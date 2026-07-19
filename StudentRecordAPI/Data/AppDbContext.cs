
using Microsoft.EntityFrameworkCore;
using StudentRecordAPI.Model;

namespace StudentRecordAPI.Data
{
    //    public class AppDbContext : DbContext
    //    {
    //        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    //        // DbSets for the domain
    //        public DbSet<Student> Students { get; set; } = null!;
    //        public DbSet<Department> Departments { get; set; } = null!;
    //        public DbSet<Course> Courses { get; set; } = null!;
    //        public DbSet<Enrollment> Enrollments { get; set; } = null!;

    //        protected override void OnModelCreating(
    //      ModelBuilder modelBuilder)
    //        {
    //            base.OnModelCreating(modelBuilder);

    //            /*
    //             * Department names must be unique.
    //             *
    //             * The service checks this rule before saving,
    //             * while this index provides database-level protection.
    //             */
    //            modelBuilder.Entity<Department>()
    //                .HasIndex(department => department.Name)
    //                .IsUnique();

    //            /*
    //             * Department one-to-many Student relationship.
    //             *
    //             * One department can have many students.
    //             * Every student must belong to one department.
    //             */
    //            modelBuilder.Entity<Student>()
    //                .HasOne(student => student.Department)
    //                .WithMany(department => department.Students)
    //                .HasForeignKey(student => student.DepartmentId)
    //                .OnDelete(DeleteBehavior.Restrict);

    //            /*
    //             * Department one-to-many Course relationship.
    //             *
    //             * One department can have many courses.
    //             * Every course belongs to one department.
    //             */
    //            modelBuilder.Entity<Course>()
    //                .HasOne(course => course.Department)
    //                .WithMany(department => department.Courses)
    //                .HasForeignKey(course => course.DepartmentId)
    //                .OnDelete(DeleteBehavior.Restrict);

    //            /*
    //             * Student one-to-many Enrollment relationship.
    //             */
    //            modelBuilder.Entity<Enrollment>()
    //                .HasOne(enrollment => enrollment.Student)
    //                .WithMany(student => student.Enrollments)
    //                .HasForeignKey(enrollment => enrollment.StudentId)
    //                .OnDelete(DeleteBehavior.Cascade);

    //            /*
    //             * Course one-to-many Enrollment relationship.
    //             */
    //            modelBuilder.Entity<Enrollment>()
    //                .HasOne(enrollment => enrollment.Course)
    //                .WithMany(course => course.Enrollments)
    //                .HasForeignKey(enrollment => enrollment.CourseId)
    //                .OnDelete(DeleteBehavior.Cascade);

    //            /*
    //             * Composite unique index.
    //             *
    //             * StudentId alone is not unique.
    //             * CourseId alone is not unique.
    //             *
    //             * The combination prevents the same student
    //             * from enrolling in the same course twice.
    //             */
    //            modelBuilder.Entity<Enrollment>()
    //                .HasIndex(enrollment => new
    //                {
    //                    enrollment.StudentId,
    //                    enrollment.CourseId
    //                })
    //                .IsUnique();
    //        }

    //    }
    //}


    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Department names must be unique.
            modelBuilder.Entity<Department>()
                .HasIndex(department => department.Name)
                .IsUnique();

