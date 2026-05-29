namespace CyberSecurityAwarenessBotGUI.Services
{
    public class SentimentService
    {
        public string DetectSentiment(string input)
        {
            input = input.ToLower();

            if (input.Contains("worried") || input.Contains("scared") || input.Contains("afraid"))
            {
                return "worried";
            }

            if (input.Contains("curious") || input.Contains("interested"))
            {
                return "curious";
            }

            if (input.Contains("frustrated") || input.Contains("annoyed") || input.Contains("confused"))
            {
                return "frustrated";
            }

            return "";
        }

        public string GetSentimentResponse(string sentiment)
        {
            if (sentiment == "worried")
            {
                return "It is completely understandable to feel worried. Cyber threats can seem scary, but learning the warning signs will help you stay safer. ";
            }

            if (sentiment == "curious")
            {
                return "That is a great attitude. Being curious about cybersecurity helps you make smarter decisions online. ";
            }

            if (sentiment == "frustrated")
            {
                return "I understand that this can feel confusing. Let us take it step by step. ";
            }

            return "";
        }
    }
}