using StudentRecordAPI.Model;
using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Model
{
    public class Student
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime EnrolmentDate { get; set; } = DateTime.Now;
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
