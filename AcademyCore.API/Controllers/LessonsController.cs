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
    public class LessonsController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public LessonsController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters, [FromQuery] int? sectionId)
        {
            var lessonsQuery = _context.Lessons.AsQueryable();

            if (sectionId.HasValue)
            {
                lessonsQuery = lessonsQuery.Where(x => x.SectionId == sectionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterOn) && !string.IsNullOrWhiteSpace(queryParameters.FilterQuery))
            {
                if (queryParameters.FilterOn.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    lessonsQuery = lessonsQuery.Where(x => x.Title.Contains(queryParameters.FilterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
            {
                if (queryParameters.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    lessonsQuery = queryParameters.IsAscending ? lessonsQuery.OrderBy(x => x.Title) : lessonsQuery.OrderByDescending(x => x.Title);
                }
                else if (queryParameters.SortBy.Equals("SortOrder", StringComparison.OrdinalIgnoreCase))
                {
                    lessonsQuery = queryParameters.IsAscending ? lessonsQuery.OrderBy(x => x.SortOrder) : lessonsQuery.OrderByDescending(x => x.SortOrder);
                }
            }
            else
            {
                lessonsQuery = lessonsQuery.OrderBy(x => x.SortOrder);
            }

            var skipResults = (queryParameters.PageNumber - 1) * queryParameters.PageSize;
            var lessons = await lessonsQuery.Skip(skipResults).Take(queryParameters.PageSize).ToListAsync();

            var lessonDtos = lessons.Select(lesson => new LessonDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                VideoUrl = lesson.VideoUrl,
                SortOrder = lesson.SortOrder,
                SectionId = lesson.SectionId
            }).ToList();

            return Ok(lessonDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var lesson = await _context.Lessons.FindAsync(id);

            if (lesson == null)
            {
                return NotFound();
            }

            var lessonDto = new LessonDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                VideoUrl = lesson.VideoUrl,
                SortOrder = lesson.SortOrder,
                SectionId = lesson.SectionId
            };

            return Ok(lessonDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateLessonDto createLessonDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var sectionExists = await _context.Sections.AnyAsync(x => x.Id == createLessonDto.SectionId);
            if (!sectionExists)
            {
                return BadRequest("Specified section does not exist.");
            }

            var lessonDomainModel = new Lesson
            {
                Title = createLessonDto.Title,
                VideoUrl = createLessonDto.VideoUrl,
                SortOrder = createLessonDto.SortOrder,
                SectionId = createLessonDto.SectionId
            };

            await _context.Lessons.AddAsync(lessonDomainModel);
            await _context.SaveChangesAsync();

            var lessonDto = new LessonDto
            {
                Id = lessonDomainModel.Id,
                Title = lessonDomainModel.Title,
                VideoUrl = lessonDomainModel.VideoUrl,
                SortOrder = lessonDomainModel.SortOrder,
                SectionId = lessonDomainModel.SectionId
            };

            return CreatedAtAction(nameof(GetById), new { id = lessonDto.Id }, lessonDto);
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateLessonDto updateLessonDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var lessonDomainModel = await _context.Lessons.FindAsync(id);

            if (lessonDomainModel == null)
            {
                return NotFound();
            }

            lessonDomainModel.Title = updateLessonDto.Title;
            lessonDomainModel.VideoUrl = updateLessonDto.VideoUrl;
            lessonDomainModel.SortOrder = updateLessonDto.SortOrder;

            await _context.SaveChangesAsync();

            var lessonDto = new LessonDto
            {
                Id = lessonDomainModel.Id,
                Title = lessonDomainModel.Title,
                VideoUrl = lessonDomainModel.VideoUrl,
                SortOrder = lessonDomainModel.SortOrder,
                SectionId = lessonDomainModel.SectionId
            };

            return Ok(lessonDto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var lessonDomainModel = await _context.Lessons.FindAsync(id);

            if (lessonDomainModel == null)
            {
                return NotFound();
            }

            _context.Lessons.Remove(lessonDomainModel);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}