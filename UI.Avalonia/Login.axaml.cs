using ApplicationFacade.MealFacade;
using Avalonia.Controls;
using Avalonia.Interactivity;
using DataAccess.SQLServer;

namespace UI.Avalonia;

public partial class Login : Window
{
    private readonly MealFacade _mealFacade = new MealFacade(new DaoRoot());
    public Login()
    {
        InitializeComponent();
    }

    private void LoginUser(object? sender, RoutedEventArgs e)
    {
        Window ingredientsManagementWindow = new IngredientsManagement(_mealFacade);
        ingredientsManagementWindow.Show();
        // TODO Implement this handler properly
    }
}