using System.ComponentModel.DataAnnotations;

namespace AcademyCore.API.Models.DTO
{
    public class UpdateProgressDto
    {
        [Required(ErrorMessage = "Student email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        public string StudentEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lesson ID is required")]
        public int LessonId { get; set; }

        [Required(ErrorMessage = "Completion status is required")]
        public bool IsCompleted { get; set; }
    }
}