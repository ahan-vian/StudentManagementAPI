namespace StudentManagementAPI.Models;

public class Course
{
    public int Id {get; set;}
    public string CourseCode {get; set;} = string.Empty;
    public string Title {get; set;} = string.Empty;
    public int Credits {get; set;}
    public ICollection<Enrollment> Enrollments {get; set;} = new List<Enrollment>();
}