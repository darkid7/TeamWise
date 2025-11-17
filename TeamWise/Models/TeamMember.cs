using System.ComponentModel;

namespace TeamWise.Models;

public class TeamMember : INotifyPropertyChanged
{
    private int _id;
    private string _name = string.Empty;
    private string _email = string.Empty;
    private int _roleId;
    private bool _isActive = true;
    private string _roleName = string.Empty;

    public int Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(nameof(Id)); }
    }

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(nameof(Name)); }
    }

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(nameof(Email)); }
    }

    public int RoleId
    {
        get => _roleId;
        set { _roleId = value; OnPropertyChanged(nameof(RoleId)); }
    }

    public string RoleName
    {
        get => _roleName;
        set { _roleName = value; OnPropertyChanged(nameof(RoleName)); }
    }

    public bool IsActive
    {
        get => _isActive;
        set { _isActive = value; OnPropertyChanged(nameof(IsActive)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}