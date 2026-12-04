
using Application.Subjects;
using Domain.Entities;

namespace ConsoleApp.Menus;

public class SubjectMenu
{
    private readonly SubjectService _subjectService;

    public SubjectMenu(SubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n========== SUBJECT MANAGEMENT ==========");
            Console.WriteLine("1. Add Subject");
            Console.WriteLine("2. View All Subjects");
            Console.WriteLine("3. Search Subject");
            Console.WriteLine("4. Update Subject");
            Console.WriteLine("5. Delete Subject");
            Console.WriteLine("6. Back to Main Menu");
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    AddSubject();
                    break;
                case "2":
                    ViewAllSubjects();
                    break;
                case "3":
                    SearchSubject();
                    break;
                case "4":
                    UpdateSubject();
                    break;
                case "5":
                    DeleteSubject();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AddSubject()
    {
        Console.Write("Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (_subjectService.GetSubject(id) != null)
        {
            Console.WriteLine("A subject with this ID already exists.");
            return;
        }

        Console.Write("Subject Name: ");
        string name = Console.ReadLine() ?? "";

        _subjectService.AddSubject(new Subject
        {
            Id = id,
            Name = name
        });

        Console.WriteLine("Subject added successfully.");
    }

    private void ViewAllSubjects()
    {
        Console.WriteLine("\n--- Subject List ---");

        foreach (var subject in _subjectService.GetAllSubjects())
            DisplaySubject(subject);
    }

    private void SearchSubject()
    {
        Console.Write("Enter Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var subject = _subjectService.GetSubject(id);

        if (subject == null)
            Console.WriteLine("Subject not found.");
        else
            DisplaySubject(subject);
    }

    private void UpdateSubject()
    {
        Console.Write("Enter Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var subject = _subjectService.GetSubject(id);

        if (subject == null)
        {
            Console.WriteLine("Subject not found.");
            return;
        }

        Console.Write($"New Name ({subject.Name}): ");
        string? name = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
            subject.Name = name;

        _subjectService.UpdateSubject(subject);
        Console.WriteLine("Subject updated successfully.");
    }

    private void DeleteSubject()
    {
        Console.Write("Enter Subject ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        if (_subjectService.GetSubject(id) == null)
        {
            Console.WriteLine("Subject not found.");
            return;
        }

        _subjectService.DeleteSubject(id);
        Console.WriteLine("Subject deleted successfully.");
    }

    private static void DisplaySubject(Subject subject)
    {
        Console.WriteLine("----------------------------");
        Console.WriteLine($"ID: {subject.Id}");
        Console.WriteLine($"Name: {subject.Name}");
    }
}
