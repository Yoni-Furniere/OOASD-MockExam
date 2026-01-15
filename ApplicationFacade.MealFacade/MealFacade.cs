using DataAcess.Interfaces;
using Domain;

namespace ApplicationFacade.MealFacade;

public class MealFacade(IDaoRoot daoRoot)
{
    public IList<Meal> GetMeals()
    {
        return daoRoot.GetMealDao().GetMeals();
    }
}