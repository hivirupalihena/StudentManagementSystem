namespace StudentManagement.API.DTOs.Students;

public class UpdateStudentRequest
{
    public string Name { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
}