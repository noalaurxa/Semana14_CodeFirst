using System.ComponentModel.DataAnnotations;
namespace CodeFirst.Semana14.Api.DTOs;
public class LoginRequest { [Required] public string Username {get;set;}=""; [Required] public string Password {get;set;}=""; }
public class CourseRequest { [Required, StringLength(45)] public string Name {get;set;}=""; [Range(1,100)] public int Credit {get;set;} }
public class IdRequest { [Range(1,int.MaxValue)] public int Id {get;set;} }
public class GradeRequest { [Required, StringLength(45)] public string Name {get;set;}=""; [Required, StringLength(45)] public string Description {get;set;}=""; }
public class StudentRequest { [Range(1,int.MaxValue)] public int Grade {get;set;} [Required,StringLength(45)] public string FirstName {get;set;}=""; [Required,StringLength(45)] public string LastName {get;set;}=""; [Required,StringLength(45)] public string Phone {get;set;}=""; [Required,StringLength(45),EmailAddress] public string Email {get;set;}=""; }
public class ContactRequest { [Range(1,int.MaxValue)] public int Id {get;set;} [Required,StringLength(45)] public string Phone {get;set;}=""; [Required,StringLength(45),EmailAddress] public string Email {get;set;}=""; }
public class PersonalRequest { [Range(1,int.MaxValue)] public int Id {get;set;} [Required,StringLength(45)] public string FirstName {get;set;}=""; [Required,StringLength(45)] public string LastName {get;set;}=""; }
public class StudentItem { [Required,StringLength(45)] public string FirstName {get;set;}=""; [Required,StringLength(45)] public string LastName {get;set;}=""; [Required,StringLength(45)] public string Phone {get;set;}=""; [Required,StringLength(45),EmailAddress] public string Email {get;set;}=""; }
public class StudentsByGradeRequest { [Range(1,int.MaxValue)] public int IdGrade {get;set;} [Required] public List<StudentItem> List {get;set;}=[]; }
public class Curso { [Range(1,int.MaxValue)] public int IdCourse {get;set;} }
public class DeleteCoursesRequest { [Required] public List<Curso> List {get;set;}=[]; }
public class CourseItem { [Range(1,int.MaxValue)] public int IdCourse {get;set;} }
public class EnrollmentRequest { [Range(1,int.MaxValue)] public int IdStudent {get;set;} [Required] public List<CourseItem> List {get;set;}=[]; }
