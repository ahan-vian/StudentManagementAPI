using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly AppDbContext _context;
    public CourseController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost]
    public async Task<IActionResult> CreateCourse([FromBody] Course newCourse)
    {
        _context.Courses.Add(newCourse);
        await _context.SaveChangesAsync();
        return Ok(new {Massage = "Mata Kuliah Berhasil Ditambahkan!", CourseId = newCourse.Id});
    }
    [HttpGet]
    public async Task<IActionResult> GetAllCourses()
    {
        return Ok(await _context.Courses.ToListAsync());
    }
}