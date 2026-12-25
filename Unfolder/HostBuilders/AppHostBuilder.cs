using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;
using Unfolder.Services;
using Unfolder.Services.Interfaces;
using Unfolder.ViewModels;

namespace Unfolder.HostBuilders
{
    public static class AppHostBuilder
    {
        public static IHost CreateHost()
        {
            var builder = Host.CreateApplicationBuilder();

            builder.Services.AddSingleton<IRegistryScanner, RegistryScannerService>();

            builder.Services.AddSingleton<InstalledAppsViewModel>();
            builder.Services.AddSingleton<MainViewModel>();

            builder.Services.AddTransient<Unfolder.MainWindow>();

            return builder.Build();
        }
    }
}
