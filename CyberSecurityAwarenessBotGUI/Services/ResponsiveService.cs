using System;
using System.Collections.Generic;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class ResponseService
    {
        private readonly Random _random = new Random();

        private readonly Dictionary<string, List<string>> _responses =
            new Dictionary<string, List<string>>
            {
                {
                    "password",
                    new List<string>
                    {
                        "Use strong, unique passwords for every account. Avoid using your name, birthday, or simple words.",
                        "A good password should be long and difficult to guess. Try using a passphrase with numbers and symbols.",
                        "Never reuse the same password on different websites. If one account is hacked, others may also be at risk."
                    }
                },
                {
                    "phishing",
                    new List<string>
                    {
                        "Be careful of emails asking for personal information. Scammers often pretend to be banks or delivery companies.",
                        "Always check the sender’s email address before clicking links or downloading attachments.",
                        "Phishing messages often create urgency, such as saying your account will be blocked if you do not act quickly."
                    }
                },
                {
                    "scam",
                    new List<string>
                    {
                        "If something sounds too good to be true, it may be a scam. Always verify before sending money or information.",
                        "Avoid sharing OTPs, banking details, or passwords with anyone, even if they claim to be from a trusted company.",
                        "Scammers often pressure people to act quickly. Take your time and verify the message first."
                    }
                },
                {
                    "privacy",
                    new List<string>
                    {
                        "Review your privacy settings on social media and limit who can see your personal information.",
                        "Avoid posting sensitive details online, such as your address, ID number, school, or daily location.",
                        "Check app permissions regularly and remove access to your camera, contacts, or location when it is not needed."
                    }
                },
                {
                    "malware",
                    new List<string>
                    {
                        "Avoid downloading files from unknown websites because they may contain malware.",
                        "Keep your antivirus software and operating system updated to protect against malware.",
                        "Do not open suspicious attachments, especially from unknown senders."
                    }
                }
            };

        public bool HasTopic(string input, out string topic)
        {
            input = input.ToLower();

            foreach (string key in _responses.Keys)
            {
                if (input.Contains(key))
                {
                    topic = key;
                    return true;
                }
            }

            topic = "";
            return false;
        }

        public string GetRandomResponse(string topic)
        {
            if (!_responses.ContainsKey(topic))
            {
                return "I do not have enough information on that topic yet.";
            }

            List<string> tips = _responses[topic];
            int index = _random.Next(tips.Count);
            return tips[index];
        }
    }
}