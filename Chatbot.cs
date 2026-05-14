using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;

namespace CybersecurityChatbotGUI
{
    public class Chatbot
    {
        // Memory storage (Requirement 5)
        private string userName;
        private string userInterest;
        private string lastTopic;
        private Dictionary<string, string> userMemory = new Dictionary<string, string>();

        // Keyword responses with random variations (Requirement 2 & 3)
        private Dictionary<string, List<string>> keywordResponses;

        // Follow-up responses (Requirement 4)
        private Dictionary<string, string> followUpResponses;

        // Sentiment detection (Requirement 6)
        private Dictionary<string, string> sentimentResponses;

        private Random random = new Random();
        private SpeechSynthesizer speechSynthesizer;

        public Chatbot()
        {
            InitializeResponses();
            InitializeSentimentResponses();
            speechSynthesizer = new SpeechSynthesizer();
        }

        private void InitializeResponses()
        {
            keywordResponses = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
            {
                // Password safety responses
                ["password"] = new List<string>
                {
                    "🔐 Create strong passwords with at least 12 characters, including uppercase, lowercase, numbers, and symbols.",
                    "🔑 Never reuse passwords across different accounts. Use a password manager!",
                    "🛡️ Enable two-factor authentication whenever possible for an extra layer of security.",
                    "💡 A good password tip: Use a passphrase like 'Blue-Horse-Shoe-Coffee' instead of a single word."
                },

                // Scan/malware responses
                ["scan"] = new List<string>
                {
                    "📱 Regularly scan your devices for malware using trusted antivirus software like Windows Defender.",
                    "🔍 Before downloading files, scan them with your antivirus software first.",
                    "✅ Run weekly security scans to detect and remove potential threats.",
                    "🦠 If you suspect malware, run a full system scan immediately."
                },

                // Privacy responses
                ["privacy"] = new List<string>
                {
                    "👁️ Review privacy settings on social media to control who sees your information.",
                    "🔒 Use a VPN when using public Wi-Fi to protect your personal data.",
                    "📧 Avoid sharing personal information like your ID number or address in emails.",
                    "🔐 Check app permissions on your phone - many apps request unnecessary access."
                },

                // Phishing responses
                ["phishing"] = new List<string>
                {
                    "🎣 Never click on suspicious links in emails or text messages - even from friends!",
                    "⚠️ Check the sender's email address carefully - scammers use addresses that look real.",
                    "🔗 Hover over links before clicking to see the actual URL destination.",
                    "📞 If an email seems urgent, contact the company directly using their official phone number.",
                    "✉️ Banks will never ask for your password via email - that's always a scam!"
                },

                // Safe browsing responses
                ["browsing"] = new List<string>
                {
                    "🌐 Look for 'https://' and a padlock icon in the address bar before entering personal info.",
                    "🚫 Avoid clicking on pop-up ads that say your computer is infected - they're scams!",
                    "🔒 Use a secure browser and keep it updated to the latest version.",
                    "🍪 Regularly clear your browser cookies and cache to protect your privacy."
                },

                // General cybersecurity tips
                ["tip"] = new List<string>
                {
                    "💡 Back up your important files to an external drive or cloud storage regularly.",
                    "📱 Update your phone and apps as soon as updates are available - they fix security holes.",
                    "🔐 Never share your one-time passwords (OTP) with anyone, even if they claim to be from your bank.",
                    "📧 Be careful what you post on social media - criminals use that information for targeted attacks."
                },

                // How are you
                ["how are you"] = new List<string>
                {
                    "I'm doing great, thank you for asking! How can I help you stay safe online today?",
                    "I'm fully secure and ready to assist you! What would you like to learn about?",
                    "Feeling safe and sound! What cybersecurity topic interests you today?"
                },

                // What's your purpose
                ["what's your purpose"] = new List<string>
                {
                    "My purpose is to educate South African citizens about staying safe online!",
                    "I'm here to help you learn about cybersecurity threats and how to avoid them.",
                    "Think of me as your personal cybersecurity assistant - ask me anything about online safety!"
                },

                // What can I ask about
                ["what can i ask you about"] = new List<string>
                {
                    "You can ask me about: passwords, scanning for malware, privacy, phishing, or safe browsing!",
                    "Try asking about 'password safety', 'phishing tips', 'privacy', or 'how to scan for malware'.",
                    "I can help with password security, privacy protection, malware scanning, and spotting phishing attempts!"
                },

                // Help
                ["help"] = new List<string>
                {
                    "Here's what I can help with:\n- Password safety\n- Malware scanning\n- Privacy protection\n- Phishing detection\n- Safe browsing\n\nJust ask me about any of these topics!",
                    "Try asking me:\n'Tell me about passwords'\n'How do I scan for malware?'\n'What is phishing?'\n'How can I protect my privacy?'"
                }
            };

            followUpResponses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["tell me more"] = "Sure! Let me give you more details about {topic}:",
                ["another tip"] = "Here's another helpful tip about {topic}:",
                ["explain more"] = "I'd be happy to explain further about {topic}:",
                ["more"] = "Here's additional information about {topic}:",
                ["continue"] = "Let me continue with more information about {topic}:"
            };
        }

