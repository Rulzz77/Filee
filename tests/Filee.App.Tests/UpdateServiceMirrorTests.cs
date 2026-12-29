using Filee.App.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace Filee.App.Tests;

/// <summary>
/// Converter does not own the upstream Filee download mirror. Updates must come only from releases attached to the
/// repository configured for this build.
/// </summary>
public class UpdateServiceMirrorTests
{
    [Theory]
    [InlineData("win", "Filee-1.0.0-win-Setup.exe")]
    [InlineData("win-arm64", "Filee-1.0.0-win-arm64-Setup.exe")]
    [InlineData("linux-x64", "Filee-1.0.0-linux-x64.tar.gz")]
    [InlineData("osx-arm64", "Filee-1.0.0-osx-arm64.tar.gz")]
    public void Updater_does_not_use_the_original_projects_private_mirror(string platform, string fileName)
    {
        var updates = new UpdateService(NullLogger<UpdateService>.Instance, new HttpClientHandler())
        {
            TargetPlatform = platform
        };

        Assert.Null(updates.MirrorUrl(fileName));
    }
}
