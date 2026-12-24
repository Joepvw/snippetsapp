# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.1.3] — 2026-12-24

### Fixed
- Alt+F4 in de zoekpopup verbergt het venster nu, net als Escape. Eerder sloot het de popup definitief en gaf elke volgende sneltoets een foutmelding tot je de app opnieuw startte.

### Security
- De bibliotheek die snippetbestanden leest en schrijft (YamlDotNet) is bijgewerkt naar 18.1.2 vanwege een beveiligingsmelding (GHSA-r5w3-c3gf-w53h). Daarmee blijven een titel, tag of standaardwaarde zoals `null` of `~` ook bewaard; eerder raakte de app die kwijt.

## [1.1.2] — 2026-11-26

### Fixed
- De zoekpopup opent merkbaar sneller, vooral de eerste keer na het opstarten en op een drukke pc. De app draaide ongemerkt in de Windows-efficiëntiemodus (lage prioriteit); dat staat nu uit, en de popup wordt direct na het opstarten alvast opgewarmd.
- Typen werkt meteen zodra de popup opent. De eerste toetsaanslag ging soms verloren en bij de eerste keer openen kreeg het zoekvak pas na een halve seconde de focus.

### Changed
- Het logboek meet nu de opstartfasen, hoe lang een hotkey op verwerking wachtte en per oproep hoe lang het duurt tot de popup bruikbaar is.

## [1.1.1] — 2026-10-04

### Fixed
- Snellere bibliotheekstart en zoekopdrachten; laden en zoeken blokkeren de invoer niet meer door herhaald opbouwen van de volledige lijst.
- Achtergrondsynchronisatie vraagt niet meer interactief om GitHub-aanmelding; aanmelden gebeurt via een expliciete actie met een begrensde wachttijd.
- Concepten en placeholders blijven behouden tijdens verversen; opslaan, weggooien of annuleren beschermt onafgemaakte wijzigingen.
- Synchronisatieherstel bewaart lokale snippets en beide conflictversies, ook wanneer tijdens herstel wordt opgeslagen.
- Instellingen, gebruiksgegevens en synchronisatiewachtrijen worden atomair opgeslagen; afsluiten heeft een begrensde wachttijd.

### Validation
- 147 automatische tests en 19 geïsoleerde WPF-scenario’s geslaagd; Core-dekking 87,77%.
- De echte loginproef op Yasmina’s pc en volledige koude/warmestartmetingen volgen later; haar persoonlijke loginprobleem is nog niet als opgelost bevestigd.

## [1.1.0] — 2026-05-21

### Added
- **One-click installer** (Inno Setup, per-user) gepubliceerd op GitHub Releases naast de bestaande zip. Geen handmatige zip-uitpak meer, geen "Blokkering opheffen", Start Menu shortcut automatisch, optionele desktop-shortcut. Bestaande zip-installaties worden bij de eerste run van de installer eenmalig herkend en netjes vervangen — snippets en instellingen blijven behouden.
- **In-app update-notificatie**: Snippet Launcher polt 1× per dag de GitHub Releases API; bij een nieuwe versie verschijnt er een tray-toast plus een permanent menu-item dat de download-pagina opent. Uit te zetten via Instellingen → Systeem → Updates. De URL die in de browser wordt geopend is zelf opgebouwd vanuit de geparste versie (defense-in-depth: de upstream API kan geen kwaadaardige URL injecteren).
- `SHA256SUMS.txt` als 3e release-asset zodat gebruikers de download-integriteit kunnen verifiëren in afwezigheid van code-signing.

### Changed
- README en `docs/setup-second-user.md` herschreven rond de installer-flow als primair download-pad.
- Release-skill compileert nu automatisch de Inno Setup installer en genereert SHA256-checksums; release notes bevatten het checksum-blok.

## [1.0.4] — 2026-04-30

### Fixed
- "Nu synchroniseren"-knop bleef hangen op "Synchronisatie gestart…" — de VM wachtte niet op de async pull+push. De command is nu zelf async en toont na afloop "Synchronisatie voltooid." of een foutmelding.

## [1.0.3] — 2026-04-30

### Fixed
- Mutex-crash bij dubbel-starten van de app: `ReleaseMutex()` wordt nu alleen aangeroepen als deze instance ownership heeft (niet wanneer een tweede instance afsluit nadat de args zijn doorgegeven aan de draaiende instance).
- `ObjectDisposedException` bij afsluiten in `SnippetRepository.Dispose()`: dispose is nu idempotent, dubbele aanroepen (DI-container + handmatig vanuit `OnRepoPathChanged`/`OnExit`) gaan stil.

