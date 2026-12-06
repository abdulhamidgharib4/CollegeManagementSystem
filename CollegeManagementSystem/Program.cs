namespace CollegeManagementSystem
{
    public class Program
    {
        static void Main(string[] args)
        {
            Instructor instructor = new Instructor(1, "Dr.Alaa", 45, 5000);

            Course course1 = new Course("CS101", "Introduction to Computer Science", 3, instructor);

            instructor.AssignCourse(course1);

            TeachingAssistant ta = new TeachingAssistant(2, "Dr.Ahmed", 30, 3000);

            ta.AssignCourse(course1);

            

            instructor.DisplayInfo();

            ta.DisplayInfo();

        }


    }
}
