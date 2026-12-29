// Cleanup of portable-mode integration owned by this Windows executable.
using Filee.Platform.Windows;

namespace Filee.App.Services;

internal static class PortableIntegrationCleanup
{
    internal static bool HasOwnedEntries(string executable) =>
        PortableIntegration.HasOwnedEntries(executable);

    internal static Task RemoveOwnedEntriesAsync(string executable) =>
        PortableIntegration.RemoveOwnedEntriesAsync(executable);
}
