using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Filee.App.Services;
using Filee.App.Views;
using Filee.Core.Localization;

namespace Filee.App.Tests;

public class SponsorTests
{
    [Theory]
    [InlineData("ko")]
    [InlineData("en")]
    [InlineData("zh-CN")]
    public void The_only_support_link_leads_to_the_Converter_repository(string language)
    {
        var way = Assert.Single(SponsorLinks.For(language));
        Assert.Equal(SponsorLinks.RepositoryUrl, way.Url);
        Assert.Equal("GitHub", way.Name);
    }

    [Fact]
    public void No_donation_link_points_to_the_original_developers_accounts()
    {
        var urls = SponsorLinks.For("id").Select(w => w.Url).ToList();

        Assert.DoesNotContain(urls, url => url.Contains("KnifeLemon", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(urls, url => url.Contains("patreon.com", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(urls, url => url.Contains("ko-fi.com", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(urls, url => url.Contains("paypal.me", StringComparison.OrdinalIgnoreCase));
    }

    [AvaloniaTheory]
    [InlineData("id")]
    [InlineData("en")]
    public void The_support_window_has_one_repository_link_with_a_translated_note(string language)
    {
        TestServices.EnsureInitialized(language);
        var window = SponsorWindow.Create(AppHost.Get<ILocalizer>());

        var way = Assert.IsAssignableFrom<IEnumerable<SponsorWay>>(window.Ways.ItemsSource).Single();
        Assert.IsAssignableFrom<Geometry>(way.Icon);
        Assert.False(string.IsNullOrWhiteSpace(way.Note));
        Assert.DoesNotContain("sponsor.note.", way.Note);
    }
}
