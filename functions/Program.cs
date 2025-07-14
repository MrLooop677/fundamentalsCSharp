namespace functions
{
    internal class Program
    {
        static string PrintNumbers(List<int> numbers)
        {   if(numbers.Count == 0)
            {
                return "[] - the list is empty";
            }
            
            return $"[{String.Join(" ", numbers)}]";
        }
        static string AddItemToList(int item,List<int> list) {
            bool isItemExist = false;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != item)
                {
                    continue;
                }
                else
                {
                    isItemExist = true;
                    break;
                }
            }
            if (isItemExist)
            {
                return "This item already exist in the list";
            }
            list.Add(item);
            return $"{item} added";
        }
        static string CalculateAverage(List<int> numbers)
        {
            if (numbers.Count == 0)
            {
                return "Unable to calculate the mean - no data";
            }
            double sum = 0;
            for (int i = 0; i < numbers.Count; i++)
            {
                sum += numbers[i];
            }
            double average = sum / numbers.Count;
            return $"The average of the list is {average}";
        }
        static string SmallestElement(List<int>list) {
            if (list.Count==0) {
                return "Unable to determine the smallest number - list is empty";
            }
            int smallest = list[0];
            for (int i = 0; i < list.Count; i++)
            {
                if (smallest <= list[i]) {
                    continue;
                }
                else
                {
                    smallest = list[i];
                }
            }
            return $"The smallest number in the list is {smallest}";
        } 
        static string LargestElement(List<int>list) {
            if (list.Count==0) {
                return "Unable to determine the largest number - list is empty";
            }
            int maxNum = list[0];
            for (int i = 0; i < list.Count; i++)
            {
                if (maxNum >= list[i]) {
                    continue;
                }
                else
                {
                    maxNum = list[i];
                }
            }
            return $"The largest number is {maxNum}";
        }
        static string SearchElement(int item, List<int> list)
        {
            if (list.Count == 0)
            {
                return "Unable to search - list is empty";
            }
            List<int> indexes= new List<int>();
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == item)
                {
                    indexes.Add(i);
                }
            }
            return indexes.Count !=0? $"this item is exist in indexes [{string.Join(" ",indexes)}]": "is not found in the list";
        }
       static string ClearList(List<int> list)
        {
            if (list.Count == 0)
            {
                return "The list is already empty";
            }
            else
            {
                list.Clear();
                return "The list has been cleared";
            }
        }
        static string SortList(List<int> list)
        {
            if (list.Count == 0)
            {
                return "Unable to sort - list is empty";
            }

            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (list[j] > list[j + 1])
                    {
                        int temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }

            return $"The list has been sorted: [{string.Join(" ", list)}]";
        }
        static bool checkInpUserut(char inputUser, List<int> numbers)
        {
            switch (inputUser)
            {
                case 'p':
                    Console.WriteLine(PrintNumbers(numbers));
                    break;

                case 'a':
                    Console.Write("Enter the number you want to add: ");
                    int item = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(AddItemToList(item, numbers));
                    break;

                case 'm':
                    Console.WriteLine(CalculateAverage(numbers));
                    break;

                case 's':
                    Console.WriteLine(SmallestElement(numbers));
                    break;

                case 'l':
                    Console.WriteLine(LargestElement(numbers));
                    break;

                case 'c':
                    Console.WriteLine(ClearList(numbers));
                    break;

                case 'f':
                    Console.Write("Enter the number to search for: ");
                    int searchItem = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine(SearchElement(searchItem, numbers));
                    break;
                case 'o':
                    Console.WriteLine(SortList(numbers));
                    break;

                case 'q':
                    Console.WriteLine("Goodbye");
                    return true;

                default:
                    Console.WriteLine("Invalid input. Try again.");
                    break;
            }

            return false;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("p → Print list");
            Console.WriteLine("a → Add item");
            Console.WriteLine("m → Calculate average");
            Console.WriteLine("s → Smallest number");
            Console.WriteLine("l → Largest number");
            Console.WriteLine("c → Clear list");
            Console.WriteLine("f → Search item");
            Console.WriteLine("q → Quit");
            Console.WriteLine("o → Sort the list");
            List<int> numbers = new List<int> { };
            while (true)
            {
                Console.WriteLine("\nEnter a character to perform an operation:");

                Console.Write("Your choice: ");

                char inputUser = Char.ToLower(Convert.ToChar(Console.ReadLine().Trim()));

                if (checkInpUserut(inputUser, numbers))
                    break;
            }

        }


    }
}
