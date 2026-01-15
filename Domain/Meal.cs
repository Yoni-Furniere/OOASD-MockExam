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

    public void UpdateIngredient(Ingredient selectedIngredient, string name, int quantity, Unit unit)
    {
        _ingredients.TryGetValue(selectedIngredient.Name, out Ingredient? ingr);
        if (ingr == null) { throw new ArgumentException("Something went wrong!"); }
        
        if (selectedIngredient.Name != name)
        {
            _ingredients.Remove(selectedIngredient.Name);
            AddIngredient(new Ingredient(name, quantity, unit));
        }
        
        ingr.Quantity = quantity;
        ingr.Unit = unit;

    }
}