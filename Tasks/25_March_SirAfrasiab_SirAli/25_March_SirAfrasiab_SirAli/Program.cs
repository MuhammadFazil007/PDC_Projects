using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace _25_March_SirAfrasiab_SirAli
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Step 1
            TcpListener server = new TcpListener(IPAddress.Loopback,50000); // Socket

            // Step 2
            Console.WriteLine($" Server is Listening at {server.LocalEndpoint}");
            server.Start();

            // Step 3
            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine($" Clinet is Connected at {client.Client.RemoteEndPoint}");

            // Step 4
            NetworkStream stream = client.GetStream();
            using (StreamWriter sender = new StreamWriter(stream) 
            { 
                AutoFlush = true 
            
            })
            using (StreamReader receiver = new StreamReader(stream))
            {
                String dataToSend = $"Server [{server.LocalEndpoint}]: You are Connected";
                sender.WriteLine(dataToSend);
                String msg = receiver.ReadLine();
                Console.WriteLine(msg);
            }


        }
    }
}
