using Microsoft.EntityFrameworkCore;
using P01_StudentSytem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSytem.Data
{
    public class StudentSystemContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<HomeWork> HomeWorks { get; set; }
        public DbSet<StudentCourse> StudentCourses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(
                "Server=.;Database=StudentSystem;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Student>(entity =>

            {
                entity.HasKey(e => e.StudentId);
                entity.Property(e => e.Name).IsUnicode().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).IsUnicode(false).HasMaxLength(10).IsRequired(false); ;
                entity.Property(e => e.BirthDay).IsRequired(false);

            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.CourseId);
                entity.Property(e => e.Name).IsUnicode().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired(false);
            });

            modelBuilder.Entity<Resource>(entity =>
            {
                entity.HasKey(e => e.ResourceId);
                entity.Property(e => e.Name).IsUnicode().HasMaxLength(50);
                entity.Property(e => e.ResourceType).IsRequired();
                entity.HasOne(e => e.Course).WithMany(c => c.Resources).HasForeignKey(e => e.CourseId);
            });

            modelBuilder.Entity<HomeWork>(entity =>
            {
                entity.HasKey(e => e.HomeworkId);
                entity.Property(e => e.Content).IsUnicode(false);
                entity.Property(e => e.ContentType).IsRequired();
                entity.Property(e => e.SubmissionTime).IsRequired();
                entity.HasOne(e => e.Student).WithMany(s => s.HomeWorks).HasForeignKey(e => e.StudentId);
                entity.HasOne(e => e.Course).WithMany(c => c.HomeWorks).HasForeignKey(e => e.CourseId);
            });

            modelBuilder.Entity<StudentCourse>(entity =>
            {
                entity.HasKey(e => new { e.StudentId, e.CourseId });
                entity.HasOne(e => e.Student).WithMany(s => s.StudentCourses).HasForeignKey(e => e.StudentId);
                entity.HasOne(e => e.Course).WithMany(c => c.StudentCourses).HasForeignKey(e => e.CourseId);
            });


            // Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    Name = "Ali Ahmed",
                    PhoneNumber = "0101234567",
                    RegisteredOn = new DateTime(2023, 01, 15),
                    BirthDay = new DateOnly(2000, 05, 20)
                },
                new Student
                {
                    StudentId = 2,
                    Name = "Sara Mohamed",
                    PhoneNumber = "0109876543",
                    RegisteredOn = new DateTime(2023, 02, 10),
                    BirthDay = new DateOnly(1999, 11, 2)
                }
            );

            // Courses
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    CourseId = 1,
                    Name = "C# Basics",
                    Description = "Introduction to C#",
                    StartDate = new DateTime(2023, 03, 01),
                    EndDate = new DateTime(2023, 06, 01),
                    Price = 1500m
                },
                new Course
                {
                    CourseId = 2,
                    Name = "Databases",
                    Description = "Intro to SQL and Databases",
                    StartDate = new DateTime(2023, 04, 01),
                    EndDate = new DateTime(2023, 07, 01),
                    Price = 2000m
                }
            );

            // Resources
            modelBuilder.Entity<Resource>().HasData(
                new Resource
                {
                    ResourceId = 1,
                    Name = "C# Video Tutorial",
                    Url = "http://example.com/csharp",
                    ResourceType = ResourceType.Video,
                    CourseId = 1
                },
                new Resource
                {
                    ResourceId = 2,
                    Name = "SQL Presentation",
                    Url = "http://example.com/sql",
                    ResourceType = ResourceType.Presentation,
                    CourseId = 2
                }
            );

            // Homeworks
            modelBuilder.Entity<HomeWork>().HasData(
                new HomeWork
                {
                    HomeworkId = 1,
                    Content = "homework1.pdf",
                    ContentType = ContentType.PDF,
                    SubmissionTime = new DateTime(2023, 05, 15, 14, 30, 00),
                    StudentId = 1,
                    CourseId = 1
                },
                new HomeWork
                {
                    HomeworkId = 2,
                    Content = "homework2.zip",
                    ContentType = ContentType.Zip,
                    SubmissionTime = new DateTime(2023, 06, 10, 16, 00, 00),
                    StudentId = 2,
                    CourseId = 2
                }
            );

            // StudentCourse (Many-to-Many)
            modelBuilder.Entity<StudentCourse>().HasData(
                new StudentCourse { StudentId = 1, CourseId = 1 },
                new StudentCourse { StudentId = 2, CourseId = 2 }
            );
        }
    }
}