### Documentation
- `docs/setup-second-user.md` waarschuwt expliciet tegen het plaatsen van de snippets-map in OneDrive / Dropbox / Google Drive — cloudsync conflicteert met Git's eigen `.git/`-locks.

## [1.0.2] — 2026-04-30

### Added
- Settings → **Opslag** tab toont en bewerkt nu de GitHub-remote URL (was alleen wizard-only). Wijzigen herbouwt automatisch de `GitService` zodat de nieuwe origin direct actief is.
- Knop **Nu synchroniseren** in Settings én tray triggert nu een directe pull *gevolgd door* push (was push-only). Eerste plek om te kijken als snippets niet verschijnen.
- Versienummer zichtbaar in de Settings-footer en in de tray-tooltip — gevuld vanuit `AssemblyInformationalVersionAttribute` (= `Directory.Build.props`).
- `IGitService.PullNowAsync()` voor handmatige fetch + merge.

### Changed
- Wizard-copy verduidelijkt: "Snippets-map kiezen" → "Lokale werkmap kiezen" met uitleg dat de map een lokale werkkopie is en GitHub de sync-backend.

## [1.0.1] — 2026-04-30

### Fixed
- First-run wizard now clones the configured remote into an empty target folder instead of `git init` + dangling origin (which left the snippet library empty for second users). `RemoteUrl` is also persisted in settings, and an existing init-only repo with a configured origin will now bootstrap from the remote's default branch on the next pull. Wizard documentation in `docs/setup-second-user.md` updated accordingly.

### Documentation
- Added `CLAUDE.md` with release procedure for future Claude Code sessions.
- Expanded `README.md` with feature list, placeholder syntax reference, sync model diagram, and roadmap.
- Updated `docs/setup-second-user.md` with correct repository URL and standardized install location (`%LOCALAPPDATA%\Programs\SnippetLauncher\`).
- Added `CHANGELOG.md` (this file).
- Added plan for in-app update checker — [docs/plans/2026-04-29-feat-update-checker-plan-af.md](docs/plans/2026-04-29-feat-update-checker-plan-af.md).

## [1.0.0] — 2026-04-29

First usable release.

### Added
- WPF UI: search popup, snippet editor, settings window, first-run wizard.
- Global hotkey service — search popup (default `Ctrl+Shift+Space`) and quick-add (default `Ctrl+Shift+N`).
- Fuzzy search across snippet titles and content (FuzzySharp).
- Placeholder engine with `{name}` syntax — built-ins `{date}`, `{time}`, `{clipboard}`; literal braces via `{{` / `}}`.
- Git-based synchronization (LibGit2Sharp) — auto-commit, auto-push, auto-pull every 60 seconds.
- Push queue with retry-on-failure for offline scenarios.
- Conflict handling — remote wins, local copy backed up to `<snippets-map>/.local/conflicts/`.
- Windows tray icon (H.NotifyIcon.Wpf) with right-click menu.
- Start-at-login integration via Windows registry.
- Dark theme.
- Settings persistence in `%APPDATA%\SnippetLauncher\settings.json`.
- Logging to `%APPDATA%\SnippetLauncher\log\`.
- Self-contained Windows x64 publish — no .NET runtime required on target machines.

### Project infrastructure
- Solution split into `SnippetLauncher.Core` (domain, no UI dependencies) and `SnippetLauncher.App` (WPF UI).
- xUnit test suite covering placeholder engine, slug helper, hotkey binding, in-process command bus, and Git service.
- GitHub Actions CI workflow.

[Unreleased]: https://github.com/Joepvw/snippetsapp/compare/v1.1.3...HEAD
[1.1.3]: https://github.com/Joepvw/snippetsapp/compare/v1.1.2...v1.1.3
[1.1.2]: https://github.com/Joepvw/snippetsapp/compare/v1.1.1...v1.1.2
[1.1.1]: https://github.com/Joepvw/snippetsapp/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/Joepvw/snippetsapp/compare/v1.0.4...v1.1.0
[1.0.4]: https://github.com/Joepvw/snippetsapp/compare/v1.0.3...v1.0.4
[1.0.3]: https://github.com/Joepvw/snippetsapp/compare/v1.0.2...v1.0.3
[1.0.2]: https://github.com/Joepvw/snippetsapp/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/Joepvw/snippetsapp/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/Joepvw/snippetsapp/releases/tag/v1.0.0
