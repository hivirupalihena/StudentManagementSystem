using Domain.Entities;

namespace Application.Interfaces;

public interface ISubjectRepository
{
    void Add(Subject subject);

    Subject? GetById(int id);

    IEnumerable<Subject> GetAll();

    void Update(Subject subject);

    void Delete(Subject subject);
}