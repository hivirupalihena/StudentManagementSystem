using Domain.Entities;

namespace Application.Interfaces;

public interface IStudentRepository
{
    void Add(Student student);

    Student? GetById(int id);

    IEnumerable<Student> GetAll();

    void Update(Student student);

    void Delete(Student student);
}