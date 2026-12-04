
using Application.Students;
using Domain.Entities;

namespace ConsoleApp.Menus;

public class StudentMenu
{
    private readonly StudentService _studentService;

    public StudentMenu(StudentService studentService)
    {
        _studentService = studentService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n========== STUDENT MANAGEMENT ==========");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. View All Students");
            Console.WriteLine("3. Search Student");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Back to Main Menu");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    ViewAllStudents();
                    break;
                case "3":
                    SearchStudent();
                    break;
                case "4":
                    UpdateStudent();
                    break;
                case "5":
                    DeleteStudent();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AddStudent()
    {
        Console.Write("Student ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (_studentService.GetStudent(id) != null)
        {
            Console.WriteLine("A student with this ID already exists.");
            return;
        }

        Console.Write("Student Name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Date of Birth (yyyy-mm-dd): ");
        if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly dob))
        {
            Console.WriteLine("Invalid date.");
            return;
        }

        Console.Write("Address: ");
        string address = Console.ReadLine() ?? "";

        var student = new Student
        {
            Id = id,
            Name = name,
            DateOfBirth = dob,
            Address = address
        };

        _studentService.AddStudent(student);
        Console.WriteLine("Student added successfully.");
    }

    private void ViewAllStudents()
    {
        var students = _studentService.GetAllStudents();

        Console.WriteLine("\n--- Student List ---");

        foreach (var student in students)
            DisplayStudent(student);
    }

    private void SearchStudent()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var student = _studentService.GetStudent(id);

        if (student == null)
            Console.WriteLine("Student not found.");
        else
            DisplayStudent(student);
    }

    private void UpdateStudent()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var student = _studentService.GetStudent(id);

        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        Console.Write($"New Name ({student.Name}): ");
        string? name = Console.ReadLine();

        Console.Write($"New Date of Birth ({student.DateOfBirth}): ");
        string? dobInput = Console.ReadLine();

        Console.Write($"New Address ({student.Address}): ");
        string? address = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
            student.Name = name;

        if (!string.IsNullOrWhiteSpace(dobInput))
        {
            if (!DateOnly.TryParse(dobInput, out DateOnly dob))
            {
                Console.WriteLine("Invalid date. Update cancelled.");
                return;
            }

            student.DateOfBirth = dob;
        }

        if (!string.IsNullOrWhiteSpace(address))
            student.Address = address;

        _studentService.UpdateStudent(student);
        Console.WriteLine("Student updated successfully.");
    }

    private void DeleteStudent()
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (_studentService.GetStudent(id) == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }

        _studentService.DeleteStudent(id);
        Console.WriteLine("Student deleted successfully.");
    }

    private static void DisplayStudent(Student student)
    {
        Console.WriteLine("----------------------------");
        Console.WriteLine($"ID: {student.Id}");
        Console.WriteLine($"Name: {student.Name}");
        Console.WriteLine($"Date of Birth: {student.DateOfBirth}");
        Console.WriteLine($"Age: {student.Age}");
        Console.WriteLine($"Address: {student.Address}");
    }
}
