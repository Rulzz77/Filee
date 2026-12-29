// Removes Windows per-user integration and downloaded engines after Converter exits. Settings remain for reinstalling.

using Filee.Core.Platform;
using Filee.Core.Settings;
using Filee.Platform.Windows;

namespace Filee.App.Services;

internal static class UninstallCleanup
{
    public static bool Run()
    {
        if (!OperatingSystem.IsWindows())
            return false;

        IPlatformServices platform = new WindowsPlatformServices();
        var succeeded = true;
        // A copy with its own data folder (FILEE_DATA_DIR) never registered anything: only its engines go.
        var integrated = UserDataStore.OverrideDirectory is null;
        if (PortableMode.IsEnabled && Environment.ProcessPath is { } executable)
            Clean(() => PortableIntegrationCleanup.RemoveOwnedEntriesAsync(executable).GetAwaiter().GetResult());
        if (integrated)
        {
            Clean(() => platform.SetContextMenu(false, "", ""));
            Clean(() => platform.SetCleanContextMenu(false, "", ""));
            Clean(() => platform.SetStartWithSystem(false, ""));
        }
        if (integrated && ExplorerMenuRegistration.IsSupportedOs)
        {
            Clean(() =>
            {
                var task = ExplorerMenuRegistration.RemoveAsync(allowElevation: false);
                if (!task.Wait(TimeSpan.FromSeconds(40)))
                    throw new TimeoutException("Timed out removing the Explorer menu.");
                if (!task.Result.Succeeded)
                    throw new IOException(task.Result.Error ?? "Could not remove the Explorer menu.");
            });
        }
        if (succeeded)
        {
            Clean(() =>
            {
                Filee.Engines.Infrastructure.EngineInstaller.DeleteFolder(Filee.Engines.Infrastructure.EngineEnvironment.DownloadRoot);
            });
        }
        return succeeded;

        void Clean(Action action)
        {
            try { action(); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                succeeded = false;
                Console.Error.WriteLine(ex.Message);
            }
        }
    }
}
