using Avalonia.Controls;
using Avalonia.Interactivity;
using System;

namespace TeamWise.Views;

public partial class OrdersView : UserControl
{
    public OrdersView()
    {
        InitializeComponent();
    }

    private void AddOrder_Click(object? sender, RoutedEventArgs e)
    {
        Console.WriteLine("DEBUG: AddOrder_Click fired");

        if (DataContext is ViewModels.OrdersViewModel vm)
            vm.AddOrder();
    }

    private void EditOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.OrdersViewModel vm)
            vm.EditOrder();
    }

    private void DeleteOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.OrdersViewModel vm)
            vm.DeleteOrder();
    }
}
