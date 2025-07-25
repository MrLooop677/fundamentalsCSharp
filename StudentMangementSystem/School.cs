using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentMangementSystem
{
    internal class School
    {
     

        public List<Student> students { get; private set; }
        public List<Instructor> instructors { get; private set; }
        public List<Course> courses { get; private set; }
        public School()
        {
            this.students = new List<Student>();
            this.instructors = new List<Instructor>();
            this.courses = new List<Course>();
        }
        #region add student
        public bool AddStudent(Student student) {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].studentId==student.studentId) {
                    return false;
                }
            }
            students.Add(student);
            return true;
        }
        #endregion

        #region add Corse
        public bool AddCourse(Course course) {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == course.courseId) {
                    return false;
                }
            }
            courses.Add(course);
            return true;
        }
        #endregion    #region add Corse

        #region add Instructor
        public bool AddInstructor(Instructor instructor) {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].instructorId == instructor.instructorId) {
                    return false;
                }
            }
            instructors.Add(instructor);
            return true;
        }
        #endregion

        #region FindStudent
        public Student FindStudent(string studentId) {
            for (int i = 0; i <students.Count; i++)
            {
                if (students[i].studentId == studentId)
                {
                    return students[i];
                }
               
            }
            return null;
        }
        #endregion    #region FindStudent

        #region findCourse
        public Course FindCourse(string courseId) {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId == courseId)
                {
                    return courses[i];
                }
               
            }
            return null;
        }
        #endregion  #region findCourse

        #region findInstractor
        public Instructor FindInstractor(string instructorId) {
            for (int i = 0; i < instructors.Count; i++)
            {
                if (instructors[i].instructorId == instructorId)
                {
                    return instructors[i];
                }
               
            }
            return null;
        }
        #endregion

        #region EnrollStudentInCourse
        public bool EnrollStudentInCourse(string studentId,string courseId)
        {
            bool status = false;
          Course course= FindCourse(courseId);
          Student student = FindStudent(studentId);
            if (course !=null &&student!=null) {
               return  student.Enroll(course);              
            }
            return false;
           
        }
        #endregion

        #region checkstudent enroll in course
        public bool IsStuentEnroledInSpeciifcCourse(string studentId,string courseId) {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student !=null && course !=null) {

                for (int i = 0; i < student.courses.Count; i++)
                {
                    if (student.courses[i].courseId == courseId) return true;
                }
               
            }
            return false;
        }
        #endregion

        #region ReturnInstractorNameWithCourseName
        public string ReturnInstractorNameWithCourseName(string courseTitle) {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].title.ToLower() == courseTitle.ToLower())
                {
                    return $"instructor name is {courses[i].instructor.name} and course title is {courses[i].title}";
                }
            }
            return "";
        }
        #endregion

        #region FindStudentByNameOrId
        public Student FindStudentByNameOrId(string input)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].studentId.ToString() == input ||
                    students[i].name.ToLower()==input.ToLower())
                {
                    return students[i];
                }
            }
            return null;
        }
        #endregion

        #region FindCourseByNameOrId
        public Course FindCourseByNameOrId(string input)
        {
            for (int i = 0; i < courses.Count; i++)
            {
                if (courses[i].courseId.ToString() == input ||
                    courses[i].title.ToLower()==input.ToLower())
                {
                    return courses[i];
                }
            }
            return null;
        }
        #endregion

    }
}
