using System.Collections.Generic;
using CyberSecurityAwarenessBotGUI.Models;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class QuizService
    {
        public List<QuizQuestion> GetQuestions()
        {
            return new List<QuizQuestion>
            {
                new QuizQuestion
                {
                    Question = "What is phishing?",
                    Answer = "A scam email",
                    Explanation = "Phishing attempts to steal information by pretending to be trustworthy."
                },

                new QuizQuestion
                {
                    Question = "Should you use the same password everywhere?",
                    Answer = "No",
                    Explanation = "Using different passwords protects your accounts."
                },

                new QuizQuestion
                {
                    Question = "True or False: Public WiFi is always safe.",
                    Answer = "False",
                    Explanation = "Public WiFi can expose your information."
                },

                new QuizQuestion
                {
                    Question = "What should you do with suspicious emails?",
                    Answer = "Report them",
                    Explanation = "Reporting phishing emails helps prevent scams."
                },

                new QuizQuestion
                {
                    Question = "What does 2FA stand for?",
                    Answer = "Two-Factor Authentication",
                    Explanation = "2FA adds another security layer to your account."
                },

                new QuizQuestion
                {
                    Question = "Should software updates be ignored?",
                    Answer = "No",
                    Explanation = "Updates often fix security vulnerabilities."
                },

                new QuizQuestion
                {
                    Question = "True or False: Antivirus software is useful.",
                    Answer = "True",
                    Explanation = "Antivirus software helps detect threats."
                },

                new QuizQuestion
                {
                    Question = "What is social engineering?",
                    Answer = "Manipulating people",
                    Explanation = "Attackers trick people into revealing information."
                },

                new QuizQuestion
                {
                    Question = "Should you share passwords with friends?",
                    Answer = "No",
                    Explanation = "Passwords should remain private."
                },

                new QuizQuestion
                {
                    Question = "What is malware?",
                    Answer = "Malicious software",
                    Explanation = "Malware is software designed to damage or exploit systems."
                }
            };
        }
    }
}