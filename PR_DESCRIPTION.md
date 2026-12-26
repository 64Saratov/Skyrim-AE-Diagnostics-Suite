# PR #2 — Полная русская локализация (RU) — SkyrimAutoDiag

## Что добавлено

Программа теперь работает на трёх языках: **Deutsch / English / Русский**.
Переключение — комбобокс в главном окне («Русский (RU)»), выбор сохраняется между сеансами.

## Состав изменений (9 файлов + справочник)

| Файл | Что сделано |
|---|---|
| `LocalizationService.cs` | Словарь `("De","En","Ru")` на 105 ключей, `AppLanguage.Russian`, ветка RU в `Get()` с фолбэком на EN, русская Gemini-инструкция |
| `MainViewModel.cs` | 30 тернарников переведены на тройки `isRu ? RU : (isDe ? DE : EN)`; 9 `bool isRu`; жёсткие EN-строки получили русский; тройка отчётов в `GenerateBilingualHtmlReports` |
| `SkseAndPluginScanner.cs` | 5 тернарников (Address Library, MO2, ESL, co-save, сохранение), словарь известных DLL-проблем `(De, En, Ru)`, `isRu` в 4 методах |
| `GeminiDiagnosticsService.cs` | `ExplanationRu` / `StepByStepSolutionRu` в `DiagnosedIssue`, `SummaryRu` в `DiagnosticReport` (JSON-ключи `*_ru`); сообщения соединения и ошибки ключа |
| `BackupAndReportService.cs` | RU-отчёт `DiagnosticReport_RU_*` (тройка путей), заголовки, сводка, explanation/steps с RU и фолбэком на EN, «Авто-исправление через Mutagen доступно», «Пошаговое решение:» |
| `WebSolutionSearchService.cs` | Русские строки поиска, Gemini-промпт «Отвечай на РУССКОМ.», заголовок отчёта, кнопки «Открыть исходный пост» |
| `ToolWorkflowGuideService.cs` | `TitleRu` / `StepsRu` для всех 6 воркфлоу |
| `UserManualService.cs` | `BadgeRu/TitleRu/SummaryRu/DetailsRu/ProTipRu` для 7 глав + оверлей `ApplyRuOverlay` (читает `user_manual_ru.json` из Datenbanken) |
| `MainWindow.xaml` | Пункт «Русский (RU)» в комбобоксе |
| `user_manual_ru.json` | Полный русский оверлей руководства: 7 глав (setup … workflows) |

## Честные пометки

- **Новые переводы** (не из выпущенной на GamerMods сборки): RU-сообщения сканера SkseAndPluginScanner, часть жёстких строк MainViewModel, RU-объяснение ошибки API-ключа (репо использует новую формулировку «🔑 API Key erstellen»).
- **EN в ~10 Desc-записях** словаря (Feat1–8_Desc, Overview_Desc, WebSearch_Desc) в репо старее выпущенной сборки — английский не трогал, русский соответствует смыслу актуальной версии.
- **Splash-дисклеймер** остаётся DE/EN — текст жёстко в XAML окна загрузки, вне LocalizationService; RU появится в follow-up.
- **De-поле `AiProvider_OpenAi`** восстановлено переводом («OpenAI-kompatible API…»): в исходниках ключа не было, в собранной версии стоял русский текст.
- **NexusFeaturesService** (13 объяснений правил сбоев) — отложено на follow-up, чтобы не торопить непроверенный маппинг.

## Проверки

- Баланс скобок во всех файлах = 0; кавычки чётные; мутантов `: :` нет.
- 103 вызова `Get()` — 100% покрытие словарём (2 ключа `App_Error*` — для `App.xaml.cs`, вне объёма).
- 105/105 троек De/En/Ru сверены со строками собранной v1.1.0 (куча литералов DLL); единственное отклонение — намеренный фикс `AiProvider_OpenAi`.
- Кириллических протечек в De/En-полях нет; эмодзи — валидные UTF-16 суррогатные пары.

## Файлы для замены

Все файлы в этом PR — полные замены соответствующих файлов репо (не патч-фрагменты).
