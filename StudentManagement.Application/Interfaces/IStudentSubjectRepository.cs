using Domain.Entities;

namespace Application.Interfaces;

public interface IStudentSubjectRepository
{
    void Add(StudentSubject studentSubject);

    void Delete(StudentSubject studentSubject);

    IEnumerable<StudentSubject> GetByStudentId(int studentId);

    IEnumerable<StudentSubject> GetBySubjectId(int subjectId);

    bool Exists(int studentId, int subjectId);
}