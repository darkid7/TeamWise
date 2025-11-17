using TeamWise.Models;
using TeamWise.Services;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;

namespace TeamWise.ViewModels;

public class TeamMemberDialogViewModel : INotifyPropertyChanged
{
    private readonly DatabaseService _databaseService;
    private readonly TeamService _teamService;
    private readonly RoleService _roleService;

    public TeamMemberDialogViewModel(DatabaseService databaseService, TeamMember? existingMember = null)
    {
        _databaseService = databaseService;
        _teamService = new TeamService(databaseService);
        _roleService = new RoleService(databaseService);

        // Load available roles
        Roles = _roleService.GetAllRoles();

        if (existingMember != null)
        {
            // Editing existing member
            Id = existingMember.Id;
            Name = existingMember.Name;
            Email = existingMember.Email;
            SelectedRoleId = existingMember.RoleId;
            SelectedRole = Roles.FirstOrDefault(r => r.Id == existingMember.RoleId);
            IsActive = existingMember.IsActive;
            IsEditMode = true;
        }
        else
        {
            // Adding new member - default to first role
            SelectedRole = Roles.FirstOrDefault();
            SelectedRoleId = SelectedRole?.Id ?? 0;
            IsActive = true;
        }
    }

    public int Id { get; set; }

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsValid));
        }
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsValid));
        }
    }

    private int _selectedRoleId;
    public int SelectedRoleId
    {
        get => _selectedRoleId;
        set
        {
            _selectedRoleId = value;
            OnPropertyChanged();
        }
    }

    private Role? _selectedRole;
    public Role? SelectedRole
    {
        get => _selectedRole;
        set
        {
            _selectedRole = value;
            OnPropertyChanged();
            if (value != null)
            {
                SelectedRoleId = value.Id;
            }
        }
    }

    private bool _isActive;
    public bool IsActive
    {
        get => _isActive;
        set
        {
            _isActive = value;
            OnPropertyChanged();
        }
    }

    public bool IsEditMode { get; private set; }
    public List<Role> Roles { get; }

    public string Title => IsEditMode ?
        LocalizationService.Instance.GetString("EditTeamMember") :
        LocalizationService.Instance.GetString("AddTeamMember");

    public bool IsValid => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Email);

    public TeamMember GetTeamMember()
    {
        return new TeamMember
        {
            Id = Id,
            Name = Name.Trim(),
            Email = Email.Trim(),
            RoleId = SelectedRoleId,
            IsActive = IsActive
        };
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}