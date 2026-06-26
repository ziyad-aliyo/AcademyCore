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
    public class SectionsController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public SectionsController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters, [FromQuery] int? courseId)
        {
            var sectionsQuery = _context.Sections.AsQueryable();

            if (courseId.HasValue)
            {
                sectionsQuery = sectionsQuery.Where(x => x.CourseId == courseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterOn) && !string.IsNullOrWhiteSpace(queryParameters.FilterQuery))
            {
                if (queryParameters.FilterOn.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    sectionsQuery = sectionsQuery.Where(x => x.Title.Contains(queryParameters.FilterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
            {
                if (queryParameters.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    sectionsQuery = queryParameters.IsAscending ? sectionsQuery.OrderBy(x => x.Title) : sectionsQuery.OrderByDescending(x => x.Title);
                }
            }

            var skipResults = (queryParameters.PageNumber - 1) * queryParameters.PageSize;
            var sections = await sectionsQuery.Skip(skipResults).Take(queryParameters.PageSize).ToListAsync();

            var sectionDtos = sections.Select(section => new SectionDto
            {
                Id = section.Id,
                Title = section.Title,
                CourseId = section.CourseId
            }).ToList();

            return Ok(sectionDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var section = await _context.Sections.FindAsync(id);

            if (section == null)
            {
                return NotFound();
            }

            var sectionDto = new SectionDto
            {
                Id = section.Id,
                Title = section.Title,
                CourseId = section.CourseId
            };

            return Ok(sectionDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateSectionDto createSectionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var courseExists = await _context.Courses.AnyAsync(x => x.Id == createSectionDto.CourseId);
            if (!courseExists)
            {
                return BadRequest("Specified course does not exist.");
            }

            var sectionDomainModel = new Section
            {
                Title = createSectionDto.Title,
                CourseId = createSectionDto.CourseId
            };

            await _context.Sections.AddAsync(sectionDomainModel);
            await _context.SaveChangesAsync();

            var sectionDto = new SectionDto
            {
                Id = sectionDomainModel.Id,
                Title = sectionDomainModel.Title,
                CourseId = sectionDomainModel.CourseId
            };

            return CreatedAtAction(nameof(GetById), new { id = sectionDto.Id }, sectionDto);
        }

        [HttpPut]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateSectionDto updateSectionDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var sectionDomainModel = await _context.Sections.FindAsync(id);

            if (sectionDomainModel == null)
            {
                return NotFound();
            }

            sectionDomainModel.Title = updateSectionDto.Title;

            await _context.SaveChangesAsync();

            var sectionDto = new SectionDto
            {
                Id = sectionDomainModel.Id,
                Title = sectionDomainModel.Title,
                CourseId = sectionDomainModel.CourseId
            };

            return Ok(sectionDto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var sectionDomainModel = await _context.Sections.FindAsync(id);

            if (sectionDomainModel == null)
            {
                return NotFound();
            }

            _context.Sections.Remove(sectionDomainModel);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}