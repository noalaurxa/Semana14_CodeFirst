using CodeFirst.Semana14.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace CodeFirst.Semana14.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
 public DbSet<Course> Courses => Set<Course>(); public DbSet<Grade> Grades => Set<Grade>(); public DbSet<Student> Students => Set<Student>(); public DbSet<Enrollment> Enrollments => Set<Enrollment>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  modelBuilder.Entity<Course>(e => { e.HasKey(x=>x.IdCourse); e.Property(x=>x.Name).HasMaxLength(45).IsRequired(); });
  modelBuilder.Entity<Grade>(e => { e.HasKey(x=>x.IdGrade); e.Property(x=>x.Name).HasMaxLength(45).IsRequired(); e.Property(x=>x.Description).HasMaxLength(45).IsRequired(); });
  modelBuilder.Entity<Student>(e => { e.HasKey(x=>x.IdStudent); e.Property(x=>x.FirstName).HasMaxLength(45).IsRequired(); e.Property(x=>x.LastName).HasMaxLength(45).IsRequired(); e.Property(x=>x.Phone).HasMaxLength(45).IsRequired(); e.Property(x=>x.Email).HasMaxLength(45).IsRequired(); e.HasOne(x=>x.Grade).WithMany(x=>x.Students).HasForeignKey(x=>x.IdGrade).OnDelete(DeleteBehavior.Restrict); });
  modelBuilder.Entity<Enrollment>(e => { e.HasKey(x=>x.IdEnrollment); e.HasOne(x=>x.Student).WithMany(x=>x.Enrollments).HasForeignKey(x=>x.IdStudent).OnDelete(DeleteBehavior.Restrict); e.HasOne(x=>x.Course).WithMany(x=>x.Enrollments).HasForeignKey(x=>x.IdCourse).OnDelete(DeleteBehavior.Restrict); e.HasIndex(x=>new{x.IdStudent,x.IdCourse}).IsUnique(); });
 }
}
