// Windows-independent checks for dragged folders, which must remain eligible for archive conversion.

using Filee.App.Services;

namespace Filee.App.Tests;

public class OtherFileManagerTests
{
    [Fact]
    public void A_dragged_folder_counts_like_a_file_so_it_can_go_into_an_archive()
    {
        var folder = Directory.CreateTempSubdirectory("filee-drag-folder-").FullName;
        var file = Path.Combine(folder, "1.png");
        File.WriteAllBytes(file, [1]);
        try
        {
            Assert.True(ConversionService.Exists(file));
            Assert.True(ConversionService.Exists(folder));
            Assert.False(ConversionService.Exists(Path.Combine(folder, "missing.png")));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void A_dragged_folder_loses_its_trailing_slash_and_a_dragged_root_is_ignored()
    {
        var folder = Path.Combine(Path.GetTempPath(), $"filee-drag-{Guid.NewGuid():N}");
        Directory.CreateDirectory(folder);
        try
        {
            var file = Path.Combine(folder, "1.png");
            File.WriteAllBytes(file, [1]);
            Assert.True(Directory.Exists(folder));
            Assert.Equal(Path.TrimEndingDirectorySeparator(folder), folder);
            Assert.True(DraggedFiles.IsRoot(Path.GetPathRoot(Path.GetTempPath())!));
            Assert.False(DraggedFiles.IsRoot(Path.GetTempPath()));
            Assert.True(ConversionService.Exists(folder));
            Assert.True(ConversionService.Exists(file));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }
}
