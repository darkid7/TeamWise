using Avalonia.Controls;
using Avalonia.Interactivity;

namespace TeamWise.Views;

public partial class TeamMemberDialog : Window
{
    public bool? Result { get; private set; }

    public TeamMemberDialog()
    {
        InitializeComponent();
    }

    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        Result = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Result = false;
        Close();
    }
}