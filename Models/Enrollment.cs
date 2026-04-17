using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagementAPI.Models;
public class Enrollment
{
    public int Id {get; set;}
    public int StudentId {get; set;}
    [ForeignKey(nameof(StudentId))]
    public Student Student {get; set;} = null!;
    public int CourseId {get; set;}
    public Course Course {get; set;} = null!;
    public string Grade {get; set;} = "Not Assigned";
}