using Guardian.UI.Models;

namespace Guardian.UI.Services;

public interface IDashboardService
{
    DashboardSummary GetSummary();
}