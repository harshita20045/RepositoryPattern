
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RepositoryPattern.Application.Interfaces.Services;
using SingletonDemo.Domain.Entities;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetStudents());
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student student)
    {
        await _service.AddStudent(student);
        return Ok();
    }
}