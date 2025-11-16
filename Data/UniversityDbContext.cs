using Microsoft.EntityFrameworkCore;
using UniversitySystem.Models.Entities;
using UniversitySystem.Extensions;


namespace UniversitySystem.Data
{

    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options) : base(options)
        { }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName()?.ToSnakeCase());

                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.GetColumnName().ToSnakeCase());
                }

                foreach (var key in entity.GetKeys())
                {
                    key.SetName(key.GetName()?.ToSnakeCase());
                }

                foreach (var index in entity.GetIndexes())
                {
                    index.SetDatabaseName(index.GetDatabaseName()?.ToSnakeCase());
                }
                
            }
            ConfigureDepartment(modelBuilder);
            ConfigureStudent(modelBuilder);
            ConfigureCourse(modelBuilder);
            ConfigureInstructor(modelBuilder);
            ConfigureEnrollment(modelBuilder);
            
            SeedData(modelBuilder);
        }

        private void ConfigureDepartment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(entity =>
            {
                entity.HasKey(e => e.DepartmentId);
                entity.HasIndex(e => e.Code).IsUnique();
                entity.Property(e => e.Budget).HasPrecision(18, 2);
            });
        }

        private void ConfigureStudent(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
                {
                    entity.HasKey(e => e.StudentId);
                    entity.HasIndex(e => e.Email).IsUnique();
                    entity.HasIndex(e => e.StudentNumber).IsUnique();
                    entity.HasOne(e => e.Department).WithMany(d => d.Students).HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
                    
                });
        }

        private void ConfigureCourse(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.HasIndex(e => e.CourseCode).IsUnique();
                entity.HasOne(e => e       .Department)
                    .WithMany(d => d.Courses)
                    .HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureInstructor(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Instructor>(entity =>
            {
                entity.HasKey(e => e.InstructorId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasOne(e => e.Department)
                    .WithMany(d => d.Instructors)
                    .HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void ConfigureEnrollment(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId).OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new{ e.StudentId, e.CourseId }).IsUnique();
            });
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Use fixed datetime values for seeding
            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    
            // Seed Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "Computer Science", Code = "CS", Budget = 500000, CreatedAt = fixedDate, UpdatedAt = fixedDate },
                new Department { DepartmentId = 2, Name = "Mathematics", Code = "MATH", Budget = 300000, CreatedAt = fixedDate, UpdatedAt = fixedDate },
                new Department { DepartmentId = 3, Name = "Physics", Code = "PHYS", Budget = 400000, CreatedAt = fixedDate, UpdatedAt = fixedDate },
                new Department { DepartmentId = 4, Name = "Business Administration", Code = "BA", Budget = 600000, CreatedAt = fixedDate, UpdatedAt = fixedDate }
            );
        }

        


    }

}