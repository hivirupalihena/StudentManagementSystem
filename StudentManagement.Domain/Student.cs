namespace Domain.Entities;

public class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public string Address { get; set; } = string.Empty;

    public int Age => DateTime.Today.Year - DateOfBirth.Year
        - (DateTime.Today.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);

    public ICollection<StudentSubject> StudentSubjects { get; set; }
        = new List<StudentSubject>();
}