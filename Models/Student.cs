namespace StudentManagementAPI.Models;
public class Student
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string NIM {get; set;} = string.Empty;
    public string Major {get; set;} = string.Empty;
    public ICollection<Enrollment> Enrollments {get; set;} = new List<Enrollment>();

}