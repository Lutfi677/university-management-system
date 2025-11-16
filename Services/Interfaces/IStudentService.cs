using UniversitySystem.Models.DTOs;
using UniversitySystem.Models.Entities;

namespace UniversitySystem.Services.Interfaces
{

    public interface IStudentService
    {
        Task<IEnumerable<StudentDto>> GetAllStudentsAsync();
        Task<StudentDto?> GetStudentByIdAsync( int id);
        Task<StudentDto?> GetStudentByEmailAsync( string email);
        Task<StudentDto> CreateStudentAsync (CreateStudentDto createStudentDto);
        Task<StudentDto> UpdateStudentAsync (int id , UpdateStudentDto updateStudentDto);
        Task<bool> DeleteStudentAsync(int id);
        Task<IEnumerable<StudentDto>> GetStudentsByDepartmentAsync(int departmentId);
    }
}