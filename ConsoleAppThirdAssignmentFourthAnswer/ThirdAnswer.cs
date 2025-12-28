namespace ConsoleAppThirdAssignmentFourthAnswer
{
    internal class ThirdAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            int originalNumber = number;
            int sum = 0;

            while (number > 0)
            {
                int digit = number % 10;   
                // get last digit
                sum = sum + (digit * digit * digit); 
                // cube
                number = number / 10;      
                // remove last digit
            }

            if (sum == originalNumber)
            {
                Console.WriteLine("It is an Armstrong number");
            }
            else
            {
                Console.WriteLine("It is NOT an Armstrong number");
            }
        }
    }
}









