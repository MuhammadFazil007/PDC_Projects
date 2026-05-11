using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;



namespace _30March_2ndfile
{
    class Program
    {
        static void Main(string[] args)
        {
           
            IPEndPoint localPoint = new IPEndPoint(IPAddress.Loopback, 50001);
            IPEndPoint remotePoint = new IPEndPoint(IPAddress.Loopback, 50000);

            
            TcpClient senderClient = new TcpClient(localPoint);

            
            senderClient.Connect(remotePoint);
            Console.WriteLine($"Connected successfully from {senderClient.Client.LocalEndPoint}");

            
            NetworkStream dataStream = senderClient.GetStream();

            using (StreamWriter messageWriter = new StreamWriter(dataStream) { AutoFlush = true })
            using (StreamReader messageReader = new StreamReader(dataStream))
            {
                
                Console.Write("Type your message: ");
                string userInput = Console.ReadLine();

               
                messageWriter.WriteLine(userInput);

              
                string feedback = messageReader.ReadLine();
                Console.WriteLine($"Server says: {feedback}");
            }

            
            senderClient.Close();
        }
    }
}
