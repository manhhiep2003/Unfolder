using System;
using System.Collections.Generic;
using System.Text;
using Unfolder.Enums;

namespace Unfolder.Models
{
    public class InstalledApp
    {
        public string Id { get; init; } = string.Empty;
        public string DisplayName { get; init; } = string.Empty;
        public string? Publisher { get; init; }
        public string? Version { get; init; }
        public DateTime? InstallDate { get; init; }
        public string? InstallLocation { get; init; }
        public string? UninstallString { get; init; }
        public string? QuietUninstallString { get; init; }
        public long? EstimatedSizeBytes { get; init; }
        public string? DisplayIconPath { get; init; }
        public string? RegistryPath { get; init; }
        public AppSourceType SourceType { get; init; }
        public AppHealthStatus HealthStatus { get; init; } = AppHealthStatus.Unknown;
    }
}
