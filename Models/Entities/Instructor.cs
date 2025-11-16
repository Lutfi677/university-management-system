using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Entities
{

    public class Instructor : BaseEntity
    {
        [Key] 
        public int InstructorId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName {get; set;} = String.Empty;
        
        [Required]
        [EmailAddress]
        public string Email {get; set;} = String.Empty;
        
        [Required]
        public int DepartmentId {get; set;}
        
        public string? SupabaseUserId { get; set; }

        public Department Department { get; set; } = null!;
        public ICollection<Course> Courses = new List<Course>();

    }
}