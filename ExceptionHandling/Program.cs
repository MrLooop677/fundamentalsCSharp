namespace ExceptionHandling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //try { 
            //    int[] numbers = { 1, 2, 3, 4, 5 };
            //    Console.WriteLine(numbers[10]);
            //    int x = 10;
            //    int y = 0;
            //    int result = x / y; 
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine($"An error occurred: {ex.Message}");
            //}
            //catch (IndexOutOfRangeException ex)
            //{
            //    Console.WriteLine($"Index error: {ex.Message}");
            //}
            //catch (DivideByZeroException ex)
            //{
            //    Console.WriteLine($"Division by zero error: {ex.Message}");
            //}

            //finally
            //{
            //    Console.WriteLine("Execution completed.");
            //}

            Console.WriteLine("Enetre number");
            int number = Convert.ToInt32(Console.ReadLine());
            if (number == 0)
                throw new Exception("cant Enter Zero");
        }
    }
}
