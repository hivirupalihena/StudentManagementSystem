using Application.Subjects;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Web.Resource;
using StudentManagement.API.DTOs.Subjects;

namespace StudentManagement.API.Controllers;

[Authorize]
[RequiredScope("access_as_user")]
[ApiController]
[Route("api/[controller]")]
public class SubjectController : ControllerBase
{
    private readonly SubjectService _subjectService;

    public SubjectController(SubjectService subjectService)
    {
        _subjectService = subjectService;
    }

    // POST: api/Subject
    [HttpPost]
    public IActionResult CreateSubject(CreateSubjectRequest request)
    {
        var subject = new Subject
        {
            Name = request.Name
        };

        _subjectService.AddSubject(subject);

        return CreatedAtAction(
            nameof(GetSubject),
            new { id = subject.Id },
            new SubjectResponse
            {
                Id = subject.Id,
                Name = subject.Name
            });
    }

    // GET: api/Subject/{id}
    [HttpGet("{id}")]
    public IActionResult GetSubject(int id)
    {
        var subject = _subjectService.GetSubject(id);

        if (subject == null)
            return NotFound();

        return Ok(new SubjectResponse
        {
            Id = subject.Id,
            Name = subject.Name
        });
    }

    // GET: api/Subject
    [HttpGet]
    public IActionResult GetAllSubjects()
    {
        var subjects = _subjectService.GetAllSubjects();

        var response = subjects.Select(subject => new SubjectResponse
        {
            Id = subject.Id,
            Name = subject.Name
        });

        return Ok(response);
    }

    // PUT: api/Subject/{id}
    [HttpPut("{id}")]
    public IActionResult UpdateSubject(int id, UpdateSubjectRequest request)
    {
        var existingSubject = _subjectService.GetSubject(id);

        if (existingSubject == null)
            return NotFound();

        existingSubject.Name = request.Name;

        _subjectService.UpdateSubject(existingSubject);

        return NoContent();
    }

    // DELETE: api/Subject/{id}
    [HttpDelete("{id}")]
    public IActionResult DeleteSubject(int id)
    {
        var subject = _subjectService.GetSubject(id);

        if (subject == null)
            return NotFound();

        _subjectService.DeleteSubject(id);

        return NoContent();
    }
}