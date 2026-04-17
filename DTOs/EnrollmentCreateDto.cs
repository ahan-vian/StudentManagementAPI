using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs;

public class EnrollmentCreateDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int CourseId { get; set; }
}