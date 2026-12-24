using System;
using System.Collections.Generic;
using System.Text;

namespace Unfolder.Models
{
    public class UninstallResult
    {
        public bool IsSuccess { get; init; }
        public int? ExitCode { get; init; }
        public string Message { get; init; } = string.Empty;
        public List<LeftoverItem> DetectedLeftovers { get; init; } = new();
        public string? BackupRegistryPath {  get; init; }
    }
}
