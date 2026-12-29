// Where "Sponsor" can lead: the sidebar button and the About page open a window with these, the way that suits the
// language first (Korean cards and easy-pay through Fairy in Korean, GitHub Sponsors otherwise).

namespace Filee.App.Services;

/// <summary>One way to support the Converter project.</summary>
/// <param name="Id">Also the suffix of its description string, <c>sponsor.note.{Id}</c>.</param>
/// <param name="Icon">Key of the logo geometry (Styles/Brands.axaml, or Icon.Heart).</param>
/// <param name="Color">Brand colour behind the white logo.</param>
public sealed record SponsorLink(string Id, string Name, string Url, string Icon, string Color);

public static class SponsorLinks
{
    public const string RepositoryUrl = "https://github.com/Rulzz77/Filee";

    private static readonly SponsorLink Repository = new(
        "github", "GitHub", RepositoryUrl, "Icon.Star", "#7F77DD");

    /// <summary>One safe support link owned by this project: its GitHub repository.</summary>
    public static IReadOnlyList<SponsorLink> For(string language) => [Repository];
}
