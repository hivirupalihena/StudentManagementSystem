
using ConsoleApp.DependencyInjection;
using ConsoleApp.Menus;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddApplicationServices();

var serviceProvider = services.BuildServiceProvider();

var studentService = serviceProvider.GetRequiredService<Application.Students.StudentService>();
var subjectService = serviceProvider.GetRequiredService<Application.Subjects.SubjectService>();
var enrollmentService = serviceProvider.GetRequiredService<Application.Enrollments.EnrollmentService>();

var studentMenu = new StudentMenu(studentService);
var subjectMenu = new SubjectMenu(subjectService);

var enrollmentMenu = new EnrollmentMenu(
    enrollmentService,
    studentService,
    subjectService
);

while (true)
{
    Console.WriteLine("\n================================");
    Console.WriteLine("     STUDENT MANAGEMENT SYSTEM");
    Console.WriteLine("================================");

    Console.WriteLine("1. Manage Students");
    Console.WriteLine("2. Manage Subjects");
    Console.WriteLine("3. Assign Student to Subject");
    Console.WriteLine("4. View Student Enrollments");
    Console.WriteLine("5. Exit");

    Console.Write("\nSelect an option: ");

    switch (Console.ReadLine())
    {
        case "1":
            studentMenu.Run();
            break;

        case "2":
            subjectMenu.Run();
            break;

        case "3":
            enrollmentMenu.AssignStudent();
            break;

        case "4":
            enrollmentMenu.ViewStudentEnrollments();
            break;

        case "5":
            Console.WriteLine("Thank you for using the system.");
            return;

        default:
            Console.WriteLine("Invalid option. Try again.");
            break;
    }
}
