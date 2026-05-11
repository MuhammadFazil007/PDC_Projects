using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _4_10_SirAfrasiab_RoundRobinLoadBalancer_4_
{
    // Client
    internal class Program
    {
        static async Task Main()
        {
            TcpClient client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 5533);

            var stream = client.GetStream();

            Console.Write("Enter message: ");
            string msg = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(msg);
            await stream.WriteAsync(data, 0, data.Length);

            byte[] buffer = new byte[1024];
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);

            Console.WriteLine("Response: " + Encoding.UTF8.GetString(buffer, 0, bytes));

            client.Close();
        }

    }
}
