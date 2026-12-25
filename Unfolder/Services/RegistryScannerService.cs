using Microsoft.Win32;
using System.IO;
using System.Security;
using Unfolder.Enums;
using Unfolder.Models;
using Unfolder.Services.Interfaces;

namespace Unfolder.Services
{
    public class RegistryScannerService : IRegistryScanner
    {
        private const string UninstallPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";

        private sealed record HiveSource(RegistryHive Hive, RegistryView View, AppSourceType Source, string RegistryUninstallPath);

        public Task<List<InstalledApp>> ScanInstalledAppsAsync(
            CancellationToken ct = default,
            Action<string>? log = null) =>
            Task.Run(() => ScanInternal(ct, log), ct);

        private static List<InstalledApp> ScanInternal(
            CancellationToken ct, Action<string>? log)
        {
            var result = new List<InstalledApp>();

            foreach (var source in GetSources())
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    result.AddRange(ScanHive(source, ct, log));
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex) when (
                    ex is SecurityException or UnauthorizedAccessException or IOException)
                {
                    log?.Invoke($"Skipping hive {source.Source}: {ex.Message}");
                }
            }

            return result
                .GroupBy(a => $"{a.DisplayName.Trim()}|{a.Publisher?.Trim()}|{a.Version?.Trim()}|{a.UninstallString?.Trim()}",
                         StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .OrderBy(a => a.DisplayName, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static IEnumerable<HiveSource> GetSources()
        {
            if (Environment.Is64BitOperatingSystem)
            {
                yield return new HiveSource(
                    RegistryHive.LocalMachine, RegistryView.Registry64, AppSourceType.Registry64,
                    @"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
            }

            yield return new HiveSource(
                RegistryHive.LocalMachine, RegistryView.Registry32, AppSourceType.Registry32,
                @"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall");

            yield return new HiveSource(
                RegistryHive.CurrentUser,
                Environment.Is64BitOperatingSystem ? RegistryView.Registry64 : RegistryView.Registry32,
                AppSourceType.RegistryCurrentUser,
                @"HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
        }

        private static List<InstalledApp> ScanHive(
            HiveSource source, CancellationToken ct, Action<string>? log)
        {
            var apps = new List<InstalledApp>();

            using var baseKey = RegistryKey.OpenBaseKey(source.Hive, source.View);
            using var uninstallKey = baseKey.OpenSubKey(UninstallPath, writable: false);
            if (uninstallKey is null)
            {
                log?.Invoke($"Failed to open Uninstall key: {source.RegistryUninstallPath}"); 
                return apps;
            }

            foreach (var subKeyName in uninstallKey.GetSubKeyNames())
            {
                ct.ThrowIfCancellationRequested();
                try
                {
                    using var subKey = uninstallKey.OpenSubKey(subKeyName, writable: false);
                    if (subKey is null) continue;

                    var displayName = ReadString(subKey, "DisplayName");
                    if (displayName is null) continue;

                    if (subKey.GetValue("SystemComponent") is int sc && sc == 1)
                        continue;

                    var installLocation = CleanPath(ReadString(subKey, "InstallLocation"));
                    var (healthStatus, healthReason) = EvaluateHealth(installLocation);

                    if (healthStatus == AppHealthStatus.BrokenOrDeletedFolder)
                        log?.Invoke($"[{source.Source}] {displayName}: {healthReason} - {installLocation}");

                    apps.Add(new InstalledApp
                    {
                        Id = $"{source.Source}:{subKeyName}",
                        DisplayName = displayName,
                        Publisher = ReadString(subKey, "Publisher"),
                        Version = ReadString(subKey, "DisplayVersion"),
                        InstallLocation = installLocation,
                        UninstallString = ReadString(subKey, "UninstallString"),
                        RegistryPath = $@"{source.RegistryUninstallPath}\{subKeyName}",
                        SourceType = source.Source,
                        HealthStatus = healthStatus,
                    });
                }
                catch (Exception ex) when (
                    ex is SecurityException or UnauthorizedAccessException or IOException)
                {
                    log?.Invoke($"Skipping subkey {source.Source}\\{subKeyName}: {ex.Message}");
                }
            }

            return apps;
        }

        private static string? ReadString(RegistryKey key, string name)
        {
            var value = (key.GetValue(name) as string)?.Trim();
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        private static string? CleanPath(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var p = raw.Trim();

            if (p[0] == '"')
            {
                var endQuote = p.IndexOf('"', 1);
                p = endQuote > 0 ? p[1..endQuote] : p.Trim('"');
            }
            p = p.Trim();

            if (string.IsNullOrWhiteSpace(p)) return null;

            try
            {
                p = Environment.ExpandEnvironmentVariables(p);

                var exeIndex = p.IndexOf(".exe", StringComparison.OrdinalIgnoreCase);
                if (exeIndex >= 0)
                {
                    var afterExe = exeIndex + ".exe".Length;
                    if (afterExe < p.Length && char.IsWhiteSpace(p[afterExe]))
                        p = p[..afterExe];
                }

                if (!Path.IsPathRooted(p)) return null;
                return Path.GetFullPath(p);
            }
            catch (Exception ex) when (
                ex is ArgumentException or PathTooLongException or NotSupportedException or IOException)
            {
                return null;
            }
        }

        private static (AppHealthStatus Status, string Reason) EvaluateHealth(string? cleanedPath)
        {
            if (string.IsNullOrWhiteSpace(cleanedPath))
                return (AppHealthStatus.Unknown, "InstallLocation is missing");
            try
            {
                if (File.Exists(cleanedPath) || Directory.Exists(cleanedPath))
                    return (AppHealthStatus.Healthy, "Path exists");
                if (IsPathRootUnavailable(cleanedPath))
                    return (AppHealthStatus.Unknown, "Drive or network share is unavailable");
                return (AppHealthStatus.BrokenOrDeletedFolder, "Folder or file does not exist");
            }
            catch (UnauthorizedAccessException)
            {
                return (AppHealthStatus.Unknown, "Access denied when checking path");
            }
            catch (Exception ex) when (
                ex is IOException or ArgumentException or NotSupportedException or PathTooLongException)
            {
                return (AppHealthStatus.Unknown, "Path is invalid or inaccessible");
            }
        }

        private static bool IsPathRootUnavailable(string path)
        {
            try
            {
                var root = Path.GetPathRoot(path);
                if (string.IsNullOrEmpty(root)) return false;

                if (root.StartsWith(@"\\", StringComparison.Ordinal))
                    return !Directory.Exists(root);

                return !new DriveInfo(root).IsReady;
            }
            catch
            {
                return false;
            }
        }
    }
}