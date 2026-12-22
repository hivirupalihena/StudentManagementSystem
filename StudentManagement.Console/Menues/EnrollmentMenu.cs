
using Application.Enrollments;
using Application.Students;
using Application.Subjects;

namespace ConsoleApp.Menus;

public class EnrollmentMenu
{
    private readonly EnrollmentService _enrollmentService;
    private readonly StudentService _studentService;
    private readonly SubjectService _subjectService;

    public EnrollmentMenu(
        EnrollmentService enrollmentService,
        StudentService studentService,
        SubjectService subjectService)
    {
        _enrollmentService = enrollmentService;
        _studentService = studentService;
        _subjectService = subjectService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n========== ENROLLMENT MANAGEMENT ==========");
            Console.WriteLine("1. Assign Student to Subject");
            Console.WriteLine("2. View Student Enrollments");
            Console.WriteLine("3. Unassign Student from Subject");
            Console.WriteLine("4. Back to Main Menu");
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AssignStudent();
                    break;

                case "2":
                    ViewStudentEnrollments();
                    break;

                case "3":
                    UnassignStudent();
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    public void AssignStudent()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int studentId))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        Console.Write("Enter Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int subjectId))
        {
            Console.WriteLine("Invalid Subject ID.");
            return;
        }

        try
        {
            _enrollmentService.AssignStudentToSubject(studentId, subjectId);
            Console.WriteLine("Student assigned to subject successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    public void ViewStudentEnrollments()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int studentId))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        var student = _studentService.GetStudent(studentId);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        var enrollments = _enrollmentService.GetStudentEnrollments(studentId);

        Console.WriteLine($"\nSubjects enrolled by {student.Name}:");

        bool found = false;

        foreach (var enrollment in enrollments)
        {
            var subject = _subjectService.GetSubject(enrollment.SubjectId);

            if (subject != null)
            {
                Console.WriteLine($"- {subject.Name} (ID: {subject.Id})");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("No subjects found for this student.");
    }
    public void UnassignStudent()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int studentId))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        Console.Write("Enter Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int subjectId))
        {
            Console.WriteLine("Invalid Subject ID.");
            return;
        }

        try
        {
            _enrollmentService.UnassignStudentFromSubject(studentId, subjectId);
            Console.WriteLine("Student unassigned from subject successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
