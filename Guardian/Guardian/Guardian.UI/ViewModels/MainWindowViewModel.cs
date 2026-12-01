using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Guardian.UI.Views;

namespace Guardian.UI.ViewModels;

public partial class MainWindowViewModel
    : ObservableObject
{
    [ObservableProperty]
    private object currentView;

    public MainWindowViewModel()
    {
        CurrentView =
            new DashboardView();
    }

    [RelayCommand]
    private void ShowDashboard()
    {
        CurrentView =
            new DashboardView();
    }

    [RelayCommand]
    private void ShowApplications()
    {
        CurrentView =
            new ApplicationsView();
    }

    [RelayCommand]
    private void ShowRuntimes()
    {
        CurrentView =
            new RuntimesView();
    }

    [RelayCommand]
    private void ShowDependencies()
    {
        CurrentView =
            new DependenciesView();
    }

    [RelayCommand]
    private void ShowFindings()
    {
        CurrentView =
            new FindingsView();
    }

    [RelayCommand]
    private void ShowVulnerabilities()
    {
        CurrentView =
            new VulnerabilitiesView();
    }

    [RelayCommand]
    private void ShowScanHistory()
    {
        CurrentView =
            new ScanHistoryView();
    }
}