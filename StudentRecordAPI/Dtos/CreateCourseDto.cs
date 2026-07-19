using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Dtos
{
    public class CreateCourseDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(1, 6)]
        public int Credits { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "DepartmentId is required.")]
        public int DepartmentId { get; set; }
    }
}
