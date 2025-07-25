using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMangementSystem
{
    internal class Student
    {
    

        public string studentId { get;private set; }
        public string name { get;private set; }
        public int age { get;private set; }
        public List<Course> courses { get;private set; }

        public Student( string name, int age, List<Course> courses)
        {
            this.studentId = Convert.ToString(Guid.NewGuid()).Substring(0,10);
            this.name = name;
            this.age = age;
            this.courses = courses ?? new List<Course>();
        }

        public bool Enroll(Course course) {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == course.courseId)
                {
                    return false;
                }
            }
            courses.Add(course);
            return true;
        }
        public string PrintDetails() {
            return $"details for this studen name is {this.name} ,age is {this.age} and enroll on {this.courses.Count} courcses ";
        }
    }
}
