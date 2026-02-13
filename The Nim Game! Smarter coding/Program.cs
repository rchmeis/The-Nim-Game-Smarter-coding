namespace The_Nim_Game__Smarter_coding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.Black;          //Welcome and rules
            Console.BackgroundColor = ConsoleColor.Green;
            Console.WriteLine("Welcome to The Nim Game!");
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Rules: There are 14 matches on the table.\n" +
                "You will play against the computer. You can each take up to 3 matches each turn.\n" +
                "The one who picks up the last match loses the game. Now, let's start!!\n");
            Console.ResetColor();

            int matchesLeft = 14;
            for (int rounds = 0; rounds < 8; rounds++)
            {
                while (matchesLeft > 0)
                {
                    Console.Write("How many matches will you pick up? Type 1, 2, or 3: ");
                    string answerStr = Console.ReadLine().ToLower();
                    int answerInt = Convert.ToInt32(answerStr);
                    matchesLeft = matchesLeft - answerInt;

                    if (matchesLeft <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("You lost - try again!");
                        Console.ResetColor();
                    }
                    else
                    {
                        Random random = new Random();
                        int computer = random.Next(1, 4);
                        matchesLeft = matchesLeft - computer;

                        if (matchesLeft <= 0)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Congratulations! You won!");
                            Console.ResetColor();
                        }
                        else { Console.WriteLine($"There are now {matchesLeft} matches left.\n"); }
                    }


                }
            }
        }
    }
}
