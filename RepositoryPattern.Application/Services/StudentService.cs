using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RepositoryPattern.Application.Interfaces.Repositories;
using RepositoryPattern.Application.Interfaces.Services;
using SingletonDemo.Domain.Entities;

namespace RepositoryPattern.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Student>> GetStudents()
        {
            return await _repo.GetAllAsync();
        }

        public async Task AddStudent(Student student)
        {
            await _repo.AddAsync(student);
        }
    }
}
