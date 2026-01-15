using Avalonia.Controls;
using Avalonia.Interactivity;

namespace UI.Avalonia;

public partial class Login : Window
{
    public Login()
    {
        InitializeComponent();
    }

    private void LoginUser(object? sender, RoutedEventArgs e)
    {
        Window ingredientsManagementWindow = new IngredientsManagement();
        ingredientsManagementWindow.Show();
        // TODO Implement this handler properly
    }
}