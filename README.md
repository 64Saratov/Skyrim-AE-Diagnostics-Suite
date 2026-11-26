<div align="center">

<!-- Optional: Upload your 1300x372 banner as banner.jpg and uncomment the next line -->
<!-- ![SkyrimAutoDiag Banner](banner.jpg) -->

# ⚔️ SkyrimAutoDiag (v1.1.0)
### 100% Offline Diagnostics Suite, Mutagen Auto-Patcher, Universal Synthesis Auto-Configurator & Optional Gemini 3.x Hybrid AI

[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-blue.svg)](https://www.gnu.org/licenses/gpl-3.0)
[![.NET 8](https://img.shields.io/badge/.NET-8.0%20WPF-512BD4.svg)](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
[![Skyrim SE/AE](https://img.shields.io/badge/Skyrim-SE%20%2F%20AE%20(Steam%20%26%20GOG)-98C379.svg)](#)
[![Mod Managers](https://img.shields.io/badge/Mod%20Managers-MO2%20%26%20Vortex-61AFEF.svg)](#installation-mo2--vortex)
[![Nexus Mods](https://img.shields.io/badge/Nexus%20Mods-Mod%20%23199528-da8e35.svg)](https://www.nexusmods.com/skyrimspecialedition/mods/199528)

**100% Deterministic C# / Mutagen Core • Zero Telemetry • No API Key Required • Bilingual UI & Reports (EN / DE)**

👉 **[🇩🇪 Direkt zur deutschen Übersetzung springen](#-deutsche-beschreibung-german-translation)**

</div>

---

## 🛡️ Security, Open Source & Transparency

* **100% Deterministic C# / Mutagen Code:** No AI ever touches, edits, or guesses inside your plugins, INIs, or Synthesis files. Every binary scan, ESL 1.71 header upgrade, and patch is powered strictly by **[Mutagen.Bethesda.Skyrim](https://github.com/Mutagen-Modding/Mutagen)** — the same open-source library used by *Synthesis*.
* **100% Offline by Default (Optional Gemini 3.x Add-On):** No account, no cloud, no telemetry, and **no API key required**. Even In-Game Screenshot OCR runs natively offline via Windows 10/11 OCR (`Windows.Media.Ocr`). Users who want extended multimodal crash & screenshot analysis can optionally enable **Google Gemini 3.x** with their own free API key — or block all cloud calls completely via the **"Local Offline Mode"** switch.
* **Non-Destructive & Automatic Backups:** Original mod plugins are never overwritten by the patcher. Timestamped backups are created automatically before ESL upgrades, INI edits, Synthesis configuration, and game launches.
* **Full Source Code (GPL-3.0):** Every line of C# (.NET 8 WPF) source code is open in this repository for full inspection or self-compilation via `dotnet build`.

---

## 🔥 Core Features (10 Tools + Optional Gemini 3.x Hybrid Engine)

### 1. 🧩 Universal Synthesis Auto-Configurator (Self-Healing)
* Reads your active **`plugins.txt`** (Steam & GOG) and all installed **SKSE DLLs** (`Data\SKSE\Plugins\*.dll`) automatically before launching Synthesis.
* **2-Stage Matching:** Combines curated rules (`Datenbanken\synthesis_rules.json`) with universal auto-discovery against the official Skyrim Synthesis Registry to match patchers for **any** load order.
* **Live GitHub Verification (HTTP 200) & Self-Healing:** Verifies every repository before adding it, repairs missing `https://github.com/` prefixes, fills empty `.csproj` subpaths from the registry, removes dead/404 repos that cause blocking errors, and sets Mutagen/Synthesis versioning to **`Match`** + **`FollowDefaultBranch`**.
* Backs up `PipelineSettings.json` into `Backup\` automatically and places newly matched patchers into a dedicated **`AutoDiag-Matched`** group without modifying your existing groups.

### 2. ⚡ 1-Click ESL Header 1.71 Upgrader (AE 1.6.1130 / 1.6.1170+ Fix)
* Detects light plugins (`.esl` or ESL-flagged `.esp`) using FormIDs below `0x800` with an outdated `< 1.71` header that corrupt references in modern Skyrim AE.
* Upgrades affected headers to **`1.71`** in a single click via Mutagen while saving timestamped `.bak` backups in `Backup\`.

### 3. 🛠️ Synthesis-Compatible Mutagen & SPID Auto-Patcher
* Generates a clean, ESL-flagged **`AutoDiagPatch.esp`** (Header 1.71) plus an optional conflict-free **`AutoDiag_DISTR.ini`** for *Spell Perk Item Distributor (SPID)*.
* **Automated Black Face Bug Fixer:** Scans both loose files and `.bsa` archives for `facegeom` meshes, merging winning visual NPC records with winning gameplay/AI records without overwriting your `Synthesis.esp` or `Bashed Patch`.
* **Leveled List & Container Merger:** Losslessly merges `LVLI` and `CONT` entries across your load order.

### 4. 🔍 Deep Binary Pre-Flight Scanner (SKSE, DDS, NIF, BSA & Saves)
* **Dynamic Version & Address Library Check:** Reads your exact `SkyrimSE.exe` binary version (Steam 1.6.1170+, GOG 1.6.1179, or 1.5.97 downgrade) and verifies the matching `versionlib-*.bin`.
* **PE-Header SKSE DLL Audit:** Catches accidentally installed 32-bit (Oldrim/LE) DLLs, flags known incompatible AE plugins, and parses `skse64.log` and `Papyrus.0.log` (stack dumps).
* **Binary `.DDS` & `.NIF` Stream Validator:** Streams `.nif` meshes (loose & inside `.bsa` archives) to verify texture paths and inspects `.dds` binary headers for non-multiple-of-4 dimensions that trigger DX11/BC7 crashes.
* **Savegame & Co-Save Health Check:** Inspects your latest `.ess` and `.skse` co-save for 0-byte corruption and missing master plugins.
* **MO2 USVFS Guard:** Automatically warns Mod Organizer 2 users if the tool was accidentally launched outside of MO2.

### 5. 📸 In-Game Visual Bug Capture + Native Windows Offline OCR
* Spot a dark face, purple texture, or missing mesh in-game? Open the console with *More Informative Console (MIC)*, click the object, and press your custom hotkey (default **`F11`**, with confirmation beep).
* Native **Windows 10/11 Offline OCR** extracts the FormID and plugin name locally, correlates the full override chain via Mutagen, and pinpoints the exact culprit — **100% offline**.

### 6. ✨ Optional Google Gemini 3.x Hybrid AI Diagnostics & Solution Finder
* **Fact-Grounded Dual-Engine (Zero Guessing):** Before any optional request is sent to Google Gemini, SkyrimAutoDiag runs its local Windows OCR, Mutagen override-chain check, and BSA/DDS scan first. Those verified facts from your installation are injected alongside your crash log callstack, Papyrus log, and MIC screenshots — producing tailored, load-order-specific step-by-step repair instructions.
* **Multimodal Vision & Register Analysis:** Evaluates crash logs and in-game screenshots simultaneously, generates structured issue cards with direct **Mutagen Auto-Fix** and **Open in SSEEdit** buttons, and saves simultaneous bilingual HTML reports (`DE` & `EN`).
* **Hybrid Solution Finder:** Enter any FormID, plugin name, or symptom in the built-in Search tab. Checks Mutagen & `crash_rules.json` offline first, optionally enriches results with Gemini 3.x, and searches `r/skyrimmods` threads live.
* **Gemini 3.x Models & Automatic Fallback:** Supports `gemini-3-flash-preview`, `gemini-3.1-pro-preview`, `gemini-3.1-flash-lite-preview`, and `gemini-2.5-flash`. On rate limits or connection loss, it automatically falls back to the next model — or seamlessly to the **100% local Offline Engine**.
* **Free 1-Click Setup & Strict Privacy:** Click **"🔑 Create API Key (Google AI Studio)"** inside *Configuration & Paths* (free tier, no credit card required). Your key stays strictly local in `Datenbanken\config.json` and only connects directly to Google's official API.

### 7. 📝 Integrated INI & Config Editor (BOM-Free)
* Auto-discovers `Skyrim.ini`, `SkyrimPrefs.ini`, `SkyrimCustom.ini`, ENB INIs, `SKSE.ini`, `EngineFixes.toml`, `SSEDisplayTweaks.ini`, and all SKSE plugin INIs (Steam & GOG).
* Includes live parameter search with automatic line-jump, BOM-free UTF-8 saving, and automatic pre-save backups.

### 8. 📦 Pre-Launch `.ZIP` Backups, HTML Checklists, Tool Hub & 9-Chapter Manual
* **Pre-Launch Safety Net:** Zips your INIs, `plugins.txt`, patches, and latest working savegame (`.ess` + `.skse`) before launching SKSE (auto-rotates to keep the 15 newest backups).
* **Open JSON Rule Engines:** Local crash analysis (`Datenbanken\crash_rules.json`), interactive checkable HTML repair workflows (`Datenbanken\tool_workflows.json`), Synthesis rules (`Datenbanken\synthesis_rules.json`), and a searchable 9-chapter bilingual manual (`Datenbanken\user_manual.json`).
* **Anonymized Discord/Reddit Export:** 1-click Markdown diagnostic report that strips your Windows username from file paths.

---

## 🛠️ Requirements & Installation (MO2 & Vortex)

### Requirements
| Component | Requirement |
| :--- | :--- |
| **OS** | Windows 10 or Windows 11 (64-bit) |
| **Runtime** | [.NET 8.0 Desktop Runtime (Windows x64)](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) |
| **Game Versions** | Skyrim SE / AE — Steam (`1.6.1170+`), GOG (`1.6.1179`), or Downgrade (`1.5.97`) |
| **Recommended Mods** | *Crash Logger SSE AE VR (PDB support)* & *More Informative Console (MIC)* |
| **Optional** | Free Google Gemini API Key via Google AI Studio (not needed for offline use) |

### Installation (MO2 & Vortex)
1. Download the latest release ZIP from **[GitHub Releases](https://github.com/piccard71/Skyrim-AE-Diagnostics-Suite/releases)** or **[Nexus Mods](https://www.nexusmods.com/skyrimspecialedition/mods/199528)**.
2. Extract the archive to any folder **outside** of `Program Files` (e.g. `C:\ModdingTools\SkyrimAutoDiag\`). Do **not** extract into your Skyrim `Data` folder.
3. **Mod Organizer 2 (MO2):** Add `SkyrimAutoDiag.exe` as an **Executable** inside MO2 and **always launch it through MO2** so it can access your virtual `Data` folder (USVFS).
4. **Vortex:** Add `SkyrimAutoDiag.exe` as a tool on your Vortex Dashboard and launch it normally.
   > **Important Vortex Note:** After using the ESL 1.71 Upgrader or INI Editor, Vortex may show an **"External Changes"** dialog on next deploy — always choose **"Save changes"** so your fixes are kept.
5. On first launch, open **Configuration & Paths** and click **"Auto-Detect Paths"**. Leave the Gemini field empty (or check *Local Offline Mode*) for 100% offline usage, or add a free Gemini API key for optional Hybrid AI diagnostics.

---

## 💻 Building from Source

Requires the **[.NET 8.0 SDK (Windows x64)](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)**:

```powershell
git clone [https://github.com/piccard71/Skyrim-AE-Diagnostics-Suite.git](https://github.com/piccard71/Skyrim-AE-Diagnostics-Suite.git)
cd Skyrim-AE-Diagnostics-Suite
dotnet build -c Release
```

For a clean, framework-dependent release publish (no single-file packer, no debug symbols):

```powershell
dotnet publish SkyrimAutoDiag.csproj -c Release -o ./publish `
  -p:PublishSingleFile=false -p:SelfContained=false `
  -p:PublishReadyToRun=false -p:PublishTrimmed=false `
  -p:DebugType=none -p:DebugSymbols=false
```

---

## ❓ Frequently Asked Questions (FAQ)

* **Does Gemini AI ever edit my mods, plugins, INIs, or load order?**
  **Never.** Not a single byte of any plugin, INI, or Synthesis file is written by AI. Gemini is strictly read-only for explaining crash logs and screenshots. All scanning, ESL 1.71 upgrading, Mutagen patching, and Synthesis configuration is 100% deterministic C# code.
* **Does `AutoDiagPatch.esp` conflict with Synthesis or Wrye Bash?**
  **No.** Run Synthesis (or Wrye Bash) first, then place `AutoDiagPatch.esp` at the bottom of your load order. It respects existing Synthesis/Bashed edits and only forwards missing FaceGen and Leveled List fixes.
* **Are SSEEdit, LOOT, Synthesis, or other third-party tools bundled?**
  **No.** Zero third-party executables are bundled; the Tool Hub only launches tools already installed on your PC.

---

## ⚖️ License, Credits & Legal Disclaimer

* **License:** Licensed under the **[GNU General Public License v3.0 (GPL-3.0)](LICENSE.txt)**.
* **Credits:** Built with [Mutagen.Bethesda.Skyrim](https://github.com/Mutagen-Modding/Mutagen) by **Noggog** and the Mutagen-Modding community. Special thanks to the creators of SKSE, Synthesis, Crash Logger SSE, and More Informative Console.
* **Warranty:** Provided **"AS IS"**, without warranty of any kind under GPL-3.0.
* **Disclaimer:** *SkyrimAutoDiag* is an independent, unofficial open-source fan utility and is not affiliated with, endorsed, or sponsored by Bethesda Softworks LLC, ZeniMax Media Inc., or Google LLC. *The Elder Scrolls* and *Skyrim* are registered trademarks of ZeniMax Media Inc.

---
---

# 🇩🇪 Deutsche Beschreibung (German Translation)

<div align="center">

### ⚔️ SkyrimAutoDiag (v1.1.0)
**100 % Offline-Diagnose-Suite, Mutagen Auto-Patcher, Universeller Synthesis-Auto-Configurator & Optionale Gemini 3.x Hybrid-KI**

**Open Source (GPL-3.0) • Auf Mutagen-Basis • Steam & GOG (1.5.97 – 1.6.1179+) • MO2 & Vortex bereit • DE / EN**

⬆️ **[Zurück zur englischen Version](#%EF%B8%8F-skyrimautodiag-v110)**

</div>

---

## 🛡️ Sicherheit, Open Source & 100 % Transparenz

* **100 % deterministischer C#- / Mutagen-Kern:** Keine KI greift jemals schreibend auf deine Plugins, INIs oder Synthesis-Dateien zu. Jeder Binär-Scan, jedes ESL-1.71-Upgrade und jeder Patch basiert ausschließlich auf **[Mutagen.Bethesda.Skyrim](https://github.com/Mutagen-Modding/Mutagen)** – derselben Open-Source-Bibliothek, auf der auch *Synthesis* aufbaut.
* **Standardmäßig 100 % Offline (Optionale Gemini-3.x-Erweiterung):** Kein Konto, keine Cloud, keine Telemetrie und **kein API-Key erforderlich**. Selbst die Texterkennung für In-Game-Screenshots läuft nativ offline über Windows 10/11 OCR (`Windows.Media.Ocr`). Wer zusätzlich multimodale Crash- und Screenshot-Auswertungen möchte, kann optional **Google Gemini 3.x** mit einem eigenen kostenlosen API-Key aktivieren – oder über **„Lokaler Offline-Modus“** sämtliche Cloud-Abfragen komplett abschalten.
* **Verlustfrei & automatische Backups:** Original-Mod-Plugins werden vom Patcher niemals überschrieben. Vor jedem ESL-Upgrade, jedem INI-Speichern, jeder Synthesis-Konfiguration und jedem Spielstart werden automatisch zeitgestempelte Backups im Ordner `Backup\` angelegt.
* **Vollständiger Quellcode inklusive (GPL-3.0):** Jede Zeile C#-Code (.NET 8 WPF) liegt öffentlich in diesem Repository und lässt sich jederzeit per `dotnet build` selbst kompilieren.

---

## 🔥 Kernfunktionen (10 Werkzeuge + Optionale Gemini 3.x Hybrid-Engine)

### 1. 🧩 Universeller Synthesis-Auto-Configurator (Selbstheilend)
* Liest vor dem Start von Synthesis automatisch deine aktive **`plugins.txt`** (Steam & GOG) sowie alle installierten **SKSE-DLLs** (`Data\SKSE\Plugins\*.dll`) aus.
* **2-Stufen-Matching:** Kombiniert kuratierte Regeln (`Datenbanken\synthesis_rules.json`) mit einem universellen Auto-Discovery gegen die gesamte offizielle Skyrim-Synthesis-Registry – passend für **jede** Modliste.
* **Live-GitHub-Prüfung (HTTP 200) & Selbstheilung:** Prüft jedes Repository vor dem Eintragen auf Erreichbarkeit, repariert fehlende `https://github.com/`-Präfixe, ergänzt leere `.csproj`-Projektpfade, entfernt tote/404-Repositories (keine Blocking Errors mehr) und setzt die Mutagen-/Synthesis-Versionierung automatisch auf **`Match`** + **`FollowDefaultBranch`**.
* Sichert vorab automatisch deine `PipelineSettings.json` in `Backup\` und trägt neue Patcher sauber in der eigenen Gruppe **`AutoDiag-Matched`** ein, ohne bestehende Gruppen anzutasten.

### 2. ⚡ 1-Klick ESL-Header-1.71-Upgrader (AE 1.6.1130 / 1.6.1170+ Fix)
* Erkennt Light-Plugins (`.esl` oder ESL-geflaggte `.esp`) mit FormIDs unter `0x800` und veraltetem Header `< 1.71`, die in modernen Skyrim-AE-Versionen zu kaputten Referenzen führen.
* Aktualisiert betroffene Header per Mutagen mit einem Klick auf **`1.71`** inklusive zeitgestempeltem `.bak`-Backup in `Backup\`.

### 3. 🛠️ Synthesis-kompatibler Mutagen- & SPID-Auto-Patcher
* Erzeugt eine saubere, ESL-geflaggte **`AutoDiagPatch.esp`** (Header 1.71) sowie optional eine konfliktfreie **`AutoDiag_DISTR.ini`** für den *Spell Perk Item Distributor (SPID)*.
* **Automatischer Black-Face-Bug-Fixer:** Durchsucht sowohl lose Dateien als auch alle `.bsa`-Archive nach `facegeom`-Meshes und führt gewinnende NPC-Gesichtsdaten sauber mit gewinnenden Gameplay-/KI-Werten zusammen – ohne deine `Synthesis.esp` oder deinen `Bashed Patch` zu überschreiben.
* **Leveled-List- & Container-Merger:** Führt Beutelisten (`LVLI`) und Truhen (`CONT`) verlustfrei über deine gesamte Ladereihenfolge zusammen.

### 4. 🔍 Binärer Pre-Flight-Tiefenscanner (SKSE, DDS, NIF, BSA & Savegames)
* **Dynamische Versions- & Address-Library-Prüfung:** Liest die exakte Binärversion deiner `SkyrimSE.exe` aus (Steam 1.6.1170+, GOG 1.6.1179 oder 1.5.97 Downgrade) und prüft die exakt passende `versionlib-*.bin`.
* **PE-Header-Prüfung für SKSE-DLLs:** Erkennt versehentlich installierte 32-Bit-DLLs (Oldrim/LE), warnt vor bekannten inkompatiblen AE-Plugins und wertet `skse64.log` sowie `Papyrus.0.log` (Stack Dumps) aus.
* **Binärer `.DDS`- & `.NIF`-Stream-Validator:** Liest `.nif`-Meshes (lose und direkt aus `.bsa`-Archiven) auf fehlende Texturpfade aus und prüft `.dds`-Binärheader auf nicht durch 4 teilbare Bildmaße (häufige Ursache für DX11-/BC7-Abstürze).
* **Savegame- & Co-Save-Check:** Prüft dein letztes `.ess`-Savegame und `.skse`-Co-Save auf 0-Byte-Defekte sowie fehlende Master-Plugins.
* **MO2-USVFS-Wächter:** Warnt Mod-Organizer-2-Nutzer automatisch, falls das Programm versehentlich außerhalb von MO2 gestartet wurde.

### 5. 📸 In-Game Bug-Erfassung + Native Windows-Offline-OCR
* Dunkles Gesicht, lila Textur oder fehlendes Mesh im Spiel entdeckt? Öffne die Konsole mit *More Informative Console (MIC)*, klicke das Objekt an und drücke deinen Hotkey (Standard: **`F11`**, mit akustischem Bestätigungston).
* Die native **Windows-10/11-Offline-OCR** liest FormID und Plugin-Namen lokal aus, korreliert die komplette Override-Kette über Mutagen und identifiziert die exakte Verursacher-Mod – **zu 100 % offline**.

### 6. ✨ Optionale Google Gemini 3.x Hybrid-KI-Diagnose & Lösungssuche
* **Faktenbasierte Dual-Engine (kein blindes Raten):** Bevor überhaupt eine optionale Anfrage an Google Gemini gesendet wird, führt SkyrimAutoDiag lokal Windows-OCR, Mutagen-Override-Analyse und BSA/DDS-Check durch. Diese echten Fakten deiner Installation werden zusammen mit Crash-Log-Callstack, Papyrus-Log und MIC-Screenshots übergeben – für exakt auf deine Modliste zugeschnittene Schritt-für-Schritt-Lösungen.
* **Multimodale Bilderkennung & Register-Analyse:** Wertet Crash-Logs und In-Game-Screenshots gleichzeitig aus, erstellt strukturierte Fehlerkarten mit Direkt-Buttons für **Mutagen Auto-Fix** und **In SSEEdit öffnen** sowie simultane zweisprachige HTML-Berichte (`DE` & `EN`).
* **Hybrid-Lösungssuche:** Gib eine FormID, einen Plugin-Namen oder ein Fehlerbild im Tab *Online-Lösungssuche* ein. Prüft zuerst offline per Mutagen und `crash_rules.json`, ergänzt optional eine Gemini-3.x-Antwort und durchsucht live relevante `r/skyrimmods`-Threads.
* **Gemini-3.x-Modelle & automatischer Fallback:** Unterstützt `gemini-3-flash-preview`, `gemini-3.1-pro-preview`, `gemini-3.1-flash-lite-preview` und `gemini-2.5-flash`. Bei Server-Auslastung oder fehlendem Internet schaltet das Programm automatisch auf das nächste Modell – oder nahtlos auf die **100 % lokale Offline-Engine** um.
* **Kostenlose 1-Klick-Einrichtung & Datenschutz:** Klicke unter *Konfiguration & Pfade* auf **„🔑 API Key erstellen (Google AI Studio)“** (kostenlos, ohne Kreditkarte). Dein Schlüssel bleibt ausschließlich lokal in `Datenbanken\config.json` und verbindet sich nur direkt mit der offiziellen Google-API.

### 7. 📝 Integrierter INI- & Config-Editor (BOM-frei)
* Findet automatisch `Skyrim.ini`, `SkyrimPrefs.ini`, `SkyrimCustom.ini`, ENB-INIs, `SKSE.ini`, `EngineFixes.toml`, `SSEDisplayTweaks.ini` sowie alle SKSE-Plugin-INIs (Steam & GOG).
* Bietet Live-Parametersuche mit automatischem Zeilensprung, BOM-freies UTF-8-Speichern und automatische Backups vor jeder Änderung.

### 8. 📦 Vorab-`.ZIP`-Backups, HTML-Checklisten, Tool-Hub & 9-Kapitel-Handbuch
* **Sicherheitsnetz vor Spielstart:** Sichert INIs, `plugins.txt`, Patches und deinen letzten funktionierenden Spielstand (`.ess` + `.skse`) vor jedem SKSE-Start im Ordner `Backup\` (automatische Rotation der 15 neuesten Archive).
* **Offene JSON-Regeldatenbanken:** Lokale Crash-Regeln (`Datenbanken\crash_rules.json`), abhakbare HTML-Reparaturanleitungen (`Datenbanken\tool_workflows.json`), Synthesis-Regeln (`Datenbanken\synthesis_rules.json`) und ein durchsuchbares 9-Kapitel-Handbuch (`Datenbanken\user_manual.json`).
* **Anonymisierter Discord-/Reddit-Export:** 1-Klick-Markdown-Zusammenfassung, die deinen Windows-Benutzernamen automatisch aus allen Dateipfaden entfernt.

---

## 🛠️ Voraussetzungen & Installation (MO2 & Vortex)

### Voraussetzungen
| Komponente | Anforderung |
| :--- | :--- |
| **Betriebssystem** | Windows 10 oder Windows 11 (64-Bit) |
| **Laufzeitumgebung** | [.NET 8.0 Desktop Runtime (Windows x64)](https://dotnet.microsoft.com/en-us/download/dotnet/8.0) |
| **Spielversionen** | Skyrim SE / AE – Steam (`1.6.1170+`), GOG (`1.6.1179`) oder Downgrade (`1.5.97`) |
| **Empfohlene Mods** | *Crash Logger SSE AE VR (PDB-Support)* & *More Informative Console (MIC)* |
| **Optional** | Kostenloser Google Gemini API-Key über Google AI Studio (für Offline-Betrieb nicht nötig) |

### Installation (MO2 & Vortex)
1. Lade das aktuelle Release-ZIP unter **[GitHub Releases](https://github.com/piccard71/Skyrim-AE-Diagnostics-Suite/releases)** oder auf **[Nexus Mods](https://www.nexusmods.com/skyrimspecialedition/mods/199528)** herunter.
2. Entpacke das Archiv in einen beliebigen Ordner **außerhalb** von `Programme / Program Files` (z. B. `C:\ModdingTools\SkyrimAutoDiag\`). **Nicht** in den Skyrim-`Data`-Ordner entpacken.
3. **Mod Organizer 2 (MO2):** Füge `SkyrimAutoDiag.exe` als **Ausführbare Datei (Executable)** in MO2 hinzu und starte sie **immer über MO2**, damit das virtuelle Dateisystem (USVFS) vollständig erkannt wird.
4. **Vortex:** Füge `SkyrimAutoDiag.exe` als Tool auf dem Vortex-Dashboard hinzu und starte sie ganz normal.
   > **Wichtiger Vortex-Hinweis:** Nach der Nutzung des ESL-1.71-Upgraders oder INI-Editors zeigt Vortex beim nächsten Deploy ggf. den Dialog **„External Changes“** an – wähle dort stets **„Save changes“**, damit deine Fixes erhalten bleiben.
5. Öffne beim ersten Start den Tab **Konfiguration & Pfade** und klicke auf **„Pfade automatisch erkennen“**. Lasse das Gemini-Feld leer (oder aktiviere *Lokaler Offline-Modus*) für den reinen Offline-Betrieb, oder hinterlege optional einen kostenlosen Gemini-API-Key.

---

## ❓ Häufig gestellte Fragen (FAQ)

* **Bearbeitet die Gemini-KI jemals meine Mods, Plugins, INIs oder meine Ladereihenfolge?**
  **Niemals.** Kein einziges Byte einer Plugin-, INI- oder Synthesis-Datei wird von einer KI geschrieben. Gemini liest ausschließlich zur Erklärung von Crash-Logs und Screenshots mit. Alle Scans, ESL-1.71-Upgrades, Mutagen-Patches und Synthesis-Konfigurationen laufen zu 100 % über deterministischen C#-Code.
* **Gibt es Konflikte zwischen `AutoDiagPatch.esp`, Synthesis oder Wrye Bash?**
  **Nein.** Erstelle zuerst deine `Synthesis.esp` (oder deinen `Bashed Patch`) und platziere `AutoDiagPatch.esp` ganz am Ende deiner Ladereihenfolge. Unser Mutagen-Patcher respektiert bestehende Patches und ergänzt gezielt fehlende FaceGen- und Leveled-List-Fixes.
* **Sind SSEEdit, LOOT, Synthesis oder andere Drittanbieter-Tools enthalten?**
  **Nein.** Es werden keinerlei fremde `.exe`-Dateien mitgeliefert; der Tool-Hub startet lediglich die bereits auf deinem PC installierten Werkzeuge.

---

## ⚖️ Lizenz, Credits & Rechtlicher Hinweis

* **Lizenz:** Veröffentlicht unter der **[GNU General Public License v3.0 (GPL-3.0)](LICENSE.txt)**.
* **Credits:** Entwickelt mit [Mutagen.Bethesda.Skyrim](https://github.com/Mutagen-Modding/Mutagen) von **Noggog** und der Mutagen-Modding-Community. Besonderer Dank an die Entwickler von SKSE, Synthesis, Crash Logger SSE und More Informative Console.
* **Gewährleistung:** Bereitgestellt ohne Mängelgewähr (**„AS IS“**) gemäß GPL-3.0.
* **Markenhinweis:** *SkyrimAutoDiag* ist ein unabhängiges, inoffizielles Open-Source-Fan-Projekt und steht in keiner Verbindung zu Bethesda Softworks LLC, ZeniMax Media Inc. oder Google LLC. *The Elder Scrolls* und *Skyrim* sind eingetragene Marken von ZeniMax Media Inc.
