using System;
using System.Collections.Generic;
using System.Text;
using Unfolder.Enums;

namespace Unfolder.Models
{
    public class LeftoverItem
    {
        public string Path { get; init; } = string.Empty;
        public LeftoverType Type { get; init; }
        public long SizeBytes { get; init; }
        public LeftoverRiskLevel RiskLevel { get; init; }
        public string Reason { get; init; } = string.Empty;
        public bool IsSelected { get; init; }
    }
}
