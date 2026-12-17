namespace Hachimi.Services
{
    /// <summary>
    /// Recolors existing controls between the dark palette used by the designers and a
    /// light equivalent. Colors are matched by ARGB value so SystemColors constants and
    /// explicit Color.FromArgb values both translate.
    /// </summary>
    public static class Theme
    {
        private static readonly Dictionary<int, int> BackDarkToLight = new()
        {
            [unchecked((int)0xFF0B1730)] = unchecked((int)0xFFF1F5F9), // app background / card base
            [unchecked((int)0x00022D30)] = unchecked((int)0xFFF1F5F9), // transparent content tint used by designers
            [unchecked((int)0xFF12233F)] = unchecked((int)0xFFE2E8F0), // card / icon surfaces
            [unchecked((int)0xFF142640)] = unchecked((int)0xFFE2E8F0), // dialog panels
            [unchecked((int)0xFF1E3255)] = unchecked((int)0xFFCBD5E1), // hover surfaces
            [unchecked((int)0xFF182D50)] = unchecked((int)0xFFBFD0E8), // focus surfaces
        };

        private static readonly Dictionary<int, int> ForeDarkToLight = new()
        {
            [unchecked((int)0xFFFFFFFF)] = unchecked((int)0xFF0F172A), // Window / white text
            [unchecked((int)0xFFF3F3F3)] = unchecked((int)0xFF0F172A), // ControlLight text
            [unchecked((int)0xFFF0F0F0)] = unchecked((int)0xFF0F172A), // Control text
            [unchecked((int)0xFFC0C0C0)] = unchecked((int)0xFF475569), // Silver
            [unchecked((int)0xFFA9A9A9)] = unchecked((int)0xFF475569), // DarkGray empty-state text
        };

        private static readonly Dictionary<int, int> BackLightToDark = BuildReverse(BackDarkToLight);
        private static readonly Dictionary<int, int> ForeLightToDark = BuildReverse(ForeDarkToLight);

        // Reverse maps must tolerate several dark colors sharing one light target.
        private static Dictionary<int, int> BuildReverse(Dictionary<int, int> forward)
        {
            var reverse = new Dictionary<int, int>();
            foreach (var pair in forward)
            {
                if (!reverse.ContainsKey(pair.Value))
                    reverse[pair.Value] = pair.Key;
            }
            return reverse;
        }

        public static bool IsLight => AppStore.ThemeLight;

        /// <summary>Applies the persisted theme to the control tree rooted at <paramref name="root"/>.</summary>
        public static void Apply(Control root)
        {
            if (root == null) return;

            Translate(root);
            foreach (Control child in root.Controls)
                Apply(child);
        }

        private static void Translate(Control control)
        {
            int back = control.BackColor.ToArgb();
            int fore = control.ForeColor.ToArgb();

            if (IsLight)
            {
                if (BackDarkToLight.TryGetValue(back, out var lightBack)) control.BackColor = Color.FromArgb(lightBack);
                if (ForeDarkToLight.TryGetValue(fore, out var lightFore)) control.ForeColor = Color.FromArgb(lightFore);
            }
            else
            {
                if (BackLightToDark.TryGetValue(back, out var darkBack)) control.BackColor = Color.FromArgb(darkBack);
                if (ForeLightToDark.TryGetValue(fore, out var darkFore)) control.ForeColor = Color.FromArgb(darkFore);
            }
        }
    }
}
