using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.DTOs;
public class StudentCreateDto
{
    [Required(ErrorMessage = "Nama Wajib Diisi")]
    public string Name {get; set;} = string.Empty;
    [Required(ErrorMessage = "NIM Wajib Diisi")]
    [StringLength(10)]
    public string NIM {get; set;} = string.Empty;
    [Required(ErrorMessage = "Jurusan Wajib Diisi")]
    public string Major {get; set;} = string.Empty;

}