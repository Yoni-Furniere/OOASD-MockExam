using DataAcess.Interfaces;
using Domain;

namespace ApplicationFacade.MealFacade;

public class MealFacade(IDaoRoot daoRoot)
{
    public IList<Meal> GetMeals()
    {
        return daoRoot.GetMealDao().GetMeals();
    }

    public IList<Meal> GetMealsByName(string mealName)
    {
        return GetMeals()
            .Where(meal => meal.Name.ToLower().Contains(mealName.ToLower()))
            .ToList();
    }

    public void AddIngredient(Ingredient ingredientToAdd, Meal selectedMeal)
    {
        selectedMeal.AddIngredient(ingredientToAdd);
        daoRoot.GetIngredientDao().SaveIngredients(selectedMeal);
    }
}