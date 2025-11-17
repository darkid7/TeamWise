using TeamWise.Models;
using TeamWise.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;

namespace TeamWise.ViewModels;

public class OrdersViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;
    private readonly DatabaseService _databaseService;
    private readonly OrderService _orderService;
    private readonly TeamService _teamService;
    private Order? _selectedOrder;

    public OrdersViewModel(MainWindowViewModel mainWindow, DatabaseService databaseService)
    {
        _mainWindow = mainWindow;
        _databaseService = databaseService;
        _orderService = new OrderService(databaseService);
        _teamService = new TeamService(databaseService);

        Orders = new ObservableCollection<Order>();
        TeamMembers = new ObservableCollection<TeamMember>();

        LoadOrders();
        LoadTeamMembers();
    }

    public ObservableCollection<Order> Orders { get; }
    public ObservableCollection<TeamMember> TeamMembers { get; }

    public Order? SelectedOrder
    {
        get => _selectedOrder;
        set
        {
            _selectedOrder = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanEditDelete));
        }
    }

    public bool CanEditDelete => SelectedOrder != null;

    private void LoadOrders()
    {
        var orders = _orderService.GetAllOrders();
        Orders.Clear();
        foreach (var order in orders)
        {
            Orders.Add(order);
        }
    }

    private void LoadTeamMembers()
    {
        var members = _teamService.GetAllTeamMembers();
        TeamMembers.Clear();
        foreach (var member in members)
        {
            TeamMembers.Add(member);
        }
    }

    public void AddOrder()
    {
        var newOrder = new Order
        {
            Title = "New Order",
            CustomerName = "New Customer",
            CustomerEmail = "customer@example.com",
            Amount = 100.00m,
            CreatedDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(7),
            Status = OrderStatus.Pending,
            Progress = OrderProgress.NewOrder,
            IsUrgent = false,
            IsBilled = false,
            Products = new ObservableCollection<OrderProduct>(),
            CustomFields = new ObservableCollection<CustomField>()
        };
    }

    public void EditOrder()
    {
        // TODO: Implement edit order dialog
        if (SelectedOrder != null)
        {
            SelectedOrder.Status = SelectedOrder.Status == OrderStatus.Pending ?
                OrderStatus.InProgress : OrderStatus.Pending;
            _orderService.UpdateOrder(SelectedOrder);
            OnPropertyChanged(nameof(SelectedOrder));
        }
    }

    public void DeleteOrder()
    {
        if (SelectedOrder != null)
        {
            var orderToDelete = SelectedOrder;
            _orderService.DeleteOrder(orderToDelete.Id);
            Orders.Remove(orderToDelete);
            SelectedOrder = null;
        }
    }
}