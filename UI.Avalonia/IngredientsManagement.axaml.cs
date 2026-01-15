using ApplicationFacade.MealFacade;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Domain;

namespace UI.Avalonia;

public partial class IngredientsManagement : Window
{
    private readonly MealFacade _mealFacade;

    public IngredientsManagement(MealFacade mealFacade)
    {
        InitializeComponent();
        _mealFacade = mealFacade;
        
        LstMeals.Items.Clear();
        foreach (Meal meal in _mealFacade.GetMeals())
        {
            LstMeals.Items.Add(meal);
        }
    }
}