using CodeFirst.Semana14.Api.Data; using CodeFirst.Semana14.Api.DTOs; using CodeFirst.Semana14.Api.Models; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore;
namespace CodeFirst.Semana14.Api.Controllers;
[ApiController, Route("api/courses"), Authorize]
public class CoursesController(AppDbContext db) : ControllerBase {
 [HttpPost] public async Task<IActionResult> Insert(CourseRequest r){var x=new Course{Name=r.Name,Credit=r.Credit};db.Courses.Add(x);await db.SaveChangesAsync();return Created($"api/courses/{x.IdCourse}",x);}
 [HttpDelete] public async Task<IActionResult> Delete(IdRequest r){var x=await db.Courses.FindAsync(r.Id);if(x is null)return NotFound();if(await db.Enrollments.AnyAsync(e=>e.IdCourse==r.Id))return Conflict("El curso tiene matrículas asociadas.");db.Remove(x);await db.SaveChangesAsync();return NoContent();}
 [HttpDelete("list")] public async Task<IActionResult> DeleteList(DeleteCoursesRequest r){var ids=r.List.Select(x=>x.IdCourse).Distinct().ToList();await using var tx=await db.Database.BeginTransactionAsync();var found=await db.Courses.Where(c=>ids.Contains(c.IdCourse)).ToListAsync();if(found.Count!=ids.Count)return NotFound("Uno o más cursos no existen.");if(await db.Enrollments.AnyAsync(e=>ids.Contains(e.IdCourse)))return Conflict("Un curso tiene matrículas asociadas.");db.RemoveRange(found);await db.SaveChangesAsync();await tx.CommitAsync();return NoContent();}
}
