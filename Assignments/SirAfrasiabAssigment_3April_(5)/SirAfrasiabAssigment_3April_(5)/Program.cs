using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
// Client 3
namespace SirAfrasiabAssigment_3April__5_
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            TcpClient client = new TcpClient();

            Console.WriteLine("Connecting to server at port 5555...");
            await client.ConnectAsync("127.0.0.3", 5555);
            Console.WriteLine("Client 3 Connected.");

            NetworkStream stream = client.GetStream();

            // Start receiving messages in background
            _ = Task.Run(() => Receiver(stream));

            while (true)
            {
                try
                {
                    string message = Console.ReadLine();

                    if (string.IsNullOrEmpty(message))
                        continue;

                    byte[] data = Encoding.UTF8.GetBytes(message);

                    await stream.WriteAsync(data, 0, data.Length);

                    Console.WriteLine($"Sending: {message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    break;
                }
            }
        }

        public static async Task Receiver(NetworkStream stream)
        {
            byte[] buffer = new byte[4096];

            while (true)
            {
                try
                {
                    Console.WriteLine("Receiving from Server...");

                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                        break; // Server disconnected

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    Console.WriteLine($"[Server]: {message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Receiver Error: {ex.Message}");
                    break;
                }
            }
        }
    }
}
