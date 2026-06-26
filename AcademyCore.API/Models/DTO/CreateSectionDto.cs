using System.ComponentModel.DataAnnotations;

namespace AcademyCore.API.Models.DTO
{
    public class CreateSectionDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Course ID is required")]
        public int CourseId { get; set; }
    }
}