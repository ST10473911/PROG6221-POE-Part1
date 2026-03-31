# Cybersecurity Awareness Chatbot

A console-based chatbot that educates South African citizens about cybersecurity threats, developed as Part 1 of the PROG6221 POE.

## Features

- 🎤 **Voice Greeting**: Plays a recorded greeting when the application starts
- 🎨 **ASCII Art Logo**: Displays a cybersecurity-themed logo
- 👤 **Personalized Interaction**: Asks for and uses your name
- ⌨️ **Typing Effect**: Simulates natural conversation with character-by-character typing
- 🎨 **Colored Console UI**: Uses colors to enhance readability
- 💬 **Cybersecurity Responses**: Answers questions about:
  - Password safety
  - Phishing emails
  - Safe browsing practices
- ✅ **Input Validation**: Handles empty inputs and unrecognized queries gracefully
- 🆘 **Help Command**: Type "help" to see available topics
- 🚪 **Exit Command**: Type "exit" to end the conversation

## How to Run

### Prerequisites
- Visual Studio 2019 or 2022
- .NET Framework 4.8 or .NET 6/8

### Steps
1. Clone this repository:
2. Open the solution file (`CybersecurityChatbot.sln`) in Visual Studio
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

## Usage Example
Hello! I'm your Cybersecurity Awareness Assistant.
What is your name?

John

Nice to meet you, John! Let's learn about cybersecurity.

You: what is phishing?
Bot: Phishing emails often have urgent language, mismatched URLs, and ask for personal info. Never click suspicious links.

You: help
Bot: You can ask me about: password safety, phishing, safe browsing, or ask 'how are you', 'what's your purpose', 'what can i ask you about'.

You: exit
Bot: Goodbye, John! Stay safe online!

## Project Structure
CybersecurityChatbot/
├── Program.cs # Entry point, sets up console and starts chatbot
├── Chatbot.cs # Main chatbot logic and responses
├── greeting.wav # Voice greeting audio file
├── README.md # Project documentation
└── .github/
└── workflows/
└── build.yml # GitHub Actions CI workflow




























