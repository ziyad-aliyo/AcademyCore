namespace AcademyCore.API.Models.DTO
{
    public class LessonDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int SectionId { get; set; }
    }
}