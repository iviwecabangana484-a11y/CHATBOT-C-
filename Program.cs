using System;
using System.Media;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using POEPART1;
using static System.Console;
using static System.Net.Mime.MediaTypeNames;
using System.Threading;
using System.Net;
using System.Text.RegularExpressions;

namespace POE
{
    class POEPart1
    {
        static string userName = "";
        static string favouriteTopic = "";

        static Random rnd = new Random();

        static Dictionary<string, List<string>> keywordResponses = new Dictionary<string, List<string>>
{
    { "password", new List<string> {
        "Use strong, unique passwords for each account.",
        "Avoid using personal details in your passwords.",
        "Consider using a password manager to keep track of complex passwords."
    }},
    { "scam", new List<string> {
        "Scammers often impersonate trusted organisations. Always verify before responding.",
        "Don't click on suspicious links or attachments from unknown sources.",
        "Use encrypted messaging apps for sensitive communication."
    }},
    { "privacy", new List<string> {
        "Regularly review privacy settings on social media.",
        "Limit what personal information you share online.",
        "Use encrypted messaging apps for sensitive information."
    }},
    { "phishing", new List<string> {
        "Be cautious of emails asking for personal information.",
        "Check the sender's address and avoid clicking suspicious links.",
        "Phishing emails often create a sense of urgency to trick you."
    }},
    { "malware", new List<string> {
        "Install and update antivirus software regularly.",
        "Avoid downloading files or apps from untrusted sources.",
        "Keep your operating system and software up to date."
    }},
    { "2 factor authentication", new List<string> {
        "Enable two-factor authentication wherever possible.",
        "2FA adds an extra layer of security beyond just a password.",
        "Use authenticator apps rather than SMS for better protection."
    }},
    { "firewall", new List<string> {
        "A firewall helps block unauthorized access to your computer or network.",
        "Keep your firewall enabled and properly configured.",
        "Use both software and hardware firewalls for layered protection."
    }},
    { "vpn", new List<string> {
        "A VPN encrypts your internet connection and protects your privacy.",
        "Use a reputable VPN provider, especially on public Wi-Fi.",
        "VPNs can also help you access geo-restricted content securely."
    }},
    { "ransomware", new List<string> {
        "Ransomware encrypts your files and demands payment to restore access.",
        "Back up your data regularly to avoid loss.",
        "Be cautious with email attachments and keep software updated."
    }},
    { "social engineering", new List<string> {
        "Social engineering manipulates people into revealing confidential info.",
        "Always verify identities before sharing sensitive information.",
        "Educate yourself on common social engineering tactics like pretexting and baiting."
    }},
    { "encryption", new List<string> {
        "Encryption helps protect your data by making it unreadable without a key.",
        "Use end-to-end encrypted services for messaging and email.",
        "Encrypt your devices to secure stored data in case of theft."
    }},
    { "data breach", new List<string> {
        "A data breach occurs when unauthorized individuals access sensitive information.",
        "Use tools like 'Have I Been Pwned' to check if your data was exposed.",
        "Change your passwords immediately if you're affected by a breach."
    }},
    { "public wifi", new List<string> {
        "Avoid accessing sensitive accounts over public Wi-Fi.",
        "Use a VPN when using public Wi-Fi to encrypt your traffic.",
        "Disable automatic connections to open networks."
    }},
    { "updates", new List<string> {
        "Regular software updates patch security vulnerabilities.",
        "Enable automatic updates where possible.",
        "Don't ignore update notifications—install them promptly."
    }},
    { "authentication", new List<string> {
        "Strong authentication protects your accounts from unauthorized access.",
        "Use biometric authentication or security keys for added security.",
        "Avoid reusing login credentials across different platforms."
    }},
};


        static Dictionary<string, string> emotionResponses = new Dictionary<string, string>
        {
            { "worried", "It's completely understandable to feel that way. Let me help you stay safe." },
            { "curious", "I love your curiosity! Let's explore more about this topic together." },
            { "frustrated", "I know that can be confusing, but don't worry — you're doing great learning this stuff." },
            { "happy", "I'm glad you're feeling good! Cybersecurity can be empowering." },
            { "sad", "I'm here to support you. Let's focus on learning how to stay secure." },
            { "angry", "It's okay to be upset. Let's figure out how to prevent issues together." }
        };

        static Dictionary<string, string> emotionKeywords = new Dictionary<string, string>
        {
            { "anxious", "worried" },
            { "nervous", "worried" },
            { "confused", "frustrated" },
            { "irritated", "frustrated" },
            { "mad", "angry" },
            { "angry", "angry" },
            { "sad", "sad" },
            { "unhappy", "sad" },
            { "happy", "happy" },
            { "excited", "happy" },
            { "interested", "curious" },
            { "curious", "curious" },
            { "worried", "worried" },
            { "frustrated", "frustrated" }
        };

