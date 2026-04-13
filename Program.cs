using System;
using System.Text;

namespace CyberSecurityAwarenessBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // Enable UTF-8 encoding
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ChatBot bot = new ChatBot();
            bot.Start();

            Console.ReadKey();
        }
    }
}
