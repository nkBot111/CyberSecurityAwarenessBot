using System;
using System.IO;
using System.Threading;

namespace CyberSecurityAwarenessBot
{
    public class ConsoleUI
    {
        public void DisplayHeader()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "ascii.txt");

                if (!File.Exists(filePath))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ASCII art file not found at: " + filePath);
                    Console.ResetColor();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(File.ReadAllText(filePath));
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ASCII art could not be loaded: " + ex.Message);
                Console.ResetColor();
            }
        }

        public void TypingEffect(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(20);
            }
            Console.WriteLine();
        }

        public void Divider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n═══════════════════════════════════════\n");
            Console.ResetColor();
        }
    }
}