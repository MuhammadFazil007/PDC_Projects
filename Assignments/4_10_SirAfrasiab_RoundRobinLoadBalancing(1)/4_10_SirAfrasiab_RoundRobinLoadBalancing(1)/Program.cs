using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;


namespace _4_10_SirAfrasiab_RoundRobinLoadBalancing_1_
{
    // Backend Server 1
    internal class Program
    {
        static async Task Main(string[] args)
        {
            int port = 6333;
            TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), port);
            server.Start();

            Console.WriteLine($"Server1 running on port {port}");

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
            Console.WriteLine($"Server1 received: {msg}");

            string response = $"[Server1]: {msg}";
            byte[] data = Encoding.UTF8.GetBytes(response);

            await stream.WriteAsync(data, 0, data.Length);

            client.Close();
        }


    }
}
