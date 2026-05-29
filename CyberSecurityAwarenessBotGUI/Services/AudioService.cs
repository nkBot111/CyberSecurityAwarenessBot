using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class AudioService
    {
        public void PlayGreeting()
        {
            try
            {
                string path = Path.Combine(Application.StartupPath, "Assets", "greeting.wav");

                if (File.Exists(path))
                {
                    SoundPlayer player = new SoundPlayer(path);
                    player.Play();
                }
            }
            catch
            {
                // If audio fails, the chatbot must still continue running.
            }
        }
    }
}