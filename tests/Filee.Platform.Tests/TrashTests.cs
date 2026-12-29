// Windows Recycle Bin behavior for "Replace the original": never delete a source file for good.
using Filee.Platform.Windows;

#pragma warning disable CA1416

namespace Filee.Platform.Tests;

public sealed class TrashTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "converter-trash-" + Guid.NewGuid().ToString("N"));

    public TrashTests() => Directory.CreateDirectory(_root);

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void A_file_open_elsewhere_stays_in_the_Recycle_Bins_place()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows.");
        var file = Path.Combine(_root, "open.png");
        File.WriteAllText(file, "x");

        Filee.Core.Platform.TrashRefusal? refusal;
        using (new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read))
            refusal = new WindowsPlatformServices().MoveToTrash(file);

        Assert.Equal("trash.in_use", refusal?.ReasonKey);
        Assert.Equal("x", File.ReadAllText(file));
    }

    [Fact]
    public void Windows_recycles_and_never_deletes_for_good()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows.");
        var letter = "ZYXWVUTSRQPONMLKJ".Select(c => $"{c}:").First(d => !Directory.Exists(d + "\\"));
        Assert.Equal(0, Subst(letter, _root));
        try
        {
            var file = Path.Combine(letter + "\\", "kept.png");
            File.WriteAllText(file, "x");

            var refusal = new WindowsPlatformServices().MoveToTrash(file);

            Assert.Equal("trash.no_recycle_bin", refusal?.ReasonKey);
            Assert.Equal("x", File.ReadAllText(file));
        }
        finally
        {
            Subst(letter, null);
        }

        var recycled = Path.Combine(_root, $"converter-test-recycle-{Guid.NewGuid():N}.txt");
        File.WriteAllText(recycled, "x");
        Assert.Null(new WindowsPlatformServices().MoveToTrash(recycled));
        Assert.False(File.Exists(recycled));

        static int Subst(string drive, string? folder)
        {
            using var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("subst.exe")
            {
                ArgumentList = { drive, folder ?? "/D" },
                CreateNoWindow = true,
                UseShellExecute = false,
            })!;
            process.WaitForExit();
            return process.ExitCode;
        }
    }

    [Fact]
    public void A_missing_file_gives_a_reason()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows.");
        var missing = Path.Combine(_root, "gone.png");
        Assert.NotNull(new WindowsPlatformServices().MoveToTrash(missing));
    }
}
