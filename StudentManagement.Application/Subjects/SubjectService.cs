using Application.Interfaces;
using Domain.Entities;

namespace Application.Subjects;

public class SubjectService
{
    private readonly ISubjectRepository _subjectRepository;

    public SubjectService(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    public void AddSubject(Subject subject)
    {
        _subjectRepository.Add(subject);
    }

    public Subject? GetSubject(int id)
    {
        return _subjectRepository.GetById(id);
    }

    public IEnumerable<Subject> GetAllSubjects()
    {
        return _subjectRepository.GetAll();
    }

    public void UpdateSubject(Subject subject)
    {
        _subjectRepository.Update(subject);
    }

    public void DeleteSubject(int id)
    {
        var subject = _subjectRepository.GetById(id);

        if (subject != null)
        {
            _subjectRepository.Delete(subject);
        }
    }
}