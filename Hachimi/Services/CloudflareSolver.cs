using Microsoft.Web.WebView2.WinForms;
using Microsoft.Web.WebView2.Core;

namespace Hachimi.Services
{
    /// <summary>
    /// Uses an embedded WebView2 (real Chromium/Edge engine) to navigate to
    /// mangadex.org and let Cloudflare's JS challenge solve itself in the browser.
    /// Once solved, it extracts the resulting cookies and passes them back so
    /// every subsequent HttpClient call carries a valid cf_clearance token.
    /// </summary>
    public static class CloudflareSolver
    {
        // Thread-safe gate: only one solve in flight at a time.
        private static readonly SemaphoreSlim _solveLock = new(1, 1);
        private static bool _solved;

        /// <summary>
        /// Ensures the Cloudflare clearance cookies are present. Silently
        /// no-ops when already solved. Called once at startup and whenever
        /// the app detects an HTML challenge response.
        /// </summary>
        public static async Task EnsureClearedAsync()
        {
            if (_solved) return;
            await _solveLock.WaitAsync();
            try
            {
                if (_solved) return; // double-check after acquiring
                await SolveAsync();
                _solved = true;
            }
            catch
            {
                // If the solve fails (e.g. no WebView2 runtime), callers continue
                // as before — the solve is best-effort.
            }
            finally
            {
                _solveLock.Release();
            }
        }

        private static async Task SolveAsync()
        {
            var tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            cts.Token.Register(() => tcs.TrySetCanceled());

            // Run everything on the UI thread since WebView2 is a WinForms control.
            await Application.OpenForms[0].InvokeAsync(async () =>
            {
                await DoSolveOnUiThreadAsync(tcs);
            });

            await tcs.Task; // propagates cancellation / exceptions
        }

        private static async Task DoSolveOnUiThreadAsync(TaskCompletionSource<string> tcs)
        {
            var wv = new WebView2 { Visible = false, Width = 1, Height = 1 };
            var host = new Form
            {
                ShowInTaskbar = false,
                WindowState = FormWindowState.Minimized,
                FormBorderStyle = FormBorderStyle.None,
                Width = 1,
                Height = 1
            };
            host.Controls.Add(wv);

            await wv.EnsureCoreWebView2Async(null);
            wv.CoreWebView2.Settings.UserAgent =
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 " +
                "(KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

            void OnNavigated(object? sender, CoreWebView2NavigationCompletedEventArgs e)
            {
                // After navigation completes, poll for cf_clearance appearance.
                _ = PollForCookiesAsync(wv, host, tcs);
            }

            wv.CoreWebView2.NavigationCompleted += OnNavigated;
            host.Show();
            wv.CoreWebView2.Navigate("https://mangadex.org/");
        }

        private static async Task PollForCookiesAsync(
            WebView2 wv,
            Form host,
            TaskCompletionSource<string> tcs)
        {
            for (int i = 0; i < 30; i++)
            {
                try
                {
                    var cookies = await wv.CoreWebView2.CookieManager
                        .GetCookiesAsync("https://mangadex.org");

                    string? clearance = null;
                    foreach (var cookie in cookies)
                        if (cookie.Name == "cf_clearance") { clearance = cookie.Value; break; }

                    if (!string.IsNullOrEmpty(clearance))
                    {
                        // Inject all relevant cookies into the shared HttpClient handler.
                        var cookieHeader = string.Join("; ", cookies
                            .Where(c => c.Domain.Contains("mangadex.org"))
                            .Select(c => $"{c.Name}={c.Value}"));

                        MangaDexService.ApplyClearanceCookies(cookieHeader,
                            wv.CoreWebView2.Settings.UserAgent);

                        tcs.TrySetResult(clearance);

                        host.Invoke(() => host.Close());
                        return;
                    }
                }
                catch
                {
                    // Poll failure is non-fatal; keep waiting.
                }
                await Task.Delay(1000);
            }

            // 30-second timeout: proceed without clearance.
            tcs.TrySetCanceled();
            try { host.Invoke(() => host.Close()); } catch { }
        }
    }
}
