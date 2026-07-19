using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Model;


public class Department
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Required]
    [MaxLength(10)]
    public required string Code { get; set; }
    public ICollection<Student> Students { get; set; } = new List<Student>();
    //   public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<Course> Courses { get; set; } = new List<Course>();

}
