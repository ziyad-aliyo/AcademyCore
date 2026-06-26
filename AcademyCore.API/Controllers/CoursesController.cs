using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AcademyCore.API.Data;
using AcademyCore.API.Models.DTO;
using AcademyCore.API.Models.Domain;

namespace AcademyCore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public CoursesController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters)
        {
            var coursesQuery = _context.Courses.AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterOn) && !string.IsNullOrWhiteSpace(queryParameters.FilterQuery))
            {
                if (queryParameters.FilterOn.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    coursesQuery = coursesQuery.Where(x => x.Title.Contains(queryParameters.FilterQuery));
                }
                else if (queryParameters.FilterOn.Equals("InstructorName", StringComparison.OrdinalIgnoreCase))
                {
                    coursesQuery = coursesQuery.Where(x => x.InstructorName.Contains(queryParameters.FilterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
            {
                if (queryParameters.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    coursesQuery = queryParameters.IsAscending ? coursesQuery.OrderBy(x => x.Title) : coursesQuery.OrderByDescending(x => x.Title);
                }
                else if (queryParameters.SortBy.Equals("Price", StringComparison.OrdinalIgnoreCase))
                {
                    coursesQuery = queryParameters.IsAscending ? coursesQuery.OrderBy(x => x.Price) : coursesQuery.OrderByDescending(x => x.Price);
                }
            }

            var skipResults = (queryParameters.PageNumber - 1) * queryParameters.PageSize;
            var courses = await coursesQuery.Skip(skipResults).Take(queryParameters.PageSize).ToListAsync();

            return Ok(courses);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCourseDto createCourseDto)
        {
            var courseDomainModel = new Course
            {
                Title = createCourseDto.Title,
                Description = createCourseDto.Description,
                Price = createCourseDto.Price,
                InstructorName = createCourseDto.InstructorName,
                CategoryId = createCourseDto.CategoryId
            };

            await _context.Courses.AddAsync(courseDomainModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = courseDomainModel.Id }, courseDomainModel);
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateCourseDto updateCourseDto)
        {
            var courseDomainModel = await _context.Courses.FindAsync(id);
            if (courseDomainModel == null)
            {
                return NotFound();
            }

            courseDomainModel.Title = updateCourseDto.Title;
            courseDomainModel.Description = updateCourseDto.Description;
            courseDomainModel.Price = updateCourseDto.Price;
            courseDomainModel.CategoryId = updateCourseDto.CategoryId;

            await _context.SaveChangesAsync();
            return Ok(courseDomainModel);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var courseDomainModel = await _context.Courses.FindAsync(id);
            if (courseDomainModel == null)
            {
                return NotFound();
            }

            _context.Courses.Remove(courseDomainModel);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}