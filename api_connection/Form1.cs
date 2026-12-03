
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace api_connecction
{
    public partial class Form1 : Form
    {
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();

            this.Shown += Form1_Shown;
        }

      private async void Form1_Shown(object sender, EventArgs e)
{
    // debugger
    MessageBox.Show("Starting API test...");

    await TestApiConnectionAsync();

    MessageBox.Show("API test SUCCESSFUL!");
        }


        // API connection
        // Don't touch this
        // TODO: Add more extensive error handling and logging, RLS if possible??, display image,
        // more specific information retrieved from the API, and more information about the manga (like description, chapters, etc.)

        private async Task TestApiConnectionAsync()
        {   
            //endpoint
            string url = "https://graphql.anilist.co";

            
            string query = @"
    query ($search: String) {
        Page(page: 1, perPage: 5) {
            media(search: $search, type: MANGA) {
                id
                title {
                    romaji
                    english
                }
                coverImage {
                    large
                }
                averageScore
                genres
            }
        }
    }";

            try
            {
                using HttpClient client = new HttpClient();

                
                client.Timeout = TimeSpan.FromSeconds(30);

                var requestData = new
                {
                    query = query,
                    variables = new
                    {
                        // Changable search term for testing different manga titles. This value will be changed by search function in the UI
                        search = "Boku no Hero Academia"
                    }
                };

                //json as temporary storage
                string requestJson =
                    JsonSerializer.Serialize(requestData);

                using StringContent content = new StringContent(
                    requestJson,
                    Encoding.UTF8,
                    "application/json"
                );

                MessageBox.Show("Connecting to AniList API...");

                HttpResponseMessage response =
                    await client.PostAsync(url, content);

                string json =
                    await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();

                using JsonDocument document =
                    JsonDocument.Parse(json);

                JsonElement root = document.RootElement;


                //debugger
                if (root.TryGetProperty("errors", out JsonElement errors))
                {
                    throw new Exception(errors.ToString());
                }

                //this entire line is for testing purposes, but still don't touch it

                JsonElement mangaList = root
                    .GetProperty("data")
                    .GetProperty("Page")
                    .GetProperty("media");

                StringBuilder results = new StringBuilder();

                results.AppendLine("ANILIST CONNECTION SUCCESSFUL!");
                results.AppendLine();

                foreach (JsonElement manga in mangaList.EnumerateArray())
                {
                    JsonElement titles = manga.GetProperty("title");

                    string title =
                        titles.GetProperty("english").GetString()
                        ?? titles.GetProperty("romaji").GetString()
                        ?? "Unknown";

                    string coverUrl = manga
                        .GetProperty("coverImage")
                        .GetProperty("large")
                        .GetString() ?? "No cover available";

                    string rating = "Not rated";

                    if (manga.TryGetProperty("averageScore",
                        out JsonElement score) &&
                        score.ValueKind == JsonValueKind.Number)
                    {
                        rating = score.GetInt32().ToString();
                    }

                    results.AppendLine("Title: " + title);
                    results.AppendLine("Rating: " + rating);
                    results.AppendLine("Cover URL: " + coverUrl);
                    results.AppendLine("----------------------------");
                }

                MessageBox.Show(
                    results.ToString(),
                    "AniList Manga Search"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "API ERROR"
                );
            }
        }
    }
}
