using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nauka3.Data;

[Table("Student")]
public class Student
{
    [Key]
    public int Id { get; set; }
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    [MaxLength(11), MinLength(11)]
    [Column(TypeName = "char(11)")]
    public string Pesel { get; set; } = string.Empty;
    [MaxLength(9), MinLength(9)]
    [Column(TypeName = "char(9)")]
    public string? Phone { get; set; } = string.Empty;
    
    public ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();
    
    
    
    
    
}