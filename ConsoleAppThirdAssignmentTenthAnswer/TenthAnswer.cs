namespace ConsoleAppThirdAssignmentTenthAnswer
{
    internal class TenthAnswer
    {
        static void Main(string[] args)
        {
            int totalRows = 4;                                   
            // number of rows needed

            for (int row = 1; row <= totalRows; row++)          
                // loop for each row
            {
                // print increasing letters
                for (char alphabet = 'A'; alphabet < 'A' + row; alphabet++)
                {
                    Console.Write(alphabet + " ");
                }

                // print decreasing letters
                for (char alphabet = (char)('A' + row - 2); alphabet >= 'A'; alphabet--)
                {
                    Console.Write(alphabet + " ");
                }

                Console.WriteLine();                             
                // move to next line
            }

            Console.ReadKey();
        }
    }

}
