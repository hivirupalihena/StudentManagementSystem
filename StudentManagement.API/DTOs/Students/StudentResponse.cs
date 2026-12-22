namespace StudentManagement.API.DTOs.Students;

public class StudentResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public int Age { get; set; }
}