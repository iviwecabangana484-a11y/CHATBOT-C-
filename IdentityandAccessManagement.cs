using System;
using System.Drawing;

namespace POEPART1
{
    internal class IdentityandAccessManagement
    {
        public IdentityandAccessManagement()
        {
            DisplayIdentityandAccessManagementImage();
            StartIAMChatbot();
        }

        public void DisplayIdentityandAccessManagementImage()
        {
            string[] imagePaths = { "IAM.jpg" };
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

        public void StartIAMChatbot()
        {
            const int maxMessages = 100;
            string[] userMessages = new string[maxMessages];
            string[] botResponses = new string[maxMessages];
            int messageCount = 0;

            Console.WriteLine("\nChatbot: Hi there! I'm your Identity and Access Management (IAM) assistant. Type 'exit' to quit.");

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
            if (input.Contains("What is IAM", StringComparison.OrdinalIgnoreCase))
                return "IAM stands for Identity and Access Management. It ensures the right individuals access the right resources at the right time.";

            if (input.Contains("What is IAM", StringComparison.OrdinalIgnoreCase))
                return "Identity and Access Management (IAM) is a framework of policies, processes, and technologies that ensure the right individuals have the appropriate access to technology resources. IAM helps organizations manage digital identities and control user access to critical information.";

            else if (input.Contains("authentication", StringComparison.OrdinalIgnoreCase))
                return "Authentication is the process of verifying the identity of a user or system. Common methods include:\n" +
                       "- Something you know (passwords)\n" +
                       "- Something you have (ID cards, OTP tokens)\n" +
                       "- Something you are (biometrics like fingerprints or facial recognition)";

            else if (input.Contains("authorization", StringComparison.OrdinalIgnoreCase))
                return "Authorization is the process of determining which resources a verified user is allowed to access and what actions they can perform. It typically follows authentication and is enforced through access control mechanisms such as permissions, roles, and policies.";

            else if (input.Contains("MFA", StringComparison.OrdinalIgnoreCase) || input.Contains("multi-factor", StringComparison.OrdinalIgnoreCase))
                return "Multi-Factor Authentication (MFA) is a security enhancement that requires users to provide two or more verification factors to gain access. This reduces the risk of unauthorized access. Examples:\n" +
                       "- Password + fingerprint\n" +
                       "- Smart card + PIN\n" +
                       "- OTP code + device-based confirmation";

            else if (input.Contains("SSO", StringComparison.OrdinalIgnoreCase) || input.Contains("Single Sign-On", StringComparison.OrdinalIgnoreCase))
                return "Single Sign-On (SSO) is an authentication process that allows a user to access multiple applications or systems with one set of login credentials. It enhances user convenience and reduces password fatigue, while improving security by centralizing login management.";

            else if (input.Contains("RBAC", StringComparison.OrdinalIgnoreCase) || input.Contains("role-based", StringComparison.OrdinalIgnoreCase))
                return "Role-Based Access Control (RBAC) is a method for regulating access to systems or data based on a user’s role within an organization. Access rights are granted according to roles rather than individual users, promoting consistent and secure permissions management.";

            else if (input.Contains("identity lifecycle", StringComparison.OrdinalIgnoreCase))
                return "Identity lifecycle management refers to the processes used to manage user identities from creation to deletion. Key phases include:\n" +
                       "- Onboarding (account creation)\n" +
                       "- Role changes (updating permissions)\n" +
                       "- Offboarding (revoking access and deactivating accounts)";

            else if (input.Contains("provisioning", StringComparison.OrdinalIgnoreCase))
                return "Provisioning is the process of creating and configuring user accounts, roles, and permissions. Automated provisioning tools help streamline this process by ensuring new employees receive the right access quickly and securely.";

            else if (input.Contains("deprovisioning", StringComparison.OrdinalIgnoreCase))
                return "Deprovisioning is the removal of user access when it's no longer needed—such as when an employee leaves the company. It helps prevent security breaches from unused or orphaned accounts.";

            else if (input.Contains("IAM best practices", StringComparison.OrdinalIgnoreCase))
                return "IAM Best Practices:\n" +
                       "- Use strong, unique passwords and enforce password policies\n" +
                       "- Implement Multi-Factor Authentication (MFA)\n" +
                       "- Apply the principle of least privilege (users only get the access they need)\n" +
                       "- Use Role-Based Access Control (RBAC)\n" +
                       "- Conduct regular access reviews and audits\n" +
                       "- Automate provisioning and deprovisioning\n" +
                       "- Monitor and log access to detect suspicious behavior";

            else if (input.Contains("zero trust", StringComparison.OrdinalIgnoreCase))
                return "Zero Trust is a security model that assumes no user or system is trustworthy by default—even inside the network. Access is granted based on continuous verification and least privilege. It often includes:\n" +
                       "- Strict identity verification\n" +
                       "- Device posture checks\n" +
                       "- Monitoring and analytics";

            else
                return "I specialize in Identity and Access Management (IAM). You can ask me about topics like MFA, SSO, RBAC, identity lifecycle, provisioning, Zero Trust, and more!";


        }
    }
}
