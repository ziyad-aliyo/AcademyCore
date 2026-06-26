using System.ComponentModel.DataAnnotations;

namespace AcademyCore.API.Models.DTO
{
    public class CreateEnrollmentDto
    {
        [Required(ErrorMessage = "Course ID is required")]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Student email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        public string StudentEmail { get; set; } = string.Empty;
    }
}