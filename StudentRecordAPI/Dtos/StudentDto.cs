namespace StudentRecordAPI.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }
        public required string FullName { get; set; }
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime EnrolmentDate { get; set; } = DateTime.Now;
    }
}
