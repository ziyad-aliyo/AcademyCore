namespace AcademyCore.API.Models.Domain
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public string StudentEmail { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}
