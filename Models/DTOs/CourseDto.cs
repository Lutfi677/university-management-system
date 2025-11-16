namespace UniversitySystem.Models.DTOs
{

    public class CourseDto
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int? InstructorId { get; set; }
        public string? InstructorName { get; set; }
    }

    public class CreateCourseDto
    {
        public string CourseCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
        public int? InstructorId { get; set; }

    }

    public class UpdateCourseDto
    {
        public string CourseCode { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } 
        public int Credits { get; set; }
        public int DepartmentId { get; set; }
        public int? InstructorId { get; set; }
    }
}