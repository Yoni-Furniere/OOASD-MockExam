using System.Net;
using System.Net.Sockets;
using Domain;

namespace DataAccess.Network;

public class Connection : IDisposable
{
    private readonly Socket _socket;
    private const int Eom = 0;
    private const int LengthForFirstMessage = 4;

    public Connection(string ipAsText, int port)
    {
        IPAddress ip = IPAddress.Parse(ipAsText);
        IPEndPoint endpoint = new IPEndPoint(ip, port);

        _socket = new Socket(
            endpoint.AddressFamily,
            SocketType.Stream,
            ProtocolType.Tcp
        );
        _socket.Connect(endpoint);
    }

    public IList<Meal> Receive()
    {
        IList<Meal> meals = [];

        while (true)
        {
            byte[] bufferForLength = new byte[LengthForFirstMessage];
            _socket.Receive(bufferForLength, 0, LengthForFirstMessage, SocketFlags.None);
            int length = BitConverter.ToInt32(bufferForLength, 0);
            if (length == Eom) { break; }

            byte[] bufferForName = new byte[length];
            int receivedBytes = _socket.Receive(bufferForName, 0, length, SocketFlags.None);
            string mealName = System.Text.Encoding.UTF8.GetString(bufferForName, 0, receivedBytes);
            meals.Add(new Meal(mealName));
        }
        
        return meals;
    }

    public void Dispose()
    {
        _socket.Dispose();
    }
}