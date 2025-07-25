namespace StudentMangementSystem
{
    internal class Program
    {
        static bool checkInpUserut(int inputUser, School school)
        {
            switch (inputUser)
            {
                case 1:
                    AddStudent(school);
                    break;
                case 2:
                    AddInstructor(school);
                    break;
                case 3:
                    AddCourse(school);
                    break;
                case 4:
                    EnrollStudentInCourse(school);
                    break;
                case 5:
                    ShowAllStudents(school);
                    break;
                case 6:
                    ShowAllCourses(school);
                    break;
                case 7:
                    ShowAllInstructors(school);
                    break;
                case 8:
                    SearchStudentByNameOrId(school);
                    break;
                case 9:
                    SearchCourseByNameOrId(school);
                    break;
                case 10:
                    Console.WriteLine("Goodbye");
                    return true;
                case 11:
                    CheckIfStudentEnrolled(school);
                    break;
                case 12:
                    ReturnInstructorNameByCourseTitle(school);
                    break;
                default:
                    Console.WriteLine("Invalid input. Try again.");
                    break;
            }
            return false;
        }

        static void AddStudent(School school)
        {
            Console.WriteLine("Add Student");
            Console.WriteLine("Enter name student:");
            string studentName = Console.ReadLine();
            Console.WriteLine("Enter age student:");
            int age = Convert.ToInt32(Console.ReadLine().Trim());
            List<Course> courses = new List<Course>();
            bool res = school.AddStudent(new Student(studentName, age, courses));
            Console.WriteLine($"{(res ? "Added Student Successfully" : "Failed to add student")}");
        }

        static void AddInstructor(School school)
        {
            Console.WriteLine("Add Instractor");
            Console.WriteLine("Enter name instarctor");
            string instructorName = Console.ReadLine();
            Console.WriteLine("Enter secialization instarctor");
            string specialization = Console.ReadLine();
            bool IsAddInstructor = school.AddInstructor(new Instructor(instructorName, specialization));
            Console.WriteLine($"{(IsAddInstructor ? "Added Instarctor Successfully" : "Failed to add instructor")}");
        }

        static void AddCourse(School school)
        {
            Console.WriteLine("Add Course");
            Console.WriteLine("Enter name Course");
            string courseName = Console.ReadLine();
            Console.WriteLine("Enter details for instarctor for this course");
            Console.WriteLine("Enter name instarctor");
            string instructorNameForCourse = Console.ReadLine();
            Console.WriteLine("Enter secialization instarctor");
            string specializationForInstarctorCourse = Console.ReadLine();
            bool IsAddCourse = school.AddCourse(new Course(courseName, new Instructor(instructorNameForCourse, specializationForInstarctorCourse)));
            Console.WriteLine($"{(IsAddCourse ? "Added Course Successfully" : "Failed to add Course")}");
        }

        static void EnrollStudentInCourse(School school)
        {
            Console.WriteLine("Enroll Student in Course");
            Console.WriteLine("Enter Student ID:");
            string studentId = Console.ReadLine();
            Console.WriteLine("Enter Course ID:");
            string courseId = Console.ReadLine();
            bool isEnrolled = school.EnrollStudentInCourse(studentId, courseId);
            Console.WriteLine($"{(isEnrolled ? "Enroll Course Successfully" : "Failed to Enroll Course")}");
        }

        static void ShowAllStudents(School school)
        {
            Console.WriteLine("Show All Students");
            List<Student> students = school.students;
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"id: {students[i].studentId}  -{students[i].PrintDetails()}");
            }
        }

        static void ShowAllCourses(School school)
        {
            Console.WriteLine("Show All Courses");
            List<Course> coursesList = school.courses;
            for (int i = 0; i < coursesList.Count; i++)
            {
                Console.WriteLine($"id: {coursesList[i].courseId} - {coursesList[i].PrintDetails()}");
            }
        }

        static void ShowAllInstructors(School school)
        {
            Console.WriteLine("Show All Instarctors");
            List<Instructor> instructors = school.instructors;
            for (int i = 0; i < instructors.Count; i++)
            {
                Console.WriteLine($"{instructors[i].PrintDetails()}");
            }
        }

        static void SearchStudentByNameOrId(School school)
        {
            Console.WriteLine("search about student with name or id");
            string inputSaerch = Console.ReadLine();
            Student foundStudentByNameOrId = school.FindStudentByNameOrId(inputSaerch);
            if (foundStudentByNameOrId != null)
            {
                Console.WriteLine($"Found Student: {foundStudentByNameOrId.PrintDetails()}");
            }
            else
            {
                Console.WriteLine("Student not found.");
            }
        }

        static void SearchCourseByNameOrId(School school)
        {
            Console.WriteLine("search about course with name or id");
            string inputSaerchCourse = Console.ReadLine();
            Course foundCourseByNameOrId = school.FindCourseByNameOrId(inputSaerchCourse);
            if (foundCourseByNameOrId != null)
            {
                Console.WriteLine($"Found Course: {foundCourseByNameOrId.PrintDetails()}");
            }
            else
            {
                Console.WriteLine("Course not found.");
            }
        }

        static void CheckIfStudentEnrolled(School school)
        {
            Console.WriteLine("Check if Student is Enrolled in a Course");
            Console.WriteLine("Enter CourseID");
            string courseIdToCheck = Console.ReadLine();
            Console.WriteLine("Enter StudentID");
            string studentIdToCheck = Console.ReadLine();
            Console.WriteLine(
                school.IsStuentEnroledInSpeciifcCourse(studentIdToCheck, courseIdToCheck)
                    ? "Yes, this student is enrolled in this course."
                    : "This student is not enrolled."
            );
        }

        static void ReturnInstructorNameByCourseTitle(School school)
        {
            Console.WriteLine("Get Instructor Name by Course Title");
            Console.WriteLine("Enter Course Title:");
            string courseTitle = Console.ReadLine();
            string isInstructorName = school.ReturnInstractorNameWithCourseName(courseTitle);
            if (isInstructorName != "")
            {
                Console.WriteLine(isInstructorName);
            }
            else
            {
                Console.WriteLine("Course not found or no instructor assigned.");
            }
        }

        static void Main(string[] args)
        {
            School school = new();
            Console.WriteLine("1 => Add Student");
            Console.WriteLine("2 => Add Instructor");
            Console.WriteLine("3 => Add Course");
            Console.WriteLine("4 => Enroll Student in Course");
            Console.WriteLine("5 => Show All Students");
            Console.WriteLine("6 => Show All Courses");
            Console.WriteLine("7 => Show All Instructors");
            Console.WriteLine("8 => Find Student by ID or Name");
            Console.WriteLine("9 => Find Course by ID or Name");
            Console.WriteLine("10 => Exit");
            Console.WriteLine("11 => Check if Student is Enrolled in a Course");
            Console.WriteLine("12 => Get Instructor Name by Course Title");

            while (true)
            {
                Console.WriteLine("\nEnter Number to perform an operation:");
                Console.Write("Your choice: ");
                int inputUser = Convert.ToInt32(Console.ReadLine().Trim());

                if (checkInpUserut(inputUser, school))
                    break;
            }
        }
    }
}
