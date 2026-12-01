using CommunityToolkit.Mvvm.ComponentModel;
using Guardian.UI.Models;
using Guardian.UI.Services;

namespace Guardian.UI.ViewModels;

public partial class DashboardViewModel
    : ObservableObject
{
    [ObservableProperty]
    private DashboardSummary summary;

    private readonly IDashboardService _dashboardService;

    public DashboardViewModel()
    {


        _dashboardService = new DashboardService();

        Summary = _dashboardService.GetSummary();
    }
}