using Application.Interfaces;
using Domain.Entities;
using StudentManagement.Infrastructure.Data;

namespace StudentManagement.Infrastructure.Repositories;

public class SubjectRepository : ISubjectRepository
{
    private readonly StudentDbContext _context;

    public SubjectRepository(StudentDbContext context)
    {
        _context = context;
    }

    public void Add(Subject subject)
    {
        _context.Subjects.Add(subject);
        _context.SaveChanges();
    }

    public Subject? GetById(int id)
    {
        return _context.Subjects.FirstOrDefault(s => s.Id == id);
    }

    public IEnumerable<Subject> GetAll()
    {
        return _context.Subjects.ToList();
    }

    public void Update(Subject subject)
    {
        _context.Subjects.Update(subject);
        _context.SaveChanges();
    }

    public void Delete(Subject subject)
    {
        _context.Subjects.Remove(subject);
        _context.SaveChanges();
    }
}