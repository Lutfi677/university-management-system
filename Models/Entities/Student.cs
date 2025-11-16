using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Entities
{

    public class Student : BaseEntity
    {
        [Key] 
        public int StudentId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string StudentNumber { get; set; } = string.Empty;

        public DateTime EnrollmentDate { get; set; }

        [Required] 
        public int DepartmentId { get; set; }

        public string? SupabaseUserId { get; set; }

        public Department Department { get; set; } = null!;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

    }
}