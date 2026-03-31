using System;
using System.Collections.Generic;
using System.Threading;

namespace CybersecurityChatbox
{
    public class Chatbot
    {
        private string userName;

        // Predefined responses
        private Dictionary<string, string> responses;

        public Chatbot()
        {
            // Initialize the response dictionary (case-insensitive)
            responses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "how are you", "I'm functioning well, thank you for asking! How can I assist you today?" },
                { "what's your purpose", "My purpose is to educate South African citizens about cybersecurity and help them stay safe online." },
                { "what can i ask you about", "You can ask me about password safety, phishing emails, safe browsing, and general cybersecurity tips." },
                { "password safety", "Always use strong, unique passwords. Consider a password manager and enable two-factor authentication." },
                { "phishing", "Phishing emails often have urgent language, mismatched URLs, and ask for personal info. Never click suspicious links." },
                { "safe browsing", "Look for 'https://' and a padlock icon in the address bar. Avoid public Wi-Fi for sensitive transactions." }
            };
        }

        private void PlayVoiceGreeting()
        {
            try
            {
                // The WAV file must be in the output folder (copied via Build Action)
                using (var player = new System.Media.SoundPlayer("greeting.wav"))
                {
                    player.PlaySync(); // Play and wait until finished
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Voice greeting failed: {ex.Message}");
            }
        }

        private void DisplayAsciiArt()
        {
            string art = @"
            ______________.___._______________________________                     
            \_   ___ \__  |   |\______   \_   _____/\______   \                    
            /    \  \//   |   | |    |  _/|    __)_  |       _/                    
            \     \___\____   | |    |   \|        \ |    |   \                    
             \______  / ______| |______  /_______  / |____|_  /                    
                    \/\/               \/        \/         \/                     
  _________________  .____     ____ __________________ ___.___ _______    _________
 /   _____/\_____  \ |    |   |    |   \__    ___/    |   \   |\      \  /   _____/
 \_____  \  /   |   \|    |   |    |   / |    |  |    |   /   |/   |   \ \_____  \ 
 /        \/    |    \    |___|    |  /  |    |  |    |  /|   /    |    \/        \
/_______  /\_______  /_______ \______/   |____|  |______/ |___\____|__  /_______  /
        \/         \/        \/                                       \/        \/ 
      ";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(art);
            Console.ResetColor();
        }

        // TODO: Add Start() method in next commit
        // TODO: Add RunConversation() method in next commit
        // TODO: Add GetResponse() method in next commit
        // TODO: Add TypeLine() method in next commit
        private void TypeLine(string message, int delay = 40)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        public void Start()
        {
            // Play the voice greeting
            PlayVoiceGreeting();

            // Display ASCII art logo
            DisplayAsciiArt();

            // Text greeting and name input
            TypeLine("Hello! I'm your Cybersecurity Awareness Assistant.");
            TypeLine("What is your name?");
            userName = Console.ReadLine();

            // Validate name input
            while (string.IsNullOrWhiteSpace(userName))
            {
                TypeLine("I didn't catch that. Please tell me your name:");
                userName = Console.ReadLine();
            }

            TypeLine($"Nice to meet you, {userName}! Let's learn about cybersecurity.");
            TypeLine("You can ask me about password safety, phishing, safe browsing, or just say 'help'.");
            TypeLine("Type 'exit' to end the chat.");
        }

        public void RunConversation()
        {
            while (true)
            {
                Console.Write("\nYou: ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    TypeLine("I didn't quite understand that. Could you rephrase?");
                    continue;
                }

                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                {
                    TypeLine($"Goodbye, {userName}! Stay safe online!");
                    break;
                }

                string response = GetResponse(input);
                TypeLine(response);
            }
        }

        private string GetResponse(string input)
        {
            // Check if input contains any keyword from responses
            foreach (var kvp in responses)
            {
                // Case-insensitive check using IndexOf (works in all .NET versions)
                if (input.IndexOf(kvp.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return kvp.Value;
                }
            }

            // Handle help command
            if (input.Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                return "You can ask me about: password safety, phishing, safe browsing, or ask 'how are you', 'what's your purpose', 'what can I ask you about'.";
            }

            // Default response for unrecognized input
            return "I'm not sure about that. Try asking about password safety, phishing, or safe browsing.";
        }
    }
}



