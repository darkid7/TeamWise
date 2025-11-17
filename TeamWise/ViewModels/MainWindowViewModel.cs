using System.ComponentModel;
using System.Runtime.CompilerServices;
using TeamWise.Services;

namespace TeamWise.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    private ViewModelBase _currentPage;
    private readonly DatabaseService _databaseService;

    public MainWindowViewModel()
    {
        _databaseService = new DatabaseService();
        _currentPage = new DashboardViewModel(this, _databaseService);
    }

    public ViewModelBase CurrentPage
    {
        get => _currentPage;
        set
        {
            _currentPage = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public void ShowDashboard()
    {
        CurrentPage = new DashboardViewModel(this, _databaseService);
    }

    public void ShowOrders()
    {
        CurrentPage = new OrdersViewModel(this, _databaseService);
    }

    public void ShowTeam()
    {
        CurrentPage = new TeamViewModel(this, _databaseService);
    }

    public void ShowSettings()
    {
        CurrentPage = new SettingsViewModel(this, _databaseService);
    }
}