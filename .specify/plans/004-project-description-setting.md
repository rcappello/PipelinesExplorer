# 004 — Setting to show or hide project descriptions

> Status: **Done**  
> Owner: @rcappello  
> Created: 2026-12-22  
> Last updated: 2026-12-23

## 1. Context / problem

Azure DevOps project descriptions are free text. On large organizations
(e.g. `VSOGD`) many descriptions are long or multi-line, which makes the tree
noisy. Users want to be able to hide them. The request explicitly places the
toggle in the host settings UI: **VS Code Settings** and **VS 2026 Tools →
Options** (unified settings).

Today neither client exposes any setting.

## 2. UX and expected behavior

- New boolean setting **Show project descriptions**, default **on** (current
  behavior is preserved).
- When **off**, project nodes show only the project name; the tooltip still
  shows the full description, so no information is lost.
- Changing the setting updates already-rendered project nodes immediately,
  without a refresh, without re-fetching data, and without collapsing the
  tree or clearing the filter.
- The filter does not match on project descriptions, so the setting does not
  change filter results.

## 3. Cross-client parity

| Aspect | VS Code | VS 2026 | Notes |
| --- | --- | --- | --- |
| Location | Settings → Extensions → Pipelines Explorer | Tools → Options → Pipelines Explorer | Host-native settings UI. |
| Id | `pipelinesExplorer.showProjectDescriptions` | `pipelinesExplorer.showProjectDescriptions` | Same id on both. |
| Default | `true` | `true` | |
| Live update | `onDidChangeConfiguration` | `Settings().SubscribeAsync` | |
| Multi-line descriptions | Rendered single-line by VS Code | Collapsed to one line (0.4.1 fix) | Already on par. |

## 4. Scope — VS Code (`src/vscode/`)

- Files touched: `package.json`, `package.nls*.json`,
  `src/pipelinesTreeProvider.ts`, `src/test/extension.test.ts`,
  `CHANGELOG.md`, `README.md`.
- New settings: `pipelinesExplorer.showProjectDescriptions` (boolean, default
  `true`), contributed under a `Pipelines Explorer` configuration section.
- New l10n strings: `configuration.title`,
  `configuration.showProjectDescriptions.description` in every
  `package.nls*.json`.
- New runtime dependencies: none.

## 5. Scope — VS 2026 (`src/vs2026/`)

- Files touched: `ExtensionSettings.cs` **(new, project root — a `Settings/`
  folder/namespace would shadow `Microsoft.VisualStudio.Extensibility.Settings`)**,
  `ViewModels/PipelinesViewModel.cs`, `ViewModels/TreeNodeViewModel.cs`,
  `ToolWindows/PipelinesToolWindow.cs`, `.vsextension/**/string-resources.json`,
  `CHANGELOG.md`, `README.md`.
- New settings: `SettingCategory` `pipelinesExplorer` + `Setting.Boolean`
  `showProjectDescriptions`, registered via `[VisualStudioContribution]`.
- New resources: category display name and setting display name /
  description in `.vsextension/string-resources.json` and every locale folder
  (settings metadata is resolved by the Extensibility runtime, not by
  `Strings.resx`). The category description is not emitted by the SDK 17.14
  generator, so none is defined.
- New runtime NuGet references: none.

## 6. Out of scope

- Other settings (e.g. pipeline folder descriptions, script task names).
- A toolbar toggle in the tool window.

## 7. Tests & validation

- Automated tests: VS Code unit test for `ProjectNode` description
  visibility. VS 2026 has no test project.
- Manual smoke (VS Code): toggle the setting and verify project rows update
  live; tooltip still shows the description.
- Manual smoke (VS 2026): F5, Tools → Options → Pipelines Explorer, toggle
  the setting and verify the same.
- Build commands run: `npm run compile`, `npm test`,
  `dotnet build src/vs2026/PipelinesExplorer.VisualStudio.csproj -c Debug`.

## 8. Risks / open questions

- The VisualStudio.Extensibility Settings API is **preview** in SDK 17.14
  (`VSEXTPREVIEW_SETTINGS`). It is the only way for an out-of-process
  extension to appear in the VS 2026 unified Options page. The diagnostic is
  suppressed only in `ExtensionSettings.cs` and at the read /
  subscribe call sites. If the API changes in a later SDK, only these places
  need updating. If reading the setting fails, the extension falls back to
  the default (`true`).

## 9. Release impact

Per the matrix in
[project.instructions.md](../../.github/instructions/project.instructions.md):

- VS Code: shipped in **0.4.1** at the developer's request, aligned with VS 2026 (semver would suggest a minor: new `contributes.configuration` entry).
- VS 2026: shipped in **0.4.1** at the developer's request (semver would
  suggest a minor).
- Action: author confirmed 0.4.1 for both clients on 2026-12-23.

## 10. Change log (filled during implementation)

- 2026-12-22 — Plan created; implementation started.
- 2026-12-22 — Implemented in both clients. VS Code: compile + 28 tests green
  (2 new). VS 2026: Release build green; `settingsRegistration.json` and all
  locale `string-resources.json` verified inside the VSIX. Manual smoke
  pending.
- 2026-12-23 — Manual smoke passed in both clients (VS 2026 Experimental hive,
  VS Code Insiders Extension Development Host). Released as 0.4.1 in both.
