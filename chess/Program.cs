namespace chess
{
    using System;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    public class ChessValidator
    {
        // Validation method (Equivalence Partition logic)
        public static bool IsValidPosition(int row, int column)
        {
            return (row >= 1 && row <= 8) && (column >= 1 && column <= 8);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Chess Board Validator ===\n");

            // 1. Run predefined test cases
            RunTestCases();

            Console.WriteLine("\n=== User Input Test ===");

            // 2. Allow user input
            Console.Write("Enter row (1-8): ");
            int row = int.Parse(Console.ReadLine());

            Console.Write("Enter column (1-8): ");
            int col = int.Parse(Console.ReadLine());

            // 3. Validate input
            bool isValid = ChessValidator.IsValidPosition(row, col);

            Console.WriteLine(isValid ? "Valid position" : "Invalid position");
        }

        static void RunTestCases()
        {
            Console.WriteLine("Running Test Cases...\n");

            Test(1, 1);   // Boundary (min)
            Test(8, 8);   // Boundary (max)
            Test(0, 5);   // Row below
            Test(9, 5);   // Row above
            Test(5, 0);   // Column below
            Test(5, 9);   // Column above
            Test(4, 5);   // Valid middle
        }

        static void Test(int row, int col)
        {
            bool result = ChessValidator.IsValidPosition(row, col);
            Console.WriteLine($"Row: {row}, Col: {col} => {(result ? "Valid" : "Invalid")}");
        }
    }
}
