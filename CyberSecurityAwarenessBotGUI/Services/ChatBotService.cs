using CyberSecurityAwarenessBotGUI.Models;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public delegate string BotResponseHandler(string userInput);

    public class ChatBotService
    {
        private readonly UserMemory _memory;
        private readonly ResponseService _responseService;
        private readonly SentimentService _sentimentService;
        private readonly BotResponseHandler _responseHandler;

        public ChatBotService()
        {
            _memory = new UserMemory();
            _responseService = new ResponseService();
            _sentimentService = new SentimentService();

            _responseHandler = GenerateResponse;
        }

        public string GetBotResponse(string userInput)
        {
            return _responseHandler(userInput);
        }

        private string GenerateResponse(string userInput)
        {
            if (string.IsNullOrWhiteSpace(userInput))
            {
                return "Please type something so I can help you.";
            }

            string lowerInput = userInput.ToLower();

            if (lowerInput.Contains("my name is"))
            {
                string name = userInput.Substring(lowerInput.IndexOf("my name is") + 10).Trim();
                _memory.Name = name;

                return $"Nice to meet you, {_memory.Name}. How can I help you stay safe online today?";
            }

            if (lowerInput.Contains("how are you"))
            {
                return $"I am doing great, {_memory.Name}. I am ready to help you learn about cybersecurity.";
            }

            if (lowerInput.Contains("purpose") || lowerInput.Contains("what do you do"))
            {
                return "My purpose is to teach South African citizens how to stay safe online by learning about phishing, scams, passwords, privacy, and malware.";
            }

            if (lowerInput.Contains("what can i ask"))
            {
                return "You can ask me about password safety, phishing, scams, privacy, malware, safe browsing, and online threats.";
            }

            bool wantsMore =
                lowerInput.Contains("tell me more") ||
                lowerInput.Contains("explain more") ||
                lowerInput.Contains("another tip") ||
                lowerInput.Contains("more") ||
                lowerInput.Contains("continue");

            if (wantsMore && !string.IsNullOrWhiteSpace(_memory.LastTopic))
            {
                return $"Here is another tip about {_memory.LastTopic}: " +
                       _responseService.GetRandomResponse(_memory.LastTopic);
            }

            string sentiment = _sentimentService.DetectSentiment(userInput);

            if (_responseService.HasTopic(userInput, out string topic))
            {
                _memory.LastTopic = topic;

                if (lowerInput.Contains("interested in"))
                {
                    _memory.FavouriteTopic = topic;

                    return $"Great, {_memory.Name}. I will remember that you are interested in {topic}. " +
                           _responseService.GetRandomResponse(topic);
                }

                string sentimentMessage = "";

                if (!string.IsNullOrWhiteSpace(sentiment))
                {
                    _memory.LastSentiment = sentiment;
                    sentimentMessage = _sentimentService.GetSentimentResponse(sentiment);
                }

                return sentimentMessage + _responseService.GetRandomResponse(topic);
            }

            if (!string.IsNullOrWhiteSpace(_memory.FavouriteTopic) &&
                (lowerInput.Contains("remember") || lowerInput.Contains("my interest")))
            {
                return $"Yes, {_memory.Name}. I remember that you are interested in {_memory.FavouriteTopic}. " +
                       _responseService.GetRandomResponse(_memory.FavouriteTopic);
            }

            return "I am not sure I understand. Can you try rephrasing? You can ask about passwords, phishing, scams, privacy, or malware.";
        }
    }
}