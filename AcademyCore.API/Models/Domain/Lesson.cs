namespace AcademyCore.API.Models.Domain
{
    public class Lesson
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public int SortOrder { get; set; }
        public int SectionId { get; set; }
        public Section Section { get; set; } = null!;
    }
}
