namespace ConsoleAppThirdAssignmentSeventhAnswer
{
    internal class SeventhAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number: ");
            int originalNumber = int.Parse(Console.ReadLine());    
            // read number

            int temporaryNumber = originalNumber;
            int reversedNumber = 0;

            while (temporaryNumber > 0)                            
                // reverse number logic
            {
                int lastDigit = temporaryNumber % 10;             
                // take last digit
                reversedNumber = reversedNumber * 10 + lastDigit;  
                // build reversed number
                temporaryNumber = temporaryNumber / 10;            
                // remove last digit
            }

            if (reversedNumber == originalNumber)
                Console.WriteLine("Palindrome Number");            
            // both same → palindrome
            else
                Console.WriteLine("Not Palindrome");              
            // not same → not palindrome

            Console.ReadKey();
        }
    }

}
