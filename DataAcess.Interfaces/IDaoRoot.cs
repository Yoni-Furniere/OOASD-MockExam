namespace DataAcess.Interfaces;

public interface IDaoRoot
{
    IMealDao GetMealDao();
    IIngredientDao GetIngredientDao();
}