using System;
using System.Collections.Generic;
using System.Text;

namespace Unfolder.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        public MainViewModel(InstalledAppsViewModel installedApps)
        {
            InstalledApps = installedApps;

            if (InstalledApps.ScanCommand.CanExecute(null))
                InstalledApps.ScanCommand.Execute(null);
        }

        public InstalledAppsViewModel InstalledApps { get; }

        public object CurrentViewModel => InstalledApps;

        public override void Dispose()
        {
            InstalledApps.Dispose();
            base.Dispose();
        }
    }
}
