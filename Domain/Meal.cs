namespace Domain;

public class Meal
{
    private readonly IDictionary<string, Ingredient> _ingredients = new Dictionary<string, Ingredient>();
    public string Name { get; }
    public IList<Ingredient> Ingredients => _ingredients.Values.ToList();
    
    public Meal(string name)
    {
        Name = name;
    }
    
    public Meal(string name, IList<Ingredient> ingredients) : this(name)
    {
        foreach (Ingredient ingredient in ingredients)
        {
            _ingredients.Add(ingredient.Name, ingredient);
        }
    }

    public override string ToString()
    {
        return Name;
    }

    public void AddIngredient(Ingredient ingredientToAdd)
    {
        _ingredients.Add(ingredientToAdd.Name, ingredientToAdd);
    }
}