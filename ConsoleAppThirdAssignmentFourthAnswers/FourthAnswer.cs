namespace ConsoleAppThirdAssignmentFourthAnswers
{
    internal class FourthAnswer
    {
        static void Main(string[] args)
        
        {
        
            Console.WriteLine("Enter the number");
            int number = int.Parse(Console.ReadLine());

            // Assume number is prime initially
            bool isPrime = true;

            // Prime numbers must be greater than 1
            if (number <= 1)
            {
                isPrime = false;   
                // Numbers 0, 1, negative numbers are NOT prime
            }
            else
            {
                // Start checking divisibility from 2 up to number - 1
                for (int i = 2; i < number; i++)
                {
                    // If number divides evenly by i, it is NOT prime
                    if (number % i == 0)
                    {
                        isPrime = false; 
                        break;          
                    }
                }
            }

            // Print Result
            if (isPrime)
                Console.WriteLine("It is a Prime Number");
            else
                Console.WriteLine("It is NOT a Prime Number");
        }
    }
}
