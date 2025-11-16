using System.ComponentModel.DataAnnotations;

namespace UniversitySystem.Models.Entities
{
    public class Department : BaseEntity
    {
        [Key] 
        public int DepartmentId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } =  string.Empty;

        [Required]
        [MaxLength(10)]
        public string Code { get; set; } = string.Empty;

        public decimal Budget {get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<Course> Courses { get; set; } = new List<Course>();
        public ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

    }
}