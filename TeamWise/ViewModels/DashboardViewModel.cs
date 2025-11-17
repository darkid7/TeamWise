using TeamWise.Services;

namespace TeamWise.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;
    private readonly DatabaseService _databaseService;

    public DashboardViewModel(MainWindowViewModel mainWindow, DatabaseService databaseService)
    {
        _mainWindow = mainWindow;
        _databaseService = databaseService;
    }
}