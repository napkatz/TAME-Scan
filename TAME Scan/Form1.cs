using System.Configuration;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;
using Tame;

[assembly: System.Runtime.Versioning.SupportedOSPlatform("windows")]

namespace TAME_Scan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ApplySystemTheme();
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;

            HandleCreated += Form1_HandleCreated;
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            Resize += Form1_Resize;
            UpdateLayout();
        }

        private void Form1_HandleCreated(object? sender, EventArgs e)
        {
            SetDarkTitleBar(IsSystemInDarkMode());
        }

        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (e.Category is UserPreferenceCategory.General or UserPreferenceCategory.VisualStyle)
            {
                ApplySystemTheme();
            }
        }

        private void ApplySystemTheme()
        {
            bool isDark = IsSystemInDarkMode();

            BackColor = isDark ? Color.FromArgb(32, 32, 32) : SystemColors.Control;

            ApplyControlTheme(ApiURL, isDark);
            ApplyControlTheme(apiKey, isDark);
            ApplyControlTheme(ResponsesText, isDark);
            ApplyControlTheme(Result, isDark);

            if (isDark)
            {
                button1.FlatStyle = FlatStyle.Flat;
                button1.FlatAppearance.BorderColor = Color.FromArgb(96, 96, 96);
                button1.BackColor = Color.FromArgb(45, 45, 45);
                button1.ForeColor = Color.FromArgb(245, 245, 245);
                processingIndicator.ForeColor = Color.FromArgb(255, 181, 71);
            }
            else
            {
                button1.FlatStyle = FlatStyle.Standard;
                button1.UseVisualStyleBackColor = true;
                button1.BackColor = SystemColors.Control;
                button1.ForeColor = SystemColors.ControlText;
                processingIndicator.ForeColor = SystemColors.ControlText;
            }

            SetDarkTitleBar(isDark);
        }

        private static void ApplyControlTheme(TextBox textBox, bool isDark)
        {
            textBox.BackColor = isDark ? Color.FromArgb(45, 45, 45) : SystemColors.Window;
            textBox.ForeColor = isDark ? Color.FromArgb(245, 245, 245) : SystemColors.WindowText;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }

        private static bool IsSystemInDarkMode()
        {
            try
            {
                using var personalizeKey = Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");

                var appsUseLightTheme = personalizeKey?.GetValue("AppsUseLightTheme") as int?;
                return appsUseLightTheme is 0;
            }
            catch
            {
                return false;
            }
        }

        private void SetDarkTitleBar(bool isDark)
        {
            if (!IsHandleCreated)
            {
                return;
            }

            int useDarkMode = isDark ? 1 : 0;
            DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE,
                ref useDarkMode, Marshal.SizeOf(useDarkMode));
        }

        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute,
            ref int value, int sizeOfValue);

        private void Form1_Load(object? sender, EventArgs e)
        {
            ApiURL.Text = ConfigurationManager.AppSettings["ResponsesEndpoint"] ?? string.Empty;
            apiKey.Text = ConfigurationManager.AppSettings["ApiKey"] ?? string.Empty;
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged;
            SaveSettings();
        }

        private void SaveSettings()
        {
            var configuration = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = configuration.AppSettings.Settings;

            UpdateAppSetting(settings, "ResponsesEndpoint", ApiURL.Text);
            UpdateAppSetting(settings, "ApiKey", apiKey.Text);

            configuration.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static void UpdateAppSetting(KeyValueConfigurationCollection settings,
            string key, string value)
        {
            if (settings[key] is null)
            {
                settings.Add(key, value);
            }
            else
            {
                settings[key].Value = value;
            }
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            const int margin = 12;
            const int gap = 12;

            var contentWidth = ClientSize.Width - (margin * 2);
            ApiURL.SetBounds(margin, ApiURL.Top, contentWidth, ApiURL.Height);
            apiKey.SetBounds(margin, apiKey.Top, contentWidth, apiKey.Height);

            button1.SetBounds(
                ClientSize.Width - margin - button1.Width,
                ClientSize.Height - margin - button1.Height,
                button1.Width,
                button1.Height);

            processingIndicator.SetBounds(
                margin,
                ClientSize.Height - margin - processingIndicator.Height,
                processingIndicator.Width,
                processingIndicator.Height);

            processingIndicator.BringToFront();

            var largeTop = ResponsesText.Top;
            var largeBottom = button1.Top - gap;
            var largeHeight = Math.Max(100, largeBottom - largeTop);
            var largeWidth = (contentWidth - gap) / 2;

            ResponsesText.SetBounds(margin, largeTop, largeWidth, largeHeight);
            Result.SetBounds(margin + largeWidth + gap, largeTop,
                contentWidth - largeWidth - gap, largeHeight);
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            button1.Enabled = false;
            processingIndicator.Visible = true;
            Cursor = Cursors.WaitCursor;

            try
            {
                SaveSettings();

                using var httpClient = new HttpClient
                {
                    Timeout = TimeSpan.FromSeconds(60)
                };

                Result.Text = "";
                var analyzer = new ToolConflictAnalyzer(
                    httpClient,
                    apiKey.Text, "gpt-6-luna"
                );
                analyzer.Endpoint = ApiURL.Text;
                string requestJson = ResponsesText.Text;

                InspectionOutcome result =
                    await analyzer.AnalyzeAsync(requestJson);

                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                Result.Text =
                    $"Status: {result.Status}{Environment.NewLine}" +
                    $"Conflicts: {result.Conflicts.Count}{Environment.NewLine}" +
                    JsonSerializer.Serialize(result.Conflicts, options) +
                    Environment.NewLine +
                    $"Coverage gaps: {result.Coverage.Count}{Environment.NewLine}" +
                    JsonSerializer.Serialize(result.Coverage, options) +
                    Environment.NewLine +
                    $"Decision: {result.Action}{Environment.NewLine}" +
                    $"Tokens used: {ToolMetadataExtractor.TokensUsed}";

                if (!result.CanProceed())
                {
                    Result.Text += Environment.NewLine + "Request blocked.";
                }
            }
            finally
            {
                processingIndicator.Visible = false;
                button1.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void Result_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
