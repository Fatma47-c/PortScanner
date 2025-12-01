using System;
using System.Net;
using System.Net.Sockets;

namespace PortScanner
{
    internal class Program
    {
        private static readonly int[] CommonPorts = new int[]
        {
            21,   // FTP
            22,   // SSH
            23,   // Telnet
            25,   // SMTP
            53,   // DNS
            80,   // HTTP
            110,  // POP3
            443,  // HTTPS
            3306, // MySQL
            8080  // HTTP Alternate
        };

        static void Main(string[] args)
        {
            Console.WriteLine("=== Simple Port Scanner ===\n");

            string targetIP = GetTargetIP();
            if (string.IsNullOrEmpty(targetIP))
            {
                Console.WriteLine("Invalid IP address. Exiting...");
                return;
            }

            Console.WriteLine($"\nScanning ports on: {targetIP}\n");
            Console.WriteLine($"{"PORT",-10} {"STATUS",-12} {"SERVICE"}");
            Console.WriteLine($"{"----",-10} {"------",-12} {"-------"}");

            foreach (int port in CommonPorts)
            {
                ScanPort(targetIP, port);
            }

            Console.WriteLine("\nScan completed!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        private static string GetTargetIP()
        {
            Console.Write("Enter target IP address (e.g., 127.0.0.1): ");
            string input = Console.ReadLine();

            if (IPAddress.TryParse(input, out _))
                return input;

            return null;
        }

        private static void ScanPort(string targetIP, int port)
        {
            try
            {
                using (TcpClient tcpClient = new TcpClient())
                {
                    var result = tcpClient.BeginConnect(targetIP, port, null, null);
                    bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1));

                    if (success)
                    {
                        tcpClient.EndConnect(result);
                        PrintResult(port, "OPEN", ConsoleColor.Green);
                    }
                    else
                    {
                        PrintResult(port, "CLOSED", ConsoleColor.Red);
                    }
                }
            }
            catch (SocketException ex)
            {
                PrintError(port, ex.Message);
            }
            catch (Exception)
            {
                PrintResult(port, "CLOSED", ConsoleColor.Red);
            }
        }

        private static void PrintResult(int port, string status, ConsoleColor color)
        {
            string serviceName = GetServiceName(port);

            Console.ForegroundColor = color;
            Console.WriteLine($"{port,-10} {status,-12} {serviceName}");
            Console.ResetColor();
        }

        private static void PrintError(int port, string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"{port,-10} ERROR       {message}");
            Console.ResetColor();
        }

        private static string GetServiceName(int port)
        {
            return port switch
            {
                21 => "FTP",
                22 => "SSH",
                23 => "Telnet",
                25 => "SMTP",
                53 => "DNS",
                80 => "HTTP",
                110 => "POP3",
                443 => "HTTPS",
                3306 => "MySQL",
                8080 => "HTTP-Alt",
                _ => "Unknown"
            };
        }
    }
}
