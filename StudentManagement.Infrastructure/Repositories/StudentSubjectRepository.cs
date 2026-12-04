using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class StudentSubjectRepository : IStudentSubjectRepository
{
    private readonly List<StudentSubject> _enrollments = new();

    public void Add(StudentSubject studentSubject)
    {
        _enrollments.Add(studentSubject);
    }

    public IEnumerable<StudentSubject> GetByStudentId(int studentId)
    {
        return _enrollments
            .Where(e => e.StudentId == studentId);
    }

    public IEnumerable<StudentSubject> GetBySubjectId(int subjectId)
    {
        return _enrollments
            .Where(e => e.SubjectId == subjectId);
    }

    public bool Exists(int studentId, int subjectId)
    {
        return _enrollments.Any(e =>
            e.StudentId == studentId &&
            e.SubjectId == subjectId);
    }
}