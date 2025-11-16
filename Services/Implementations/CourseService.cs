using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Data;
using UniversitySystem.Models.DTOs;
using UniversitySystem.Models.Entities;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Services.Implementations
{
    public class CourseService : ICourseService
    {
        private readonly UniversityDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CourseService> _logger;
        
        //Main Constructor
        public CourseService(UniversityDbContext context, IMapper mapper, ILogger<CourseService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }
        
        
        
        public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
        {
            try
            {
                var courses = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .OrderBy(c => c.CourseCode)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CourseDto>>(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all courses");
                throw;
            }
        }

        public async Task<CourseDto?> GetCourseByIdAsync(int id)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .FirstOrDefaultAsync(c => c.CourseId == id);

                return course == null ? null : _mapper.Map<CourseDto>(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course with ID {CourseId}", id);
                throw;
            }
        }

        public async Task<CourseDto?> GetCourseByCodeAsync(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                throw new ArgumentException("Course code cannot be null or empty", nameof(courseCode));
            }

            try
            {
                var course = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .FirstOrDefaultAsync(c => c.CourseCode == courseCode);

                return course == null ? null : _mapper.Map<CourseDto>(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course with code {CourseCode}", courseCode);
                throw;
            }
        }

        public async Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto)
        {
            try
            {
             
                var existingCourse = await _context.Courses
                    .FirstOrDefaultAsync(c => c.CourseCode == createCourseDto.CourseCode);

                if (existingCourse != null)
                {
                    throw new InvalidOperationException("A course with this course code already exists");
                }

               
                var department = await _context.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentId == createCourseDto.DepartmentId);

                if (department == null)
                {
                    throw new InvalidOperationException("Department not found");
                }

                
                if (createCourseDto.InstructorId.HasValue)
                {
                    var instructor = await _context.Instructors
                        .FirstOrDefaultAsync(i => i.InstructorId == createCourseDto.InstructorId.Value);

                    if (instructor == null)
                    {
                        throw new InvalidOperationException("Instructor not found");
                    }
                }

                var course = _mapper.Map<Course>(createCourseDto);

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                
                await _context.Entry(course).Reference(c => c.Department).LoadAsync();
                if (course.InstructorId.HasValue)
                {
                    await _context.Entry(course).Reference(c => c.Instructor).LoadAsync();
                }

                _logger.LogInformation("Created a new course with ID {CourseId}", course.CourseId);

                return _mapper.Map<CourseDto>(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                throw;
            }
        }

        public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto)
        {
            try
            {
                var course = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .FirstOrDefaultAsync(c => c.CourseId == id);

                if (course == null)
                {
                    throw new InvalidOperationException("This course doesn't exist");
                }

                
                if (course.CourseCode != updateCourseDto.CourseCode)
                {
                    var existingCourse = await _context.Courses
                        .FirstOrDefaultAsync(c => c.CourseCode == updateCourseDto.CourseCode && c.CourseId != id);

                    if (existingCourse != null)
                    {
                        throw new InvalidOperationException("A course with this course code already exists");
                    }
                }

                // Validate department exists
                var department = await _context.Departments
                    .FirstOrDefaultAsync(d => d.DepartmentId == updateCourseDto.DepartmentId);

                if (department == null)
                {
                    throw new InvalidOperationException("Department not found");
                }

                // Validate instructor exists if provided
                if (updateCourseDto.InstructorId.HasValue)
                {
                    var instructor = await _context.Instructors
                        .FirstOrDefaultAsync(i => i.InstructorId == updateCourseDto.InstructorId.Value);

                    if (instructor == null)
                    {
                        throw new InvalidOperationException("Instructor not found");
                    }
                }

                // Apply all updates
                _mapper.Map(updateCourseDto, course);
                course.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated course with ID {CourseId}", course.CourseId);

                return _mapper.Map<CourseDto>(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course with ID {CourseId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var course = await _context.Courses.FirstOrDefaultAsync(c => c.CourseId == id);

                if (course == null)
                {
                    throw new InvalidOperationException("This course doesn't exist");
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted course with ID {CourseId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course with ID {CourseId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>> GetCourseByDepartmentAsync(int departmentId)
        {
            try
            {
                var courses = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .Where(c => c.DepartmentId == departmentId)
                    .OrderBy(c => c.CourseCode)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CourseDto>>(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses for department {DepartmentId}", departmentId);
                throw;
            }
        }

        public async Task<IEnumerable<CourseDto>> GetCourseByInstructorAsync(int instructorId)
        {
            try
            {
                var courses = await _context.Courses
                    .Include(c => c.Department)
                    .Include(c => c.Instructor)
                    .Where(c => c.InstructorId == instructorId)
                    .OrderBy(c => c.CourseCode)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CourseDto>>(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving courses for instructor {InstructorId}", instructorId);
                throw;
            }
        }
    }
}