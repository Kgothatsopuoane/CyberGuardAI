using System;
using System.Collections.Generic;
using System.Media;
using System.Windows;
using System.Windows.Input;

namespace CyberGuardAI
{
    public partial class MainWindow : Window
    {
        string favouriteTopic = "";
        string currentTopic = "";
        string userName = "";

        Random random = new Random();

        Dictionary<string, List<string>> keywordResponses =
            new Dictionary<string, List<string>>()
        {
            {
                "password",
                new List<string>()
                {
                    "Use strong passwords with numbers and symbols.",
                    "Never reuse passwords across websites.",
                    "Use a password manager to store passwords safely."
                }
            },

            {
                "privacy",
                new List<string>()
                {
                    "Review your privacy settings regularly.",
                    "Avoid sharing personal information online.",
                    "Enable two-factor authentication for better privacy."
                }
            },

            {
                "scam",
                new List<string>()
                {
                    "Never click suspicious links from strangers.",
                    "Scammers often pretend to be trusted companies.",
                    "Always verify emails before opening attachments."
                }
            },

            {
                "phishing",
                new List<string>()
                {
                    "Be careful of fake emails asking for information.",
                    "Check email addresses carefully before replying.",
                    "Do not share banking details through email."
                }
            }
        };

        public MainWindow()
        {
            InitializeComponent();

            question.KeyDown += Question_KeyDown;

            PlayGreeting();

            AddMessage(
                "CyberGuard AI",
                "Hello! I am CyberGuard AI. How can I help you stay safe online today?"
            );
        }

        // ENTER KEY
        private void Question_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ProcessMessage();
            }
        }

        // SEND BUTTON
        private void send(object sender, RoutedEventArgs e)
        {
            ProcessMessage();
        }

        // PROCESS USER MESSAGE
        private void ProcessMessage()
        {
            try
            {
                string input = question.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    return;
                }

                AddMessage("You", input);

                string lowerInput = input.ToLower();

                bool found = false;

                foreach (var keyword in keywordResponses)
                {
                    if (lowerInput.Contains(keyword.Key))
                    {
                        found = true;

                        currentTopic = keyword.Key;

                        AddMessage(
                            "CyberGuard AI",
                            GetRandomResponse(keyword.Key)
                        );
                    }
                }

                if (!found)
                {
                    AddMessage(
                        "CyberGuard AI",
                        "I am not sure I understand. Try asking about passwords, scams, phishing, or privacy."
                    );
                }

                question.Clear();
            }
            catch
            {
                AddMessage(
                    "CyberGuard AI",
                    "Something went wrong."
                );
            }
        }

        // GREETING SOUND
        private void PlayGreeting()
        {
            try
            {
                SoundPlayer player =
                    new SoundPlayer("greeting.wav");

                player.Play();
            }
            catch
            {
                // Ignore missing sound file
            }
        }

        // RANDOM RESPONSE
        private string GetRandomResponse(string topic)
        {
            List<string> responses =
                keywordResponses[topic];

            return responses[random.Next(responses.Count)];
        }

        // DISPLAY CHAT MESSAGE
        private void AddMessage(string sender, string message)
        {
            chats.Items.Add(sender + ": " + message);
        }

        // PROCEED BUTTON
        private void proceed(object sender, RoutedEventArgs e)
        {
            home_grid.Visibility = Visibility.Hidden;
            username_grid.Visibility = Visibility.Visible;
        }

        // SUBMIT USERNAME
        private void submit_name(object sender, RoutedEventArgs e)
        {
            string enteredUsername = usernames_input.Text.Trim();

            // CHECK EMPTY
            if (string.IsNullOrWhiteSpace(enteredUsername))
            {
                error_message.Text = "Please enter a username.";
                return;
            }

            // CHECK LENGTH
            if (enteredUsername.Length < 3)
            {
                error_message.Text = "Username is too short.";
                return;
            }

            // CHECK LETTERS ONLY
            foreach (char c in enteredUsername)
            {
                if (!char.IsLetter(c))
                {
                    error_message.Text =
                        "Username must contain letters only.";
                    return;
                }
            }

            // REJECT RANDOM NON-READABLE NAMES
            string lower = enteredUsername.ToLower();

            if (lower.Contains("aaa") ||
                lower.Contains("zzz") ||
                lower.Contains("xxx") ||
                lower.Contains("123"))
            {
                error_message.Text =
                    "Please enter a readable name.";
                return;
            }

            // SUCCESS
            username_grid.Visibility = Visibility.Hidden;

            chat_grid.Visibility = Visibility.Visible;

            chats.Items.Add(
                "CyberGuardAI: Welcome " + enteredUsername + "!"
            );
        }
    }
}