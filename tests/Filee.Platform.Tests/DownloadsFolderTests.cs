using Filee.Core.Platform;
using Filee.Platform.Windows;

#pragma warning disable CA1416

namespace Filee.Platform.Tests;

public sealed class DownloadsFolderTests
{
    [Fact]
    public void Windows_names_an_absolute_downloads_folder()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows.");
        IPlatformServices platform = new WindowsPlatformServices();
        Assert.True(Path.IsPathFullyQualified(platform.DownloadsFolder));
        Assert.Equal(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"),
            ((IPlatformServices)new NullPlatformServices()).DownloadsFolder);
    }
}
