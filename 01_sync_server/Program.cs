using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace _01_sync_server
{
    internal class Program
    {
        static string address = "127.0.0.1";
        static int port = 8080;

        static void Main(string[] args)
        {
            IPEndPoint ipPoint = new IPEndPoint(IPAddress.Parse(address), port);
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            using UdpClient listener = new UdpClient(ipPoint);
            try
            {
                Console.WriteLine("Server started! Waiting for connection...");
                while (true)
                {
                    byte[] data = listener.Receive(ref remoteEndPoint);
                    string msg = Encoding.Unicode.GetString(data);
                    Console.WriteLine($"{DateTime.Now.ToShortTimeString()}: {msg} from {remoteEndPoint}");

                    string message = "Message was sent!";
                    data = Encoding.Unicode.GetBytes(message);
                    listener.Send(data, data.Length, remoteEndPoint);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
