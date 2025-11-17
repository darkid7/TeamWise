using TeamWise.Models;
using TeamWise.Services;
using TeamWise.Views;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using System;
using System.Threading.Tasks;

namespace TeamWise.ViewModels;

public class TeamViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;
    private readonly DatabaseService _databaseService;
    private readonly TeamService _teamService;
    private TeamMember? _selectedTeamMember;

    public TeamViewModel(MainWindowViewModel mainWindow, DatabaseService databaseService)
    {
        _mainWindow = mainWindow;
        _databaseService = databaseService;
        _teamService = new TeamService(databaseService);

        TeamMembers = new ObservableCollection<TeamMember>();

        // Load team members on initialization
        LoadTeamMembers();
    }

    public ObservableCollection<TeamMember> TeamMembers { get; }

    public TeamMember? SelectedTeamMember
    {
        get => _selectedTeamMember;
        set
        {
            _selectedTeamMember = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanEditDelete));
        }
    }

    public bool CanEditDelete => SelectedTeamMember != null;

    private void LoadTeamMembers()
    {
        var members = _teamService.GetAllTeamMembers();
        TeamMembers.Clear();
        foreach (var member in members)
        {
            TeamMembers.Add(member);
        }
    }

    public void AddMember()
    {
        System.Diagnostics.Debug.WriteLine("AddMember method called");

        try
        {
            var dialog = new TeamMemberDialog
            {
                DataContext = new TeamMemberDialogViewModel(_databaseService)
            };

            System.Diagnostics.Debug.WriteLine("Dialog created");

            var mainWindow = GetParentWindow();
            if (mainWindow != null)
            {
                System.Diagnostics.Debug.WriteLine("Main window found, showing dialog");

                // Use a simpler approach - show the dialog and check result
                var task = dialog.ShowDialog(mainWindow);
                task.ContinueWith(t =>
                {
                    System.Diagnostics.Debug.WriteLine($"Dialog closed with result: {dialog.Result}");

                    if (dialog.DataContext is TeamMemberDialogViewModel dialogViewModel && dialog.Result == true)
                    {
                        System.Diagnostics.Debug.WriteLine("Saving new member");
                        var newMember = dialogViewModel.GetTeamMember();
                        _teamService.AddTeamMember(newMember);
                        LoadTeamMembers();
                        System.Diagnostics.Debug.WriteLine("New member added successfully");
                    }
                }, TaskScheduler.FromCurrentSynchronizationContext());
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("Main window is null");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in AddMember: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
        }
    }

    public void EditMember()
    {
        if (SelectedTeamMember != null)
        {
            try
            {
                var dialog = new TeamMemberDialog
                {
                    DataContext = new TeamMemberDialogViewModel(_databaseService, SelectedTeamMember)
                };

                var mainWindow = GetParentWindow();
                if (mainWindow != null)
                {
                    dialog.ShowDialog(mainWindow).ContinueWith(task =>
                    {
                        if (dialog.DataContext is TeamMemberDialogViewModel dialogViewModel && dialog.Result == true)
                        {
                            var updatedMember = dialogViewModel.GetTeamMember();
                            _teamService.UpdateTeamMember(updatedMember);
                            LoadTeamMembers();
                        }
                    }, TaskScheduler.FromCurrentSynchronizationContext());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error editing member: {ex.Message}");
            }
        }
    }

    public void DeleteMember()
    {
        if (SelectedTeamMember != null)
        {
            var memberToDelete = SelectedTeamMember;
            _teamService.DeleteTeamMember(memberToDelete.Id);
            TeamMembers.Remove(memberToDelete);
            SelectedTeamMember = null;
        }
    }

    private Window GetParentWindow()
    {
        if (App.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow ?? throw new InvalidOperationException("MainWindow is null");
        }
        throw new InvalidOperationException("Application lifetime is not desktop");
    }
}