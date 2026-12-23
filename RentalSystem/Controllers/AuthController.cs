using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RentalSystem.Data;
using RentalSystem.Models;

namespace RentalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login(string login, string password)
        {
            var user = _db.Employees.FirstOrDefault(e => e.Login == login && e.Password == password);
            if (user == null) return BadRequest("Неверный логин или пароль");

            return Ok(new LoginResult
            {
                Id = user.Id,
                Role = user.Role,
                Name = user.FullName,
                Token = MakeToken(user)
            });
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register(Employee e)
        {
            if (string.IsNullOrWhiteSpace(e.Login) || string.IsNullOrWhiteSpace(e.Password))
                return BadRequest("Заполните логин и пароль");

            if (_db.Employees.Any(x => x.Login == e.Login))
                return BadRequest("Такой логин уже есть");

            var emp = new Employee
            {
                FullName = e.FullName,
                Position = e.Position,
                BirthDate = e.BirthDate,
                Login = e.Login,
                Password = e.Password,
                Role = string.IsNullOrEmpty(e.Role) ? "Manager" : e.Role
            };
            _db.Employees.Add(emp);
            _db.SaveChanges();
            return Ok(emp);
        }

        private string MakeToken(Employee user)
        {
            var key = _config["Jwt:Key"] ?? "super-secret-key-for-course-project-2025-very-long";
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role)
            };
            var creds = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);
            var jwt = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"] ?? "RentalSystem",
                audience: _config["Jwt:Audience"] ?? "RentalSystemWpf",
                claims: claims,
                expires: DateTime.Now.AddHours(8),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }
    }
}