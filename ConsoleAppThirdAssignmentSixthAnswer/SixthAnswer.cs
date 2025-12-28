namespace ConsoleAppThirdAssignmentSixthAnswer
{
    internal class SixthAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of terms: ");
            int totalTerms = int.Parse(Console.ReadLine());
            // read total terms

            int firstValue = 0;
            int secondValue = 1;

            Console.Write(firstValue + " " + secondValue + " ");
            // print first two values

            for (int termCounter = 3; termCounter <= totalTerms; termCounter++)
            {
                int nextValue = firstValue + secondValue;
                // calculate next value
                Console.Write(nextValue + " ");

                firstValue = secondValue;
                // update first number
                secondValue = nextValue;
                // update second number
            }

            Console.ReadKey();
        }
    }
}