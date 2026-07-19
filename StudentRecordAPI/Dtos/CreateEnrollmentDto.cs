using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Dtos
{
    public class CreateEnrollmentDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "StudentId is required.")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "CourseId is required.")]
        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;

        [StringLength(10)]
        public string? Grade { get; set; }
    }
}
