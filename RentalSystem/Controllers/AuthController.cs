using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentalSystem.Data;

namespace RentalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;

        public AuthController(AppDbContext db)
        {
            _db = db;
        }

        [HttpPost("login")]
        public IActionResult Login(string login, string password)
        {
            var user = _db.Employees.FirstOrDefault(e => e.Login == login && e.Password == password);
            if (user == null)
                return BadRequest("Неверный логин или пароль");

            return Ok(new { id = user.Id, role = user.Role, name = user.FullName });
        }
    }
}