using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
// Background Server
namespace SirAfrasiabAssignment_3April_2_
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5556);
            listener.Start();

            Console.WriteLine("Server listening at port 5556");

            while (true) // Continuously accept new clients
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                Console.WriteLine($"{client.Client.RemoteEndPoint} connected");

                // Handle each client in separate task (multi-client support)
                _ = Task.Run(() => HandleClient(client));
            }
        }

        private static async Task HandleClient(TcpClient client)
        {
            using (client)
            {
                NetworkStream stream = client.GetStream();

                // Start receiving and echoing messages
                await Echo(stream);
            }
        }

        public static async Task Echo(NetworkStream stream)
        {
            byte[] buffer = new byte[4096];

            while (true)
            {
                try
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                        break; // Client disconnected

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    string reply = $"[Echo from Server]: {message}";
                    byte[] responseData = Encoding.UTF8.GetBytes(reply);

                    await stream.WriteAsync(responseData, 0, responseData.Length);

                    Console.WriteLine($"[Client]: {message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    break;
                }
            }
        }

    }
}
