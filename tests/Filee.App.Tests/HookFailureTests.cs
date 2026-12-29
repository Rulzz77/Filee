using Filee.App.ViewModels.Pages;

namespace Filee.App.Tests;

public class HookFailureTests
{
    [Fact]
    public void A_hook_failure_shows_a_clear_message()
    {
        var loc = new KeyLocalizer();
        Assert.Equal("triggers.hook_failed|denied", TriggersPageViewModel.HookFailure(loc, "denied"));
    }
}
