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
    public class ReviewsController : ControllerBase
    {
        private readonly AcademyCoreDbContext _context;

        public ReviewsController(AcademyCoreDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters, [FromQuery] int? courseId)
        {
            var reviewsQuery = _context.Reviews.AsQueryable();

            if (courseId.HasValue)
            {
                reviewsQuery = reviewsQuery.Where(x => x.CourseId == courseId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterOn) && !string.IsNullOrWhiteSpace(queryParameters.FilterQuery))
            {
                if (queryParameters.FilterOn.Equals("StudentName", StringComparison.OrdinalIgnoreCase))
                {
                    reviewsQuery = reviewsQuery.Where(x => x.StudentName.Contains(queryParameters.FilterQuery));
                }
                else if (queryParameters.FilterOn.Equals("Comment", StringComparison.OrdinalIgnoreCase))
                {
                    reviewsQuery = reviewsQuery.Where(x => x.Comment.Contains(queryParameters.FilterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
            {
                if (queryParameters.SortBy.Equals("Rating", StringComparison.OrdinalIgnoreCase))
                {
                    reviewsQuery = queryParameters.IsAscending ? reviewsQuery.OrderBy(x => x.Rating) : reviewsQuery.OrderByDescending(x => x.Rating);
                }
                else if (queryParameters.SortBy.Equals("CreatedAt", StringComparison.OrdinalIgnoreCase))
                {
                    reviewsQuery = queryParameters.IsAscending ? reviewsQuery.OrderBy(x => x.CreatedAt) : reviewsQuery.OrderByDescending(x => x.CreatedAt);
                }
            }
            else
            {
                reviewsQuery = reviewsQuery.OrderByDescending(x => x.CreatedAt);
            }

            var skipResults = (queryParameters.PageNumber - 1) * queryParameters.PageSize;
            var reviews = await reviewsQuery.Skip(skipResults).Take(queryParameters.PageSize).ToListAsync();

            var reviewDtos = reviews.Select(review => new ReviewDto
            {
                Id = review.Id,
                CourseId = review.CourseId,
                StudentName = review.StudentName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            }).ToList();

            return Ok(reviewDtos);
        }

        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            var reviewDto = new ReviewDto
            {
                Id = review.Id,
                CourseId = review.CourseId,
                StudentName = review.StudentName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return Ok(reviewDto);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create([FromBody] CreateReviewDto createReviewDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var courseExists = await _context.Courses.AnyAsync(x => x.Id == createReviewDto.CourseId);
            if (!courseExists)
            {
                return BadRequest("Specified course does not exist.");
            }

            var reviewDomainModel = new Review
            {
                CourseId = createReviewDto.CourseId,
                StudentName = createReviewDto.StudentName,
                Rating = createReviewDto.Rating,
                Comment = createReviewDto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Reviews.AddAsync(reviewDomainModel);
            await _context.SaveChangesAsync();

            var reviewDto = new ReviewDto
            {
                Id = reviewDomainModel.Id,
                CourseId = reviewDomainModel.CourseId,
                StudentName = reviewDomainModel.StudentName,
                Rating = reviewDomainModel.Rating,
                Comment = reviewDomainModel.Comment,
                CreatedAt = reviewDomainModel.CreatedAt
            };

            return CreatedAtAction(nameof(GetById), new { id = reviewDto.Id }, reviewDto);
        }

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var reviewDomainModel = await _context.Reviews.FindAsync(id);

            if (reviewDomainModel == null)
            {
                return NotFound();
            }

            _context.Reviews.Remove(reviewDomainModel);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}