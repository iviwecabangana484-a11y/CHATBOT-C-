using System;
using System.Drawing;

namespace POEPART1
{
    internal class NetworkSecurity
    {
        public NetworkSecurity()
        {
            DisplayNetworkSecurityImage();
            StartNetworkSecurityChatbot();
        }

        public void DisplayNetworkSecurityImage()
        {
            string[] imagePaths = { "NetworkSecurity.jpg" };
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

        public void StartNetworkSecurityChatbot()
        {
            const int maxMessages = 100;
            string[] userMessages = new string[maxMessages];
            string[] botResponses = new string[maxMessages];
            int messageCount = 0;

            Console.WriteLine("\nChatbot: Hi there! I'm your Network Security assistant. Type 'exit' to quit.");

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
            if (input.Contains("network security", StringComparison.OrdinalIgnoreCase))
                return "Network Security is the protection of computer networks from hackers, malware, and other threats using tools like firewalls, encryption, and antivirus software.";

            else if (input.Contains("firewall", StringComparison.OrdinalIgnoreCase))
                return "A firewall is a security system that monitors and controls incoming and outgoing network traffic based on security rules, acting like a gatekeeper for your network.";

            else if (input.Contains("vpn", StringComparison.OrdinalIgnoreCase))
                return "A VPN (Virtual Private Network) creates a secure tunnel between your device and the internet, encrypting your data to protect your online privacy and security.";

            else if (input.Contains("2fa", StringComparison.OrdinalIgnoreCase) || input.Contains("two-factor", StringComparison.OrdinalIgnoreCase))
                return "Two-Factor Authentication (2FA) adds a second layer of security by requiring a second piece of information in addition to your password—like a phone code or fingerprint.";

            else if (input.Contains("malware", StringComparison.OrdinalIgnoreCase))
                return "Malware refers to any malicious software like viruses, worms, or ransomware that is designed to harm, exploit, or otherwise compromise your computer or network.";

            else if (input.Contains("encryption", StringComparison.OrdinalIgnoreCase))
                return "Encryption is the process of encoding data so that only authorized parties can access it. It protects sensitive data in transit and at rest.";

            else if (input.Contains("network threats", StringComparison.OrdinalIgnoreCase) || input.Contains("cyber threats", StringComparison.OrdinalIgnoreCase))
                return "Common threats include phishing, ransomware, viruses, DDoS attacks, and unauthorized access. Stay secure by using up-to-date protection and best practices.";

            else if (input.Contains("monitoring", StringComparison.OrdinalIgnoreCase))
                return "Network monitoring involves continuously observing your network for unusual activity, performance issues, or security breaches.";

            else
                return "I specialize in Network Security. Ask me about topics like firewalls, VPNs, 2FA, encryption, malware, and network monitoring!";
        }
    }
}
