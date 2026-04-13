using System;

namespace CyberSecurityAwarenessBot
{
    public class ResponseEngine
    {
        public string GetResponse(string input, string userName)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "⚠️ Please enter something so I can assist you.";

            input = input.ToLower();

            if (input.Contains("how are you"))
                return $"I'm doing great, {userName}! 😊 Ready to help you stay cyber-safe.";

            if (input.Contains("purpose"))
                return "My purpose is to educate users in South Africa about cybersecurity risks and safe online behaviour.";

            if (input.Contains("what can i ask"))
                return "You can ask me about phishing, passwords, safe browsing, and general cyber safety tips.";

            if (input.Contains("phishing"))
                return "🎣 Phishing is when attackers pretend to be trusted organisations to steal your information. Never click suspicious links or share OTPs.";

            if (input.Contains("password"))
                return "🔐 Use strong passwords with a mix of letters, numbers, and symbols. Avoid using personal details like your name or birthdate.";

            if (input.Contains("safe browsing"))
                return "🌍 Always check for HTTPS websites, avoid public WiFi for banking, and never download files from unknown sources.";

            if (input.Contains("scam") || input.Contains("fraud"))
                return "🚨 Be cautious of messages asking for urgent payments or personal info. Always verify before acting.";

            if (input.Contains("south africa") || input.Contains("sa"))
                return "🇿🇦 Cybercrime is increasing in South Africa. Stay alert and never share sensitive banking details.";

            return "🤖 I didn't quite understand that. Try asking about phishing, passwords, or safe browsing.";
        }
    }
}