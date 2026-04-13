using System;

namespace CyberSecurityAwarenessBot
{
    public class ChatBot
    {
        private UserProfile user;
        private ConsoleUI ui;
        private ResponseEngine engine;
        private AudioPlayer audio;

        public ChatBot()
        {
            user = new UserProfile();
            ui = new ConsoleUI();
            engine = new ResponseEngine();
            audio = new AudioPlayer();
        }

        public void Start()
        {
            audio.PlayGreeting();

            ui.DisplayHeader();

            ui.TypingEffect("👋 Welcome to the Cybersecurity Awareness Bot!");
            ui.Divider();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Please enter your name: ");
            Console.ResetColor();

            user.Name = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(user.Name))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("⚠️ Name cannot be empty. Please enter your name: ");
                Console.ResetColor();

                user.Name = Console.ReadLine();
            }

            ui.TypingEffect($"Nice to meet you, {user.Name}! 😊");
            ui.TypingEffect("You can ask me about phishing, passwords, and safe browsing.");
            ui.Divider();

            RunChat();
        }

        private void RunChat()
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("\nYou: ");
                Console.ResetColor();

                string input = Console.ReadLine();

                if (input != null && input.ToLower() == "exit")
                {
                    ui.TypingEffect("👋 Goodbye! Stay safe online.");
                    break;
                }

                string response = engine.GetResponse(input, user.Name);

                Console.ForegroundColor = ConsoleColor.Green;
                ui.TypingEffect($"Bot: {response}");
                Console.ResetColor();
            }
        }
    }
}