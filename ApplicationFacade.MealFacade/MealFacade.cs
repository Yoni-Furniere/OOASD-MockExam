using DataAcess.Interfaces;
using Domain;

namespace ApplicationFacade.MealFacade;

public class MealFacade(IDaoRoot daoRoot)
{
    public IList<Meal> GetMeals()
    {
        IList<Meal> mealsFromServer = daoRoot.GetMealDao().GetMeals();
        return mealsFromServer
            .Select(meal => new Meal(
                meal.Name,
                daoRoot.GetIngredientDao().GetIngredients(meal)
            ))
            .ToList();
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