        static void Main(string[] args)
        {
            if (OperatingSystem.IsWindows())
            {
                SoundPlayer MyGreetSound = new SoundPlayer("ChatBotApp.wav");
                MyGreetSound.Load();
                MyGreetSound.Play();
            }

            string[] imagePaths = { "C:\\Users\\RC_Student_lab\\source\\repos\\POE PART 1\\ PROG6221 POE PART 1\\ POEPART1 \\ POEPART1 \\APicture.jpg" };
            Bitmap[] images = new Bitmap[imagePaths.Length];
            

            for (int i = 0; i < imagePaths.Length; i++)
            {
                try
                {
                    images[i] = new Bitmap(imagePaths[i]);
                    Console.WriteLine($"Loaded image: {imagePaths[i]}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading {imagePaths[i]}: {ex.Message}");
                }
            }

            foreach (var img in images)
            {
                if (img != null)
                {
                    Console.WriteLine($"ASCII representation of {img.Width}x{img.Height} image:");
                    Console.WriteLine($"Original dimensions: {img.Width}x{img.Height}");
                    Bitmap resizedImage = ResizeImage(img, 100, 100);
                    Console.WriteLine($"Resized dimensions: {resizedImage.Width}x{resizedImage.Height}");

                    Bitmap grayscaleImage = ConvertToGrayscale(resizedImage);
                    DisplayImageAsASCII(grayscaleImage);

                }
            }

            {

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("***********************************************");
                Console.WriteLine("Welcome to the Cybersecurity Awareness Chatbot!");
                Console.WriteLine("***********************************************");

                Console.ResetColor();
                Console.Write("Before we start, what's your name? ");
                userName = Console.ReadLine();


                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n****************************");
                Console.WriteLine($"*   Welcome, {userName}!   *");
                Console.WriteLine($"****************************\n");

                Console.ResetColor();
                Console.WriteLine($"Nice to meet you, {userName}! Ask me anything about cybersecurity.");
                Console.ReadKey();
            }

            while (true)
            {
                Console.Write("\nYou: ");
                string input = Console.ReadLine()?.ToLowerInvariant().Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Chatbot: Please enter something so I can help you.");
                    continue;
                }

                if (input.Contains("bye") || input.Contains("exit"))
                {
                    Console.WriteLine($"Chatbot: Goodbye, {userName}! Stay safe online.");
                    break;
                }

                if (HandleEmotions(input)) continue;

                bool keywordRecognized = false;
                foreach (var keyword in keywordResponses.Keys)
                {
                    if (Regex.IsMatch(input, $@"\b{Regex.Escape(keyword)}\b"))
                    {
                        keywordRecognized = true;
                        favouriteTopic = keyword;
                        Console.WriteLine($"Chatbot: {GetRandomResponse(keywordResponses[keyword])}");
                        break;
                    }
                }

                if (!keywordRecognized)
                {
                    if (!string.IsNullOrEmpty(favouriteTopic) && input.Contains("more"))
                    {
                        Console.WriteLine($"Chatbot: Here's more on {favouriteTopic}: {GetRandomResponse(keywordResponses[favouriteTopic])}");
                    }
                    else
                    {
                        Console.WriteLine("Chatbot: I'm not sure I understand. Can you rephrase?");
                    }
                }
            }

            
            Console.ReadKey();
         }

            static Bitmap ConvertToGrayscale(Bitmap original)
            {
                Bitmap grayscale = new Bitmap(original.Width, original.Height);

                for (int x = 0; x < original.Width; x++)
                {
                    for (int y = 0; y < original.Height; y++)
                    {
                        Color pixelColor = original.GetPixel(x, y);
                        int grayValue = (int)(pixelColor.R * 0.3 + pixelColor.G * 0.59 + pixelColor.B * 0.11);
                        Color grayColor = Color.FromArgb(grayValue, grayValue, grayValue);
                        grayscale.SetPixel(x, y, grayColor);
                    }
                }
                return grayscale;

            }

            static Bitmap ResizeImage(Bitmap original, int width, int height)
            {
                Bitmap resized = new Bitmap(width, height);
                using (Graphics g = Graphics.FromImage(resized))
                {
                    g.DrawImage(original, 0, 0, width, height);
                }
                return resized;
            }

            static void DisplayImageAsASCII(Bitmap img)
            {
                string asciiChars = "@%#*+=-: ";

                for (int y = 0; y < img.Height; y += 2)
                {
                    for (int x = 0; x < img.Width; x++)
                    {
                        Color pixel = img.GetPixel(x, y);
                        int grayValue = (int)(pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
                        char asciiChar = asciiChars[grayValue * (asciiChars.Length - 1) / 255];
                        Console.Write(asciiChar);
                    }
                    Console.WriteLine();
                }
            }
        

        


       

        static string GetRandomResponse(List<string> responses)
        {
            return responses[rnd.Next(responses.Count)];
        }

        static bool HandleEmotions(string input)
        {
            foreach (var pair in emotionKeywords)
            {
                if (Regex.IsMatch(input, $@"\b{Regex.Escape(pair.Key)}\b"))
                {
                    Console.WriteLine($"Chatbot: {emotionResponses[pair.Value]}");
                    return true;
                }
            }
            return false;
        }

    }
}



           
