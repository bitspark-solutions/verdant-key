using System;
using System.IO.Ports;

class Program
{
    static void Main(string[] args)
    {
        string portName = args.Length > 0 ? args[0] : FindPort();
        Console.WriteLine($"Attempting to open {portName}...");

        try
        {
            var port = new SerialPort(portName);
            port.Open();
            Console.WriteLine("Port opened successfully.");

            // Send test message
            byte[] test = System.Text.Encoding.ASCII.GetBytes("VK?");
            port.Write(test, 0, test.Length);
            Console.WriteLine("Sent: VK?");

            // Try to read response
            try
            {
                byte[] buffer = new byte[256];
                int bytesRead = port.Read(buffer, 0, buffer.Length);
                if (bytesRead > 0)
                {
                    string response = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);
                    Console.WriteLine($"Received: {response}");
                }
                else
                {
                    Console.WriteLine("No response received (timeout).");
                }
            }
            catch (TimeoutException)
            {
                Console.WriteLine("Read timed out - no response.");
            }

            port.Close();
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine($"Access denied to {portName}. Is the port in use?");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"I/O error on {portName}: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error: {ex.Message}");
        }
    }

    static string FindPort()
    {
        string[] ports = SerialPort.GetPortNames();
        foreach (string p in ports)
            Console.WriteLine($"Found port: {p}");

        return Array.Find(ports, p => p.Contains("COM6") || p.Contains("USB-SERIAL")) ?? ports.FirstOrDefault();
    }
}
