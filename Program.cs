namespace Console_class_student_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course();
            course.CourseId = 1;
            course.CourseName = "Programing Basic";
            course.CourseCode = "PB2";
            course.CourseCredit = 3;

            Course course2 = new Course();
            course.CourseId = 2;
            course.CourseName = "Data Structure";
            course.CourseCode = "DS";
            course.CourseCredit = 3;

            Course course3 = new Course();
            course.CourseId = 3;
            course.CourseName = "Database Managment System";
            course.CourseCode = "DBMS";
            course.CourseCredit = 2;

            Console.WriteLine();

        }
    }
}
