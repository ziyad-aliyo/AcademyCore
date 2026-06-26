using AcademyCore.API.Data;
using AcademyCore.API.Models.Domain;
using AcademyCore.API.Models.DTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AcademyCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProgressController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public ProgressController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("course/{courseId:int}")]
        public async Task<IActionResult> GetCourseProgress([FromRoute] int courseId, [FromQuery] string studentEmail)
        {
            if (string.IsNullOrWhiteSpace(studentEmail))
            {
                return BadRequest("Student email is required.");
            }

            var course = await _context.Courses
                .Include(c => c.Sections)
                .ThenInclude(s => s.Lessons)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return NotFound("Course not found.");
            }

            var lessonIds = course.Sections.SelectMany(s => s.Lessons).Select(l => l.Id).ToList();
            var totalLessons = lessonIds.Count;

            if (totalLessons == 0)
            {
                return Ok(new CourseProgressDto
                {
                    CourseId = course.Id,
                    CourseTitle = course.Title,
                    TotalLessons = 0,
                    CompletedLessons = 0,
                    ProgressPercentage = 0
                });
            }

            var completedLessonsCount = await _context.LessonProgresses
                .CountAsync(p => p.StudentEmail == studentEmail && lessonIds.Contains(p.LessonId) && p.IsCompleted);

            double percentage = ((double)completedLessonsCount / totalLessons) * 100;

            var progressDto = new CourseProgressDto
            {
                CourseId = course.Id,
                CourseTitle = course.Title,
                TotalLessons = totalLessons,
                CompletedLessons = completedLessonsCount,
                ProgressPercentage = Math.Round(percentage, 2)
            };

            return Ok(progressDto);
        }

        [HttpPost]
        public async Task<IActionResult> MarkLessonProgress([FromBody] UpdateProgressDto updateProgressDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var lessonExists = await _context.Lessons.AnyAsync(l => l.Id == updateProgressDto.LessonId);
            if (!lessonExists)
            {
                return BadRequest("Specified lesson does not exist.");
            }

            var existingProgress = await _context.LessonProgresses
                .FirstOrDefaultAsync(p => p.StudentEmail == updateProgressDto.StudentEmail && p.LessonId == updateProgressDto.LessonId);

            if (existingProgress != null)
            {
                existingProgress.IsCompleted = updateProgressDto.IsCompleted;
            }
            else
            {
                var newProgress = new LessonProgress
                {
                    StudentEmail = updateProgressDto.StudentEmail,
                    LessonId = updateProgressDto.LessonId,
                    IsCompleted = updateProgressDto.IsCompleted
                };
                await _context.LessonProgresses.AddAsync(newProgress);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}