using System;
using System.Collections.Generic;
using System.Text;

namespace Unfolder.Enums
{
    public enum AppHealthStatus
    {
        Healthy,
        MissingInstallLocation,
        BrokenUninstaller,
        BrokenOrDeletedFolder,
        Unknown,
    }
}
