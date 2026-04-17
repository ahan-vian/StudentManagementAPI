namespace StudentManagementAPI.DTOs;
public class StudentQueryParameters
{
    public string? SearchName { get; set; }
    public string? FilterMajor { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10; 
}