using ExaminationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ExminationSystem
{
    public class MultiChooseQuestion : Question
    {
        public MultiChooseQuestion(string body, int marks, string level, List<string> choices, List<string> correctAnswers)
        {
            Body = body;
            Marks = marks;
            Level = level;
            Choices = choices;
            CorrectAnswers = correctAnswers;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Body} (Marks: {Marks}, Level: {Level})");
            for (int i = 0; i < Choices.Count; i++)
            {
                Console.WriteLine($"{i + 1}- {Choices[i]}");
            }
            Console.WriteLine("Note: You can choose multiple answers (comma separated).");
        }
    }
}
