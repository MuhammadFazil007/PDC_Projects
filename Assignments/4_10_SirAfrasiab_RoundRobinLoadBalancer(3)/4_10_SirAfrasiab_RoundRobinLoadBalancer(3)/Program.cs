using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace _4_10_SirAfrasiab_RoundRobinLoadBalancer_3_
{
    internal class ServerInfo
    {
        public string Address { get; }
        public int Port { get; }

        public ServerInfo(string address, int port)
        {
            Address = address;
            Port = port;
        }
    }

    class RoundRobin
    {
        private List<ServerInfo> servers;
        private int index = 0;

        public RoundRobin(List<ServerInfo> list)
        {
            servers = list;
        }

        public ServerInfo NextServer()
        {
            int i = index++ % servers.Count;
            return servers[i];
        }
    }

    class LoadBalancer
    {
        private const int PORT = 5533;
        private List<ServerInfo> servers = new List<ServerInfo>();
        private RoundRobin rr;

        public LoadBalancer()
        {
            servers.Add(new ServerInfo("127.0.0.1", 6333));
            servers.Add(new ServerInfo("127.0.0.1", 6444));

            rr = new RoundRobin(servers);
        }

        public async Task Start()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, PORT);
            listener.Start();

            Console.WriteLine($"Load Balancer running on port {PORT}");

            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                _ = Handle(client);
            }
        }

        private async Task Handle(TcpClient client)
        {
            var backend = rr.NextServer();

            Console.WriteLine($"Routing to {backend.Address}:{backend.Port}");

            TcpClient server = new TcpClient();
            await server.ConnectAsync(backend.Address, backend.Port);

            var clientStream = client.GetStream();
            var serverStream = server.GetStream();

            // Read from client
            byte[] buffer = new byte[1024];
            int bytes = await clientStream.ReadAsync(buffer, 0, buffer.Length);

            // Send to backend
            await serverStream.WriteAsync(buffer, 0, bytes);

            // Receive from backend
            bytes = await serverStream.ReadAsync(buffer, 0, buffer.Length);

            // Send back to client
            await clientStream.WriteAsync(buffer, 0, bytes);

            client.Close();
            server.Close();
        }

        static async Task Main()
        {
            await new LoadBalancer().Start();
        }
    }
}
