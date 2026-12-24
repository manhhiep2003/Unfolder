using Microsoft.Win32;
using System.IO;
using System.Security;
using Unfolder.Enums;
using Unfolder.Models;

namespace Unfolder.Services
{
    public class RegistryScannerService
    {
        private const string UninstallPath = @"SOFTWARE\Microsoft\Windows\Current\Version\Uninstall";

        public Task<List<InstalledApp>> ScanInstalledAppsAsync(
            CancellationToken ct = default) =>
            Task.Run(() => ScanInternal(ct), ct);

        private static List<InstalledApp> ScanInternal(CancellationToken ct)
        {
            var apps = new List<InstalledApp>();
            ScanHive(RegistryHive.LocalMachine, RegistryView.Registry64,
                AppSourceType.Registry64, apps, ct);
            ScanHive(RegistryHive.LocalMachine, RegistryView.Registry32,
                AppSourceType.Registry32, apps, ct);
            ScanHive(RegistryHive.CurrentUser, RegistryView.Registry64,
                AppSourceType.RegistryCurrentUser, apps, ct);

            return apps
                .GroupBy(a => $"{a.DisplayName}|{a.UninstallString}", StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .OrderBy(a => a.DisplayName, StringComparer.OrdinalIgnoreCase)
                .ToList();

        }

        private static void ScanHive(RegistryHive hive, RegistryView view,
            AppSourceType source, List<InstalledApp> result, CancellationToken ct)
        {
            using var baseKey = RegistryKey.OpenBaseKey(hive, view);
            using var uninstallKey = baseKey.OpenSubKey(UninstallPath);
            if (uninstallKey is null) return;

            foreach (var subKeyName in uninstallKey.GetSubKeyNames())
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    using var subKey = uninstallKey.OpenSubKey(subKeyName);
                    if (subKey is null) continue;

                    var displayName = subKey.GetValue("DisplayName") as string;
                    if (string.IsNullOrWhiteSpace(displayName)) continue;
                    if (subKey.GetValue("SystemComponent") is int sc && sc == 1) continue;

                    var installLocation = CleanPath(subKey.GetValue("InstallLocation") as string);
                    result.Add(new InstalledApp
                    {
                        Id = $"{source}:{subKeyName}",
                        DisplayName = displayName.Trim(),
                        Publisher = subKey.GetValue("Publisher") as string,
                        Version = subKey.GetValue("DisplayVersion") as string, 
                        InstallLocation = installLocation,
                        UninstallString = subKey.GetValue("UninstallString") as string,
                        RegistryPath = subKeyName,
                        SourceType = source,
                        HealthStatus = DetermineHealth(installLocation),
                    });
                }
                catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException) { }
            }
        }

        private static AppHealthStatus DetermineHealth(string? installLocation)
        {
            if (string.IsNullOrWhiteSpace(installLocation)) return AppHealthStatus.Unknown;
            try
            {
                return Directory.Exists(installLocation)
                ? AppHealthStatus.Healthy
                : AppHealthStatus.BrokenOrDeletedFolder;
            }
            catch { return AppHealthStatus.Unknown; }
        }

        private static string? CleanPath(string? p) => string.IsNullOrWhiteSpace(p) 
            ? null : Environment.ExpandEnvironmentVariables(p.Trim().Trim('"'));
    }
}