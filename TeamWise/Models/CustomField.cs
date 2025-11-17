using System.Collections.Generic;
using System.ComponentModel;

namespace TeamWise.Models;

public class CustomField : INotifyPropertyChanged
{
    private string _name = string.Empty;
    private CustomFieldType _fieldType;
    private string _stringValue = string.Empty;
    private List<string> _dropdownOptions = new();
    private string _selectedOption = string.Empty;

    public string Name
    {
        get => _name;
        set { _name = value; OnPropertyChanged(nameof(Name)); }
    }

    public CustomFieldType FieldType
    {
        get => _fieldType;
        set { _fieldType = value; OnPropertyChanged(nameof(FieldType)); }
    }

    public string StringValue
    {
        get => _stringValue;
        set { _stringValue = value; OnPropertyChanged(nameof(StringValue)); }
    }

    public List<string> DropdownOptions
    {
        get => _dropdownOptions;
        set { _dropdownOptions = value; OnPropertyChanged(nameof(DropdownOptions)); }
    }

    public string SelectedOption
    {
        get => _selectedOption;
        set { _selectedOption = value; OnPropertyChanged(nameof(SelectedOption)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public enum CustomFieldType
{
    TextField,
    Dropdown
}