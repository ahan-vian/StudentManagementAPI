namespace StudentManagementAPI.DTOs;
public class StudentResponseDto
{
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public string NIM {get; set;} = string.Empty;
    public string Major {get; set;} = string.Empty;
    public List<string> EnrolledCourses {get; set;} = new List<string>();
}