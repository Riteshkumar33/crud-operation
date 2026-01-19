using System;
using Models;
using Repositories;
using Services;

class Program
{
    static void Main()
    {
        IStudentRepository repo = new StudentRepository();
        IStudentService service = new StudentService(repo);

        while (true)
        {
            Console.WriteLine("\n1. Add\n2. View All\n3. Get By Id\n4. Update\n5. Delete\n6. Exit");
            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Id: ");
                    int id = int.Parse(Console.ReadLine());
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    Console.Write("Age: ");
                    int age = int.Parse(Console.ReadLine());

                    service.Create(new Student { Id = id, Name = name, Age = age });
                    break;

                case 2:
                    foreach (var s in service.GetAll())
                        Console.WriteLine($"{s.Id} {s.Name} {s.Age}");
                    break;

                case 3:
                    Console.Write("Enter Id: ");
                    var student = service.Get(int.Parse(Console.ReadLine()));
                    Console.WriteLine(student == null ? "Not Found" : $"{student.Id} {student.Name} {student.Age}");
                    break;

                case 4:
                    Console.Write("Id: ");
                    int uid = int.Parse(Console.ReadLine());
                    Console.Write("Name: ");
                    string uname = Console.ReadLine();
                    Console.Write("Age: ");
                    int uage = int.Parse(Console.ReadLine());

                    service.Update(new Student { Id = uid, Name = uname, Age = uage });
                    break;

                case 5:
                    Console.Write("Id: ");
                    service.Delete(int.Parse(Console.ReadLine()));
                    break;

                case 6:
                    return;
            }
        }
    }
}
