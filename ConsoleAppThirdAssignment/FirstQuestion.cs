namespace ConsoleAppThirdAssignment
{
    internal class FirstQuestion
    {
        static void Main(string[] args)
        {
            int n, sum = 0; 
            // declare variables

            Console.WriteLine("Enter the number of terms:");
            n = Convert.ToInt32(Console.ReadLine()); 
            // read input

            Console.WriteLine("Square of natural numbers:");

            for (int i = 1; i <= n; i++) 
                // loop from 1 to n
            {
                int square = i * i; 
                // calculate square
                Console.WriteLine(square); 
                // display square
                sum = sum + square; 
                // add to sum
            }

            Console.WriteLine("Sum of square natural numbers: " + sum);
            // print total sum
            Console.ReadKey();         }
    }
}






