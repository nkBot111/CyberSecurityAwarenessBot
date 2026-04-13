using System;
using System.IO;
using System.Media;

namespace CyberSecurityAwarenessBot
{
    public class AudioPlayer
    {
        public void PlayGreeting()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "greeting.wav");

                if (!File.Exists(filePath))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Audio file not found at: " + filePath);
                    Console.ResetColor();
                    return;
                }

                using (SoundPlayer player = new SoundPlayer(filePath))
                {
                    player.Load();
                    player.PlaySync();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Audio could not be played: " + ex.Message);
                Console.ResetColor();
            }
        }
    }
}