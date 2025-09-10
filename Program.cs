using System;



namespace GameWith
{
    class Program
    {
        static
        static void Main(string[] args)
        {
            Console.Write("Enter ROCK, PAPER, or SCISSORS: ");
            String? PLayer = Console.ReadLine();
            PLayer = PLayer?.ToUpper();



            Random random = new Random();

            int computer = random.Next(1, 3);

            if (computer == 1)
            {
                Console.Write("Computer: ROCK");
            }
            else if (computer == 2)
            {
                Console.Write("Computer: PAPER");
            }
            else
            {
                Console.Write("Computer: SCISSORS");
            }
                
                


        }
    }
}
