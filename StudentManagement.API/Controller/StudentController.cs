using Application.Students;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.API.DTOs.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Identity.Web.Resource;

namespace StudentManagement.API.Controllers;

[Authorize]
[RequiredScope("access_as_user")]
[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly StudentService _studentService;

    public StudentController(StudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpPost]
    public IActionResult CreateStudent(CreateStudentRequest request)
    {
        var student = new Student
        {
            Name = request.Name,
            DateOfBirth = request.DateOfBirth,
            Address = request.Address
        };

        _studentService.AddStudent(student);

        return CreatedAtAction(
            nameof(GetStudent),
            new { id = student.Id },
            new StudentResponse
            {
                Id = student.Id,
                Name = student.Name,
                DateOfBirth = student.DateOfBirth,
                Address = student.Address,
                Age = student.Age
            });
    }

    [HttpGet]
    public IActionResult GetAllStudents()
    {
        var students = _studentService.GetAllStudents();

        var response = students.Select(student => new StudentResponse
        {
            Id = student.Id,
            Name = student.Name,
            DateOfBirth = student.DateOfBirth,
            Address = student.Address,
            Age = student.Age
        }).ToList();

        return Ok(response);
    }

    [HttpGet("{id}")]
    public IActionResult GetStudent(int id)
    {
        var student = _studentService.GetStudent(id);

        if (student == null)
            return NotFound();

        return Ok(new StudentResponse
        {
            Id = student.Id,
            Name = student.Name,
            DateOfBirth = student.DateOfBirth,
            Address = student.Address,
            Age = student.Age
        });
    }

    [HttpPut("{id}")]
    public IActionResult UpdateStudent(int id, UpdateStudentRequest request)
    {
        var existingStudent = _studentService.GetStudent(id);

        if (existingStudent == null)
            return NotFound();

        existingStudent.Name = request.Name;
        existingStudent.DateOfBirth = request.DateOfBirth;
        existingStudent.Address = request.Address;

        _studentService.UpdateStudent(existingStudent);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteStudent(int id)
    {
        var student = _studentService.GetStudent(id);

        if (student == null)
            return NotFound();

        _studentService.DeleteStudent(id);

        return NoContent();
    }
}