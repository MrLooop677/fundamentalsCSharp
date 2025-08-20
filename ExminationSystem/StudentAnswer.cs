using ExaminationSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExminationSystem
{
    public class StudentAnswer
    {
        public Question Question { get; set; }
        public List<string> SelectedAnswers { get; set; } = new List<string>();
    }
}
