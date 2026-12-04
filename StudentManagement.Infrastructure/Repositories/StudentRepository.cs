using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new();

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public IEnumerable<Student> GetAll()
    {
        return _students;
    }

    public void Update(Student student)
    {
        var existingStudent = GetById(student.Id);

        if (existingStudent != null)
        {
            int index = _students.IndexOf(existingStudent);
            _students[index] = student;
        }
    }

    public void Delete(Student student)
    {
        _students.Remove(student);
    }
}