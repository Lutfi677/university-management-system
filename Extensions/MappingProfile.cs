using AutoMapper;
using UniversitySystem.Models.DTOs;
using UniversitySystem.Models.Entities;

namespace UniversitySystem.Extensions
{

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentDto>().ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));
            
            CreateMap<CreateStudentDto, Student>().ForMember(dest => dest.EnrollmentDate, opt => opt.MapFrom(src => DateTime.UtcNow));
            
            CreateMap<UpdateStudentDto, Student>().ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            
            
            CreateMap<Course, CourseDto>().ForMember(dest => dest.DepartmentName , opt => opt.MapFrom(src => src.Department.Name)).ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor != null ? $"{src.Instructor.FirstName} {src.Instructor.LastName}" : null));
            
            CreateMap<CreateCourseDto, Course>();
            
            CreateMap<UpdateCourseDto, Course>().ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            
        }

    }
}