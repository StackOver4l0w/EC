namespace EC.GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            InitializeUi();
            WireEvents();

            // Применяем авто-выбор сразу при запуске
            ApplyAutoFontFromEncoding();
        }

        private void InitializeUi()
        {
            // Encoding
            comboEncoding.Items.Clear();
            comboEncoding.Items.Add("ANSI → Unicode");
            comboEncoding.Items.Add("Unicode → ANSI");
            comboEncoding.SelectedIndex = 0;

            // Font
            comboFont.Items.Clear();
            comboFont.Items.Add("Sylfaen");
            comboFont.Items.Add("Arial");
            comboFont.SelectedIndex = 0;

            // Custom font: по умолчанию пустой
            textBoxFontCustom.Text = string.Empty;
        }

        private void WireEvents()
        {
            comboEncoding.SelectedIndexChanged += comboEncoding_SelectedIndexChanged;
            textBoxFontCustom.Leave += textBoxFontCustom_Leave;
        }

        // =========================
        //  Encoding -> Auto Font
        // =========================

        private void comboEncoding_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Если пользователь ввёл кастомный шрифт — НЕ меняем автоматически
            if (HasCustomFont())
                return;

            ApplyAutoFontFromEncoding();
        }

        private void ApplyAutoFontFromEncoding()
        {
            // 0 = ANSI → Unicode => Sylfaen
            // 1 = Unicode → ANSI => Arial
            string desiredFont = comboEncoding.SelectedIndex == 0 ? "Sylfaen" : "Arial";

            SelectFontInCombo(desiredFont);
            LogInfo($"Encoding changed -> Auto Font: {desiredFont}");
        }

        // =========================
        //  Custom Font
        // =========================

        private void textBoxFontCustom_Leave(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFontCustom.Text))
            {
                ApplyAutoFontFromEncoding();
                LogInfo("Custom font cleared -> using auto font");
            }
            else
            {
                LogInfo($"Custom font set: {textBoxFontCustom.Text.Trim()}");
            }
        }

        private bool HasCustomFont()
            => !string.IsNullOrWhiteSpace(textBoxFontCustom.Text);

        private string GetFontNameForConversion()
        {
            // Приоритет: Custom font
            var custom = textBoxFontCustom.Text.Trim();
            if (!string.IsNullOrWhiteSpace(custom))
                return custom;

            // Иначе берём из comboFont
            return comboFont.SelectedItem?.ToString() ?? "Sylfaen";
        }

        private void SelectFontInCombo(string fontName)
        {
            for (int i = 0; i < comboFont.Items.Count; i++)
            {
                if (string.Equals(comboFont.Items[i]?.ToString(), fontName, StringComparison.OrdinalIgnoreCase))
                {
                    comboFont.SelectedIndex = i;
                    return;
                }
            }

            // Если шрифта нет в списке — добавим и выберем
            comboFont.Items.Add(fontName);
            comboFont.SelectedItem = fontName;
        }

        // =========================
        //  Browse File / Folder
        // =========================

        private void btnBrowseFile_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog();
            dlg.Filter = "Word/Excel files|*.doc;*.docx;*.xls;*.xlsx|All files|*.*";

            if (dlg.ShowDialog(this) == DialogResult.OK)
                txtPath.Text = dlg.FileName;
        }

        private void btnBrowseFolder_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog();

            if (dlg.ShowDialog(this) == DialogResult.OK)
                txtPath.Text = dlg.SelectedPath;
        }

        // =========================
        //  Convert (пока тест)
        // =========================

        private void btnConvert_Click(object? sender, EventArgs e)
        {
            progressBar.Value = 0;

            LogInfo("Conversion started");
            LogInfo("Font for conversion: " + GetFontNameForConversion());

            // Тут позже будет реальная конвертация
        }

        // =========================
        //  Logging
        // =========================

        private void Log(string prefix, string message)
        {
            string line = $"[{DateTime.Now:HH:mm:ss}] {prefix} {message}";
            richLog.AppendText(line + Environment.NewLine);
            richLog.SelectionStart = richLog.Text.Length;
            richLog.ScrollToCaret();
        }

        private void LogInfo(string msg) => Log("INFO", msg);
    }
}