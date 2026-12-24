using System;
using System.Collections.Generic;
using System.Text;

namespace Unfolder.Models
{
    public class AppSettings
    {
        public bool AutoBackupRegistry { get; set; } = true;
        public bool MoveToRecybleBin { get; set; } = true;
        public string BackupFolderPath { get; set; } = string.Empty;
        public bool IsDarkTheme { get; set; }
    }
}
