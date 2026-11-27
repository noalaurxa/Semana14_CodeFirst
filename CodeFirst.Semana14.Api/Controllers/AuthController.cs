using CodeFirst.Semana14.Api.DTOs; using CodeFirst.Semana14.Api.Services; using Microsoft.AspNetCore.Authorization; using Microsoft.AspNetCore.Mvc;
namespace CodeFirst.Semana14.Api.Controllers;
[ApiController, Route("api/auth")]
public class AuthController(ITokenService tokens) : ControllerBase { [AllowAnonymous, HttpPost("login")] public IActionResult Login(LoginRequest request) { if(request.Username!="admin"||request.Password!="123456") return Unauthorized(); return Ok(new { token=tokens.CreateToken(request.Username,"Admin") }); } }
