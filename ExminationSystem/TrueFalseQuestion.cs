using System.Reflection.Emit;

namespace ExaminationSystem
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string body, int marks, string level, string correctAnswer)
        {
            Body = body;
            Marks = marks;
            Level = level;
            Choices.Add("True");
            Choices.Add("False");
            CorrectAnswers.Add(correctAnswer);
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Body} (Marks: {Marks}, Level: {Level})");
            Console.WriteLine("1- True\n2- False");
        }
    }
}
    

