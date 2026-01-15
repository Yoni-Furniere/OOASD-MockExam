using System.Net;
using System.Net.Sockets;
using DataAcess.Interfaces;
using Domain;

namespace DataAccess.Network;

public class MealDao : IMealDao
{
    public IList<Meal> GetMeals()
    {
        using (Connection con = new Connection("127.0.0.1", 32123))
        {
            IList<Meal> mealsFromServer = con.Receive();
            return mealsFromServer;
        }
    }
}