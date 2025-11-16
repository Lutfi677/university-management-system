using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Entities
{
    public class Course : BaseEntity
    {
        [Key] 
        public int CourseId { get; set; }

        [Required] 
        [MaxLength(50)] 
        public string CourseCode { get; set; } = String.Empty;

        [Required] 
        [MaxLength(200)] 
        public string Title { get; set; } = String.Empty;

        public string? Description { get; set; }
        
        [Required] 
        [Range(1,6)]
        public int Credits {get; set;}

        [Required] 
        public int DepartmentId { get; set; }
        
        public int? InstructorId {get; set;}

        public Department Department { get; set; } = null!;
        public Instructor? Instructor {get; set;}
        public ICollection<Enrollment> Enrollments {get; set;} = new List<Enrollment>();


    }
}