            // One department has many students.
            modelBuilder.Entity<Student>()
                .HasOne(student => student.Department)
                .WithMany(department => department.Students)
                .HasForeignKey(student => student.DepartmentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // One department has many courses.
            modelBuilder.Entity<Course>()
                .HasOne(course => course.Department)
                .WithMany(department => department.Courses)
                .HasForeignKey(course => course.DepartmentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // One student can have many enrollment records.
            modelBuilder.Entity<Enrollment>()
                .HasOne(enrollment => enrollment.Student)
                .WithMany(student => student.Enrollments)
                .HasForeignKey(enrollment => enrollment.StudentId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // One course can have many enrollment records.
            modelBuilder.Entity<Enrollment>()
                .HasOne(enrollment => enrollment.Course)
                .WithMany(course => course.Enrollments)
                .HasForeignKey(enrollment => enrollment.CourseId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent the same student from enrolling in the same course twice.
            modelBuilder.Entity<Enrollment>()
                .HasIndex(enrollment => new
                {
                    enrollment.StudentId,
                    enrollment.CourseId
                })
                .IsUnique();

            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            // Departments must be seeded first because
            // Students and Courses depend on them.
            modelBuilder.Entity<Department>().HasData(
                new Department
                {
                    Id = 1,
                    Name = "Computer Science",
                    Code = "CSC"
                },
                new Department
                {
                    Id = 2,
                    Name = "Business Administration",
                    Code = "BUS"
                },
                new Department
                {
                    Id = 3,
                    Name = "Engineering",
                    Code = "ENG"
                }
            );

            // Every seeded student uses an existing DepartmentId.
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FullName = "Amina Yusuf",
                    Email = "amina.yusuf@example.com",
                    Age = 20,
                    EnrolmentDate = new DateTime(2025, 9, 10),
                    DepartmentId = 1
                },
                new Student
                {
                    Id = 2,
                    FullName = "Chinedu Okafor",
                    Email = "chinedu.okafor@example.com",
                    Age = 22,
                    EnrolmentDate = new DateTime(2024, 9, 12),
                    DepartmentId = 3
                },
                new Student
                {
                    Id = 3,
                    FullName = "Fatima Bello",
                    Email = "fatima.bello@example.com",
                    Age = 19,
                    EnrolmentDate = new DateTime(2025, 9, 15),
                    DepartmentId = 2
                },
                new Student
                {
                    Id = 4,
                    FullName = "David Adewale",
                    Email = "david.adewale@example.com",
                    Age = 24,
                    EnrolmentDate = new DateTime(2023, 9, 11),
                    DepartmentId = 1
                }
            );

            // Every seeded course uses an existing DepartmentId.
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Title = "Introduction to Programming",
                    Credits = 3,
                    DepartmentId = 1
                },
                new Course
                {
                    Id = 2,
                    Title = "Database Systems",
                    Credits = 4,
                    DepartmentId = 1
                },
                new Course
                {
                    Id = 3,
                    Title = "Business Management",
                    Credits = 3,
                    DepartmentId = 2
                },
                new Course
                {
                    Id = 4,
                    Title = "Financial Accounting",
                    Credits = 3,
                    DepartmentId = 2
                },
                new Course
                {
                    Id = 5,
                    Title = "Engineering Mathematics",
                    Credits = 4,
                    DepartmentId = 3
                },
                new Course
                {
                    Id = 6,
                    Title = "Technical Drawing",
                    Credits = 2,
                    DepartmentId = 3
                }
            );

            /*
             * Each StudentId and CourseId combination must be unique.
             * This seed data does not repeat any combination.
             */
            modelBuilder.Entity<Enrollment>().HasData(
                new Enrollment
                {
                    Id = 1,
                    StudentId = 1,
                    CourseId = 1,
                    EnrollmentDate = new DateTime(2025, 9, 20),
                    Grade = "A"
                },
                new Enrollment
                {
                    Id = 2,
                    StudentId = 1,
                    CourseId = 2,
                    EnrollmentDate = new DateTime(2025, 9, 20),
                    Grade = null
                },
                new Enrollment
                {
                    Id = 3,
                    StudentId = 2,
                    CourseId = 5,
                    EnrollmentDate = new DateTime(2024, 9, 20),
                    Grade = "B"
                },
                new Enrollment
                {
                    Id = 4,
                    StudentId = 2,
                    CourseId = 6,
                    EnrollmentDate = new DateTime(2024, 9, 20),
                    Grade = "A"
                },
                new Enrollment
                {
                    Id = 5,
                    StudentId = 3,
                    CourseId = 3,
                    EnrollmentDate = new DateTime(2025, 9, 22),
                    Grade = null
                },
                new Enrollment
                {
                    Id = 6,
                    StudentId = 3,
                    CourseId = 4,
                    EnrollmentDate = new DateTime(2025, 9, 22),
                    Grade = null
                },
                new Enrollment
                {
                    Id = 7,
                    StudentId = 4,
                    CourseId = 1,
                    EnrollmentDate = new DateTime(2023, 9, 18),
                    Grade = "B"
                },
                new Enrollment
                {
                    Id = 8,
                    StudentId = 4,
                    CourseId = 2,
                    EnrollmentDate = new DateTime(2023, 9, 18),
                    Grade = "A"
                }
            );
        }
    }
}