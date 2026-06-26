using System.ComponentModel.DataAnnotations;

namespace AcademyCore.API.Models.DTO
{
    public class CreateCourseDto
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(150, ErrorMessage = "Title cannot exceed 150 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MinLength(20, ErrorMessage = "Description must be at least 20 characters long")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(0, 5000, ErrorMessage = "Price must be between 0 and 5000")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Instructor name is required")]
        public string InstructorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category ID is required")]
        public int CategoryId { get; set; }
    }
}