# Pipelines Explorer for Visual Studio 2026

Browse Azure DevOps pipelines without leaving Visual Studio. Drill into the YAML graph, jump to referenced templates and scripts (PowerShell, Bash, Cmd, Python, Azure CLI), and open the matching files inside your loaded solution — all from a dedicated tool window.

![Pipelines Explorer in Visual Studio 2026](https://raw.githubusercontent.com/rcappello/PipelinesExplorer/main/docs/screenshots/vs2026-screenshot.png)

![Filter Pipelines Explorer](https://raw.githubusercontent.com/rcappello/PipelinesExplorer/main/docs/screenshots/vs2026-search.png)

## Features

- **Pipelines tree** grouped by Microsoft Entra tenant, Azure DevOps organization, project, and repository.
- **Multi-tenant sign-in** with Microsoft Entra (interactive + silent token cache); switch tenant from the toolbar.
- **PAT fallback** for Azure DevOps organizations that don't accept Entra tokens.
- **Per-repository branch override** (vertical scrollable picker) when you need to inspect a non-default branch.
- **Workspace ↔ pipeline linking**: bind a project/repo node to a folder under your loaded solution and open referenced YAML / script files with a single click.
- **Filter by name**: type in the filter box at the top of the tool window to shrink the tree to pipelines, templates and scripts whose name contains a substring; the scan covers every organization / project / repository the signed-in identity can see and recurses into same-repo templates.
- **Configurable** from **Tools → Options → Pipelines Explorer** (e.g. show or hide project descriptions in the tree).
- **Localized UI** in English (default), Italian, French, German, Spanish, and Swedish — follows the Visual Studio display language.
- **Accessible by design**: keyboard-only navigation, screen reader names, theme-aware brushes (light / dark / high-contrast).

## Getting started

1. Install the extension and restart Visual Studio 2026.
2. **View → Other Windows → Pipelines Explorer**.
3. Click **Sign in with Microsoft** (or paste a PAT).
4. Pick a tenant, then expand orgs / projects / pipelines.
5. (Optional) Right-click a project / repository → **Link to workspace folder** to enable jump-to-file.

## Requirements

- Visual Studio 2026 (any SKU).
- An Azure DevOps account with read access to the pipelines you want to browse.

## Links

- Source code & issues: https://github.com/rcappello/PipelinesExplorer
- License: MIT
