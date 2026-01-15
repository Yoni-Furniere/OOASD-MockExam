using DataAcess.Interfaces;
using Domain;

namespace DataAccess.File;

public class IngredientDao : IIngredientDao
{
    private const string IngredientsDir = "ingredients";
    private const string FileExtension = ".txt";
    private const string Delimiter = "\t";

    private string Ingredient2Line(Ingredient ingredient)
    {
        return ingredient.Name + Delimiter + ingredient.Quantity + Delimiter + ingredient.Unit;
    }

    private string ToFileName(Meal meal)
    {
        return meal.Name.Replace(" ", "-") + FileExtension;
    }
    
    public void SaveIngredients(Meal meal)
    {
        Directory.CreateDirectory(IngredientsDir);
        string filePath = Path.Combine(IngredientsDir, ToFileName(meal));
        System.IO.File.WriteAllLines(filePath, meal.Ingredients.Select(Ingredient2Line));
    }
}