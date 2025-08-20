using ExaminationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ExminationSystem
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string body, int marks, string level, List<string> choices, string correctAnswer)
        {
            Body = body;
            Marks = marks;
            Level = level;
            Choices = choices;
            CorrectAnswers.Add(correctAnswer);
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Body} (Marks: {Marks}, Level: {Level})");
            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1}- {Choices[i]}");
            }
        }
    }
}
