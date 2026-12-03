using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using CampusMvc.Models;

namespace CampusMvc.Services
{
    public class DemoStudentStore : IStudentStore
    {
        private readonly object _gate = new();
        private int _nextId = 2;
        private readonly List<Student> _students = new()
        {
            new Student { Id = 1, FullName = "Ana Cruz",
            Email = "ana@example.com",
            Course = "Computer Science"}
        };
        public IReadOnlyList<Student> GetAll()
        {
            lock (_gate)
                return _students.Select(Copy).ToList();
        }

        public Student? Find(int id)
        {
            lock (_gate)
            {
                var student = _students.FirstOrDefault(
                    s => s.Id == id);
                return student is null ? null : Copy(student);
            }
        }
        public void Add(Student student)
        {
            lock (_gate)
            {
                var saved = Copy(student);
                saved.Id = _nextId++;
                _students.Add(saved);
                student.Id = saved.Id;
            }
        }
        private static Student Copy(Student student)
            => new Student
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                Course = student.Course,
                Block = student.Block
            };
    }


}
