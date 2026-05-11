using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;

namespace _4_10_SirAfrasiab_RoundRobinLoadBalancing_2_
{
    // Backend Server 2
    internal class Program
    {
        static async Task Main(string[] args)
        {
            int port = 6444;
            TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), port);
            server.Start();

            Console.WriteLine($"Server2 running on port {port}");

            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();
                _ = HandleClient(client);
            }
        }

        static async Task HandleClient(TcpClient client)
        {
            var stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);

            string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
            Console.WriteLine($"Server2 received: {msg}");

            string response = $"[Server2]: {msg}";
            byte[] data = Encoding.UTF8.GetBytes(response);

            await stream.WriteAsync(data, 0, data.Length);

            client.Close();
        }
    }
}
