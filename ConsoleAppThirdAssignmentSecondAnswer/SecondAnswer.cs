using System.Reflection.Metadata;

namespace ConsoleAppThirdAssignmentSecondAnswer
{
    internal class SecondAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("\n enter the limit:");
            int limit = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= limit; i++)
            {
                // Print spaces
                for (int space = 1; space <= limit - i; space++)
                {
                    Console.Write(" ");
                }
                for (int star = 1; star <= 2 * i - 1; star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            for (int i = limit - 1; i >= 1; i--)
            {

                for (int space=1; space<=limit-i; space++)
                {
                    Console.Write(" ");
                }
                for (int star=1;star<=2*i-1;star++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();

            }
            Console.WriteLine("enter any key to exit");
            Console.ReadKey();



        }
    }
}