        private void InitializeSentimentResponses()
        {
            sentimentResponses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["worried"] = "It's completely normal to feel worried about online security. Don't worry - I'm here to help you stay safe! Let me share some practical tips:",
                ["scared"] = "I understand your concern. Cybersecurity can feel overwhelming, but taking small steps makes a big difference. Here's what you can do:",
                ["frustrated"] = "I hear your frustration. Online security can be annoying sometimes, but these precautions protect you. Let me simplify this for you:",
                ["curious"] = "That's great that you're curious! Learning about cybersecurity is the first step to staying safe. Here's what you should know:",
                ["confused"] = "I understand this can be confusing. Let me explain it in simpler terms:",
                ["happy"] = "I'm glad you're in good spirits! Let me share something interesting about cybersecurity:"
            };
        }

        public void PlayVoiceGreeting()
        {
            try
            {
                string fullPath = "greeting.wav";
                if (System.IO.File.Exists(fullPath))
                {
                    using (var player = new SoundPlayer(fullPath))
                    {
                        player.PlaySync();
                    }
                }
                else
                {
                    speechSynthesizer.Speak("Hello! Welcome to the Cybersecurity Awareness Bot. I'm here to help you stay safe online.");
                }
            }
            catch (Exception)
            {
                // Silently fail - UI will still work
            }
        }

        public string GetAsciiArt()
        {
            return @"   ________  ___  ___  ___  ___  ________   
  |\   ____\|\  \|\  \|\  \|\  \|\   ____\  
  \ \  \___|\ \  \\\  \ \  \\\  \ \  \___|  
   \ \  \    \ \   __  \ \   __  \ \  \    
    \ \  \____\ \  \ \  \ \  \ \  \ \  \____
     \ \_______\ \__\ \__\ \__\ \__\ \_______\
      \|_______|\|__|\|__|\|__|\|__|\|_______|
      
      🔐 CYBERSECURITY AWARENESS BOT 🔐
      Protecting South African citizens online";
        }

        public string ProcessInput(string input)
        {
            // Error handling - empty input (Requirement 7)
            if (string.IsNullOrWhiteSpace(input))
            {
                return "Please type a message so I can help you with cybersecurity!";
            }

            // Sentiment detection first (Requirement 6)
            string sentiment = DetectSentiment(input);
            if (sentiment != null && sentimentResponses.ContainsKey(sentiment))
            {
                return sentimentResponses[sentiment] + " " + GetRandomCybersecurityTip();
            }

            // Extract and remember name (Requirement 5 - Memory)
            if (string.IsNullOrEmpty(userName))
            {
                string extractedName = ExtractName(input);
                if (extractedName != null)
                {
                    userName = extractedName;
                    userMemory["Name"] = userName;
                    return $"Nice to meet you, {userName}! I'll remember that. What would you like to learn about cybersecurity today?";
                }
            }

            // Extract and remember interest (Requirement 5 - Memory)
            string interest = ExtractInterest(input);
            if (interest != null)
            {
                userInterest = interest;
                userMemory["Interest"] = interest;
                return $"Great! I'll remember that you're interested in {interest}. It's a very important topic for staying safe online!";
            }

            // Handle follow-up questions (Requirement 4 - Conversation Flow)
            string followUpResponse = HandleFollowUp(input);
            if (followUpResponse != null)
            {
                return followUpResponse;
            }

            // Keyword recognition with random responses (Requirement 2 & 3)
            string keywordResponse = GetKeywordResponse(input);
            if (keywordResponse != null)
            {
                lastTopic = keywordResponse;
                userMemory["LastTopic"] = keywordResponse;
                return keywordResponse;
            }

            // Recall memory when asked (Requirement 5)
            if (input.Contains("my name") || input.Contains("who am i") || input.Contains("what is my name"))
            {
                if (!string.IsNullOrEmpty(userName))
                    return $"You told me your name is {userName}!";
                else
                    return "I don't know your name yet. What should I call you?";
            }

            if (input.Contains("my interest") || input.Contains("interested in") || input.Contains("what do i like"))
            {
                if (!string.IsNullOrEmpty(userInterest))
                    return $"You're interested in {userInterest}. Would you like to learn more about that?";
                else
                    return "You haven't told me what cybersecurity topic interests you yet. Try saying 'I'm interested in privacy' or 'I like learning about phishing'";
            }

            // Default response for unrecognized input (Requirement 7)
            return "I'm not sure I understand. Can you try rephrasing? You can ask me about passwords, scanning for malware, privacy, phishing, or safe browsing. Type 'help' to see all options.";
        }

        private string GetKeywordResponse(string input)
        {
            foreach (var keyword in keywordResponses.Keys)
            {
                if (input.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                {
                    List<string> responses = keywordResponses[keyword];
                    string selectedResponse = responses[random.Next(responses.Count)];
                    return selectedResponse;
                }
            }
            return null;
        }

        private string HandleFollowUp(string input)
        {
            if (string.IsNullOrEmpty(lastTopic)) return null;

            foreach (var followUp in followUpResponses.Keys)
            {
                if (input.Contains(followUp, StringComparison.OrdinalIgnoreCase))
                {
                    // Check if we have responses for the last topic
                    var topicKey = keywordResponses.Keys.FirstOrDefault(k =>
                        lastTopic.Contains(k, StringComparison.OrdinalIgnoreCase) ||
                        k.Contains(lastTopic, StringComparison.OrdinalIgnoreCase));

                    if (topicKey != null && keywordResponses.ContainsKey(topicKey))
                    {
                        var responses = keywordResponses[topicKey];
                        string newResponse = responses[random.Next(responses.Count)];
                        return followUpResponses[followUp].Replace("{topic}", topicKey) + " " + newResponse;
                    }
                    else
                    {
                        return $"Let me give you more information about cybersecurity. {GetRandomCybersecurityTip()}";
                    }
                }
            }
            return null;
        }

        private string DetectSentiment(string input)
        {
            if (Regex.IsMatch(input, @"worried|anxious|nervous|concerned|scared of", RegexOptions.IgnoreCase))
                return "worried";
            if (Regex.IsMatch(input, @"scared|terrified|fear|afraid|frightened", RegexOptions.IgnoreCase))
                return "scared";
            if (Regex.IsMatch(input, @"frustrated|annoyed|angry|upset", RegexOptions.IgnoreCase))
                return "frustrated";
            if (Regex.IsMatch(input, @"curious|interested|want to learn|tell me about", RegexOptions.IgnoreCase))
                return "curious";
            if (Regex.IsMatch(input, @"confused|don't understand|unclear|what does that mean", RegexOptions.IgnoreCase))
                return "confused";
            if (Regex.IsMatch(input, @"happy|great|awesome|excited|wonderful", RegexOptions.IgnoreCase))
                return "happy";
            return null;
        }

        private string ExtractName(string input)
        {
            var nameMatch = Regex.Match(input, @"my name is (\w+)", RegexOptions.IgnoreCase);
            if (nameMatch.Success) return nameMatch.Groups[1].Value;

            nameMatch = Regex.Match(input, @"call me (\w+)", RegexOptions.IgnoreCase);
            if (nameMatch.Success) return nameMatch.Groups[1].Value;

            nameMatch = Regex.Match(input, @"i am (\w+)", RegexOptions.IgnoreCase);
            if (nameMatch.Success && !nameMatch.Groups[1].Value.Equals("worried", StringComparison.OrdinalIgnoreCase))
                return nameMatch.Groups[1].Value;

            // Also check for "I'm Name"
            nameMatch = Regex.Match(input, @"i'm (\w+)", RegexOptions.IgnoreCase);
            if (nameMatch.Success && !nameMatch.Groups[1].Value.Equals("interested", StringComparison.OrdinalIgnoreCase))
                return nameMatch.Groups[1].Value;

            return null;
        }

        private string ExtractInterest(string input)
        {
            string[] interests = { "password", "privacy", "phishing", "malware", "scanning", "browsing" };
            foreach (string interest in interests)
            {
                if (Regex.IsMatch(input, $@"interested in {interest}|like {interest}|want to learn about {interest}|tell me about {interest}", RegexOptions.IgnoreCase))
                {
                    return interest;
                }
            }
            return null;
        }

        private string GetRandomCybersecurityTip()
        {
            string[] tips = {
                "Always use strong, unique passwords for each account.",
                "Enable two-factor authentication wherever possible.",
                "Never share your passwords with anyone - not even with 'tech support'.",
                "Keep your software and operating system updated.",
                "Be careful what you download and click on - if it seems too good to be true, it probably is.",
                "Use antivirus software and keep it updated.",
                "Back up your important files regularly to an external drive.",
                "Be cautious of unsolicited emails asking for personal information.",
                "Lock your computer screen when you step away from your desk.",
                "Don't use public USB charging ports - they can install malware on your phone."
            };
            return tips[random.Next(tips.Length)];
        }

        public string GetUserName()
        {
            return userName ?? "Friend";
        }

        public string GetUserInterest()
        {
            return userInterest ?? "cybersecurity";
        }
    }
}
