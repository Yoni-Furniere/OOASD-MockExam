using DataAccess.File;
using DataAccess.Network;
using DataAcess.Interfaces;

namespace DataAccess.SQLServer;

public class DaoRoot : IDaoRoot
{
    public IMealDao GetMealDao()
    {
        return new MealDao();
    }

    public IIngredientDao GetIngredientDao()
    {
        return new IngredientDao();
    }
}