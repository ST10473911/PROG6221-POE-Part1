using CybersecurityChatbox;
using System;

namespace CybersecurityChatbot
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Cybersecurity Awareness Bot";
            Console.WindowWidth = 100;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Clear();

            Chatbot bot = new Chatbot();
            bot.Start();
            bot.RunConversation();

            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}
