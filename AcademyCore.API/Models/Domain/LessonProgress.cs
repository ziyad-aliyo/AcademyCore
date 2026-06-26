namespace AcademyCore.API.Models.Domain
{
    public class LessonProgress
    {
        public int Id { get; set; }
        public string StudentEmail { get; set; } = string.Empty;
        public int LessonId { get; set; }
        public Lesson Lesson { get; set; } = null!;
        public bool IsCompleted { get; set; }
    }
}
