using Unfolder.Models;

namespace Unfolder.Services.Interfaces
{
    public interface IRegistryScanner
    {
        Task<List<InstalledApp>> ScanInstalledAppsAsync(
            CancellationToken ct = default,
            Action<string>? log = null);
    }
}
