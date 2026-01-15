using Domain;

namespace DataAcess.Interfaces;

public interface IMealDao
{
    IList<Meal> GetMeals();
}