namespace Domain;

public class Ingredient
{
    public string Name { get; }
    public int Quantity { get; }
    public Unit Unit { get; }
    
    public Ingredient(string name, int quantity, Unit unit)
    {
        Name = name;
        Quantity = quantity;
        Unit = unit;
    }

    public override string ToString()
    {
        return Name + " " + Quantity + " " + Unit;
    }
}