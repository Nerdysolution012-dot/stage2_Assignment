
using System;
using System.ComponentModel.DataAnnotations;

namespace StudentRecordAPI.Dtos
{
    public class UpdateStudentDto
    {
        [Required]
        [StringLength(100)]
        public required string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Range(16, 100)]
        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; } = DateTime.UtcNow;

        [Required]
        public int DepartmentId { get; set; }
    }
}
