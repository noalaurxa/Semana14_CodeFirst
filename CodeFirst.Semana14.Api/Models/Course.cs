namespace CodeFirst.Semana14.Api.Models;
public class Course { public int IdCourse { get; set; } public string Name { get; set; } = string.Empty; public int Credit { get; set; } public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>(); }
