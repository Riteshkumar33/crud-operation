using Models;
using System.Collections.Generic;

namespace Services;

public interface IStudentService
{
    void Create(Student student);
    List<Student> GetAll();
    Student Get(int id);
    void Update(Student student);
    void Delete(int id);
}
