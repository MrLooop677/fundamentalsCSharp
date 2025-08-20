namespace ExaminationSystem
{
    public abstract class Question
    {
        public string Body { get; set; }
        public int Marks { get; set; }
        public string Level { get; set; }
        public List<string> Choices { get; set; } = new List<string>();
        public List<string> CorrectAnswers { get; set; } = new List<string>();

        public abstract void ShowQuestion();
    }
}
