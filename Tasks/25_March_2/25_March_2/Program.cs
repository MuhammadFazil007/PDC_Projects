using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _25_March_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IPEndPoint mySocket = new IPEndPoint(IPAddress.Loopback, 50001);
            IPEndPoint serverSocket = new IPEndPoint(IPAddress.Loopback, 50000);

            // Step 1
            TcpClient imClient = new TcpClient(mySocket);

            // Step 2
            imClient.Connect(serverSocket);

            // Step 3
            NetworkStream stream = imClient.GetStream();
            Console.WriteLine($" Connected with {imClient.Client.LocalEndPoint}");
            using (StreamWriter sender = new StreamWriter(stream)
            {
                AutoFlush = true
            }) 
            using (StreamReader receiver = new StreamReader(stream))
            {
                string msg = receiver.ReadLine();
                Console.WriteLine(msg);
                String dataToSend = $"Client [{imClient.Client.LocalEndPoint}]: Ok I'm Connected";
                sender.WriteLine(dataToSend);
                Console.WriteLine(" Message Sent to Server");
                
            }





        }
    }
}
