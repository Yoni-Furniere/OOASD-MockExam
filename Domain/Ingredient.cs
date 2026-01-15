namespace Domain;

public class Ingredient
{
    public string Name { get; set; }
    public int Quantity { get; set; }
    public Unit Unit { get; set; }
    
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