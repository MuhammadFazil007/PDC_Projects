using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

// Proxy Server Code
namespace AssignmentSirAfrasiab3_April
{
    internal class Program
    {
        private const int ProxyPort = 5555;
        private const string BackendHost = "127.0.0.1";
        private const int BackendPort = 5556;

        private static bool _isRunning = true;

        static async Task Main(string[] args)
        {
            Console.CancelKeyPress += (sender, e) =>
            {
                _isRunning = false;
                e.Cancel = true;
                Console.WriteLine("Shutting down proxy server...");
            };

            var proxyListener = new TcpListener(IPAddress.Any, ProxyPort);
            proxyListener.Start();

            Console.WriteLine($"Proxy server listening at port {ProxyPort}");

            try
            {
                while (_isRunning)
                {
                    try
                    {
                        var client = await proxyListener.AcceptTcpClientAsync();
                        _ = HandleClientConnectionAsync(client); // Fire & Forget
                    }
                    catch (ObjectDisposedException) when (!_isRunning)
                    {
                        break; // Normal shutdown
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error accepting client: {ex.Message}");
                    }
                }
            }
            finally
            {
                proxyListener.Stop();
                Console.WriteLine("Proxy server stopped.");
            }
        }

        private static async Task HandleClientConnectionAsync(TcpClient client)
        {
            using (client)
            {
                var clientEndpoint = client.Client.RemoteEndPoint?.ToString() ?? "Unknown";
                Console.WriteLine($"Client connected: {clientEndpoint}");

                try
                {
                    var backend = new TcpClient();

                    var connectTask = backend.ConnectAsync(BackendHost, BackendPort);

                    if (await Task.WhenAny(connectTask, Task.Delay(5000)) != connectTask)
                    {
                        Console.WriteLine($"Connection to backend timed out for {clientEndpoint}");
                        return;
                    }

                    if (!backend.Connected)
                    {
                        Console.WriteLine($"Failed to connect to backend for {clientEndpoint}");
                        return;
                    }

                    Console.WriteLine($"Backend connection established for {clientEndpoint}");

                    var clientStream = client.GetStream();
                    var backendStream = backend.GetStream();

                    var clientToBackend = ForwardDataAsync(
                        clientStream,
                        backendStream,
                        $"{clientEndpoint} -> Backend");

                    var backendToClient = ForwardDataAsync(
                        backendStream,
                        clientStream,
                        $"Backend -> {clientEndpoint}");

                    await Task.WhenAny(clientToBackend, backendToClient);

                    Console.WriteLine($"Client {clientEndpoint} disconnected");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling client {clientEndpoint}: {ex.Message}");
                }
            }
        }

        private static async Task ForwardDataAsync(
            NetworkStream source,
            NetworkStream destination,
            string connectionDescription)
        {
            byte[] buffer = new byte[4096];

            try
            {
                while (true)
                {
                    var bytesRead = await source.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                    {
                        Console.WriteLine($"Connection closed for {connectionDescription}");
                        break;
                    }

                    var messagePreview = Encoding.UTF8.GetString(
                        buffer, 0, Math.Min(bytesRead, 100));

                    Console.WriteLine(
                        $"[{connectionDescription}] {bytesRead} bytes: " +
                        $"{messagePreview}{(bytesRead > 100 ? "..." : "")}");

                    await destination.WriteAsync(buffer, 0, bytesRead);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Network error in {connectionDescription}: {ex.Message}");
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine($"Connection disposed for {connectionDescription}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in {connectionDescription}: {ex.Message}");
            }
            finally
            {
                try { source.Close(); } catch { }
                try { destination.Close(); } catch { }
            }
        }
    }
}