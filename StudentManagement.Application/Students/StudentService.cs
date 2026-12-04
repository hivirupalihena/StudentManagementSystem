using Application.Interfaces;
using Domain.Entities;

namespace Application.Students;

public class StudentService
{
    private readonly IStudentRepository _studentRepository;

    public StudentService(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public void AddStudent(Student student)
    {
        _studentRepository.Add(student);
    }

    public Student? GetStudent(int id)
    {
        return _studentRepository.GetById(id);
    }

    public IEnumerable<Student> GetAllStudents()
    {
        return _studentRepository.GetAll();
    }

    public void UpdateStudent(Student student)
    {
        _studentRepository.Update(student);
    }

    public void DeleteStudent(int id)
    {
        var student = _studentRepository.GetById(id);

        if (student != null)
        {
            _studentRepository.Delete(student);
        }
    }
}