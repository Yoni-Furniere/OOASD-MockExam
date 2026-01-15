
using System.Net;
using System.Net.Sockets;

const int PORT = 32123;

string[] meals =
[
    "Spaghetti cacio e pepe",
    "Spaghetti cacio e pepe",
    "Lasagne alla bolognese",
    "Ravioli al burro e salvia",
    "Penne arrabbiata",
    "Tagliatelle al ragu",
    "Fettuccine Alfredo",
    "Tortellini panna e prosciutto",
    "Gnocchi al pesto",
    "Pappardelle ai funghi porcini",
    "Orecchiette alle cime di rapa",
    "Linguine alle vongole",
    "Rigatoni alla carbonara",
    "Fusilli al pomodoro e basilico",
    "Troffie al pesto genovese",
    "Conchiglie ai quattro formaggi",
];

Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
serverSocket.Bind(new IPEndPoint(IPAddress.Parse("127.0.0.1"), PORT));
serverSocket.Listen();

while (true)
{
    Console.WriteLine("Waiting for a connection...");
    using (Socket clientSocket = serverSocket.Accept())
    {
        Console.WriteLine("Connection has been made...");
        foreach (string meal in meals)
        {
            byte[] data = System.Text.Encoding.UTF8.GetBytes(meal);
            byte[] lengthPrefix = BitConverter.GetBytes(data.Length);
            clientSocket.Send(lengthPrefix);
            clientSocket.Send(data);
        }

        clientSocket.Send(BitConverter.GetBytes(0));
    }
    
}
