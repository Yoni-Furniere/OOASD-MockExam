namespace Domain;

public class Meal
{
    public string Name { get; }
    
    public Meal(string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return Name;
    }
}