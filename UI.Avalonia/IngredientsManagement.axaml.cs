using System;
using System.Collections.Generic;
using ApplicationFacade.MealFacade;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Domain;

namespace UI.Avalonia;

public partial class IngredientsManagement : Window
{
    private readonly MealFacade _mealFacade;
    private Meal? _selectedMeal;
    private Ingredient? _selectedIngredient;

    public IngredientsManagement(MealFacade mealFacade)
    {
        InitializeComponent();
        _mealFacade = mealFacade;

        LoadMeals(_mealFacade.GetMeals());
        LstMeals.SelectionChanged += LoadIngredients;
    }

    private void LoadMeals(IList<Meal> meals)
    {
        LstMeals.Items.Clear();
        foreach (Meal meal in meals)
        {
            LstMeals.Items.Add(meal);
        }
    }

    private void FilterMealsByName(object? sender, RoutedEventArgs e)
    {
        string mealName = TxtMealName.Text ?? String.Empty;
        IList<Meal> meals = _mealFacade.GetMealsByName(mealName);
        LoadMeals(meals);
    }
    
    private void LoadIngredients(object? sender, RoutedEventArgs e)
    {
        _selectedMeal = (Meal?) LstMeals.SelectedItem;
        if (_selectedMeal == null) { return; }
        
        LstIngredients.ItemsSource = _selectedMeal.Ingredients;
    }

    private void UpdateIngredient(object? sender, RoutedEventArgs e)
    {
        if (_selectedMeal == null) { return; }
        
        string name = TxtIngredientName.Text ?? string.Empty;
        int quantity = int.Parse(TxtIngredientQuantity.Text ?? "0");
        Unit unit = Unit.L;
        // TODO Enum.Parse<Unit>(CmbIngredientUnit.SelectedValue?.ToString() ?? string.Empty);
        
        if (_selectedIngredient == null)
        {
            Ingredient ingredientToAdd = new(name, quantity, unit);
            _mealFacade.AddIngredient(ingredientToAdd, _selectedMeal);
        }
        else
        {
            // _mealFacade.UpdateIngredient(_selectedIngredient, _selectedMeal, name, quantity, unit);
        }
    }
}