using FluentAssertions;
using SnippetLauncher.App.Services;

namespace SnippetLauncher.App.Tests;

/// <summary>
/// Alt+F4 on the search popup must hide it, not destroy it: the app keeps one instance and a
/// closed WPF window cannot be shown again.
/// </summary>
public sealed class PopupCloseDecisionTests
{
    [Fact]
    public void NormalPopup_HidesInsteadOfClosing()
    {
        PopupCloseDecision.ShouldHideInsteadOfClose(prewarmOnly: false, appShuttingDown: false)
            .Should().BeTrue();
    }

    [Fact]
    public void PrewarmWindow_ClosesForReal()
    {
        PopupCloseDecision.ShouldHideInsteadOfClose(prewarmOnly: true, appShuttingDown: false)
            .Should().BeFalse();
    }

    [Fact]
    public void PopupOfShuttingDownApp_ClosesForReal()
    {
        PopupCloseDecision.ShouldHideInsteadOfClose(prewarmOnly: false, appShuttingDown: true)
            .Should().BeFalse();
    }

    [Fact]
    public void PrewarmWindowOfShuttingDownApp_ClosesForReal()
    {
        PopupCloseDecision.ShouldHideInsteadOfClose(prewarmOnly: true, appShuttingDown: true)
            .Should().BeFalse();
    }
}
