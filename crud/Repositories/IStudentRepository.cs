using Models;
using System.Collections.Generic;

namespace Repositories;

public interface IStudentRepository
{
    void Add(Student student);
    List<Student> GetAll();
    Student GetById(int id);
    void Update(Student student);
    void Delete(int id);
}
