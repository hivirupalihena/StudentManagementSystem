using Application.Interfaces;
using Application.Models;

namespace Application.Dashboard;

public class DashboardService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IStudentSubjectRepository _studentSubjectRepository;

    public DashboardService(
        IStudentRepository studentRepository,
        ISubjectRepository subjectRepository,
        IStudentSubjectRepository studentSubjectRepository)
    {
        _studentRepository = studentRepository;
        _subjectRepository = subjectRepository;
        _studentSubjectRepository = studentSubjectRepository;
    }

    public DashboardSummary GetDashboardSummary()
    {
        return new DashboardSummary
        {
            TotalStudents = _studentRepository.GetTotalCount(),
            TotalSubjects = _subjectRepository.GetTotalCount(),
            TotalEnrollments = _studentSubjectRepository.GetTotalCount(),
            RecentStudents = _studentRepository.GetRecentStudents(5)
        };
    }
}