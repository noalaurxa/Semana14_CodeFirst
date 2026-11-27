namespace CodeFirst.Semana14.Api.Models;
public class Enrollment { public int IdEnrollment { get; set; } public int IdStudent { get; set; } public Student? Student { get; set; } public int IdCourse { get; set; } public Course? Course { get; set; } public DateTime Date { get; set; } }
