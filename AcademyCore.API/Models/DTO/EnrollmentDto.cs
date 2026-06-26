namespace AcademyCore.API.Models.DTO
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string StudentEmail { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}