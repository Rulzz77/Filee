// Cleanup of portable-mode integration owned by this Windows executable.
using Filee.Platform.Windows;

namespace Filee.App.Services;

internal static class PortableIntegrationCleanup
{
    internal static bool HasOwnedEntries(string executable) =>
        OperatingSystem.IsWindows() && PortableIntegration.HasOwnedEntries(executable);

    internal static Task RemoveOwnedEntriesAsync(string executable) =>
        OperatingSystem.IsWindows()
            ? PortableIntegration.RemoveOwnedEntriesAsync(executable)
            : Task.CompletedTask;
}
