namespace ConsoleAppThirdFifthAnswer
{
    internal class FifthAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter starting number: ");
            int startNumber = int.Parse(Console.ReadLine());      
            // read start value

            Console.Write("Enter ending number: ");
            int endNumber = int.Parse(Console.ReadLine());        
            // read end value

            Console.WriteLine("Prime numbers are:");

            for (int currentNumber = startNumber; currentNumber <= endNumber; currentNumber++)
            {
                if (currentNumber < 2)
                    continue;                                      
                // numbers less than 2 not prime

                bool isPrime = true;                               
                // assume number is prime

                for (int divisor = 2; divisor < currentNumber; divisor++)
                {
                    if (currentNumber % divisor == 0)             
                        // if divisible then not prime
                    {
                        isPrime = false;
                        break;
                    }
                }

                if (isPrime)
                    Console.WriteLine(currentNumber);             
                // print prime number
            }

            Console.ReadKey();
        }
    }
}
