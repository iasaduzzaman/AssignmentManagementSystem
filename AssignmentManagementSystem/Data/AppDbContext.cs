using AssignmentManagementSystem.Model.Domain;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;

namespace AssignmentManagementSystem.Data
{
     public class AppDbContext : DbContext
     {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }
            public DbSet<Assignment> Assignments { get; set; }
            public DbSet<ClassEntity> ClassEntities { get; set; }
            public DbSet<ClassSubject> ClassSubjects { get; set; }
            public DbSet<Student> Students { get; set; }
            public DbSet<Subject> Subjects { get; set; }
            public DbSet<Submission> Submissions { get; set; }
            public DbSet<Teacher> Teachers { get; set; }
            public DbSet<StudentEnrollment> StudentEnrollments { get; set; }
            public DbSet<TeacherAssignment> TeacherAssignments { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<Assignment>()
               .Property(a => a.Status)
               .HasConversion<string>()
               .HasMaxLength(20);

                modelBuilder.Entity<Submission>()
               .Property(s => s.Status)
               .HasConversion<string>()
               .HasMaxLength(30);

            // teacher seed data

            var teachers = new List<Teacher>
            {
              new Teacher
              {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                Name = "Mr. Rahim"
              },
              new Teacher
              {
                Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                Name = "Mr Mahfuz"
              }
            };
            modelBuilder.Entity<Teacher>().HasData(teachers);

            //class entity

            var classes = new List<ClassEntity>
            {
               new ClassEntity
               {
                 Id = Guid.Parse("40000000-0000-0000-0000-000000000001"),
                 Name = "Grade 10 - Section A"
               },
               new ClassEntity
               {
                 Id = Guid.Parse("40000000-0000-0000-0000-000000000002"),
                 Name = "Grade 10 - Section B"
               },
               new ClassEntity
               {
                 Id = Guid.Parse("40000000-0000-0000-0000-000000000003"),
                 Name = "Grade 11 - Section A"
               }
            };

             modelBuilder.Entity<ClassEntity>().HasData(classes);

            //seed subject data

            var subjects = new List<Subject>
            {
              new Subject
              {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                Name = "Mathematics"
              },
              new Subject
              {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                Name = "Physics"
              },
              new Subject
              {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000003"),
                Name = "English"
              },
              new Subject
              {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000004"),
                Name = "Bangla"
              },
              new Subject
              {
                Id = Guid.Parse("50000000-0000-0000-0000-000000000005"),
                Name = "Chemistry"
              }
            };

             modelBuilder.Entity<Subject>().HasData(subjects);

            //assignment seed data

            var assignments = new List<Assignment>
            {
             new Assignment
             {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000001"),
                Title = "Quadratic Equations Worksheet",
                Description = "Solve problems 1-20 from Chapter 5. Show all steps clearly. Use the quadratic formula where applicable.",
                Deadline = new DateTime(2026, 8, 25, 23, 59, 0, DateTimeKind.Utc),
                Maxmarks = 50,
                Status = AssignmentStatus.Published,
                AllowResubmission = true,
                CreatedAt = new DateTime(2026, 8, 10, 9, 0, 0, DateTimeKind.Utc),
                UpdateAt = new DateTime(2026, 8, 10, 9, 0, 0, DateTimeKind.Utc),
                TeacherId = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
             },
             new Assignment
             {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000002"),
                Title = "Newton's Laws Lab Report",
                Description = "Write a detailed lab report on the experiment conducted in class about Newton's Second Law of Motion.",
                Deadline = new DateTime(2026, 8, 28, 23, 59, 0, DateTimeKind.Utc),
                Maxmarks = 100,
                Status = AssignmentStatus.Published,
                AllowResubmission = false,
                CreatedAt = new DateTime(2026, 8, 11, 10, 30, 0, DateTimeKind.Utc),
                UpdateAt = new DateTime(2026, 8, 11, 10, 30, 0, DateTimeKind.Utc),
                TeacherId = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
             },
             new Assignment
             {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000003"),
                Title = "Essay: Climate Change and Its Impact",
                Description = "Write a 500-word essay on the effects of climate change on Bangladesh. Include at least 3 references.",
                Deadline = new DateTime(2026, 9, 1, 23, 59, 0, DateTimeKind.Utc),
                Maxmarks = 40,
                Status = AssignmentStatus.Published,
                AllowResubmission = true,
                CreatedAt = new DateTime(2026, 8, 12, 8, 0, 0, DateTimeKind.Utc),
                UpdateAt = new DateTime(2026, 8, 12, 14, 0, 0, DateTimeKind.Utc),
                TeacherId = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000003"),
                ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
             },
             new Assignment
             {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000004"),
                Title = "Trigonometry Practice Set",
                Description = "Practice problems on sin, cos, tan identities.",
                Deadline = new DateTime(2026, 9, 5, 23, 59, 0, DateTimeKind.Utc),
                Maxmarks = 30,
                Status = AssignmentStatus.Draft,
                AllowResubmission = true,
                CreatedAt = new DateTime(2026, 8, 13, 11, 0, 0, DateTimeKind.Utc),
                UpdateAt = new DateTime(2026, 8, 13, 11, 0, 0, DateTimeKind.Utc),
                TeacherId = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
             },
             new Assignment
             {
                Id = Guid.Parse("90000000-0000-0000-0000-000000000005"),
                Title = "কবিতা বিশ্লেষণ: জীবনানন্দ দাশ",
                Description = "জীবনানন্দ দাশের বনলতা সেন কবিতাটি পড়ে ৩০০ শব্দের মধ্যে একটি বিশ্লেষণ লিখো।",
                Deadline = new DateTime(2026, 9, 10, 23, 59, 0, DateTimeKind.Utc),
                Maxmarks = 25,
                Status = AssignmentStatus.Published,
                AllowResubmission = false,
                CreatedAt = new DateTime(2026, 8, 13, 15, 30, 0, DateTimeKind.Utc),
                UpdateAt = new DateTime(2026, 8, 13, 15, 30, 0, DateTimeKind.Utc),
                TeacherId = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000004"),
                ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
             }
          };

            modelBuilder.Entity<Assignment>().HasData(assignments);

            //Student seed data
            var student = new List<Student>
            {
                new Student
                {
                    Id = Guid.Parse("80000000-0000-0000-0000-000000000001"),
                    SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                    Name = "Abdul Rahim",
                },
                new Student
                {
                    Id = Guid.Parse("80000000-0000-0000-0000-000000000002"),
                    SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                    Name = "Mahmudul Hasan"
                },
                new Student
                {
                    Id = Guid.Parse("80000000-0000-0000-0000-000000000003"),
                    SubjectId = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                    Name = "Mohammad Rafiq"
                }
            };
            modelBuilder.Entity<Student>().HasData(student);


            // studentenrollment seed data
            var studentenrollment = new List<StudentEnrollment>
            {
                new StudentEnrollment
                {
                    Id = Guid.Parse("70000000-0000-0000-0000-000000000001"),
                    StudentId = Guid.Parse("80000000-0000-0000-0000-000000000001"),
                    ClassId = Guid.Parse("40000000-0000-0000-0000-000000000001")
                },
                new StudentEnrollment
                {
                    Id = Guid.Parse("70000000-0000-0000-0000-000000000002"),
                    StudentId = Guid.Parse("80000000-0000-0000-0000-000000000003"),
                    ClassId = Guid.Parse("40000000-0000-0000-0000-000000000003")
                }
            };
            modelBuilder.Entity<StudentEnrollment>().HasData(studentenrollment);

        }
    }
}
