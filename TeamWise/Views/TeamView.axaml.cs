using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TeamWise.Views;

public partial class TeamView : UserControl
{
    public TeamView()
    {
        InitializeComponent();
    }

    private void AddMember_Click(object? sender, RoutedEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("Add Member button clicked");

        if (DataContext is ViewModels.TeamViewModel viewModel)
        {
            System.Diagnostics.Debug.WriteLine("ViewModel found, calling AddMember");
            viewModel.AddMember();
        }
        else
        {
            System.Diagnostics.Debug.WriteLine("DataContext is not TeamViewModel");
        }
    }

    private void EditMember_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.TeamViewModel viewModel)
        {
            viewModel.EditMember();
        }
    }

    private void DeleteMember_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ViewModels.TeamViewModel viewModel)
        {
            viewModel.DeleteMember();
        }
    }
}