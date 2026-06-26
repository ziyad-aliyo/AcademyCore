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
    public class EnrollmentsController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public EnrollmentsController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters, [FromQuery] string? studentEmail)
        {
            var enrollmentsQuery = _context.Enrollments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(studentEmail))
            {
                enrollmentsQuery = enrollmentsQuery.Where(x => x.StudentEmail == studentEmail);
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterOn) && !string.IsNullOrWhiteSpace(queryParameters.FilterQuery))
            {
                if (queryParameters.FilterOn.Equals("StudentEmail", StringComparison.OrdinalIgnoreCase))
                {
                    enrollmentsQuery = enrollmentsQuery.Where(x => x.StudentEmail.Contains(queryParameters.FilterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
            {
                if (queryParameters.SortBy.Equals("StudentEmail", StringComparison.OrdinalIgnoreCase))
                {
                    enrollmentsQuery = queryParameters.IsAscending ? enrollmentsQuery.OrderBy(x => x.StudentEmail) : enrollmentsQuery.OrderByDescending(x => x.StudentEmail);
                }
                else if (queryParameters.SortBy.Equals("EnrolledAt", StringComparison.OrdinalIgnoreCase))
                {
                    enrollmentsQuery = queryParameters.IsAscending ? enrollmentsQuery.OrderBy(x => x.EnrolledAt) : enrollmentsQuery.OrderByDescending(x => x.EnrolledAt);
                }
            }

            var skipResults = (queryParameters.PageNumber - 1) * queryParameters.PageSize;
            var enrollments = await enrollmentsQuery.Skip(skipResults).Take(queryParameters.PageSize).ToListAsync();

            var enrollmentDtos = enrollments.Select(enrollment => new EnrollmentDto
            {
                Id = enrollment.Id,
                CourseId = enrollment.CourseId,
                StudentEmail = enrollment.StudentEmail,
                EnrolledAt = enrollment.EnrolledAt
            }).ToList();

            return Ok(enrollmentDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
            {
                return NotFound();
            }

            var enrollmentDto = new EnrollmentDto
            {
                Id = enrollment.Id,
                CourseId = enrollment.CourseId,
                StudentEmail = enrollment.StudentEmail,
                EnrolledAt = enrollment.EnrolledAt
            };

            return Ok(enrollmentDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEnrollmentDto createEnrollmentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var courseExists = await _context.Courses.AnyAsync(x => x.Id == createEnrollmentDto.CourseId);
            if (!courseExists)
            {
                return BadRequest("Specified course does not exist.");
            }

            var isAlreadyEnrolled = await _context.Enrollments.AnyAsync(x =>
                x.CourseId == createEnrollmentDto.CourseId &&
                x.StudentEmail == createEnrollmentDto.StudentEmail);

            if (isAlreadyEnrolled)
            {
                return BadRequest("Student is already enrolled in this course.");
            }

            var enrollmentDomainModel = new Enrollment
            {
                CourseId = createEnrollmentDto.CourseId,
                StudentEmail = createEnrollmentDto.StudentEmail,
                EnrolledAt = DateTime.UtcNow
            };

            await _context.Enrollments.AddAsync(enrollmentDomainModel);
            await _context.SaveChangesAsync();

            var enrollmentDto = new EnrollmentDto
            {
                Id = enrollmentDomainModel.Id,
                CourseId = enrollmentDomainModel.CourseId,
                StudentEmail = enrollmentDomainModel.StudentEmail,
                EnrolledAt = enrollmentDomainModel.EnrolledAt
            };

            return CreatedAtAction(nameof(GetById), new { id = enrollmentDto.Id }, enrollmentDto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var enrollmentDomainModel = await _context.Enrollments.FindAsync(id);

            if (enrollmentDomainModel == null)
            {
                return NotFound();
            }

            _context.Enrollments.Remove(enrollmentDomainModel);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}