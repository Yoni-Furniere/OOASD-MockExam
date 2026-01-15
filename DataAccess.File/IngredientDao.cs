using DataAcess.Interfaces;
using Domain;

namespace DataAccess.File;

public class IngredientDao : IIngredientDao
{
    private const string IngredientsDir = "ingredients";
    private const string FileExtension = ".txt";
    private const string Delimiter = "\t";

    public IngredientDao()
    {
        Directory.CreateDirectory(IngredientsDir);
        // To make sure the directory exists
    }

    private string Ingredient2Line(Ingredient ingredient)
    {
        return ingredient.Name + Delimiter + ingredient.Quantity + Delimiter + ingredient.Unit;
    }

    private Ingredient ParseIngredient(string line)
    {
        string[] parts = line.Split(Delimiter, 3);
        string name = parts[0];
        int quantity = int.Parse(parts[1]);
        Unit unit = Enum.Parse<Unit>(parts[2]);

        return new Ingredient(name, quantity, unit);
    }

    private string ToFileName(Meal meal)
    {
        return meal.Name.Replace(" ", "-") + FileExtension;
    }
    
    public void SaveIngredients(Meal meal)
    {
        string filePath = Path.Combine(IngredientsDir, ToFileName(meal));
        System.IO.File.WriteAllLines(filePath, meal.Ingredients.Select(Ingredient2Line));
    }

    public IList<Ingredient> GetIngredients(Meal meal)
    {
        string filePath = Path.Combine(IngredientsDir, ToFileName(meal));
        
        if (!System.IO.File.Exists(filePath)) { return []; }
        
        string[] lines = System.IO.File.ReadAllLines(filePath);
        return lines.Select(ParseIngredient).ToList();
    }
}