
using System;

class Program
{
    const int MAX_GUESS = 7;
    static string GetFeedback(string targetString, string guess)
    {
        string feedback = "";
        for (int i = 0; i < 3; i++) {
            if (guess[i] == targetString[i])  {
                feedback += "+";
            }
            else if (targetString.Contains(guess[i]))   {
                feedback += "?";
            }
        }
        return feedback;
    }
    static void Main()
    {
        Random random = new Random();
        int targetNumber = random.Next(100, 1000);
        string targetString = targetNumber.ToString();
        int attempt = 0;
        string guess = "";
        string feedback = "";

        Console.WriteLine("=== CHUONG TRINH DOAN SO ===");

        while (attempt < MAX_GUESS)
        {
            Console.Write("Nhap so ban doan (100 - 999): ");
            guess = Console.ReadLine();

       
            if (guess.Length != 3 ||
                !int.TryParse(guess, out int number) ||
                number < 100 || number > 999)
            {
                Console.WriteLine("Vui long nhap so co 3 chu so!");
                continue;
            }

            attempt++;

            feedback = GetFeedback(targetString, guess);
            Console.WriteLine("Lan doan thu: " + attempt);
            Console.WriteLine("Phan hoi tu may tinh: " + feedback);
            if (feedback == "+++")
            {
                Console.WriteLine("Chuc mung! Ban da doan dung!");
                Console.WriteLine("So can doan la: " + targetNumber);
                Console.WriteLine("So lan doan: " + attempt);
                return;
            }
        }
        Console.WriteLine("Ban da het 7 lan doan!");
        Console.WriteLine("Ban thua cuoc!");
        Console.WriteLine("So can doan la: " + targetNumber);
    }
}

