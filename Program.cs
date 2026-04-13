<<<<<<< HEAD
﻿using System;
=======
using System;
>>>>>>> f8ecb20e7f33b020e594ecdf17cb0d40d941bf04
using System.Text;

namespace CyberSecurityAwarenessBot
{
    class Program
    {
        static void Main(string[] args)
        {
            // Enable UTF-8 encoding for emoji support
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            ChatBot bot = new ChatBot();
            bot.Start();

            Console.ReadKey();
        }
    }
}
