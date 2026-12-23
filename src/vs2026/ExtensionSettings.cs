using Microsoft.VisualStudio.Extensibility;
using Microsoft.VisualStudio.Extensibility.Settings;

namespace PipelinesExplorer.VisualStudio;

// The VisualStudio.Extensibility Settings API is still in preview
// (VSEXTPREVIEW_SETTINGS), but it is the only way for an out-of-process
// extension to appear in Tools > Options. Suppressions are limited to this
// file and to the read/subscribe call sites (plan 004 §8).
#pragma warning disable VSEXTPREVIEW_SETTINGS

/// <summary>
/// Settings surfaced under Tools &gt; Options &gt; Pipelines Explorer. Ids match
/// the VS Code client's <c>pipelinesExplorer.*</c> configuration keys.
/// </summary>
internal static class ExtensionSettings
{
    [VisualStudioContribution]
    internal static SettingCategory Category { get; } = new("pipelinesExplorer", "%PipelinesExplorer.Settings.Category.DisplayName%");

    [VisualStudioContribution]
    internal static Setting.Boolean ShowProjectDescriptions { get; } = new(
        "showProjectDescriptions",
        "%PipelinesExplorer.Settings.ShowProjectDescriptions.DisplayName%",
        Category,
        defaultValue: true)
    {
        Description = "%PipelinesExplorer.Settings.ShowProjectDescriptions.Description%",
    };
}

#pragma warning restore VSEXTPREVIEW_SETTINGS
