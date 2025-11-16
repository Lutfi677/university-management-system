using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Entities
{

    public class Enrollment : BaseEntity
    {
        [Key]
        public int EnrollmentId { get; set; }

        [Required] 
        public int StudentId { get; set; }
        
        [Required]
        public int CourseId { get; set; }

        public DateTime EnrollmentDate { get; set; }
        
        [MaxLength(2)]
        public string? Grade {get; set;}

        public bool IsActive { get; set; } = true;

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }
}