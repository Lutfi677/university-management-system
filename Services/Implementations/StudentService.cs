using AutoMapper;
using Microsoft.EntityFrameworkCore;
using UniversitySystem.Data;
using UniversitySystem.Models.DTOs;
using UniversitySystem.Models.Entities;
using UniversitySystem.Services.Interfaces;

namespace UniversitySystem.Services.Implementations
{

    public class StudentService : IStudentService
    {
        private readonly UniversityDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<StudentService> _logger;

        public StudentService(UniversityDbContext context, IMapper mapper, ILogger<StudentService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
        {
            try
            {
                var students = await _context.Students.Include(s => s.Department).OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync();
                
                return _mapper.Map<IEnumerable<StudentDto>>(students);
            }
            catch (Exception ex)
            {
               _logger.LogError(ex,"Error retrieving all students");
               throw;
            }
        }

        public async Task<StudentDto?> GetStudentByIdAsync(int id)
        {
            try
            {
               var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.StudentId == id);
               
               return student == null ? null : _mapper.Map<StudentDto>(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex , "Error retrieving  student with ID {StudentId}", id);
                throw;
            }
        }

        public async Task<StudentDto?> GetStudentByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email cannot be null or empty", nameof(email));
            }

            try
            {
                var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Email == email);

                return student == null ? null : _mapper.Map<StudentDto>(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student with email {Email}", email);
                throw;
            }
        }

        public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
        {
            try
            {
                // Check for existing email or student number in a single query
                var existingStudent = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == createStudentDto.Email || s.StudentNumber == createStudentDto.StudentNumber);

                if (existingStudent != null)
                {
                    if (existingStudent.Email == createStudentDto.Email)
                    {
                        throw new InvalidOperationException("A student with this email already exists");
                    }
                    throw new InvalidOperationException("A student with this student number already exists");
                }

                var department = await _context.Departments.FirstOrDefaultAsync(d => d.DepartmentId == createStudentDto.DepartmentId);

                if (department == null)
                {
                    throw new InvalidOperationException("Department not found");
                }

                var student = _mapper.Map<Student>(createStudentDto);
                student.EnrollmentDate = DateTime.UtcNow;

                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                // Load the Department navigation property
                await _context.Entry(student).Reference(s => s.Department).LoadAsync();

                _logger.LogInformation("Created a new student with ID {StudentId}", student.StudentId);

                return _mapper.Map<StudentDto>(student);
            }
            catch (Exception ex)
            {
               _logger.LogError(ex, "Error creating student");
               throw;
            }
        }

        public async Task<StudentDto> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
        {
            try
            {
                var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.StudentId == id);

                if (student == null)
                {
                    throw new InvalidOperationException("This student doesn't exist");
                }

                // Check if email is being changed and validate uniqueness
                if (student.Email != updateStudentDto.Email)
                {
                    var existingStudent = await _context.Students.FirstOrDefaultAsync(s =>
                        s.Email == updateStudentDto.Email && s.StudentId != id);

                    if (existingStudent != null)
                    {
                        throw new InvalidOperationException("A student with this email already exists");
                    }
                }

                // Validate department exists
                var department = await _context.Departments.FirstOrDefaultAsync(d =>
                    d.DepartmentId == updateStudentDto.DepartmentId);

                if (department == null)
                {
                    throw new InvalidOperationException("Department not found");
                }

                // Apply all updates
                _mapper.Map(updateStudentDto, student);
                student.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated a student with ID {StudentId}", student.StudentId);

                return _mapper.Map<StudentDto>(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student with ID {StudentId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                var student = await _context.Students.FirstOrDefaultAsync(s => s.StudentId == id);

                if (student == null)
                {
                    throw new InvalidOperationException("This student doesn't exist");
                }

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted a student with ID {StudentId}", id);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student with ID {StudentId}", id);
                throw;
            }
        }
        public async Task<IEnumerable<StudentDto>> GetStudentsByDepartmentAsync(int departmentId)
        {
            try
            {
                var students = await _context.Students.Include(s => s.Department).Where(s => s.DepartmentId == departmentId).OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync();
                
                return _mapper.Map<IEnumerable<StudentDto>>(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex , "Error retrieving students for department {DepartmentId}", departmentId);
                throw;
            }
        }
    }
}