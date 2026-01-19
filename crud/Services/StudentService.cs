using Models;
using Repositories;
using System.Collections.Generic;

namespace Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository repository;

    public StudentService(IStudentRepository repository)
    {
        this.repository = repository;
    }

    public void Create(Student student)
    {
        repository.Add(student);
    }

    public List<Student> GetAll()
    {
        return repository.GetAll();
    }

    public Student Get(int id)
    {
        return repository.GetById(id);
    }

    public void Update(Student student)
    {
        repository.Update(student);
    }

    public void Delete(int id)
    {
        repository.Delete(id);
    }
}
