using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;
using Unfolder.Commands;
using Unfolder.Enums;
using Unfolder.Models;
using Unfolder.Services.Interfaces;

namespace Unfolder.ViewModels
{
    public class InstalledAppsViewModel : ViewModelBase
    {
        private readonly IRegistryScanner _scanner;
        private CancellationTokenSource _scanCts;

        private IReadOnlyList<InstalledApp> _allApps = Array.Empty<InstalledApp>();
        private string _searchText = string.Empty;
        private bool _showOnlyBroken;
        private bool _isBusy;
        private string _statusMessage = "Tap Scan to load the list of applications.";
        private int _totalCount;
        private int _brokenCount;
        private InstalledApp? _selectedApp;

        public InstalledAppsViewModel(IRegistryScanner scanner)
        {
            _scanner = scanner;

            ScanCommand = new RelayAsyncCommand(
                async _ => await ScanAsync(),
                _ => !IsBusy);

            CancelScanCommand = new RelayAsyncCommand(
                _ =>
                {
                    _scanCts?.Cancel();
                    return Task.CompletedTask;
                },
                _ => IsBusy);
        }

        public ObservableCollection<InstalledApp> Apps { get; } = new();
        public RelayAsyncCommand ScanCommand { get; }
        public RelayAsyncCommand CancelScanCommand { get; }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilter();
            }
        }

        public bool ShowOnlyBroken
        {
            get => _showOnlyBroken;
            set
            {
                if (SetProperty(ref _showOnlyBroken, value))
                    ApplyFilter();
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (!SetProperty(ref _isBusy, value)) return;
                ScanCommand.RaiseCanExecuteChanged();
                CancelScanCommand.RaiseCanExecuteChanged();
                OnPropertyChanged(nameof(ShowEmptyState));
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            private set => SetProperty(ref _statusMessage, value);
        }

        public int TotalCount
        {
            get => _totalCount;
            private set => SetProperty(ref _totalCount, value);
        }

        public int BrokenCount
        {
            get => _brokenCount;
            private set => SetProperty(ref _brokenCount, value);
        }

        public InstalledApp? SelectedApp
        {
            get => _selectedApp;
            set => SetProperty(ref _selectedApp, value);
        }

        public bool HasApps => Apps.Count > 0;

        public bool ShowEmptyState => !IsBusy && Apps.Count == 0;

        public string EmptyMessage => _allApps.Count == 0
            ? "No apps yet. Tap Scan to load the list."
            : "No suitable application found.";

        private async Task ScanAsync()
        {
            if (IsBusy) return;

            _scanCts = new CancellationTokenSource();
            var token = _scanCts.Token;
            IsBusy = true;
            StatusMessage = "Scanning list of applications...";

            try
            {
                var apps = await _scanner.ScanInstalledAppsAsync(
                    token, msg => Debug.WriteLine(msg));

                _allApps = apps;
                TotalCount = apps.Count;
                BrokenCount = apps.Count(
                    a => a.HealthStatus == AppHealthStatus.BrokenOrDeletedFolder);

                ApplyFilter();

                StatusMessage =
                    $"Scan complete: {TotalCount} apps, {BrokenCount} apps broken or with missing directories.";
            }
            catch (OperationCanceledException)
            {
                StatusMessage = "Scan cancelled.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Scan failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                _scanCts.Dispose();
                _scanCts = null;
            }
        }

        private void ApplyFilter()
        {
            var keyword = _searchText.Trim();

            var filtered = _allApps.Where(a =>
                (!ShowOnlyBroken ||
                 a.HealthStatus == AppHealthStatus.BrokenOrDeletedFolder) &&
                (keyword.Length == 0 ||
                 Contains(a.DisplayName, keyword) ||
                 Contains(a.Publisher, keyword) ||
                 Contains(a.Version, keyword)));

            Apps.Clear();
            foreach (var app in filtered)
                Apps.Add(app);

            if (SelectedApp is not null && !Apps.Contains(SelectedApp))
                SelectedApp = null;

            OnPropertyChanged(nameof(HasApps));
            OnPropertyChanged(nameof(ShowEmptyState));
            OnPropertyChanged(nameof(EmptyMessage));
        }

        private static bool Contains(string? source, string keyword) =>
            !string.IsNullOrEmpty(source) &&
            source.Contains(keyword, StringComparison.OrdinalIgnoreCase);

        public override void Dispose()
        {
            _scanCts.Cancel();
            base.Dispose();
        }
    }
}
