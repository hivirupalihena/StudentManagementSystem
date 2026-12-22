using Application.Interfaces;
using Domain.Entities;

namespace Application.Enrollments;

public class EnrollmentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IStudentSubjectRepository _enrollmentRepository;

    public EnrollmentService(
        IStudentRepository studentRepository,
        ISubjectRepository subjectRepository,
        IStudentSubjectRepository enrollmentRepository)
    {
        _studentRepository = studentRepository;
        _subjectRepository = subjectRepository;
        _enrollmentRepository = enrollmentRepository;
    }

    public void AssignStudentToSubject(int studentId, int subjectId)
    {
        var student = _studentRepository.GetById(studentId);
        var subject = _subjectRepository.GetById(subjectId);

        if (student == null)
            throw new Exception("Student not found.");

        if (subject == null)
            throw new Exception("Subject not found.");

        if (_enrollmentRepository.Exists(studentId, subjectId))
            throw new Exception("Student is already enrolled in this subject.");

        var enrollment = new StudentSubject
        {
            StudentId = studentId,
            Student = student,
            SubjectId = subjectId,
            Subject = subject,
            EnrolledDate = DateTime.Now
        };

        _enrollmentRepository.Add(enrollment);
    }

    public void UnassignStudentFromSubject(int studentId, int subjectId)
    {
        var enrollment = _enrollmentRepository
            .GetByStudentId(studentId)
            .FirstOrDefault(ss => ss.SubjectId == subjectId);

        if (enrollment == null)
            throw new Exception("Enrollment not found.");

        _enrollmentRepository.Delete(enrollment);
    }

    public IEnumerable<StudentSubject> GetStudentEnrollments(int studentId)
    {
        return _enrollmentRepository.GetByStudentId(studentId);
    }
}