namespace CyberSecurityAwarenessBotGUI.Services
{
    public class NLPProcessor
    {
        public string DetectIntent(string input)
        {
            input = input.ToLower();

            if (input.Contains("task") ||
                input.Contains("remind") ||
                input.Contains("reminder"))
            {
                return "task";
            }

            if (input.Contains("quiz") ||
                input.Contains("game"))
            {
                return "quiz";
            }

            if (input.Contains("password"))
            {
                return "password";
            }

            if (input.Contains("phishing") ||
                input.Contains("scam"))
            {
                return "phishing";
            }

            if (input.Contains("privacy"))
            {
                return "privacy";
            }

            if (input.Contains("log") ||
                input.Contains("what have you done"))
            {
                return "log";
            }

            return "unknown";
        }
    }
}