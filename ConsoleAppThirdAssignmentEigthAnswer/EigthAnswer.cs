namespace ConsoleAppThirdAssignmentEigthAnswer
{
    internal class EigthAnswer
    {
        static void Main(string[] args)
        {
            int totalSum = 0;                                      
            // to store total sum

            Console.WriteLine("Numbers divisible by 9 between 100 and 200:");

            for (int currentNumber = 100; currentNumber <= 200; currentNumber++)
            {
                if (currentNumber % 9 == 0)                        
                    // check divisible by 9
                {
                    Console.Write(currentNumber + " ");            
                    // print number
                    totalSum += currentNumber;                     
                    // add to sum
                }
            }

            Console.WriteLine("\nSum = " + totalSum);              
            // display sum
            Console.ReadKey();
        }
    }
}
