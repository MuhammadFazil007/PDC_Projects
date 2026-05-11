using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment_27March_
{
    // Multi Client Server
    class Program
    {
        static List<TcpClient> clients = new List<TcpClient>();

        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Loopback, 50000);
            server.Start();

            Console.WriteLine("Server started... Waiting for clients");

            while (true)
            {
                TcpClient client = server.AcceptTcpClient();
                clients.Add(client);

                Console.WriteLine($"Client Connected: {client.Client.RemoteEndPoint}");

                Thread t = new Thread(HandleClient);
                t.Start(client);
            }
        }

        static void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();

            StreamReader reader = new StreamReader(stream);
            StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

            writer.WriteLine("Connected to Broadcast Server!");

            while (true)
            {
                try
                {
                    string msg = reader.ReadLine();
                    Console.WriteLine(msg);

                    Broadcast(msg);
                }
                catch
                {
                    clients.Remove(client);
                    Console.WriteLine("Client Disconnected");
                    break;
                }
            }
        }

        static void Broadcast(string message)
        {
            foreach (var client in clients)
            {
                try
                {
                    StreamWriter writer = new StreamWriter(client.GetStream())
                    {
                        AutoFlush = true
                    };
                    writer.WriteLine(message);
                }
                catch { }
            }
        }
    }
}
