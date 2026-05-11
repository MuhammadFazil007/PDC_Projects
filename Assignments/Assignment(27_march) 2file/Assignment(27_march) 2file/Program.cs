using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Assignment_27_march__2file
{
    // Multiple Clients (3)
    class Program
    {
        static void Main(string[] args)
        {
            TcpClient client = new TcpClient();
            client.Connect(IPAddress.Loopback, 50000);

            Console.WriteLine("Connected to Server");

            NetworkStream stream = client.GetStream();

            StreamReader reader = new StreamReader(stream);
            StreamWriter writer = new StreamWriter(stream) { AutoFlush = true };

            // Receive Thread
            Thread receiveThread = new Thread(() =>
            {
                while (true)
                {
                    try
                    {
                        string msg = reader.ReadLine();
                        Console.WriteLine(msg);
                    }
                    catch { break; }
                }
            });

            receiveThread.Start();

            // Send Loop
            while (true)
            {
                string msg = Console.ReadLine();
                writer.WriteLine(msg);
            }
        }
    }
}
