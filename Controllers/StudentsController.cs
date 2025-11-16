using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using UniversitySystem.Models.DTOs;
using UniversitySystem.Services.Interfaces;


namespace UniversitySystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Policy = "InstructorOrAdminOnly")]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudents()
        {
            try
            {
                var students = await _studentService.GetAllStudentsAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving students");
                return StatusCode(500, new {message = "An error occurred while retrieving students"});
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(int id)
        {
            try
            {
                var student = await _studentService.GetStudentByIdAsync(id);

                if (student == null)
                {
                    return NotFound(new {message = "Student not found"});
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student with ID {StudentId}", id);

                return StatusCode(500, new {message = "An error occurred while retrieving student"});
            }
        }

        [HttpGet("by-email/{email}")]
        public async Task<ActionResult<StudentDto>> GetStudentByEmail(string email)
        {
            try
            {
                var student = await _studentService.GetStudentByEmailAsync(email);

                if (student == null)
                {
                    return NotFound(new {message = "Student not found"});
                }
                return Ok(student);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student with email {Email}", email);

                return StatusCode(500, new {message = "An error occurred while retrieving student"});
            }
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<StudentDto>> CreateNewStudent([FromBody]CreateStudentDto createStudentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var newStudent = await _studentService.CreateStudentAsync(createStudentDto);

                return CreatedAtAction(nameof(GetStudent), new
                {
                    id = newStudent.StudentId
                }, newStudent);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating new student");

                return StatusCode(500, new {message = "An error occurred while creating new student"});
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<StudentDto>> UpdateStudent(int id, [FromBody] UpdateStudentDto updateStudentDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                var student = await _studentService.UpdateStudentAsync(id, updateStudentDto);

                return Ok(student);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student with ID {StudentId}", id);

                return StatusCode(500, new {message = "An error occurred while updating student"});
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            try
            {
                await _studentService.DeleteStudentAsync(id);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student with ID {StudentId}", id);
                return StatusCode(500, new {message = "An error occurred while deleting student"});
            }
        }

        [HttpGet("department/{departmentId}")]
        [Authorize(Policy = "InstructorOrAdminOnly")]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetStudentsByDepartmentId(int departmentId)
        {
            try
            {
                var students = await _studentService.GetStudentsByDepartmentAsync(departmentId);

                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving students through their department");

                return StatusCode(500, new{message = "An error occurred while retrieving students"});
            }
        }
    }

}