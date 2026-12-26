using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace SkyrimAutoDiag
{
    public class ManualSectionItem : INotifyPropertyChanged
    {
        public string CategoryBadge { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<string> Steps { get; set; } = new();
        public string ProTip { get; set; } = string.Empty;

        private bool _isExpanded;
        public bool IsExpanded
        {
            get => _isExpanded;
            set { _isExpanded = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded))); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        public AppConfig Config { get; } = AppConfig.LoadOrCreate();
        public ObservableCollection<DiagnosedIssue> DetectedIssues { get; } = new();
        public ObservableCollection<ManualSectionItem> FilteredManualSections { get; } = new();
        public ObservableCollection<WebSearchResultItem> WebSearchResults { get; } = new();
        public IReadOnlyList<string> AvailableGeminiModels => GeminiDiagnosticsService.AvailableModels;

        public event Action? HotkeyChanged;
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly List<string> _shots = new();
        private readonly List<ManualSectionItem> _allManualSections = new();
        private readonly SkseAndPluginScanner _scanner = new();
        private readonly CompatibleSkyrimPatcher _patcher = new();
        private readonly BackupAndReportService _backupAndReport = new();
        private readonly NexusFeaturesService _nexus = new();
        private readonly ToolWorkflowGuideService _workflowGuide = new();
        private readonly WebSolutionSearchService _webSearch = new();
        private DiagnosticReport? _lastReport;

        public ICommand LaunchSkyrimCommand { get; }
        public ICommand BuildCompatiblePatchCommand { get; }
        public ICommand RunPreFlightScanCommand { get; }
        public ICommand FixEslHeadersCommand { get; }
        public ICommand AutoDetectPathsCommand { get; }
        public ICommand CopyDiscordReportCommand { get; }
        public ICommand LaunchToolCommand { get; }
        public ICommand OpenInSseEditCommand { get; }
        public ICommand OpenWorkflowGuideCommand { get; }
        public ICommand SaveConfigCommand { get; }
        public ICommand BrowsePathCommand { get; }
        public ICommand TestGeminiApiCommand { get; }
        public ICommand OpenGeminiStudioCommand { get; }
        public ICommand ExpandAllManualCommand { get; }
        public ICommand CollapseAllManualCommand { get; }
        public ICommand ResetManualSearchCommand { get; }
        public ICommand ExecuteWebSearchCommand { get; }
        public ICommand SaveWebSearchHtmlCommand { get; }
        public ICommand OpenWebUrlCommand { get; }
        public ICommand OpenFolderCommand { get; }

        public MainViewModel()
        {
            _backupAndReport.EnsureDirectoriesExist();

            LaunchSkyrimCommand = new RelayCommand(async _ => await LaunchSkyrimAsync());
            BuildCompatiblePatchCommand = new RelayCommand(async _ => await BuildPatchAsync());
            RunPreFlightScanCommand = new RelayCommand(async _ => await PreFlightScanAsync());
            FixEslHeadersCommand = new RelayCommand(async _ => await FixEslHeadersAsync());
            AutoDetectPathsCommand = new RelayCommand(_ => AutoDetectPaths());
            CopyDiscordReportCommand = new RelayCommand(_ => CopyDiscordReport());
            LaunchToolCommand = new RelayCommand(p => LaunchTool(p as string));
            OpenInSseEditCommand = new RelayCommand(p => OpenSseEdit(p as string));
            OpenWorkflowGuideCommand = new RelayCommand(p => OpenWorkflowGuide(p as DiagnosedIssue));
            SaveConfigCommand = new RelayCommand(_ => SaveConfig());
            BrowsePathCommand = new RelayCommand(p => BrowsePath(p as string));
            TestGeminiApiCommand = new RelayCommand(async _ => await TestGeminiApiAsync());
            OpenGeminiStudioCommand = new RelayCommand(_ => OpenGeminiStudio());

            ExpandAllManualCommand = new RelayCommand(_ => SetAllManualExpanded(true));
            CollapseAllManualCommand = new RelayCommand(_ => SetAllManualExpanded(false));
            ResetManualSearchCommand = new RelayCommand(_ => ManualSearchQuery = string.Empty);

            ExecuteWebSearchCommand = new RelayCommand(async _ => await ExecuteWebSearchAsync());
            SaveWebSearchHtmlCommand = new RelayCommand(_ => SaveWebSearchHtml());
            OpenWebUrlCommand = new RelayCommand(p => OpenWebUrl(p as string));
            OpenFolderCommand = new RelayCommand(p => OpenFolder(p as string));

            // Fix 1 (PR2): restore persisted UI language (De/En/Ru) and sync the language selector
            switch (Config.Language)
            {
                case "Ru": LocalizationService.CurrentLanguage = AppLanguage.Russian; _langIndex = 2; break;
                case "En": LocalizationService.CurrentLanguage = AppLanguage.English; _langIndex = 1; break;
                default: LocalizationService.CurrentLanguage = AppLanguage.German; _langIndex = 0; break;
            }

            switch (Config.AiProvider)
            {
                case "OpenAI": _aiProviderIndex = 1; break;
                case "Local": _aiProviderIndex = 2; break;
                default: _aiProviderIndex = 0; break;
            }

            RebuildManualSections();
        }

        public string GeminiApiKey { get => Config.GeminiApiKey; set { Config.GeminiApiKey = value; Notify(); } }
        public string SelectedGeminiModel { get => Config.SelectedGeminiModel; set { Config.SelectedGeminiModel = value; Notify(); } }
        public bool UseOfflineModeOnly { get => Config.UseOfflineModeOnly; set { Config.UseOfflineModeOnly = value; Notify(); } }
        public bool GenerateSpidIni { get => Config.GenerateSpidIni; set { Config.GenerateSpidIni = value; Notify(); } }
        public string SkyrimRootPath { get => Config.SkyrimRootPath; set { Config.SkyrimRootPath = value; Notify(); } }
        public string SseEditExePath { get => Config.SseEditExePath; set { Config.SseEditExePath = value; Notify(); } }
        public string SseEditQuickCleanExePath { get => Config.SseEditQuickCleanExePath; set { Config.SseEditQuickCleanExePath = value; Notify(); } }
        public string WryeBashExePath { get => Config.WryeBashExePath; set { Config.WryeBashExePath = value; Notify(); } }
        public string LootExePath { get => Config.LootExePath; set { Config.LootExePath = value; Notify(); } }
        public string SynthesisExePath { get => Config.SynthesisExePath; set { Config.SynthesisExePath = value; Notify(); } }
        public string PandoraExePath { get => Config.PandoraExePath; set { Config.PandoraExePath = value; Notify(); } }
        public string BodySlideExePath { get => Config.BodySlideExePath; set { Config.BodySlideExePath = value; Notify(); } }
        public string BethIniExePath { get => Config.BethIniExePath; set { Config.BethIniExePath = value; Notify(); } }

        // ===== PR3: выбор ИИ-провайдера =====
        private System.Collections.Generic.List<string>? _aiProviderNames;
        public System.Collections.Generic.List<string> AiProviderNames => _aiProviderNames ??= new()
        {
            LocalizationService.Get("AiProvider_Gemini"),
            LocalizationService.Get("AiProvider_OpenAi"),
            LocalizationService.Get("AiProvider_Local")
        };

        private int _aiProviderIndex;
        public int AiProviderIndex
        {
            get => _aiProviderIndex;
            set
            {
                _aiProviderIndex = value;
                if (value == AiProviderIndex) return;
                Config.AiProvider = value switch { 1 => "OpenAI", 2 => "Local", _ => "Gemini" };
                Config.Save();
                Notify(nameof(ShowGeminiPanel));
                Notify(nameof(ShowApiKeyField));
                Notify(nameof(ShowOpenAiFields));
                Notify(nameof(ShowLocalFields));
            }
        }

        public bool ShowGeminiPanel => AiProviderIndex == 0;
        public bool ShowApiKeyField => AiProviderIndex != 2;
        public bool ShowOpenAiFields => AiProviderIndex == 1;
        public bool ShowLocalFields => AiProviderIndex == 2;

        public string OpenAiCompatibleEndpoint { get => Config.OpenAiCompatibleEndpoint; set { Config.OpenAiCompatibleEndpoint = value; Notify(); } }
        public string OpenAiCompatibleModel { get => Config.OpenAiCompatibleModel; set { Config.OpenAiCompatibleModel = value; Notify(); } }
        public string LocalAiEndpoint { get => Config.LocalAiEndpoint; set { Config.LocalAiEndpoint = value; Notify(); } }
        public string LocalAiModel { get => Config.LocalAiModel; set { Config.LocalAiModel = value; Notify(); } }

        public string AiProviderLabelText => LocalizationService.Get("Lbl_AiProvider");
        public string OpenAiEndpointLabelText => LocalizationService.Get("Lbl_OpenAiEndpoint");
        public string OpenAiModelLabelText => LocalizationService.Get("Lbl_OpenAiModel");
        public string LocalAiEndpointLabelText => LocalizationService.Get("Lbl_LocalAiEndpoint");
        public string LocalAiModelLabelText => LocalizationService.Get("Lbl_LocalAiModel");
        // ===== PR3.1: список моделей с машины =====
        public System.Collections.ObjectModel.ObservableCollection<string> AvailableAiModels { get; } = new();
        public string ModelRefreshStatusText { get; private set; } = string.Empty;
        public string RefreshModelsButtonText => LocalizationService.Get("Btn_RefreshModels");

        public System.Windows.Input.ICommand RefreshAiModelsCommand => new RelayCommand(async _ => await RefreshAiModelsAsync());

        private async System.Threading.Tasks.Task RefreshAiModelsAsync()
        {
            try
            {
                string provider = AiProviderIndex switch { 1 => "OpenAI", 2 => "Local", _ => "Gemini" };
                string endpoint = provider == "Local" ? Config.LocalAiEndpoint
                                : provider == "OpenAI" ? Config.OpenAiCompatibleEndpoint
                                : "https://generativelanguage.googleapis.com/v1beta";
                string? apiKey = provider == "Local" ? null : Config.GeminiApiKey;

                var (ok, models, msg) = await AiProviderClient.FetchModelsAsync(provider, endpoint, apiKey);
                AvailableAiModels.Clear();
                foreach (var m in models) AvailableAiModels.Add(m);
                ModelRefreshStatusText = ok
                    ? string.Format(LocalizationService.Get("Msg_ModelsFound"), models.Count)
                    : string.Format(LocalizationService.Get("Msg_ModelsFail"), msg);
                Notify(nameof(ModelRefreshStatusText));
            }
            catch (Exception ex)
            {
                ModelRefreshStatusText = string.Format(LocalizationService.Get("Msg_ModelsFail"), ex.Message);
                Notify(nameof(ModelRefreshStatusText));
            }
        }

        public string ScreenshotHotkey
        {
            get => Config.ScreenshotHotkey;
            set { Config.ScreenshotHotkey = value; Notify(); Notify(nameof(HotkeyHintText)); HotkeyChanged?.Invoke(); }
        }

        private int _selectedTabIndex = 0;
        public int SelectedTabIndex { get => _selectedTabIndex; set { _selectedTabIndex = value; Notify(); } }

        private int _reportProgressValue = 0;
        public int ReportProgressValue { get => _reportProgressValue; set { _reportProgressValue = value; Notify(); } }

        private string _reportProgressStatusText = LocalizationService.Get("Progress_Idle");
        public string ReportProgressStatusText { get => _reportProgressStatusText; set { _reportProgressStatusText = value; Notify(); } }

        private string _manualSearchQuery = string.Empty;
        public string ManualSearchQuery
        {
            get => _manualSearchQuery;
            set { _manualSearchQuery = value; Notify(); ApplyManualFilter(); }
        }

        private string _webSearchQuery = string.Empty;
        public string WebSearchQuery
        {
            get => _webSearchQuery;
            set { _webSearchQuery = value; Notify(); }
        }

        private string _webSearchStatusText = string.Empty;
        public string WebSearchStatusText
        {
            get => _webSearchStatusText;
            set { _webSearchStatusText = value; Notify(); }
        }

        private int _langIndex;
        public int SelectedLanguageIndex
        {
            get => _langIndex;
            set
            {
                _langIndex = value;
                LocalizationService.CurrentLanguage = value switch { 2 => AppLanguage.Russian, 1 => AppLanguage.English, _ => AppLanguage.German };
                Config.Language = value switch { 2 => "Ru", 1 => "En", _ => "De" }; // Fix 1: persist (De/En/Ru)
                Config.Save();
                if (_lastReport != null)
                {
                    ReportSummary = _lastReport.Summary;
                    var copy = _lastReport.DetectedIssues.ToList();
                    DetectedIssues.Clear();
                    copy.ForEach(i => DetectedIssues.Add(i));
                }
                if (ReportProgressValue == 0)
                    ReportProgressStatusText = LocalizationService.Get("Progress_Idle");
                RebuildManualSections();
                Notify(string.Empty);
            }
        }

        public string LaunchBtnText => LocalizationService.Get("Btn_Launch");
        public string BuildPatchBtnText => LocalizationService.Get("Btn_BuildPatch");
        public string ScanSkseBtnText => LocalizationService.Get("Btn_ScanSkse");
        public string FixEslBtnText => LocalizationService.Get("Btn_FixEslHeaders");
        public string AutoDetectBtnText => LocalizationService.Get("Btn_AutoDetectPaths");
        public string CopyDiscordBtnText => LocalizationService.Get("Btn_CopyDiscord");
        public string SaveConfigBtnText => LocalizationService.Get("Btn_SaveConfig");
        public string TestApiBtnText => LocalizationService.Get("Btn_TestApi");
        public string OpenStudioBtnText => LocalizationService.Get("Btn_OpenStudio");
        public string OfflineModeChkText => LocalizationService.Get("Chk_OfflineMode");
        public string SpidExportChkText => LocalizationService.Get("Chk_SpidExport");
        public string ModelSelectLabelText => LocalizationService.Get("Lbl_ModelSelect");
        public string ReportProgressLabelText => LocalizationService.Get("Lbl_ReportProgress");

        public string TabOverviewText => LocalizationService.Get("Tab_Overview");
        public string TabDiagnosticsText => LocalizationService.Get("Tab_Diagnostics");
        public string TabSettingsText => LocalizationService.Get("Tab_Settings");
        public string TabManualText => LocalizationService.Get("Tab_Manual");
        public string TabWebSearchText => LocalizationService.Get("Tab_WebSearch");

        public string ToolsHeaderText => LocalizationService.Get("Header_Tools");
        public string ReportHeaderText => LocalizationService.Get("Header_Report");
        public string SettingsHeaderText => LocalizationService.Get("Header_Settings");

        public string OverviewTitleText => LocalizationService.Get("Overview_Title");
        public string OverviewDescText => LocalizationService.Get("Overview_Desc");
        public string Feat1Title => LocalizationService.Get("Feat1_Title");
        public string Feat1Desc => LocalizationService.Get("Feat1_Desc");
        public string Feat2Title => LocalizationService.Get("Feat2_Title");
        public string Feat2Desc => LocalizationService.Get("Feat2_Desc");
        public string Feat3Title => LocalizationService.Get("Feat3_Title");
        public string Feat3Desc => LocalizationService.Get("Feat3_Desc");
        public string Feat4Title => LocalizationService.Get("Feat4_Title");
        public string Feat4Desc => LocalizationService.Get("Feat4_Desc");
        public string Feat5Title => LocalizationService.Get("Feat5_Title");
        public string Feat5Desc => LocalizationService.Get("Feat5_Desc");
        public string Feat6Title => LocalizationService.Get("Feat6_Title");
        public string Feat6Desc => LocalizationService.Get("Feat6_Desc");
        public string Feat7Title => LocalizationService.Get("Feat7_Title");
        public string Feat7Desc => LocalizationService.Get("Feat7_Desc");
        public string Feat8Title => LocalizationService.Get("Feat8_Title");
        public string Feat8Desc => LocalizationService.Get("Feat8_Desc");
        public string Feat9Title => LocalizationService.Get("Feat9_Title");
        public string Feat9Desc => LocalizationService.Get("Feat9_Desc");
        public string Feat10Title => LocalizationService.Get("Feat10_Title");
        public string Feat10Desc => LocalizationService.Get("Feat10_Desc");

        public string ManualHeaderText => LocalizationService.Get("Manual_Header");
        public string ManualSearchPlaceholderText => LocalizationService.Get("Manual_SearchPlaceholder");
        public string ManualExpandAllBtnText => LocalizationService.Get("Manual_BtnExpandAll");
        public string ManualCollapseAllBtnText => LocalizationService.Get("Manual_BtnCollapseAll");
        public string ManualResetSearchBtnText => LocalizationService.Get("Manual_BtnResetSearch");

        public string WebSearchHeaderText => LocalizationService.Get("WebSearch_Header");
        public string WebSearchDescText => LocalizationService.Get("WebSearch_Desc");
        public string WebSearchBtnText => LocalizationService.Get("WebSearch_BtnSearch");
        public string WebSearchSaveHtmlBtnText => LocalizationService.Get("WebSearch_BtnSaveHtml");
        public string WebSearchOpenUrlBtnText => LocalizationService.Get("WebSearch_BtnOpenUrl");
        public string OpenReportsFolderBtnText => LocalizationService.Get("Btn_OpenReportsFolder");
        public string OpenBackupFolderBtnText => LocalizationService.Get("Btn_OpenBackupFolder");
        public string OpenDatabasesFolderBtnText => LocalizationService.Get("Btn_OpenDatabasesFolder");
        public string OpenReportsFolderShortBtnText => LocalizationService.Get("Btn_OpenReportsFolderShort");
        public string OpenBackupFolderShortBtnText => LocalizationService.Get("Btn_OpenBackupFolderShort");
        public string ManageFoldersHeaderText => LocalizationService.Get("Lbl_ManageFolders");
        public string ApiKeyOptionalLabelText => LocalizationService.Get("Lbl_ApiKeyOptional");
        public string HotkeyLabelText => LocalizationService.Get("Lbl_HotkeyHint");
        public string IssueAutoFixBtnText => LocalizationService.Get("Btn_IssueAutoFix");
        public string IssueCheckSseEditBtnText => LocalizationService.Get("Btn_IssueCheckSseEdit");
        public string IssueOpenWorkflowBtnText => LocalizationService.Get("Btn_IssueOpenWorkflow");
        public string WindowTitle => LocalizationService.Get("Window_Title");
        public string ExternalToolsHeaderText => LocalizationService.Get("Header_ExternalTools");
        public string SkyrimRootLabelText => LocalizationService.Get("Lbl_SkyrimRoot");
        public string TabIniEditorText => LocalizationService.Get("Tab_IniEditor");
        public string ReportDirsHeaderText => LocalizationService.Get("Header_ReportDirs");

        public string SubtitleText => LocalizationService.Get("Subtitle");

        public string HotkeyHintText => string.Format(LocalizationService.Get("HotkeyHint"), ScreenshotHotkey);

        private string _reportSummary = LocalizationService.Get("Status_Ready");
        public string ReportSummary { get => _reportSummary; set { _reportSummary = value; Notify(); } }

        private string _status = LocalizationService.Get("Status_Ready");
        public string CurrentStatusText { get => _status; set { _status = value; Notify(); } }

        private void OpenFolder(string? target)
        {
            _backupAndReport.EnsureDirectoriesExist();
            string path = target switch
            {
                "Backup" => _backupAndReport.BackupFolderPath,
                "Reports" => _backupAndReport.ReportsFolderPath,
                "Database" => AppConfig.DatabaseFolderPath,
                _ => AppDomain.CurrentDomain.BaseDirectory
            };

            try
            {
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true });
            }
            catch (Exception ex) { CurrentStatusText = ex.Message; }
        }

        private void OpenGeminiStudio()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://aistudio.google.com/app/apikey",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                CurrentStatusText = string.Format(LocalizationService.Get("Status_BrowserError"), ex.Message);
            }
        }

        private async Task ExecuteWebSearchAsync()
        {
            bool isDe = LocalizationService.CurrentLanguage == AppLanguage.German;
            bool isRu = LocalizationService.CurrentLanguage == AppLanguage.Russian;
            if (string.IsNullOrWhiteSpace(WebSearchQuery))
            {
                WebSearchStatusText = isRu
                    ? "Опишите проблему в поле поиска."
                    : isDe
                    ? "Bitte beschreibe zuerst dein Problem im Eingabefeld."
                    : "Please describe your issue in the input box first.";
                return;
            }

            WebSearchStatusText = isRu
                ? $"Ищу решения (Reddit r/skyrimmods, локальная база и ИИ) для: '{WebSearchQuery}'..."
                : isDe
                ? $"Suche nach Lösungen (Reddit r/skyrimmods, lokale DB & KI) für: '{WebSearchQuery}'..."
                : $"Searching for solutions (Reddit r/skyrimmods, local DB & AI) to: '{WebSearchQuery}'...";
            CurrentStatusText = WebSearchStatusText;

            var hits = await _webSearch.SearchSolutionsOnlineAsync(WebSearchQuery, Config, isDe);
            WebSearchResults.Clear();
            foreach (var h in hits)
                WebSearchResults.Add(h);

            WebSearchStatusText = isRu
                ? $"Найдено решений и советов сообщества: {WebSearchResults.Count}."
                : isDe
                ? $"{WebSearchResults.Count} passende Lösungsansätze und Community-Beiträge gefunden."
                : $"Found {WebSearchResults.Count} matching solutions and community posts.";
            CurrentStatusText = WebSearchStatusText;
        }

        private void SaveWebSearchHtml()
        {
            if (WebSearchResults.Count == 0) return;
            bool isDe = LocalizationService.CurrentLanguage == AppLanguage.German;
            bool isRu = LocalizationService.CurrentLanguage == AppLanguage.Russian;
            string path = _webSearch.SaveWebSearchAsHtmlReport(WebSearchQuery, WebSearchResults.ToList(), isDe);
            CurrentStatusText = isRu
                ? $"Результаты поиска сохранены в HTML-отчёт: Berichte\\{Path.GetFileName(path)}"
                : isDe
                ? $"Suchergebnisse als HTML-Bericht gespeichert: Berichte\\{Path.GetFileName(path)}"
                : $"Search results saved as HTML report: Berichte\\{Path.GetFileName(path)}";
        }

        private void OpenWebUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            try
            {
                Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex) { CurrentStatusText = ex.Message; }
        }

        private void RebuildManualSections()
        {
            bool isDe = LocalizationService.CurrentLanguage == AppLanguage.German;
            bool isRu = LocalizationService.CurrentLanguage == AppLanguage.Russian;
            _allManualSections.Clear();

            var chapters = UserManualService.LoadOrCreateManual();
            bool first = true;

            foreach (var ch in chapters)
            {
                _allManualSections.Add(new ManualSectionItem
                {
                    CategoryBadge = isRu && !string.IsNullOrEmpty(ch.BadgeRu) ? ch.BadgeRu : (isDe ? ch.BadgeDe : ch.BadgeEn),
                    Title = isRu && !string.IsNullOrEmpty(ch.TitleRu) ? ch.TitleRu : (isDe ? ch.TitleDe : ch.TitleEn),
                    Summary = isRu && !string.IsNullOrEmpty(ch.SummaryRu) ? ch.SummaryRu : (isDe ? ch.SummaryDe : ch.SummaryEn),
                    Steps = new List<string>(isRu && ch.DetailsRu != null && ch.DetailsRu.Count > 0 ? ch.DetailsRu : (isDe ? ch.DetailsDe : ch.DetailsEn)),
                    ProTip = isRu && !string.IsNullOrEmpty(ch.ProTipRu) ? ch.ProTipRu : (isDe ? ch.ProTipDe : ch.ProTipEn),
                    IsExpanded = first
                });
                first = false;
            }

            ApplyManualFilter();
        }

        private void ApplyManualFilter()
        {
            FilteredManualSections.Clear();
            string q = (_manualSearchQuery ?? string.Empty).Trim();

            foreach (var sec in _allManualSections)
            {
                if (string.IsNullOrEmpty(q) ||
                    sec.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    sec.Summary.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    sec.CategoryBadge.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    sec.ProTip.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    sec.Steps.Any(s => s.Contains(q, StringComparison.OrdinalIgnoreCase)))
                {
                    if (!string.IsNullOrEmpty(q))
                        sec.IsExpanded = true;
                    FilteredManualSections.Add(sec);
                }
            }
        }

        private void SetAllManualExpanded(bool expanded)
        {
            foreach (var sec in FilteredManualSections)
                sec.IsExpanded = expanded;
        }

        private void SaveConfig()
        {
            Config.Save();
            HotkeyChanged?.Invoke();
            CurrentStatusText = $"{LocalizationService.Get("Status_ConfigSaved")} [{ScreenshotHotkey}]";
        }

        private void OpenWorkflowGuide(DiagnosedIssue? issue)
        {
            if (issue == null) return;
            bool isDe = LocalizationService.CurrentLanguage == AppLanguage.German;
            bool isRu = LocalizationService.CurrentLanguage == AppLanguage.Russian;
            string htmlPath = _workflowGuide.GenerateAndOpenStandaloneWorkflowHtml(issue, isDe, isRu);
            var wf = _workflowGuide.FindBestWorkflowForIssue(issue);

            CurrentStatusText = isRu
                ? $"Инструкция ({wf.ToolDisplayName}) открыта: Berichte\\{Path.GetFileName(htmlPath)}"
                : isDe
                ? $"Tool-Workflow ({wf.ToolDisplayName}) als HTML geöffnet: Berichte\\{Path.GetFileName(htmlPath)}"
                : $"Tool workflow ({wf.ToolDisplayName}) opened as HTML: Berichte\\{Path.GetFileName(htmlPath)}";
        }

        private void AutoDetectPaths()
        {
            int count = _nexus.AutoDetectPaths(Config);
            Notify(string.Empty);
            CurrentStatusText = string.Format(LocalizationService.Get("Status_AutoDetectDone"), count);
        }

        private async Task FixEslHeadersAsync()
        {
            try
            {
                ReportProgressValue = 30;
                CurrentStatusText = LocalizationService.Get("Status_EslScanning");
                ReportProgressStatusText = CurrentStatusText;

                int fixedCount = await Task.Run(() =>
                    _nexus.UpgradeOutdatedEslHeaders(Config.SkyrimDataPath, _backupAndReport.BackupFolderPath));

                ReportProgressValue = 100;
                CurrentStatusText = string.Format(LocalizationService.Get("Status_EslDone"), fixedCount);
                ReportProgressStatusText = CurrentStatusText;
            }
            catch (Exception ex)
            {
                ReportProgressValue = 0;
                CurrentStatusText = ex.Message;
            }
        }

        private void CopyDiscordReport()
        {
            try
            {
                string md = _nexus.BuildAnonymizedDiscordMarkdown(_lastReport, ReportSummary);
                Clipboard.SetText(md);
                CurrentStatusText = LocalizationService.Get("Status_DiscordCopied");
            }
            catch (Exception ex) { CurrentStatusText = ex.Message; }
        }

        private async Task TestGeminiApiAsync()
        {
            CurrentStatusText = LocalizationService.Get("Status_ApiTesting");

            var service = new GeminiDiagnosticsService(Config.GeminiApiKey, Config.SelectedGeminiModel, Config);
            var (ok, workingModel, msg) = await service.TestConnectionAsync();

            if (ok && SelectedGeminiModel != workingModel)
            {
                SelectedGeminiModel = workingModel;
            }
            Config.Save();

            CurrentStatusText = ok ? msg : LocalizationService.Get("Status_ApiFailed");
            MessageBox.Show(msg, ok ? (AiProviderIndex switch { 1 => "OpenAI API Test: OK", 2 => "Проверка локального ИИ: OK", _ => "Gemini API Test: OK" }) : (AiProviderIndex switch { 1 => "OpenAI API Info", 2 => "Проверка локального ИИ", _ => "Gemini API Info" }),
                MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void BrowsePath(string? key)
        {
            if (key == "SkyrimRoot")
            {
                using var fd = new FolderBrowserDialog();
                if (fd.ShowDialog() == DialogResult.OK) { SkyrimRootPath = fd.SelectedPath; Config.Save(); }
                return;
            }
            using var ofd = new OpenFileDialog { Filter = "Exe (*.exe)|*.exe" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            switch (key)
            {
                case "SSEEdit": SseEditExePath = ofd.FileName; break;
                case "SSEEditQuickClean": SseEditQuickCleanExePath = ofd.FileName; break;
                case "WryeBash": WryeBashExePath = ofd.FileName; break;
                case "LOOT": LootExePath = ofd.FileName; break;
                case "Synthesis": SynthesisExePath = ofd.FileName; break;
                case "Pandora": PandoraExePath = ofd.FileName; break;
                case "BodySlide": BodySlideExePath = ofd.FileName; break;
                case "BethINI": BethIniExePath = ofd.FileName; break;
            }
            Config.Save();
        }

        public void CaptureInGameMicScreenshot()
        {
            if (!IsSkyrimOrToolActive()) return;
            try
            {
                string dir = Path.Combine(Path.GetTempPath(), "SkyrimAutoDiag_Session");
                Directory.CreateDirectory(dir);
                string file = Path.Combine(dir, $"mic_{DateTime.Now:HHmmss}.png");
                var b = Screen.PrimaryScreen?.Bounds ?? new Rectangle(0, 0, 1920, 1080);
                using var bmp = new Bitmap(b.Width, b.Height);
                using (var g = Graphics.FromImage(bmp)) g.CopyFromScreen(Point.Empty, Point.Empty, b.Size);
                bmp.Save(file, ImageFormat.Png);
                _shots.Add(file);
                SystemSounds.Beep.Play();
                bool isRuShot = LocalizationService.CurrentLanguage == AppLanguage.Russian;
                CurrentStatusText = isRuShot
                    ? $"Скриншот [{ScreenshotHotkey}] сохранён ({_shots.Count})."
                    : $"Screenshot [{ScreenshotHotkey}] saved ({_shots.Count}).";
            }
            catch (Exception ex) { CurrentStatusText = ex.Message; }
        }

        private bool IsSkyrimOrToolActive()
        {
            try
            {
                IntPtr hwnd = GetForegroundWindow();
                if (hwnd == IntPtr.Zero) return false;
                GetWindowThreadProcessId(hwnd, out uint pid);
                using var proc = Process.GetProcessById((int)pid);
                string name = proc.ProcessName;
                return name.Contains("Skyrim", StringComparison.OrdinalIgnoreCase) ||
                       name.Contains("SkyrimAutoDiag", StringComparison.OrdinalIgnoreCase);
            }
            catch { return true; }
        }

        private async Task LaunchSkyrimAsync()
        {
            _shots.Clear();
            var start = DateTime.Now;
            if (!File.Exists(Config.SkseLoaderPath))
            {
                bool isRuLaunch = LocalizationService.CurrentLanguage == AppLanguage.Russian;
                CurrentStatusText = isRuLaunch
                    ? $"Отсутствует: {Config.SkseLoaderPath}"
                    : $"Missing: {Config.SkseLoaderPath}";
                return;
            }

            SelectedTabIndex = 1;
            ReportProgressValue = 5;
            ReportProgressStatusText = LocalizationService.Get("Status_Backup");

            try
            {
                string zipName = await Task.Run(() => _backupAndReport.CreatePreLaunchBackupZip(Config.SkyrimRootPath));
                ReportProgressValue = 12;
                ReportProgressStatusText = string.Format(LocalizationService.Get("Status_BackupOk"), zipName, LocalizationService.Get("Status_Running"));
            }
            catch (Exception ex) { CurrentStatusText = string.Format(LocalizationService.Get("Status_BackupWarning"), ex.Message); }

            try
            {
                var p = Process.Start(new ProcessStartInfo
                {
                    FileName = Config.SkseLoaderPath,
                    WorkingDirectory = Config.SkyrimRootPath
                });
                if (p != null) await p.WaitForExitAsync();
            }
            catch (Exception ex) { CurrentStatusText = ex.Message; return; }

            ReportProgressValue = 20;
            ReportProgressStatusText = LocalizationService.Get("Status_Analyzing");

            var log = Directory.Exists(Config.SkseLogFolder)
                ? new DirectoryInfo(Config.SkseLogFolder).GetFiles("crash-*.log")
                    .Where(f => f.CreationTime >= start)
                    .OrderByDescending(f => f.CreationTime).FirstOrDefault()
                : null;

            string excerpt = log != null
                ? string.Join("\n", (await File.ReadAllLinesAsync(log.FullName)).Take(130))
                : (LocalizationService.CurrentLanguage == AppLanguage.Russian ? "CTD не найден." : "No CTD.");

            var (scan, papyrus) = await Task.Run(() =>
            {
                var s = _scanner.ScanEnvironment(Config.SkyrimRootPath, Config.SkseLogFile);
                var pap = _scanner.AnalyzePapyrusLog();
                return (s, pap);
            });

            string combinedWarnings = scan.ToFormattedSummary() + "\n--- PAPYRUS LOG ---\n" + papyrus;

            bool hasApiKey = !string.IsNullOrWhiteSpace(Config.GeminiApiKey) &&
                             Config.GeminiApiKey != "DEIN_GEMINI_API_KEY_HIER";

            DiagnosticReport? rep = null;
            string engineUsed = LocalizationService.CurrentLanguage == AppLanguage.Russian ? "Офлайн-движок" : "Offline Engine";

            if (!Config.UseOfflineModeOnly && hasApiKey)
            {
                var progressReporter = new Progress<(int Percent, string StatusMessage)>(u =>
                {
                    ReportProgressValue = u.Percent;
                    ReportProgressStatusText = u.StatusMessage;
                });

                try
                {
                    var gemini = new GeminiDiagnosticsService(Config.GeminiApiKey, Config.SelectedGeminiModel, Config);
                    rep = await gemini.AnalyzeSessionAsync(excerpt, combinedWarnings, _shots, progressReporter);
                    engineUsed = gemini.LastUsedModel;
                }
                catch
                {
                    rep = _nexus.AnalyzeOffline(excerpt, combinedWarnings, _shots);
                    engineUsed = LocalizationService.CurrentLanguage == AppLanguage.Russian ? "Офлайн-резерв" : "Offline Fallback";
                }
            }
            else
            {
                ReportProgressValue = 65;
                rep = await Task.Run(() => _nexus.AnalyzeOffline(excerpt, combinedWarnings, _shots));
            }

            if (rep != null)
            {
                _lastReport = rep;
                ReportSummary = rep.Summary;
                DetectedIssues.Clear();
                rep.DetectedIssues.ForEach(i => DetectedIssues.Add(i));

                var (dePath, enPath, ruPath) = _backupAndReport.GenerateBilingualHtmlReports(rep, combinedWarnings, _shots);
                ReportProgressValue = 100;
                string donePath = LocalizationService.CurrentLanguage == AppLanguage.Russian ? ruPath : enPath;
                string done = string.Format(LocalizationService.Get("Status_Done"), engineUsed, Path.GetFileName(donePath));
                ReportProgressStatusText = done;
                CurrentStatusText = done;
            }
        }

        private async Task PreFlightScanAsync()
        {
            SelectedTabIndex = 1;
            ReportProgressValue = 25;
            CurrentStatusText = LocalizationService.Get("Status_Scanning");
            ReportProgressStatusText = CurrentStatusText;

            var (s, combined, rep) = await Task.Run(() =>
            {
                var scanRes = _scanner.ScanEnvironment(Config.SkyrimRootPath, Config.SkseLogFile);
                string comb = scanRes.ToFormattedSummary() + "\n" + _scanner.AnalyzePapyrusLog();
                var offlineRep = _nexus.AnalyzeOffline(LocalizationService.CurrentLanguage == AppLanguage.Russian ? "CTD не найден." : "No CTD.", comb, _shots);
                return (scanRes, comb, offlineRep);
            });

            _lastReport = rep;
            ReportSummary = combined;
            DetectedIssues.Clear();
            _lastReport.DetectedIssues.ForEach(i => DetectedIssues.Add(i));
            ReportProgressValue = 100;
            ReportProgressStatusText = s.IsHealthy ? LocalizationService.Get("Status_ScanOk") : string.Format(LocalizationService.Get("Status_ScanErrors"), s.Errors.Count, s.Warnings.Count);
            CurrentStatusText = ReportProgressStatusText;
        }

        private async Task BuildPatchAsync()
        {
            try
            {
                ReportProgressValue = 25;
                CurrentStatusText = LocalizationService.Get("Status_Building");
                ReportProgressStatusText = CurrentStatusText;

                int n = await Task.Run(() =>
                    _patcher.BuildCompatiblePatch(Config.SkyrimDataPath, Config.GenerateSpidIni));

                ReportProgressValue = 100;
                CurrentStatusText = $"{LocalizationService.Get("Patch_Success")} ({n} Records).";
                ReportProgressStatusText = CurrentStatusText;
            }
            catch (Exception ex)
            {
                ReportProgressValue = 0;
                CurrentStatusText = ex.Message;
            }
        }

        private void LaunchTool(string? key)
        {
            if (key == "SSEEditQuickClean")
            {
                string qacExe = File.Exists(Config.SseEditQuickCleanExePath)
                    ? Config.SseEditQuickCleanExePath
                    : Config.SseEditExePath;

                if (File.Exists(qacExe))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = qacExe,
                        Arguments = $"-quickautoclean -D:\"{Config.SkyrimDataPath}\"",
                        WorkingDirectory = Path.GetDirectoryName(qacExe),
                        UseShellExecute = true
                    });
                }
                else
                {
                    CurrentStatusText = LocalizationService.CurrentLanguage == AppLanguage.Russian ? $"SSEEdit Quick Auto Clean не найден: {qacExe}" : $"SSEEdit Quick Auto Clean not found: {qacExe}";
                }
                return;
            }

            string? p = key switch
            {
                "SSEEdit" => Config.SseEditExePath,
                "WryeBash" => Config.WryeBashExePath,
                "LOOT" => Config.LootExePath,
                "Synthesis" => Config.SynthesisExePath,
                "Pandora" => Config.PandoraExePath,
                "BodySlide" => Config.BodySlideExePath,
                "BethINI" => Config.BethIniExePath,
                _ => null
            };
            if (!string.IsNullOrEmpty(p) && File.Exists(p))
                Process.Start(new ProcessStartInfo { FileName = p, WorkingDirectory = Path.GetDirectoryName(p), UseShellExecute = true });
            else
                CurrentStatusText = LocalizationService.CurrentLanguage == AppLanguage.Russian ? $"Инструмент не найден: {p}" : $"Tool not found: {p}";
        }

        private void OpenSseEdit(string? plugin)
        {
            if (File.Exists(Config.SseEditExePath))
                Process.Start(new ProcessStartInfo { FileName = Config.SseEditExePath, Arguments = $"-D:\"{Config.SkyrimDataPath}\" \"{plugin}\"" });
        }

        protected void Notify([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

