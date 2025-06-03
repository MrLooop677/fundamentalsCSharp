using System.Text;

namespace cSharpFundamental.consoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            Student student = new Student("eslam","0151535","miya");
            Animal animal = new Animal { Name="Saif"};
            //Console.WriteLine("enter name");
            //student.Name = Console.ReadLine();
            //Console.WriteLine("enter phone");
            //student.Phone = Console.ReadLine(); 
            //Console.WriteLine("enter Adress");
            //student.Address = Console.ReadLine();
            Student[] listOfStudent = new Student[10];
            student.Age = "156";
            listOfStudent[0] = student;
            Console.WriteLine("res "+ listOfStudent[0].Age);
            Console.WriteLine("Animal Class "+animal.Name);
            //StringBuilder sb=new StringBuilder(32);
            //sb.AppendLine("eslam");
            //sb.AppendLine("mahmoud");
            //sb.AppendLine("ali");
            //Console.WriteLine(sb.ToString());
            //string formating
            //double salary =10000;
            //string fullName = "{0} Mahmoud{1,4} and my salary{2:c2}";

            //Console.WriteLine(string.Format(fullName, "eslam", "Ali", salary));
            //Console.Write("Enter number seprate by coma");
            //string numbers=Console.ReadLine();
            //string[] numOfArray = numbers.Split(",");
            //int sum = 0;
            //double average = 0;
            //foreach (string item in numOfArray)
            //{
            //    sum += int.Parse(item);
            //}
            //average = sum / numOfArray.Length;

            //Console.WriteLine("the average"+average);
            //string convertToSrting = string.Join(" ",numOfArray);
            //Console.WriteLine("convert to string from array "+convertToSrting);
            //string name = "eslam";
            //string nextName = name;
            //name = "mahmoud";
            //Console.WriteLine(nextName);
            //int cv = 3;
            // impleced casting
            //double bn = cv;
            //double d1 = 21.25;
            // expleced casting
            //int nm =(int) d1;
            //string[] names = { "eslam","mahmoud","ali" };
            //int[] age = {3,2,1};
            //int[] shallowCopyArr = new int[3];
            //Array.Sort(age);
            //Array.Copy(age, shallowCopyArr, age.Length);
            //for (int i=0;i< shallowCopyArr.Length;i++) { 

            //Console.WriteLine($"shallow copy after sort index {i} => value {shallowCopyArr[i]}");
            //}
            //int[] numbers = new int[5];
            //Console.WriteLine("Please Enter 5 Numbers:");
            //for (int i=0;i<numbers.Length;i++)
            //{
            //    numbers[i]=int.Parse(Console.ReadLine());
            //}
            //Array.Sort(numbers);
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine($"Number Is => {numbers[i]} and type is => {(numbers[i] % 2 == 0 && numbers[i] != 0 ? "is Even" : "is Odd")}");
            //}
            //int sum = 0;
            //Console.WriteLine("Enter Size Array:");
            //int sizeArr = int.Parse(Console.ReadLine());
            //int[] numbers = new int[sizeArr];
            //int[] reverseNumbers = new int[sizeArr];
            //Console.WriteLine("Enter numbers");
            //for (int i=0;i<numbers.Length;i++) {
            //    numbers[i] = int.Parse(Console.ReadLine());

            //}
            //Array.Reverse(numbers);
            //for (int j = 0; j < numbers.Length; j++)
            //{
            //    reverseNumbers[j] = numbers[numbers.Length - 1 - j];

            //}

            //Console.WriteLine("reverse array");
            //foreach (int el in reverseNumbers) { 
            //    Console.WriteLine("element"+el);
            //    sum += el;
            //}
            //int average = sum / numbers.Length;
            //Console.WriteLine("average" + average);
            //double res= calculateAverage([1,2,3]);
            // Console.WriteLine("calculateAverage result "+res);
            //    Console.WriteLine("Enter size array");
            //    int sizeArray = int.Parse(Console.ReadLine());
            //    int[] numbres = new int[sizeArray];
            //    Console.WriteLine("Enters Numbers");
            //    for (int i = 0; i <numbres.Length; i++)
            //    {
            //        int value=int.Parse(Console.ReadLine());
            //        numbres[i] = value;
            //    }
            //    int smallestNumber = numbres[0];
            //    int greatestNumber = numbres[0];

            //    for (int i = 0; i < numbres.Length; i++)
            //    {
            //        smallestNumber = smallestNumber < numbres[i] ? smallestNumber : numbres[i];
            //        greatestNumber = greatestNumber > numbres[i] ? greatestNumber : numbres[i];
            //    }
            //    Console.WriteLine("smallest number "+smallestNumber);
            //    Console.WriteLine("greatest number "+ greatestNumber);
            //}
            //Console.WriteLine("Enter word");
            //string word = Console.ReadLine();
            //bool isBlondrom = true;
            //char [] arrSTring = word.Trim().ToLower().ToCharArray();
            //for (int i = 0; i < arrSTring.Length/2; i++)
            //{
            //    if (arrSTring[i] != arrSTring[arrSTring.Length - 1 - i])
            //    {
            //        isBlondrom = false;
            //        break;
            //    }
            //}
            //Console.WriteLine($"is Blendrom {(isBlondrom?"yes this Blendrom":" not Blendrom")}");
            /// <summary>
            /// calculats average for array
            /// </summary>
            /// <param name="numbers">its aarray contain on numbers</param>
            /// <param name="name">is optional</param>
            /// <param name="print">is optional</param>
            /// <returns> return avarage and type is douple</returns>
            //static double calculateAverage(int[] numbers,string name="eslam",bool print=false)
            //{
            //    int sum = 0;
            //    double average = 0;
            //    foreach (int el in numbers) {
            //        sum += el;
            //    }0
            //    average = sum / numbers.Length;
            //    if (print) {
            //        Console.WriteLine("print");
            //    }  if (name !="") {
            //        Console.WriteLine("name "+ name);
            //    }
            //    return average;
            //}
        }
    }
}
