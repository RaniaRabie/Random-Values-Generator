using System.CodeDom.Compiler;
using System.Runtime.CompilerServices;
using System.Text;

namespace CSharpFundamentals.TrainingApps
{
    public class Program
    {
        // Make the Random instance static and reuse it. Creating new instances in a loop is inefficient and can produce non-random sequences.
        private static readonly Random random = new Random();

        private const string CapitalLetters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string SmallLetters = "abcdefghijklmnopqrstuvwxyz";
        private const string Numbers = "0123456789";
        private const string SpecialChars = "~!@#$%^&*(){}|/\\?<>[]";
        static void Main(string[] args)
        {
           
            while (true)
            {
                 Console.WriteLine("Please Select an Option");
                Console.WriteLine("[1] Generate random number\n[2] Generate random string\n[3] Exit");
                string selectedOption = Console.ReadLine();
                
                switch (selectedOption)
                {
                    case "1":
                        Console.WriteLine($"Random Number: {GenerateRandomNumber()}");
                        break;
                    case "2":
                        Console.WriteLine($"Random String: {GenerateRandomString()}");
                        break;
                    case "3":
                        return; // Exit the program
                    default:
                        Console.WriteLine("Please select a correct Option");
                        break;
                }
                Console.WriteLine("----------------------------------------------------");
            }

        }
        public static int GenerateRandomNumber()
        {
            int minValue, maxValue;
            //Validate user input
            while (true) {
                Console.Write("Min Value: ");
                if (int.TryParse(Console.ReadLine(), out minValue))
                {
                    break;
                }
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
            while (true)
            {
                Console.Write("Max Value: ");
                if (int.TryParse(Console.ReadLine(), out maxValue))
                {
                    if (maxValue > minValue)
                    {
                        break;
                    }
                    Console.WriteLine("Max value must be greater than the min value.");

                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                }
            }

            int value = random.Next(minValue, maxValue);
            return value;
        }

       
        public static string GenerateRandomString()
        {
            StringBuilder sb = new StringBuilder();
            int stringLength ;

            while (true) {
                Console.Write("Enter String Length: ");
                if (int.TryParse(Console.ReadLine(), out stringLength) && stringLength > 0)
                {
                    break;
                }
                Console.WriteLine("Invalid input. Please enter a positive number.");
            }

            var list = new List<(string name, string chars, bool isIncluded)>();
            list.Add(("Capital Letters", CapitalLetters, getYesNoAnswers("Include Capital Letters?")));
            list.Add(("Small Letters", SmallLetters, getYesNoAnswers("Include Small Letters?")));
            list.Add(("Numbers", Numbers, getYesNoAnswers("Include Numbers?")));
            list.Add(("SpecialCharacters", SpecialChars, getYesNoAnswers("Include Special Characters?")));

            StringBuilder SbBuffer = new StringBuilder();
            foreach (var item in list)
            {
                if (item.isIncluded)
                {
                    SbBuffer.Append(item.chars);
                }
            }

            string Buffer = SbBuffer.ToString();
            if (string.IsNullOrEmpty(Buffer)) {
                Console.WriteLine("You must include at least one character type. Please try again.");
                return string.Empty;
            }

            for (int i = 0; i < stringLength; i++)
            {
                int generatedIndex = random.Next(0, Buffer.Length);
                sb.Append(Buffer[generatedIndex]);
            }
            return sb.ToString();
        }
        private static bool getYesNoAnswers(string prompt)
        {
            
            while (true)
            {
                Console.Write($"{prompt} (yes/no): ");
                string answer = Console.ReadLine().ToLower();
                if (answer == "yes")
                {
                    return true;
                }
                else if (answer == "no") { 
                    return false;
                }else
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
            }
        }
    }
}
