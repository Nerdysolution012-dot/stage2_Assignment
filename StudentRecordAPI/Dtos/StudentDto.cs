namespace StudentRecordAPI.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int Age { get; set; }

        public DateTime EnrolmentDate { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        // Nested course titles prove that the API can project related data.
        public List<string> EnrolledCourseTitles { get; set; }
            = new List<string>();
    }
}
