using UniversitySystem.Models.DTOs;

namespace UniversitySystem.Services.Interfaces
{

    public interface ICourseService
    {
        Task<IEnumerable<CourseDto>> GetAllCoursesAsync();
        Task<CourseDto?> GetCourseByIdAsync(int id);
        Task<CourseDto?> GetCourseByCodeAsync(string courseCode);
        Task<CourseDto> CreateCourseAsync(CreateCourseDto createCourseDto);
        Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto updateCourseDto);
        Task<bool> DeleteCourseAsync(int id);
        Task<IEnumerable<CourseDto>> GetCourseByDepartmentAsync(int departmentId);
        Task<IEnumerable<CourseDto>> GetCourseByInstructorAsync(int instructorId);
    }
}