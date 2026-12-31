using Application.Enrollments;
using Application.Students;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;

namespace StudentManagement.API.Controllers;

[Authorize]
[RequiredScope("access_as_user")]
[ApiController]
[Route("api/students/{studentId}/subjects")]
public class EnrollmentController : ControllerBase
{
    private readonly EnrollmentService _enrollmentService;
    private readonly StudentService _studentService;

    public EnrollmentController(
        EnrollmentService enrollmentService,
        StudentService studentService)
    {
        _enrollmentService = enrollmentService;
        _studentService = studentService;
    }

    [HttpPost("{subjectId}")]
    public IActionResult AssignStudent(int studentId, int subjectId)
    {
        try
        {
            _enrollmentService.AssignStudentToSubject(studentId, subjectId);

            return Ok("Student assigned to subject successfully.");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{subjectId}")]
    public IActionResult UnassignStudent(int studentId, int subjectId)
    {
        try
        {
            _enrollmentService.UnassignStudentFromSubject(studentId, subjectId);

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult GetStudentEnrollments(int studentId)
    {
        var student = _studentService.GetStudent(studentId);

        if (student == null)
            return NotFound("Student not found.");

        var enrollments = _enrollmentService.GetStudentEnrollments(studentId);

        var response = enrollments.Select(enrollment => new
        {
            StudentId = enrollment.StudentId,
            StudentName = student.Name,
            SubjectId = enrollment.SubjectId,
            SubjectName = enrollment.Subject.Name,
            EnrolledDate = enrollment.EnrolledDate
        });

        return Ok(response);
    }
}