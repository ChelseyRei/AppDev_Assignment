using CampusMvc.Models;

namespace CampusMvc.Services;

public interface IStudentStore
{
    IReadOnlyList<Student> GetAll();
    Student? Find(int id);
    void Add(Student student);
}
