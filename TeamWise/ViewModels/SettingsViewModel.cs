using TeamWise.Services;

namespace TeamWise.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;
    private readonly DatabaseService _databaseService;

    public SettingsViewModel(MainWindowViewModel mainWindow, DatabaseService databaseService)
    {
        _mainWindow = mainWindow;
        _databaseService = databaseService;
    }
}