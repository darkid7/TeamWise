using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace TeamWise.Models;

public class Order : INotifyPropertyChanged
{
    private int _id;
    private string _title = string.Empty;
    private string _description = string.Empty;
    private decimal _amount;
    private DateTime _createdDate;
    private DateTime _dueDate;
    private OrderStatus _status;
    private OrderProgress _progress;
    private bool _isUrgent;
    private bool _isBilled;
    private int _assignedToId;
    private string _assignedToName = string.Empty;
    private string _customerName = string.Empty;
    private string _customerEmail = string.Empty;
    private ObservableCollection<OrderProduct> _products = new();
    private ObservableCollection<CustomField> _customFields = new();

    public int Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(nameof(Id)); }
    }

    public string Title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(nameof(Title)); }
    }

    public string Description
    {
        get => _description;
        set { _description = value; OnPropertyChanged(nameof(Description)); }
    }

    public decimal Amount
    {
        get => _amount;
        set { _amount = value; OnPropertyChanged(nameof(Amount)); }
    }

    public DateTime CreatedDate
    {
        get => _createdDate;
        set { _createdDate = value; OnPropertyChanged(nameof(CreatedDate)); }
    }

    public DateTime DueDate
    {
        get => _dueDate;
        set { _dueDate = value; OnPropertyChanged(nameof(DueDate)); }
    }

    public OrderStatus Status
    {
        get => _status;
        set { _status = value; OnPropertyChanged(nameof(Status)); }
    }

    public OrderProgress Progress
    {
        get => _progress;
        set { _progress = value; OnPropertyChanged(nameof(Progress)); }
    }

    public bool IsUrgent
    {
        get => _isUrgent;
        set { _isUrgent = value; OnPropertyChanged(nameof(IsUrgent)); }
    }

    public bool IsBilled
    {
        get => _isBilled;
        set { _isBilled = value; OnPropertyChanged(nameof(IsBilled)); }
    }

    public int AssignedToId
    {
        get => _assignedToId;
        set { _assignedToId = value; OnPropertyChanged(nameof(AssignedToId)); }
    }

    public string AssignedToName
    {
        get => _assignedToName;
        set { _assignedToName = value; OnPropertyChanged(nameof(AssignedToName)); }
    }

    public string CustomerName
    {
        get => _customerName;
        set { _customerName = value; OnPropertyChanged(nameof(CustomerName)); }
    }

    public string CustomerEmail
    {
        get => _customerEmail;
        set { _customerEmail = value; OnPropertyChanged(nameof(CustomerEmail)); }
    }

    public ObservableCollection<OrderProduct> Products
    {
        get => _products;
        set { _products = value; OnPropertyChanged(nameof(Products)); }
    }

    public ObservableCollection<CustomField> CustomFields
    {
        get => _customFields;
        set { _customFields = value; OnPropertyChanged(nameof(CustomFields)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}