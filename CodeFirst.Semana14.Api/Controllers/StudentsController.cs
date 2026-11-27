using CodeFirst.Semana14.Api.Data; using CodeFirst.Semana14.Api.DTOs; using CodeFirst.Semana14.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace CodeFirst.Semana14.Api.Controllers;
[ApiController, Route("api/students"), Authorize]
public class StudentsController(AppDbContext db) : ControllerBase {
 [HttpPost] public async Task<IActionResult> Insert(StudentRequest r){if(!await db.Grades.AnyAsync(g=>g.IdGrade==r.Grade))return NotFound("Grade not found.");var x=new Student{IdGrade=r.Grade,FirstName=r.FirstName,LastName=r.LastName,Phone=r.Phone,Email=r.Email};db.Students.Add(x);await db.SaveChangesAsync();return Created($"api/students/{x.IdStudent}",x);}
 [HttpPut("contact")] public async Task<IActionResult> Contact(ContactRequest r){var x=await db.Students.FindAsync(r.Id);if(x is null)return NotFound();x.Phone=r.Phone;x.Email=r.Email;await db.SaveChangesAsync();return Ok(x);}
 [HttpPut("personal")] public async Task<IActionResult> Personal(PersonalRequest r){var x=await db.Students.FindAsync(r.Id);if(x is null)return NotFound();x.FirstName=r.FirstName;x.LastName=r.LastName;await db.SaveChangesAsync();return Ok(x);}
 [HttpPost("by-grade")] public async Task<IActionResult> InsertByGrade(StudentsByGradeRequest r){if(r.List.Count==0)return BadRequest("La lista está vacía.");if(!await db.Grades.AnyAsync(g=>g.IdGrade==r.IdGrade))return NotFound("Grade not found.");await using var tx=await db.Database.BeginTransactionAsync();var students=r.List.Select(s=>new Student{IdGrade=r.IdGrade,FirstName=s.FirstName,LastName=s.LastName,Phone=s.Phone,Email=s.Email}).ToList();db.Students.AddRange(students);await db.SaveChangesAsync();await tx.CommitAsync();return Ok(students);}
}
