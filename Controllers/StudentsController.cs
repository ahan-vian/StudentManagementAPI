using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;

namespace StudentManagementAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentRepository _repository;
    public StudentsController(IStudentRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public async Task<IActionResult> GetAllStudents([FromQuery] StudentQueryParameters query)
    {
        // Panggil repository yang baru
        var result = await _repository.GetAllAsync(query);
        
        // Map ke DTO
        var responseData = result.Students.Select(s => new StudentResponseDto
        {
            Id = s.Id,
            NIM = s.NIM,
            Name = s.Name,
            Major = s.Major
        });

        // Bungkus data dengan metadata halaman
        var response = new 
        {
            TotalData = result.TotalCount,
            TotalPages = (int)Math.Ceiling(result.TotalCount / (double)query.PageSize),
            CurrentPage = query.PageNumber,
            Data = responseData // Ini adalah array mahasiswanya
        };

        return Ok(response);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetStudentById(int id)
    {
        var student = await _repository.GetStudentWithCoursesAsync(id);
        if(student == null) return NotFound(new {Message = $"Mahasiswa dengan id {id} tidak ditemukan"});
        var response = new StudentResponseDto
        {
            Id = student.Id,
            Name = student.Name,
            NIM = student.NIM,
            EnrolledCourses = student.Enrollments.Select(e=> e.Course.Title).ToList(),
        };
        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> CreateStudent([FromBody] StudentCreateDto dto)
    {
        bool isNimTaken = await _repository.IsNimExistsAsync(dto.NIM);
        if(isNimTaken)
        {
            return Conflict(new { Message = $"Gagal menyimpan. NIM {dto.NIM} sudah terdaftar di sistem!" });
        }
        var student = new Student
        {
            Name = dto.Name,
            NIM = dto.NIM,
            Major = dto.Major
        };
        await _repository.AddAsync(student);
        return CreatedAtAction(nameof(GetStudentById), new {id = student.Id});
    }
    [HttpPost("enroll")]
    public async Task<IActionResult> EnrollStudent([FromBody] EnrollmentCreateDto dto)
    {
        var result = await _repository.EnrollToCourseAsync(dto.StudentId, dto.CourseId);
        if(result == "Sukses") return Ok(new { Message = "Berhasil mendaftar mata kuliah!" });
        return BadRequest(new {Error = result});
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentCreateDto dto)
    {
        var existingStudent = await _repository.GetByIdAsync(id);
        if(existingStudent == null) return NotFound(new { Message = $"Mahasiswa dengan ID {id} tidak ditemukan." });
        bool isNimTaken = await _repository.IsNimExistsAsync(dto.NIM, id);
        if (isNimTaken)
        {
            return Conflict(new { Message = $"NIM {dto.NIM} sudah digunakan oleh mahasiswa lain!" });
        }
        existingStudent.NIM = dto.NIM;
        existingStudent.Name = dto.Name;
        existingStudent.Major = dto.Major;
        await _repository.UpdateAsync(existingStudent);
        return Ok(new{Massage = "Data Mahasiswa Berhasil Diperbarui!"});
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _repository.GetByIdAsync(id);
        if(student == null) return NotFound(new { Message = $"Mahasiswa dengan ID {id} tidak ditemukan." });
        await _repository.DeleteAsync(id);
        return Ok(new { Message = "Mahasiswa berhasil dihapus dari sistem." });
    }

    [HttpPut("grade")]
    public async Task<IActionResult> UpdateGrade(int studentId, int courseId, string grade)
    {
        var result = await _repository.UpdateGradeAsync(studentId, courseId, grade);
        
        if(result.Equals("sukses", StringComparison.OrdinalIgnoreCase)) 
            return Ok(new { Message = $"Berhasil memberikan nilai {grade}!" });
            
        return BadRequest(new { Error = result });
    }
    [HttpDelete("drop")]
    public async Task<IActionResult> DropCourse(int studentId, int courseId)
    {
        var result = await _repository.DropCourseAsync(studentId, courseId);
        if(result.Equals("sukses", StringComparison.OrdinalIgnoreCase)) 
            return Ok(new { Message = "Berhasil membatalkan mata kuliah!" });
        return BadRequest(new { Error = result });
    }
}