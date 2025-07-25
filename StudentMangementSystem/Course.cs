using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMangementSystem
{
    internal class Course
    {


        public string courseId { get; set; }
        public string title { get;private set; }
        public Instructor instructor { get;private set; }
        public Course( string title, Instructor instructor)
        {
            this.courseId = Convert.ToString(Guid.NewGuid()).Substring(0, 10); ;
            this.title = title;
            this.instructor = instructor;
        }
        public String PrintDetails()
        {
            return $"details for this course title is {this.title} and instructor name is {this.instructor.name} ";
        }
    }
}
