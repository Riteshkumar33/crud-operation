using Models;
using System.Collections.Generic;
using System.Linq;

namespace Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new List<Student>();

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public List<Student> GetAll()
    {
        return _students;
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public void Update(Student student)
    {
        var existingStudent = GetById(student.Id);
        if (existingStudent != null)
        {
            existingStudent.Name = student.Name;
            existingStudent.Age = student.Age;
        }
    }

    public void Delete(int id)
    {
        var student = GetById(id);
        if (student != null)
        {
            _students.Remove(student);
        }
    }
    
}
