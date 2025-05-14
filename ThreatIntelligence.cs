using System;
using System.Drawing;

namespace POEPART1
{
    internal class ThreatIntelligence
    {
        public ThreatIntelligence()
        {
            DisplayThreatIntelligenceImage();
            StartThreatIntelligenceChatbot();
        }

        public void DisplayThreatIntelligenceImage()
        {
            string[] imagePaths = { "Treat Intelligence.jpg" };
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
                    Console.WriteLine($"Image size: {img.Width}x{img.Height}");

                    Bitmap resized = ResizeImage(img, 110, 100);
                    Bitmap grayscaleImage = ConvertToGrayscale(resized);
                    DisplayImageAsASCII(grayscaleImage);
                }
            }
        }

        private Bitmap ResizeImage(Bitmap original, int width, int height)
        {
            Bitmap resized = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.DrawImage(original, 0, 0, width, height);
            }
            return resized;
        }

        private Bitmap ConvertToGrayscale(Bitmap original)
        {
            Bitmap grayscale = new Bitmap(original.Width, original.Height);
            for (int x = 0; x < original.Width; x++)
            {
                for (int y = 0; y < original.Height; y++)
                {
                    Color originalColor = original.GetPixel(x, y);
                    int grayScale = (int)((originalColor.R * 0.3) + (originalColor.G * 0.59) + (originalColor.B * 0.11));
                    Color newColor = Color.FromArgb(grayScale, grayScale, grayScale);
                    grayscale.SetPixel(x, y, newColor);
                }
            }
            return grayscale;
        }

        private void DisplayImageAsASCII(Bitmap img)
        {
            string asciiChars = "@%#*+=-:. ";
            int consoleWidth = Console.WindowWidth;
            double aspectRatio = 2.0;
            int adjustedWidth = (int)(img.Width / aspectRatio);

            for (int y = 0; y < img.Height; y++)
            {
                string line = "";
                for (int x = 0; x < adjustedWidth; x++)
                {
                    int originalX = (int)(x * aspectRatio);
                    if (originalX >= img.Width) continue;

                    Color pixel = img.GetPixel(originalX, y);
                    int grayValue = (int)((pixel.R * 0.3) + (pixel.G * 0.59) + (pixel.B * 0.11));
                    int index = (int)(grayValue / 255.0 * (asciiChars.Length - 1));
                    line += asciiChars[index];
                }

                int padding = (consoleWidth - line.Length) / 2;
                Console.WriteLine(new string(' ', Math.Max(0, padding)) + line);
            }
        }

        public void StartThreatIntelligenceChatbot()
        {
            const int maxMessages = 100;
            string[] userMessages = new string[maxMessages];
            string[] botResponses = new string[maxMessages];
            int messageCount = 0;

            Console.WriteLine("\nChatbot: Hi there! I'm your Threat Intelligence assistant. Type 'exit' to quit.");

            while (true)
            {
                Console.Write("You: ");
                string userInput = Console.ReadLine();

                if (userInput.ToLower() == "exit")
                {
                    Console.WriteLine("Chatbot: Goodbye!");
                    break;
                }

                userMessages[messageCount] = userInput;
                string botResponse = GenerateResponse(userInput);
                botResponses[messageCount] = botResponse;

                Console.WriteLine("Chatbot: " + botResponse);
                messageCount++;

                if (messageCount >= maxMessages)
                {
                    Console.WriteLine("Chatbot: Memory full. Clearing old messages.");
                    messageCount = 0;
                }
            }
        }

        private string GenerateResponse(string input)
        {
            if (input.Contains("what is threat intelligence", StringComparison.OrdinalIgnoreCase) || input.Contains("explain threat intelligence", StringComparison.OrdinalIgnoreCase))
                return "Threat Intelligence is the practice of collecting and using information about current and future cyber threats. It helps organizations understand, prevent, and respond to attacks.";

            if (input.Contains("indicators of compromise", StringComparison.OrdinalIgnoreCase) || input.Contains("ioc", StringComparison.OrdinalIgnoreCase))
                return "Indicators of Compromise (IoCs) are signs that a system has been breached. Examples include unusual traffic, unauthorized logins, or malicious files.";

            if (input.Contains("types of threat intelligence", StringComparison.OrdinalIgnoreCase))
                return "There are four types of threat intelligence:\n1. Strategic\n2. Tactical\n3. Operational\n4. Technical";

            if (input.Contains("osint", StringComparison.OrdinalIgnoreCase) || input.Contains("open source intelligence", StringComparison.OrdinalIgnoreCase))
                return "OSINT is data collected from publicly available sources such as social media, websites, and news. It helps identify risks without intrusive methods.";

            if (input.Contains("threat actor", StringComparison.OrdinalIgnoreCase))
                return "A threat actor is any person or group responsible for a cyberattack. This includes hackers, cybercriminals, insiders, and state-sponsored groups.";

            if (input.Contains("zero day", StringComparison.OrdinalIgnoreCase))
                return "A Zero-Day is a security flaw unknown to the software maker. Attackers exploit it before a fix is available, making it highly dangerous.";

            if (input.Contains("apt", StringComparison.OrdinalIgnoreCase) || input.Contains("advanced persistent threat", StringComparison.OrdinalIgnoreCase))
                return "An APT is a long-term targeted attack where the attacker remains hidden to steal data over time, usually backed by organizations or states.";

            if (input.Contains("kill chain", StringComparison.OrdinalIgnoreCase))
                return "The Cyber Kill Chain includes steps attackers follow: Recon, Weaponize, Deliver, Exploit, Install, Command & Control, Act. Breaking any step can stop an attack.";

            if (input.Contains("how to protect", StringComparison.OrdinalIgnoreCase) || input.Contains("stay safe", StringComparison.OrdinalIgnoreCase))
                return "To stay safe: use firewalls, antivirus, update software, train staff, and apply threat intelligence tools to detect and respond early.";

            if (input.Contains("examples of threat", StringComparison.OrdinalIgnoreCase))
                return "Examples: phishing, ransomware, malware, spyware, and data breaches.";

            if (input.Contains("importance of threat intelligence", StringComparison.OrdinalIgnoreCase))
                return "Threat Intelligence helps you prepare for, detect, and respond to attacks. It gives insight into attacker behavior and improves cybersecurity decision-making.";

            return "I'm your Threat Intelligence assistant. Ask me about IoCs, Zero-Day, APTs, OSINT, types of threat intelligence, protection strategies, and more!";
        }
    }
}
