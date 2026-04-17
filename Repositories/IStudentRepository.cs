using StudentManagementAPI.DTOs;
using StudentManagementAPI.Models;
namespace StudentManagementAPI.Repositories;
public interface IStudentRepository
{
    Task<(IEnumerable<Student> Students, int TotalCount)> GetAllAsync(StudentQueryParameters query);
    Task<Student?> GetByIdAsync(int id);
    Task<Student?> GetStudentWithCoursesAsync(int id); 
    Task AddAsync(Student student);
    Task UpdateAsync(Student student);
    Task DeleteAsync(int id);
    Task<string> EnrollToCourseAsync(int studentId, int courseId);
    Task<string> UpdateGradeAsync(int studentId, int courseId, string grade);
    Task<string> DropCourseAsync(int studentId, int courseId);
    Task<bool> IsNimExistsAsync(string nim, int? excludeStudentId = null);
}