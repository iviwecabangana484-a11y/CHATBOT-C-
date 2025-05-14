using System;
using System.Drawing;

namespace POEPART1
{
    internal class ApplicationSecurity
    {
        public ApplicationSecurity()
        {
            DisplayApplicationSecurityImage();
            StartApplicationSecurityChatbot();
        }

        public void DisplayApplicationSecurityImage()
        {
            string[] imagePaths = { "Application Security.jpg" };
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

        public void StartApplicationSecurityChatbot()
        {
            const int maxMessages = 100;
            string[] userMessages = new string[maxMessages];
            string[] botResponses = new string[maxMessages];
            int messageCount = 0;

            Console.WriteLine("\nChatbot: Hi there! I'm your Application Security assistant. Type 'exit' to quit.");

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
            input = input.ToLower();

            if (input.Contains("what is application security") || input.Contains("explain app security") || input.Contains("about application security"))
                return "Application Security is all about making apps safe from cyber threats. It includes tools, practices, and processes used to protect apps during development and after they're released.";

            else if (input.Contains("why is application security important") || input.Contains("why care about app security") || input.Contains("importance of app security"))
                return "Apps often hold sensitive data. Without proper security, hackers could access or damage that data. Good security builds trust and avoids legal or financial trouble.";

            else if (input.Contains("common app security risks") || input.Contains("types of app security problems") || input.Contains("what can go wrong in app security"))
                return "Common risks include:\n- SQL Injection\n- Cross-Site Scripting (XSS)\n- Broken Authentication\n- Insecure APIs\n- Poor input validation";

            else if (input.Contains("how to make apps secure") || input.Contains("how to protect app") || input.Contains("steps to secure app"))
                return "To secure an app:\n- Validate all input\n- Use HTTPS\n- Hash passwords\n- Apply patches\n- Test using SAST/DAST tools\n- Follow secure coding standards";

            else if (input.Contains("what is secure coding") || input.Contains("secure development") || input.Contains("coding safely"))
                return "Secure coding is writing code to reduce vulnerabilities. Practices include:\n- Avoid hardcoded passwords\n- Validate inputs\n- Handle errors safely";

            else if (input.Contains("what is penetration testing") || input.Contains("what is pen testing") || input.Contains("testing for security"))
                return "Penetration testing simulates real cyber attacks to find vulnerabilities before attackers do. It's a key part of an app's security audit.";

            else if (input.Contains("what are security tools") || input.Contains("tools for app security") || input.Contains("security scanners"))
                return "Common tools include:\n- SAST\n- DAST\n- OWASP ZAP\n- Burp Suite\n- Dependency scanners";

            else if (input.Contains("what is owasp") || input.Contains("owasp top 10") || input.Contains("owasp risks"))
                return "OWASP is a global non-profit focused on app security. Their Top 10 is a list of the most critical web app security risks.";

            else if (input.Contains("how do hackers attack apps") || input.Contains("how apps get hacked") || input.Contains("ways apps are attacked"))
                return "Hackers exploit weak logins, inject code, use stolen credentials, or abuse APIs. Patch often and follow secure coding to stay safe.";

            else if (input.Contains("how to stay safe when using apps") || input.Contains("protect myself in apps") || input.Contains("safe app usage"))
                return "Use strong passwords, enable 2FA, avoid shady links, limit app permissions, and keep apps updated.";

            else
                return "I can help with questions about Application Security! Try asking me things like:\n- What is app security?\n- What are OWASP Top 10 risks?\n- How to secure your app?";
        }
    }
}
