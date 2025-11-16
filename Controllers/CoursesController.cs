using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UniversitySystem.Models.DTOs;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;
        private readonly ILogger _logger;

        public CoursesController(ICourseService courseService, ILogger<CoursesController> logger)
        {
            _courseService = courseService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize (Policy = "AdminOnly")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetAllCourses()
        {
            try
            {
                var courses = await _courseService.GetAllCoursesAsync();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving all courses");
                return StatusCode(500, "Error retrieving all courses");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<CourseDto>> GetCourse(int id)
        {
            try
            {
                var course = await _courseService.GetCourseByIdAsync(id);

                if (course == null)
                {
                    return NotFound(new { message = "Course not found" });
                }
                return Ok(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving course with ID {CourseId}", id);

                return StatusCode(500, "Error retrieving course by ID");
            }
        }

        [HttpGet("by-code/{courseCode}")]
        public async Task<ActionResult<CourseDto>> GetCourseByCode(string courseCode)
        {
            try
            {
                var course = await _courseService.GetCourseByCodeAsync(courseCode);

                if (course == null)
                {
                    return NotFound(new { message = "Course not found" });
                }
                return Ok(course);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving course with code {CourseCode}", courseCode);
                return StatusCode(500, "Error retrieving course by code.");
            }
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<CourseDto>> CreateCourse([FromBody]CreateCourseDto createCourseDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var newCourse = await _courseService.CreateCourseAsync(createCourseDto);

                return CreatedAtAction(nameof(GetCourse), new
                {
                    id = newCourse.CourseId
                }, newCourse);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating course");

                return StatusCode(500, "Error creating course");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<CourseDto>> UpdateCourse(int id,
            [FromBody] UpdateCourseDto updateCourseDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var course = await _courseService.UpdateCourseAsync(id, updateCourseDto);

                return Ok(course);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating course of ID {id}", id);
                return StatusCode(500, "Error updating course");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> DeleteCourse(int id)
        {
            try
            {
                await _courseService.DeleteCourseAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting course with ID {id}", id);
                return StatusCode(500, "Error deleting course");
            }
        }

    }
}