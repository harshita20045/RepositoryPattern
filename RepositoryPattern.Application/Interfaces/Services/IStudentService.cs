using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SingletonDemo.Domain.Entities;

namespace RepositoryPattern.Application.Interfaces.Services
{
    public interface IStudentService
    {
        Task<List<Student>> GetStudents();
        Task AddStudent(Student student);
    }
}
