// Gestures set to "File managers and desktop" also start over file managers other than Explorer (issue #124).

using System.Runtime.Versioning;
using Filee.Platform.Windows;

namespace Filee.App.Tests;

// These are pure name checks for the Windows file-manager integration.
[SupportedOSPlatform("windows")]
public class FileManagerScopeTests
{
    [Theory]
    [InlineData("CabinetWClass", "explorer")]
    [InlineData("Progman", "explorer")]
    [InlineData("WinUIDesktopWin32WindowClass", "Files")]
    [InlineData("dopus.lister", "dopus")]
    [InlineData("TTOTAL_CMD", "TOTALCMD64")]
    [InlineData("ThunderRT6FormDC", "XYplorer")]
    [InlineData("Unknown", "FPilot")] // File Pilot: found by its process name alone
    [InlineData("ATL:ExplorerFrame", "xplorer2_64")] // xplorer² (#1424)
    [InlineData("Zed::Window", "rustyfiles")] // rustyfiles (#1714)
    [InlineData("Zed::Window", "arke")] // Arke (#1790)
    [InlineData("Zed::Window", "arke-0.13.2")] // run as downloaded, with its version (#2394)
    [InlineData("Zed::Window", "Arke_v1.0")]
    public void Explorer_the_desktop_and_other_file_managers_count(string windowClass, string process) =>
        Assert.True(WindowsPlatformServices.IsFileManager(windowClass, process));

    [Theory]
    [InlineData("Chrome_WidgetWin_1", "chrome")]
    [InlineData("Notepad", "notepad")]
    [InlineData("WinUIDesktopWin32WindowClass", "FilesBackup")]
    [InlineData("Notepad", "notepad-0.13.2")]
    [InlineData("Notepad", "Files2")]
    [InlineData("Notepad", "-1.0")]
    [InlineData(null, null)]
    public void Other_programs_dont(string? windowClass, string? process) =>
        Assert.False(WindowsPlatformServices.IsFileManager(windowClass, process));
}
