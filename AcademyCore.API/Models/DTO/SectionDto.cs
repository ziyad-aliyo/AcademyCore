namespace AcademyCore.API.Models.DTO
{
    public class SectionDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CourseId { get; set; }
    }
}