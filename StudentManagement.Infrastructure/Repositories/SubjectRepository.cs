using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly List<Subject> _subjects = new();

    public void Add(Subject subject)
    {
        _subjects.Add(subject);
    }

    public Subject? GetById(int id)
    {
        return _subjects.FirstOrDefault(s => s.Id == id);
    }

    public IEnumerable<Subject> GetAll()
    {
        return _subjects;
    }

    public void Update(Subject subject)
    {
        var existingSubject = GetById(subject.Id);

        if (existingSubject != null)
        {
            int index = _subjects.IndexOf(existingSubject);
            _subjects[index] = subject;
        }
    }

    public void Delete(Subject subject)
    {
        _subjects.Remove(subject);
    }
}