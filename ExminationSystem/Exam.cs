using ExminationSystem;
using System;
using System.Collections.Generic;

namespace ExaminationSystem
{
    public class Exam
    {
        private QuestionBank _bank;
        private int _totalMarks = 0;
        private int _studentMarks = 0;

        public Exam(QuestionBank bank)
        {
            _bank = bank;
        }

        public void Start()
        {
            Console.WriteLine($"\nExam started. Total Questions: {_bank.Questions.Count}\n");

            foreach (var q in _bank.Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer: ");
                string input = Console.ReadLine() ?? "";

                List<string> answers = input.Contains(",")
                    ? input.Split(',').Select(a => a.Trim()).ToList()
                    : new List<string> { input };

                _totalMarks += q.Marks;

                if (q.CorrectAnswers.All(ans => answers.Contains(ans)) &&
                    answers.All(ans => q.CorrectAnswers.Contains(ans)))
                {
                    _studentMarks += q.Marks;
                }
            }

            Console.WriteLine($"\nExam Finished! Your Score: {_studentMarks}/{_totalMarks}");
        }
    }
}
