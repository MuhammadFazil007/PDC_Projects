using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace _30_March_SirAli_task
{
    class Program
    {
        static void Main(string[] args)
        {
          
            TcpListener listener = new TcpListener(IPAddress.Loopback, 50000);
            listener.Start();

            Console.WriteLine("Server is up and running...");

           
            TcpClient userConnection = listener.AcceptTcpClient();
            Console.WriteLine($"Connected with: {userConnection.Client.RemoteEndPoint}");

            
            NetworkStream connectionStream = userConnection.GetStream();

            using (StreamReader inputReader = new StreamReader(connectionStream))
            using (StreamWriter outputWriter = new StreamWriter(connectionStream) { AutoFlush = true })
            {
                
                string incomingText = inputReader.ReadLine();
                Console.WriteLine($"Received: {incomingText}");

               
                string resultMessage;

                if (string.IsNullOrEmpty(incomingText) || incomingText.Trim() == "")
                {
                    resultMessage = "Error: Message cannot be empty";
                }
                else if (incomingText.ToLower().Contains("bad"))
                {
                    resultMessage = "Error: Inappropriate content detected";
                }
                else
                {
                    resultMessage = "Success: Message is valid";
                }

                
                outputWriter.WriteLine(resultMessage);
                Console.WriteLine("Validation result sent.");
            }

            
            userConnection.Close();
            listener.Stop();
        }
    }
}
