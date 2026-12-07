namespace CollegeManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            #region CREATE INSTRUCTORS
            Instructor instructor1 = new Instructor(101, "Ahmed Hassan", 45, 3000);
            Instructor instructor2 = new Instructor(102, "Mohamed Ali", 50, 3500);
            Instructor instructor3 = new Instructor(103, "Omar Khaled", 42, 4000);
            #endregion

            #region  CREATE TEACHING ASSISTANTS 
            TeachingAssistant ta1 = new TeachingAssistant(201, "Ali Mahmoud", 28, 2000);
            TeachingAssistant ta2 = new TeachingAssistant(202, "Hassan Adel", 26, 3000);
            TeachingAssistant ta3 = new TeachingAssistant(203, "Youssef Samir", 27, 2000);
            TeachingAssistant ta4 = new TeachingAssistant(204, "Mostafa Ahmed", 25, 1000);
            #endregion

            #region CREATE COURSES
            Course course1 = new Course("Programming", "CS101", 3, instructor1);
            Course course2 = new Course("Mathematics", "CS102", 2, instructor2);
            Course course3 = new Course("Database", "CS103", 3, instructor3);
            Course course4 = new Course("OOP", "CS104", 3, instructor1);
            Course course5 = new Course("Data Structures", "CS105", 2, instructor2);
            #endregion

            #region Assign Courses
            instructor1.AssignCourse(course1);
            instructor2.AssignCourse(course2);
            instructor3.AssignCourse(course3);
            instructor1.AssignCourse(course4);
            instructor3.AssignCourse(course5);

            Console.WriteLine();

            ta1.AssignCourse(course1);
            ta2.AssignCourse(course2);
            ta3.AssignCourse(course3);
            ta4.AssignCourse(course4);
            
            #endregion

            #region CREATE STUDENTS
            Student student1 = new Student(1, "Ahmed", 19, 1);
            Student student2 = new Student(2, "Omar", 20, 2);
            Student student3 = new Student(3, "Ali", 19, 1);
            Student student4 = new Student(4, "Mohamed", 21, 3);
            Student student5 = new Student(5, "Youssef", 20, 2);
            Student student6 = new Student(6, "Khaled", 22, 4);
            Student student7 = new Student(7, "Mostafa", 19, 1);
            Student student8 = new Student(8, "Mahmoud", 21, 3);
            Student student9 = new Student(9, "Hassan", 20, 2);
            Student student10 = new Student(10, "Ibrahim", 22, 4);
            #endregion

            #region COURSE REGISTRATION
            student1.RegisterCourse(course1);
            student1.RegisterCourse(course2);
            student1.RegisterCourse(course3);

            student2.RegisterCourse(course1);
            student2.RegisterCourse(course4);

            student3.RegisterCourse(course2);
            student3.RegisterCourse(course5);

            student4.RegisterCourse(course1);
            student4.RegisterCourse(course3);

            student5.RegisterCourse(course3);
            student5.RegisterCourse(course4);

            student6.RegisterCourse(course2);
            student6.RegisterCourse(course5);

            student7.RegisterCourse(course1);
            student7.RegisterCourse(course5);

            student8.RegisterCourse(course2);
            student8.RegisterCourse(course3);

            student9.RegisterCourse(course4);
            student9.RegisterCourse(course5);

            student10.RegisterCourse(course1);
            student10.RegisterCourse(course2);

            #endregion

            #region TEST ADD GRADES
            student1.AddGrade(course1, 90);
            student1.AddGrade(course2, 85);
            student1.AddGrade(course3, 95);

            student2.AddGrade(course1, 80);
            student2.AddGrade(course4, 88);

            student3.AddGrade(course2, 75);
            student3.AddGrade(course5, 90);

            student4.AddGrade(course1, 92);
            student4.AddGrade(course3, 87);

            student5.AddGrade(course3, 82);
            student5.AddGrade(course4, 91);

            student6.AddGrade(course2, 78);
            student6.AddGrade(course5, 85);

            student7.AddGrade(course1, 89);
            student7.AddGrade(course5, 94);

            student8.AddGrade(course2, 86);
            student8.AddGrade(course3, 90);

            student9.AddGrade(course4, 84);
            student9.AddGrade(course5, 88);

            student10.AddGrade(course1, 95);
            student10.AddGrade(course2, 92);
            #endregion

            #region STUDENT DISPLAY
            student1.DisplayInfo();
            Console.WriteLine();

            student2.DisplayInfo();
            Console.WriteLine();

            student3.DisplayInfo();
            Console.WriteLine();

            student4.DisplayInfo();
            Console.WriteLine();

            student5.DisplayInfo();
            Console.WriteLine();

            student6.DisplayInfo();
            Console.WriteLine();

            student7.DisplayInfo();
            Console.WriteLine();

            student8.DisplayInfo();
            Console.WriteLine();

            student9.DisplayInfo();
            Console.WriteLine();

            student10.DisplayInfo();

            #endregion

            #region GPA CALCULATION
            Console.WriteLine($"{student1.Name}: {student1.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student2.Name}: {student2.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student3.Name}: {student3.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student4.Name}: {student4.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student5.Name}: {student5.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student6.Name}: {student6.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student7.Name}: {student7.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student8.Name}: {student8.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student9.Name}: {student9.CalculateGPA():F2} / 4");
            Console.WriteLine($"{student10.Name}: {student10.CalculateGPA():F2} / 4");

            #endregion

            #region COURSE INFORMATION
            Console.WriteLine($"{course1.Code} - {course1.Name} - {course1.CreditHours} Hours - {course1.Instructor.Name}");
            Console.WriteLine($"{course2.Code} - {course2.Name} - {course2.CreditHours} Hours - {course2.Instructor.Name}");
            Console.WriteLine($"{course3.Code} - {course3.Name} - {course3.CreditHours} Hours - {course3.Instructor.Name}");
            Console.WriteLine($"{course4.Code} - {course4.Name} - {course4.CreditHours} Hours - {course4.Instructor.Name}");
            Console.WriteLine($"{course5.Code} - {course5.Name} - {course5.CreditHours} Hours - {course5.Instructor.Name}");

            #endregion

            #region SALARY CALCULATION
            Console.WriteLine();
            Console.WriteLine($"{instructor1.Name}: {instructor1.CalculateSalary()}");
            Console.WriteLine($"{instructor2.Name}: {instructor2.CalculateSalary()}");
            Console.WriteLine($"{instructor3.Name}: {instructor3.CalculateSalary()}");
            Console.WriteLine();
            Console.WriteLine($"{ta1.Name}: {ta1.CalculateSalary()}");
            Console.WriteLine($"{ta2.Name}: {ta2.CalculateSalary()}");
            Console.WriteLine($"{ta3.Name}: {ta3.CalculateSalary()}");
            Console.WriteLine($"{ta4.Name}: {ta4.CalculateSalary()}");
            #endregion

            #region EMPLOYEE DISPLAY
            Console.WriteLine("\n========== INSTRUCTORS ==========");

            instructor1.DisplayInfo();
            instructor2.DisplayInfo();
            instructor3.DisplayInfo();


            Console.WriteLine("\n========== TEACHING ASSISTANTS ==========");

            ta1.DisplayInfo();
            ta2.DisplayInfo();
            ta3.DisplayInfo();
            ta4.DisplayInfo();

            #endregion




        }


    }
}
