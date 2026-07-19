using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Model;

public class Course
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public required string Title { get; set; }

    [Range(1, 6)]
    public int Credits { get; set; }

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
