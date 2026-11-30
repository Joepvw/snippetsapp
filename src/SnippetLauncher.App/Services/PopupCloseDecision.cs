namespace SnippetLauncher.App.Services;

/// <summary>
/// Decides what a close request on the search popup does. Kept free of WPF types so it can be
/// unit-tested from the App.Tests project, which links this file instead of referencing the
/// Windows-only App assembly.
/// </summary>
public static class PopupCloseDecision
{
    /// <summary>
    /// True when the popup must hide instead of really closing. Only the throwaway warm-up window
    /// and a popup of an app that is shutting down may close for real.
    /// </summary>
    public static bool ShouldHideInsteadOfClose(bool prewarmOnly, bool appShuttingDown)
        => !prewarmOnly && !appShuttingDown;
}
