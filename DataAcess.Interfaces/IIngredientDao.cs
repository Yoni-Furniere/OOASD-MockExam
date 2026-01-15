using Domain;

namespace DataAcess.Interfaces;

public interface IIngredientDao
{
    void SaveIngredients(Meal meal);
    IList<Ingredient> GetIngredients(Meal meal);
}