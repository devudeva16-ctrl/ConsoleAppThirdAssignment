namespace ConsoleAppThirdAssignmentNinthAnswer
{
    internal class NinthAnswer
    {
        static void Main(string[] args)
        {
            Console.Write("Enter binary number: ");
            int binaryNumber = int.Parse(Console.ReadLine());    
            // input binary number

            int decimalValue = 0;
            int placeValue = 1;                                    
            // power of 2

            for (; binaryNumber > 0; binaryNumber = binaryNumber / 10)
            {
                int lastDigit = binaryNumber % 10;                 
                // get last digit
                decimalValue += lastDigit * placeValue;            
                // add equivalent value
                placeValue *= 2;                                  
                // increase power of 2
            }

            Console.WriteLine("Decimal Value = " + decimalValue);
            Console.ReadKey();
        }
    }

}
