using System.Collections.Generic;

namespace SkyrimAutoDiag
{
    public enum AppLanguage { German, English, Russian }

    public static class LocalizationService
    {
        public static AppLanguage CurrentLanguage { get; set; } = AppLanguage.German;

        private static readonly Dictionary<string, (string De, string En, string Ru)> _strings = new()
        {
            ["Btn_Launch"] = (
                "Skyrim AE (SKSE) starten & überwachen",
                "Launch & Monitor Skyrim AE (SKSE)",
                "Запустить и контролировать Skyrim AE (SKSE)"),
            ["Btn_BuildPatch"] = (
                "Kompatibilitäts-Patch + SPID erstellen",
                "Build Compatibility Patch + SPID",
                "Создать патч совместимости + SPID"),
            ["Btn_ScanSkse"] = (
                "SKSE, Save, DDS & Load Order prüfen",
                "Scan SKSE, Save, DDS & Load Order",
                "Проверить SKSE, сохранения, DDS и порядок загрузки"),
            ["Btn_FixEslHeaders"] = (
                "ESL-Header (< 1.71) automatisch reparieren",
                "Auto-Fix ESL Headers (< 1.71)",
                "Автоматически починить ESL-заголовки (< 1.71)"),
            ["Btn_AutoDetectPaths"] = (
                "Pfade automatisch erkennen (Registry & Laufwerke)",
                "Auto-Detect Paths (Registry & Drives)",
                "Определить пути автоматически (реестр и диски)"),
            ["Btn_CopyDiscord"] = (
                "Bericht für Discord / Reddit kopieren (Anonymisiert)",
                "Copy Report for Discord / Reddit (Anonymized)",
                "Скопировать отчёт для Discord / Reddit (анонимизированный)"),
            ["Btn_SaveConfig"] = (
                "Einstellungen dauerhaft speichern",
                "Save Configuration Permanently",
                "Сохранить настройки навсегда"),
            ["Btn_TestApi"] = (
                "API & Modell testen",
                "Test API & Model",
                "Проверить API и модель"),
            ["Btn_OpenStudio"] = (
                "🔑 API Key erstellen (Google AI Studio)",
                "🔑 Create API Key (Google AI Studio)",
                "🔑 Создать API-ключ (Google AI Studio)"),
                        ["AiProvider_Gemini"] = (
                "Google Gemini (Cloud)",
                "Google Gemini (cloud)",
                "Google Gemini (облако)"),
            ["AiProvider_OpenAi"] = (
                "OpenAI-kompatible API (OpenRouter, Groq, OpenAI...)",
                "OpenAI-compatible API (OpenRouter, Groq, OpenAI...)",
                "OpenAI-совместимый API (OpenRouter, Groq, OpenAI…)"),
            ["AiProvider_Local"] = (
                "Lokale KI auf diesem PC (Ollama / LM Studio)",
                "Local AI on this PC (Ollama / LM Studio)",
                "Локальный ИИ на этом ПК (Ollama / LM Studio)"),
            ["Lbl_AiProvider"] = (
                "KI-Anbieter:",
                "AI provider:",
                "ИИ-провайдер:"),
            ["Lbl_OpenAiEndpoint"] = (
                "API-Adresse (endpoint):",
                "API endpoint:",
                "API-адрес (endpoint):"),
            ["Lbl_OpenAiModel"] = (
                "Modellname:",
                "Model name:",
                "Имя модели:"),
            ["Lbl_LocalAiEndpoint"] = (
                "Adresse des lokalen Servers:",
                "Local server address:",
                "Адрес локального сервера:"),
            ["Lbl_LocalAiModel"] = (
                "Modellname (z.B. llama3.1):",
                "Model name (e.g. llama3.1):",
                "Имя модели (например, llama3.1):"),
            ["Btn_RefreshModels"] = (
                "🔄 Aktualisieren",
                "🔄 Refresh list",
                "🔄 Обновить список"),
            ["Msg_ModelsFound"] = (
                "Gefundene Modelle: {0}",
                "Models found: {0}",
                "Найдено моделей: {0}"),
            ["Msg_ModelsFail"] = (
                "Server antwortet nicht: {0}",
                "Server not responding: {0}",
                "Сервер не отвечает: {0}"),["Chk_OfflineMode"] = (
                "Lokaler Offline-Modus (Keine Gemini KI / Kein API-Key erforderlich)",
                "Local Offline Mode (No Gemini AI / No API Key required)",
                "Локальный офлайн-режим (без Gemini AI / без API-ключа)"),
            ["Chk_SpidExport"] = (
                "Zusätzlich konfliktfreie SPID-Datei (AutoDiag_DISTR.ini) erzeugen",
                "Also generate conflict-free SPID file (AutoDiag_DISTR.ini)",
                "Дополнительно создать бесконфликтный SPID-файл (AutoDiag_DISTR.ini)"),
            ["Lbl_ModelSelect"] = (
                "Bevorzugtes Gemini KI-Modell (wechselt bei Ausfall automatisch auf aktuelle 3.x Modelle):",
                "Preferred Gemini AI Model (auto-switches to current 3.x models on failure):",
                "Предпочитаемая модель Gemini AI (при сбое автоматически переключается на актуальные модели 3.x):"),
            ["Lbl_ReportProgress"] = (
                "Fortschritt der Diagnose & Berichterstellung:",
                "Diagnostics & Report Generation Progress:",
                "Ход диагностики и формирования отчёта:"),
            ["Progress_Idle"] = (
                "Bereit. Warte auf Spielsitzung oder Diagnose-Start...",
                "Idle. Waiting for game session or diagnostic start...",
                "Жду запуска игры или диагностики..."),
            ["Tab_Overview"] = (
                "Übersicht",
                "Overview",
                "Обзор"),
            ["Tab_Diagnostics"] = (
                "Diagnose & Lösungen",
                "Diagnostics & Solutions",
                "Диагностика и решения"),
            ["Tab_Settings"] = (
                "Konfiguration & Pfade",
                "Configuration & Paths",
                "Конфигурация и пути"),
            ["Tab_WebSearch"] = (
                "🌐 Online-Lösungssuche",
                "🌐 Online Solution Finder",
                "🌐 Онлайн-поиск решений"),
            ["Tab_Manual"] = (
                "📘 Benutzerhandbuch",
                "📘 User Manual",
                "📘 Руководство"),
            ["Header_Tools"] = (
                "Modding-Tools & Patcher",
                "Modding Tools & Patcher",
                "Инструменты моддинга и патчеры"),
            ["Header_Report"] = (
                "Diagnose-Bericht & Schritt-für-Schritt-Lösungen (Offline & KI)",
                "Diagnostic Report & Step-by-Step Solutions (Offline & AI)",
                "Отчёт о диагностике и пошаговые решения (офлайн и ИИ)"),
            ["Header_Settings"] = (
                "Programm- & Tool-Konfiguration",
                "Application & Tool Configuration",
                "Конфигурация программы и инструментов"),
            ["Status_Ready"] = (
                "Bereit.",
                "Ready.",
                "Готово."),
            ["Status_Backup"] = (
                "Erstelle Sicherheits-Backup (.zip) im Ordner 'Backup'...",
                "Creating safety backup (.zip) in 'Backup' folder...",
                "Создаю резервную копию (.zip) в папке 'Backup'..."),
            ["Status_Running"] = (
                "Skyrim AE läuft... Drücke deinen Hotkey für Bug-Screenshots.",
                "Skyrim AE is running... Press your hotkey for bug screenshots.",
                "Skyrim AE запущен... Нажимайте вашу горячую клавишу для скриншотов багов."),
            ["Status_Analyzing"] = (
                "Analysiere Sitzungsdaten und erstelle HTML-Berichte (DE/EN)...",
                "Analyzing session data and building HTML reports (DE/EN)...",
                "Анализирую данные сеанса и создаю HTML-отчёты (DE/EN)..."),
            ["Status_ConfigSaved"] = (
                "Konfiguration gespeichert.",
                "Configuration saved.",
                "Конфигурация сохранена."),
            ["Patch_Success"] = (
                "AutoDiagPatch.esp & AutoDiag_DISTR.ini erfolgreich erstellt.",
                "AutoDiagPatch.esp & AutoDiag_DISTR.ini successfully built.",
                "AutoDiagPatch.esp и AutoDiag_DISTR.ini успешно созданы."),
            ["Overview_Title"] = (
                "Skyrim AE Diagnostics Suite – Funktionsübersicht",
                "Skyrim AE Diagnostics Suite – Feature Overview",
                "Skyrim AE Diagnostics Suite – обзор возможностей"),
                        ["Overview_Desc"] = (
                "Überblick über alle integrierten Funktionen dieses Programms. Rechts oben findest du die '🌐 Online-Lösungssuche' für eigene Fragen sowie ganz rechts das '📘 Benutzerhandbuch'.",
                "An overview of all built-in features of this program. At the top right you'll find the '🌐 Online Solution Finder' for your own questions, and at the far right the '📘 User Manual'.",
                "Обзор всех встроенных функций программы. Сверху справа — вкладка '🌐 Онлайн-поиск решений' для ваших вопросов, а справа в самом краю — '📘 Руководство'."),
            ["Feat1_Title"] = (
                "1. Automatisches Vorab-Backup (.zip)",
                "1. Automated Pre-Launch Backup (.zip)",
                "1. Автоматический предзапусковый бэкап (.zip)"),
                        ["Feat1_Desc"] = (
                "Sichert vor jedem Spielstart automatisch deine Skyrim-INIs, die aktuelle Load Order (plugins.txt), deine AutoDiagPatch.esp sowie das letzte intakte Savegame (.ess + .skse) als ZIP im Ordner 'Backup'.",
                "Before every game start, automatically saves your Skyrim INIs, the current load order (plugins.txt), your AutoDiagPatch.esp and the last intact savegame (.ess + .skse) as a ZIP into the 'Backup' folder.",
                "Перед каждым запуском игры автоматически сохраняет ваши Skyrim-INI, текущий порядок загрузки (plugins.txt), AutoDiagPatch.esp и последнее целое сохранение (.ess + .skse) в ZIP-архив в папку 'Backup'."),
            ["Feat2_Title"] = (
                "2. Vorab-Umgebungs-, SKSE-, Savegame- & DDS-Scanner",
                "2. Pre-Flight Environment, SKSE, Savegame & DDS Scanner",
                "2. Предзапусковая проверка окружения, SKSE, сохранений и DDS"),
                        ["Feat2_Desc"] = (
                "Prüft SKSE-DLLs (inkl. 32/64-Bit-Check & Address Library), erkennt fehlende Mods oder korrupte Co-Saves im letzten Spielstand, warnt bei fehlendem Mod Organizer 2 VFS-Hook und prüft .dds-Texturen.",
                "Checks SKSE DLLs (incl. 32/64-bit check & Address Library), detects missing mods or corrupt co-saves in the last savegame, warns about a missing Mod Organizer 2 VFS hook and verifies .dds textures.",
                "Проверяет SKSE-DLL (включая проверку 32/64-бит и Address Library), находит отсутствующие моды и повреждённые co-saves в последнем сохранении, предупреждает об отсутствии VFS-хука Mod Organizer 2 и проверяет .dds-текстуры."),
            ["Feat3_Title"] = (
                "3. 1-Klick ESL-Header 1.71 Reparatur (Skyrim AE 1.6.1130+)",
                "3. 1-Click ESL Header 1.71 Repair (Skyrim AE 1.6.1130+)",
                "3. Ремонт ESL-заголовков 1.71 в один клик (Skyrim AE 1.6.1130+)"),
                        ["Feat3_Desc"] = (
                "Findet Light-Plugins (.esl / ESL-flagged .esp), die FormIDs unter 0x800 mit einem veralteten Header (< 1.71) nutzen, legt ein Backup an und aktualisiert den Header direkt auf Version 1.71.",
                "Finds light plugins (.esl / ESL-flagged .esp) that use FormIDs below 0x800 with an outdated header (< 1.71), creates a backup and updates the header directly to version 1.71.",
                "Находит light-плагины (.esl / .esp с флагом ESL), которые используют FormID ниже 0x800 с устаревшим заголовком (< 1.71), создаёт резервную копию и обновляет заголовок прямо до версии 1.71."),
            ["Feat4_Title"] = (
                "4. In-Game Bug-Erkennung (More Informative Console + Audio-Beep)",
                "4. In-Game Bug Detection (More Informative Console + Audio Beep)",
                "4. Обнаружение багов в игре (More Informative Console + звуковой сигнал)"),
                        ["Feat4_Desc"] = (
                "Erstellt im laufenden Spiel per frei wählbarem Hotkey gezielt Screenshots von visuellen Fehlern (Black Face Bug, lila Texturen, fehlende Meshes), bestätigt per Signalton und prüft alle .bsa-Archive.",
                "In a running game, takes targeted screenshots of visual bugs (Black Face Bug, purple textures, missing meshes) via a freely selectable hotkey, confirms with a beep and checks all .bsa archives.",
                "В запущенной игре делает по свободно выбираемой горячей клавише точечные скриншоты визуальных ошибок («чёрное лицо», лиловые текстуры, отсутствующие меши), подтверждает звуковым сигналом и проверяет все .bsa-архивы."),
            ["Feat5_Title"] = (
                "5. Lokale Offline-Crash-Analyse & Optionale Google Gemini 3.x KI",
                "5. Local Offline Crash Analyzer & Optional Google Gemini 3.x AI",
                "5. Локальный офлайн-анализатор сбоев и опциональная ИИ Google Gemini 3.x"),
                        ["Feat5_Desc"] = (
                "Wertet Crash-Logs und Papyrus-Logs komplett offline über die erweiterbare 'crash_rules.json' aus (kein API-Key nötig!). Optional kann die aktuelle Gemini 3.x KI (mit Auto-Fallback) zugeschaltet werden.",
                "Analyzes crash logs and Papyrus logs fully offline via the extensible 'crash_rules.json' (no API key needed!). Optionally, the current Gemini 3.x AI (with auto-fallback) can be enabled.",
                "Разбирает журналы сбоев и логи Papyrus полностью офлайн через расширяемую 'crash_rules.json' (API-ключ не нужен!). Опционально можно подключить актуальную ИИ Gemini 3.x (с авто-фоллбэком)."),
            ["Feat6_Title"] = (
                "6. Synthesis-kompatibler Mutagen- & SPID-Auto-Patcher",
                "6. Synthesis-Compatible Mutagen & SPID Auto-Patcher",
                "6. Synthesis-совместимый авто-патчер Mutagen и SPID"),
                        ["Feat6_Desc"] = (
                "Erzeugt 'AutoDiagPatch.esp' (ESL-Flag, Header 1.71) sowie 'AutoDiag_DISTR.ini' (SPID). Behebt NPC-Black-Face-Bugs (inkl. BSA-FaceGen-Suche) und führt Leveled Lists sowie Truhen zusammen.",
                "Generates 'AutoDiagPatch.esp' (ESL flag, header 1.71) and 'AutoDiag_DISTR.ini' (SPID). Fixes NPC Black Face Bugs (incl. BSA FaceGen search) and merges leveled lists and containers.",
                "Создаёт 'AutoDiagPatch.esp' (флаг ESL, заголовок 1.71) и 'AutoDiag_DISTR.ini' (SPID). Чинит «чёрное лицо» у NPC (включая поиск FaceGen в BSA) и объединяет Leveled Lists и контейнеры."),
            ["Feat7_Title"] = (
                "7. Zweisprachige HTML-Berichte & Interaktive Tool-Workflows",
                "7. Bilingual HTML Reports & Interactive Tool Workflows",
                "7. Двуязычные HTML-отчёты и интерактивные руководства по инструментам"),
                        ["Feat7_Desc"] = (
                "Speichert nach jeder Sitzung je einen deutschen und englischen HTML-Bericht im Ordner 'Berichte' und stellt maßgeschneiderte, abhakbare HTML-Anleitungen aus der 'tool_workflows.json' bereit.",
                "After every session, saves one German and one English HTML report to the 'Berichte' folder and provides tailored, checkable HTML guides from 'tool_workflows.json'.",
                "После каждого сеанса сохраняет в папку 'Berichte' по одному HTML-отчёту на немецком и английском и выдаёт индивидуальные пошаговые HTML-инструкции из 'tool_workflows.json'."),
            ["Feat8_Title"] = (
                "8. Online-Lösungssuche (Community, Foren & Lokale Wissensbasis)",
                "8. Online Solution Finder (Community, Forums & Local Knowledge)",
                "8. Онлайн-поиск решений (сообщество, форумы и локальная база знаний)"),
                        ["Feat8_Desc"] = (
                "Beschreibe jedes Problem im Reiter '🌐 Online-Lösungssuche' einfach in eigenen Worten: Das Programm sucht live in der Modding-Community (r/skyrimmods), in unserer Datenbank und optional per KI.",
                "Describe any issue in the '🌐 Online Solution Finder' tab in your own words: the program searches live in the modding community (r/skyrimmods), in our database and optionally via AI.",
                "Опишите любую проблему на вкладке '🌐 Онлайн-поиск решений' своими словами: программа ищет вживую в моддинг-сообществе (r/skyrimmods), в нашей базе знаний и опционально через ИИ."),
                        ["Feat9_Title"] = (
                "📝 9. Integrierter INI- & Config-Editor",
                "📝 9. Built-in INI & Config Editor",
                "📝 9. Встроенный INI- и Config-редактор"),
            ["Feat9_Desc"] = (
                "Listet automatisch alle wichtigen Skyrim-, SKSE-, Plugin- und ENB-Konfigurationsdateien (inkl. EngineFixes.toml & SSEDisplayTweaks.ini) auf, bietet eine Live-Parameter-Suche mit Zeilensprung und erstellt vor jedem Speichern (BOM-frei) ein automatisches Backup.",
                "Automatically lists all important Skyrim, SKSE, plugin and ENB configuration files (incl. EngineFixes.toml & SSEDisplayTweaks.ini), offers live parameter search with jump-to-line, and creates an automatic backup (BOM-free) before every save.",
                "Автоматически перечисляет все важные конфигурационные файлы Skyrim, SKSE, плагинов и ENB (включая EngineFixes.toml и SSEDisplayTweaks.ini), даёт живой поиск параметров с переходом к строке и перед каждым сохранением создаёт автоматическую резервную копию (без BOM)."),
            ["Feat10_Title"] = (
                "🧩 10. Automatischer Synthesis-Patcher (Universal & Selbstheilend)",
                "🧩 10. Automatic Synthesis Patcher (Universal & Self-Healing)",
                "🧩 10. Автоматический Synthesis-патчер (универсальный и самовосстанавливающийся)"),
            ["Feat10_Desc"] = (
                "Erkennt beim Start von Synthesis automatisch alle aktiven Plugins und SKSE-DLLs jeder Modliste, prüft jedes GitHub-Repository live, repariert defekte URLs und setzt den Versionsabgleich auf Match.",
                "On Synthesis start it automatically detects all active plugins and SKSE DLLs of your modlist, checks every GitHub repository live, repairs broken URLs and sets the version comparison to Match.",
                "При запуске Synthesis автоматически определяет все активные плагины и SKSE-DLL вашей сборки, проверяет каждый GitHub-репозиторий вживую, чинит битые ссылки и выставляет сверку версий в режим Match."),
            ["Window_Title"] = (
                "Skyrim AE - AI & Offline Diagnostics, Solution Finder & Auto-Patcher",
                "Skyrim AE - AI & Offline Diagnostics, Solution Finder & Auto-Patcher",
                "Skyrim AE — ИИ- и офлайн-диагностика, поиск решений и авто-патчер"),
            ["Header_ExternalTools"] = (
                "External Modding Tools",
                "External Modding Tools",
                "Внешние мод-инструменты"),
            ["Lbl_SkyrimRoot"] = (
                "Skyrim AE Hauptverzeichnis (Root Folder):",
                "Skyrim AE Root Folder:",
                "Корневая папка Skyrim AE:"),
            ["Tab_IniEditor"] = (
                "📝 INI-Editor",
                "📝 INI Editor",
                "📝 INI-редактор"),
            ["Header_ReportDirs"] = (
                "📂 Berichte, Backups & JSONs",
                "📂 Reports, Backups & JSONs",
                "📂 Отчёты, бэкапы и JSON-файлы"),
            ["Manual_Header"] = (
                "📘 Interaktives Benutzerhandbuch & Schritt-für-Schritt-Hilfe",
                "📘 Interactive User Manual & Step-by-Step Guide",
                "📘 Интерактивное руководство и пошаговая помощь"),
            ["Manual_SearchPlaceholder"] = (
                "Handbuch durchsuchen (z. B. MO2, Black Face, ESL, Backup, Hotkey, SPID, KI)...",
                "Search manual (e.g., MO2, Black Face, ESL, Backup, Hotkey, SPID, AI)...",
                "Поиск по руководству (например: MO2, Black Face, ESL, бэкап, хоткей, SPID, ИИ)..."),
            ["Manual_BtnExpandAll"] = (
                "Alle Kapitel öffnen",
                "Expand All Chapters",
                "Открыть все главы"),
            ["Manual_BtnCollapseAll"] = (
                "Alle schließen",
                "Collapse All",
                "Свернуть все"),
            ["Manual_BtnResetSearch"] = (
                "Filter löschen",
                "Clear Filter",
                "Сбросить фильтр"),
            ["WebSearch_Header"] = (
                "🌐 Online-Lösungssuche – Beschreibe dein Problem in eigenen Worten",
                "🌐 Online Solution Finder – Describe Your Issue in Your Own Words",
                "🌐 Онлайн-поиск решений – опишите проблему своими словами"),
                        ["WebSearch_Desc"] = (
                "Egal ob Absturz, Grafikfehler, festgefahrene Quest oder Animations-Bug: Tippe unten einfach ein, was im Spiel passiert (z. B. 'Charakter steckt in T-Pose fest', 'Absturz in Weißlauf' oder 'Wasser flackert'). Wir suchen passende Lösungen in Foren, Datenbank und optional per KI.",
                "Crash, graphics glitch, stuck quest or animation bug: just type below what happens in the game (e.g., 'character stuck in T-pose', 'crash in Whiterun' or 'water flickering'). We search for matching solutions in forums, the database and optionally via AI.",
                "Сбой, графический глюк, застрявший квест или баг анимации: просто опишите ниже, что происходит в игре (например, «персонаж застыл в T-позе», «вылет в Вайтране» или «мерцает вода»). Мы ищем подходящие решения на форумах, в базе знаний и опционально через ИИ."),
            ["WebSearch_BtnSearch"] = (
                "🔍 Passende Lösungen suchen",
                "🔍 Find Matching Solutions",
                "🔍 Найти подходящие решения"),
            ["WebSearch_BtnSaveHtml"] = (
                "📄 Ergebnisse als Bericht speichern & öffnen",
                "📄 Save & Open Results as Report",
                "📄 Сохранить результаты как отчёт и открыть"),
            ["WebSearch_BtnOpenUrl"] = (
                "🌐 Original-Beitrag im Browser öffnen",
                "🌐 Open Original Post in Browser",
                "🌐 Открыть оригинальный пост в браузере"),
            ["App_ErrorTitle"] = (
                "Kritischer Fehler",
                "Critical Error",
                "Критическая ошибка"),
            ["App_ErrorBody"] = (
                "Kritischer Fehler:",
                "Critical error:",
                "Критическая ошибка:"),
            ["Status_BackupWarning"] = (
                "Backup Warning: {0}",
                "Backup Warning: {0}",
                "Проблема с резервной копией: {0}"),
            ["Status_BackupOk"] = (
                "Backup OK ({0}). {1}",
                "Backup OK ({0}). {1}",
                "Резервная копия готова ({0}). {1}"),
            ["Status_Done"] = (
                "Fertig ({0})! HTML-Berichte inkl. Tool-Workflows in: Berichte\\{1}",
                "Done ({0})! HTML reports incl. tool workflows in: Berichte\\{1}",
                "Готово! Отчёты в папке 'Berichte': {1}"),
            ["Status_Scanning"] = (
                "Scanne SKSE-DLLs, ESL-Header, Savegame & Papyrus-Log im Hintergrund...",
                "Scanning SKSE DLLs, ESL headers, savegame & Papyrus log in background...",
                "Проверка SKSE, ESL-заголовков, сохранений и лога Papyrus в фоновом режиме..."),
            ["Status_ScanErrors"] = (
                "Fehler: {0}, Warnungen: {1}",
                "Errors: {0}, Warnings: {1}",
                "Ошибок: {0}, предупреждений: {1}"),
            ["Status_ScanOk"] = (
                "Scan: OK (100%)",
                "Scan: OK (100%)",
                "Проверка пройдена (100%)"),
            ["Status_Building"] = (
                "Erstelle AutoDiagPatch.esp & SPID-Konfiguration (durchsuche Load Order & BSAs)...",
                "Building AutoDiagPatch.esp & SPID config (scanning Load Order & BSAs)...",
                "Создаю AutoDiagPatch.esp и конфигурацию SPID (просматриваю порядок загрузки и BSA)..."),
            ["Status_EslScanning"] = (
                "Prüfe und patche veraltete ESL-Header (< 1.71) im Hintergrund...",
                "Scanning and upgrading outdated ESL headers (< 1.71) in background...",
                "Проверка и обновление устаревших ESL-заголовков (< 1.71) в фоновом режиме..."),
            ["Status_EslDone"] = (
                "{0} ESL-Plugins auf Header 1.71 aktualisiert (Backups im Ordner 'Backup').",
                "{0} ESL plugins upgraded to header 1.71 (backups saved in 'Backup').",
                "Обновлено ESL-плагинов до заголовка 1.71: {0} (резервные копии в папке 'Backup')."),
            ["Status_DiscordCopied"] = (
                "Anonymisierter Markdown-Bericht für Discord / Reddit in die Zwischenablage kopiert!",
                "Anonymized Markdown report for Discord / Reddit copied to clipboard!",
                "Анонимизированный отчёт для Discord / Reddit скопирован в буфер обмена!"),
            ["Status_ApiTesting"] = (
                "Teste Gemini API & Modell...",
                "Testing Gemini API & model...",
                "Проверка Gemini API и модели..."),
            ["Status_ApiFailed"] = (
                "API-Test fehlgeschlagen.",
                "API test failed.",
                "Не удалось проверить API."),
            ["Status_BrowserError"] = (
                "Browser-Fehler: {0}",
                "Browser error: {0}",
                "Ошибка браузера: {0}"),
            ["Status_AutoDetectDone"] = (
                "Auto-Erkennung abgeschlossen: {0} Pfade gefunden und gespeichert.",
                "Auto-detection completed: {0} paths found and saved.",
                "Автоопределение завершено: найдено и сохранено путей: {0}."),
            ["Subtitle"] = (
                "Offline- & KI-Diagnose, Online-Lösungssuche, Tool-Workflows, Auto-Backup & Auto-Patcher",
                "Offline & AI Diagnostics, Online Solution Finder, Tool Workflows, Auto-Backup & Auto-Patcher",
                "Офлайн- и ИИ-диагностика, онлайн-поиск решений, инструкции для инструментов, автобэкап и автопатчер"),
            ["HotkeyHint"] = (
                "In-Game Tipp: Konsole (^) öffnen, Objekt anklicken und [{0}] drücken.",
                "In-Game Tip: Open console (^), click object, and press [{0}].",
                "Подсказка в игре: откройте консоль (^), щёлкните по объекту и нажмите [{0}]."),
            ["Lbl_HotkeyHint"] = (
                "In-Game Screenshot Hotkey (Klicken & Taste drücken / Click & press key):",
                "In-Game Screenshot Hotkey (Klicken & Taste drücken / Click & press key):",
                "Хоткей внутриигрового скриншота (щёлкните и нажмите клавишу):"),
            ["Lbl_ApiKeyOptional"] = (
                "Gemini API Key (Optional):",
                "Gemini API Key (Optional):",
                "Ключ Gemini API (необязательно):"),
            ["Lbl_ManageFolders"] = (
                "📂 Berichte, Backups & JSONs",
                "📂 Reports, Backups & JSONs",
                "📂 Отчёты, резервные копии и JSON"),
            ["Btn_OpenReportsFolder"] = (
                "📂 Ordner 'Berichte' öffnen",
                "📂 Open reports folder",
                "📂 Открыть папку 'Berichte'"),
            ["Btn_OpenBackupFolder"] = (
                "📦 Ordner 'Backup' öffnen",
                "📦 Open backup folder",
                "📦 Открыть папку 'Backup'"),
            ["Btn_OpenDatabasesFolder"] = (
                "⚙️ Ordner 'Datenbanken' (JSONs)",
                "⚙️ Databases folder (JSONs)",
                "⚙️ Папка 'Базы данных' (JSONs)"),
            ["Btn_OpenBackupFolderShort"] = (
                "📦 Ordner 'Backup'",
                "📦 Backup folder",
                "📦 Папка 'Backup'"),
            ["Btn_OpenReportsFolderShort"] = (
                "📂 Ordner 'Berichte'",
                "📂 Reports folder",
                "📂 Папка 'Berichte'"),
            ["Btn_IssueAutoFix"] = (
                "Auto-Fix in AutoDiagPatch.esp (Mutagen)",
                "Auto-Fix in AutoDiagPatch.esp (Mutagen)",
                "Автофикс в AutoDiagPatch.esp (Mutagen)"),
            ["Btn_IssueCheckSseEdit"] = (
                "In SSEEdit prüfen",
                "Check in SSEEdit",
                "Проверить в SSEEdit"),
            ["Btn_IssueOpenWorkflow"] = (
                "📘 Tool-Workflow (HTML) öffnen",
                "📘 Open tool workflow (HTML)",
                "📘 Открыть инструкцию для инструмента (HTML)"),
        };

        public static string Get(string key) =>
            _strings.TryGetValue(key, out var val)
                ? CurrentLanguage switch
                {
                    AppLanguage.German => val.De,
                    AppLanguage.English => val.En,
                    AppLanguage.Russian => string.IsNullOrEmpty(val.Ru) ? val.En : val.Ru,
                    _ => key
                }
                : key;

        public static string GetGeminiLanguageInstruction() =>
            CurrentLanguage switch
            {
                AppLanguage.German =>
                    "Antworte komplett auf DEUTSCH. Behalte jedoch g\u00E4ngige Skyrim-Modding-Fachbegriffe (wie FormID, Load Order, Black Face Bug, FaceGen, Crash Logger, SSEEdit) bei.",
                AppLanguage.Russian =>
                    "Отвечай полностью на РУССКОМ, сохраняя общепринятые термины моддинга Skyrim (FormID, Load Order, Black Face Bug, FaceGen, Crash Logger, SSEEdit).",
                _ =>
                    "Respond entirely in ENGLISH using standard Skyrim modding terminology."
            };
    }
}
