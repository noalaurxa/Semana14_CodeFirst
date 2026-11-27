namespace CodeFirst.Semana14.Api.Models;
public class Grade { public int IdGrade { get; set; } public string Name { get; set; } = string.Empty; public string Description { get; set; } = string.Empty; public ICollection<Student> Students { get; set; } = new List<Student>(); }
