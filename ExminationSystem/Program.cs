using ExminationSystem;
using System;

namespace ExaminationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            QuestionBank bank = new QuestionBank();

            while (true)
            {
                Console.WriteLine("\nSelect Mode: \n1- Doctor \n2- Student \n3- Exit");
                string mode = Console.ReadLine();

                if (mode == "1")
                {
                    Console.Write("How many questions do you want to add? ");
                    int count = int.Parse(Console.ReadLine());

                    for (int i = 0; i < count; i++)
                    {
                        Console.WriteLine("\nSelect Question Type: \n1- True/False \n2- Multi-Choose \n3- Choose One");
                        string type = Console.ReadLine();

                        Console.Write("Enter Level (Easy/Medium/Hard): ");
                        string level = Console.ReadLine();

                        Console.Write("Enter Question Body: ");
                        string body = Console.ReadLine();

                        Console.Write("Enter Marks: ");
                        int marks = int.Parse(Console.ReadLine());

                        if (type == "1")
                        {
                            Console.Write("Enter Correct Answer (True/False): ");
                            string correct = Console.ReadLine();
                            bank.AddQuestion(new TrueFalseQuestion(body, marks, level, correct));
                        }
                        else if (type == "2")
                        {
                            List<string> choices = new List<string>();
                            for (int j = 0; j < 4; j++)
                            {
                                Console.Write($"Enter choice {j + 1}: ");
                                choices.Add(Console.ReadLine());
                            }

                            Console.Write("Enter correct answers (comma separated): ");
                            List<string> corrects = new List<string>(Console.ReadLine().Split(','));
                            bank.AddQuestion(new MultiChooseQuestion(body, marks, level, choices, corrects));
                        }
                        else if (type == "3")
                        {
                            List<string> choices = new List<string>();
                            for (int j = 0; j < 4; j++)
                            {
                                Console.Write($"Enter choice {j + 1}: ");
                                choices.Add(Console.ReadLine());
                            }

                            Console.Write("Enter correct answer: ");
                            string correct = Console.ReadLine();
                            bank.AddQuestion(new ChooseOneQuestion(body, marks, level, choices, correct));
                        }
                    }
                }
                else if (mode == "2")
                {
                    Exam exam = new Exam(bank);
                    exam.Start();
                }
                else if (mode == "3")
                {
                    break;
                }
            }
        }
    }
}
