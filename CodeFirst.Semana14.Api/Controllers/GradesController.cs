using CodeFirst.Semana14.Api.Data; using CodeFirst.Semana14.Api.DTOs; using CodeFirst.Semana14.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace CodeFirst.Semana14.Api.Controllers;
[ApiController, Route("api/grades"), Authorize]
public class GradesController(AppDbContext db) : ControllerBase {
 [HttpPost] public async Task<IActionResult> Insert(GradeRequest r){var x=new Grade{Name=r.Name,Description=r.Description};db.Grades.Add(x);await db.SaveChangesAsync();return Created($"api/grades/{x.IdGrade}",x);}
 [HttpDelete] public async Task<IActionResult> Delete(IdRequest r){var x=await db.Grades.FindAsync(r.Id);if(x is null)return NotFound();if(await db.Students.AnyAsync(s=>s.IdGrade==r.Id))return Conflict("El grado tiene estudiantes asociados.");db.Remove(x);await db.SaveChangesAsync();return NoContent();}
}
