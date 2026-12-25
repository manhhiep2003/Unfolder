using Microsoft.Extensions.Hosting;
using System.Windows;
using Unfolder.HostBuilders;
using Unfolder.ViewModels;
using MainWindowView = Unfolder.MainWindow;
using Microsoft.Extensions.DependencyInjection;

namespace Unfolder
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost? _host;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                _host = AppHostBuilder.CreateHost();
                _host.StartAsync().GetAwaiter().GetResult();

                var mainWindow =
                    _host.Services.GetRequiredService<MainWindowView>();

                mainWindow.DataContext =
                    _host.Services.GetRequiredService<MainViewModel>();

                MainWindow = mainWindow;
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                _host?.Dispose();
                MessageBox.Show(
                    $"Unable to launch the application:\n{ex.Message}",
                    "Unfolder",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Shutdown(-1);
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _host?.Dispose();
            base.OnExit(e);
        }
    }

}
