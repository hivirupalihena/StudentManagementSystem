using Application.Interfaces;
using Domain.Entities;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories;

public class StudentSubjectRepository : IStudentSubjectRepository
{
    private readonly StudentDbContext _context;

    public StudentSubjectRepository(StudentDbContext context)
    {
        _context = context;
    }

    public void Add(StudentSubject studentSubject)
    {
        _context.StudentSubjects.Add(studentSubject);
        _context.SaveChanges();
    }

    public IEnumerable<StudentSubject> GetByStudentId(int studentId)
    {
        return _context.StudentSubjects
            .Where(ss => ss.StudentId == studentId)
            .ToList();
    }

    public IEnumerable<StudentSubject> GetBySubjectId(int subjectId)
    {
        return _context.StudentSubjects
            .Where(ss => ss.SubjectId == subjectId)
            .ToList();
    }

    public bool Exists(int studentId, int subjectId)
    {
        return _context.StudentSubjects
            .Any(ss => ss.StudentId == studentId &&
                       ss.SubjectId == subjectId);
    }
}