using System.ComponentModel.DataAnnotations;

namespace AcademyCore.API.Models.DTO
{
    public class CreateLessonDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Video URL is required")]
        [Url(ErrorMessage = "Please enter a valid URL")]
        public string VideoUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sort order is required")]
        [Range(1, 1000, ErrorMessage = "Sort order must be between 1 and 1000")]
        public int SortOrder { get; set; }

        [Required(ErrorMessage = "Section ID is required")]
        public int SectionId { get; set; }
    }
}