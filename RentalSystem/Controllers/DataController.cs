using System.Security.Claims;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentalSystem.Data;
using RentalSystem.Models;

namespace RentalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DataController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DataController(AppDbContext db) => _db = db;

        // товары
        [HttpGet("products")]
        public IActionResult GetProducts() => Ok(_db.Products.ToList());

        [HttpPost("products")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddProduct(Product p)
        {
            p.Price = Math.Round(p.Price, 2);
            _db.Products.Add(p);
            _db.SaveChanges();
            return Ok(p);
        }

        [HttpPut("products/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateProduct(int id, Product p)
        {
            var x = _db.Products.Find(id);
            if (x == null) return NotFound();
            x.Name = p.Name;
            x.Genre = p.Genre;
            x.Price = Math.Round(p.Price, 2);
            x.Quantity = p.Quantity;
            x.Description = p.Description;
            _db.SaveChanges();
            return Ok(x);
        }

        [HttpDelete("products/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteProduct(int id)
        {
            var x = _db.Products.Find(id);
            if (x != null) { _db.Products.Remove(x); _db.SaveChanges(); }
            return Ok();
        }

        // покупатели
        [HttpGet("customers")]
        public IActionResult GetCustomers() => Ok(_db.Customers.ToList());

        [HttpPost("customers")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddCustomer(Customer c)
        {
            _db.Customers.Add(c);
            _db.SaveChanges();
            return Ok(c);
        }

        [HttpPut("customers/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateCustomer(int id, Customer c)
        {
            var x = _db.Customers.Find(id);
            if (x == null) return NotFound();
            x.Name = c.Name;
            x.ShortName = c.ShortName;
            x.TeacherId = c.TeacherId;
            _db.SaveChanges();
            return Ok(x);
        }

        [HttpDelete("customers/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteCustomer(int id)
        {
            var x = _db.Customers.Find(id);
            if (x != null) { _db.Customers.Remove(x); _db.SaveChanges(); }
            return Ok();
        }

        // сотрудники
        [HttpGet("employees")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetEmployees() => Ok(_db.Employees.ToList());

        [HttpGet("employees/{id}")]
        public IActionResult GetEmployee(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (role != "Admin" && id != uid) return Forbid();
            var emp = _db.Employees.Find(id);
            return emp == null ? NotFound() : Ok(emp);
        }

        [HttpPost("employees")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddEmployee(Employee e)
        {
            _db.Employees.Add(e);
            _db.SaveChanges();
            return Ok(e);
        }

        [HttpPut("employees/{id}")]
        public IActionResult UpdateEmployee(int id, Employee e)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (role != "Admin" && id != uid) return Forbid();

            var x = _db.Employees.Find(id);
            if (x == null) return NotFound();

            x.FullName = e.FullName;
            x.Position = e.Position;
            x.BirthDate = e.BirthDate;
            if (!string.IsNullOrEmpty(e.Password)) x.Password = e.Password;
            if (role == "Admin" && !string.IsNullOrEmpty(e.Role)) x.Role = e.Role;

            _db.SaveChanges();
            return Ok(x);
        }

        [HttpDelete("employees/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteEmployee(int id)
        {
            var x = _db.Employees.Find(id);
            if (x != null) { _db.Employees.Remove(x); _db.SaveChanges(); }
            return Ok();
        }

        // филиалы
        [HttpGet("branches")]
        public IActionResult GetBranches() => Ok(_db.Branches.ToList());

        [HttpPost("branches")]
        [Authorize(Roles = "Admin")]
        public IActionResult AddBranch(Branch b)
        {
            _db.Branches.Add(b);
            _db.SaveChanges();
            return Ok(b);
        }

        [HttpPut("branches/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateBranch(int id, Branch b)
        {
            var x = _db.Branches.Find(id);
            if (x == null) return NotFound();
            x.Name = b.Name;
            x.StudentCount = b.StudentCount;
            x.TeacherId = b.TeacherId;
            _db.SaveChanges();
            return Ok(x);
        }

        [HttpDelete("branches/{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteBranch(int id)
        {
            var x = _db.Branches.Find(id);
            if (x != null) { _db.Branches.Remove(x); _db.SaveChanges(); }
            return Ok();
        }

        // аренды
        [HttpGet("rentals")]
        public IActionResult GetRentals()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var products = _db.Products.ToDictionary(p => p.Id, p => p.Name);
            var customers = _db.Customers.ToDictionary(c => c.Id, c => c.Name);
            var branches = _db.Branches.ToDictionary(b => b.Id, b => b.Name);
            var employees = _db.Employees.ToDictionary(e => e.Id, e => e.FullName);

            var q = _db.Rentals.AsQueryable();
            if (role != "Admin") q = q.Where(r => r.EmployeeId == uid);

            var list = q.ToList().Select(r => new RentalView
            {
                Id = r.Id,
                ProductId = r.ProductId,
                ProductName = products.ContainsKey(r.ProductId) ? products[r.ProductId] : r.ProductId.ToString(),
                CustomerId = r.CustomerId,
                CustomerName = customers.ContainsKey(r.CustomerId) ? customers[r.CustomerId] : r.CustomerId.ToString(),
                BranchId = r.BranchId,
                BranchName = branches.ContainsKey(r.BranchId) ? branches[r.BranchId] : r.BranchId.ToString(),
                EmployeeId = r.EmployeeId,
                EmployeeName = employees.ContainsKey(r.EmployeeId) ? employees[r.EmployeeId] : r.EmployeeId.ToString(),
                StartDate = r.StartDate,
                EndDate = r.EndDate,
                Quantity = r.Quantity
            }).ToList();

            return Ok(list);
        }

        [HttpPost("rentals")]
        public IActionResult AddRental(Rental r)
        {
            _db.Rentals.Add(r);
            _db.SaveChanges();
            return Ok(r);
        }

        [HttpPut("rentals/{id}")]
        public IActionResult UpdateRental(int id, Rental r)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var x = _db.Rentals.Find(id);
            if (x == null) return NotFound();
            if (role != "Admin" && x.EmployeeId != uid) return Forbid();

            x.ProductId = r.ProductId;
            x.CustomerId = r.CustomerId;
            x.BranchId = r.BranchId;
            x.StartDate = r.StartDate;
            x.EndDate = r.EndDate;
            x.Quantity = r.Quantity;
            _db.SaveChanges();
            return Ok(x);
        }

        [HttpDelete("rentals/{id}")]
        public IActionResult DeleteRental(int id)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var x = _db.Rentals.Find(id);
            if (x == null) return NotFound();
            if (role != "Admin" && x.EmployeeId != uid) return Forbid();

            _db.Rentals.Remove(x);
            _db.SaveChanges();
            return Ok();
        }

        // excel
        [HttpGet("excel")]
        public IActionResult ExportExcel()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var uid = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            var products = _db.Products.ToDictionary(p => p.Id, p => p.Name);
            var customers = _db.Customers.ToDictionary(c => c.Id, c => c.Name);
            var branches = _db.Branches.ToDictionary(b => b.Id, b => b.Name);
            var employees = _db.Employees.ToDictionary(e => e.Id, e => e.FullName);

            var q = _db.Rentals.AsQueryable();
            if (role != "Admin") q = q.Where(r => r.EmployeeId == uid);
            var rentals = q.ToList();

            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Аренды");

            ws.Cell(1, 1).Value = "Код";
            ws.Cell(1, 2).Value = "Товар";
            ws.Cell(1, 3).Value = "Покупатель";
            ws.Cell(1, 4).Value = "Филиал";
            ws.Cell(1, 5).Value = "Сотрудник";
            ws.Cell(1, 6).Value = "Начало";
            ws.Cell(1, 7).Value = "Окончание";
            ws.Cell(1, 8).Value = "Кол-во";

            for (int i = 0; i < rentals.Count; i++)
            {
                var r = rentals[i];
                int row = i + 2;
                ws.Cell(row, 1).Value = r.Id;
                ws.Cell(row, 2).Value = products.ContainsKey(r.ProductId) ? products[r.ProductId] : r.ProductId.ToString();
                ws.Cell(row, 3).Value = customers.ContainsKey(r.CustomerId) ? customers[r.CustomerId] : r.CustomerId.ToString();
                ws.Cell(row, 4).Value = branches.ContainsKey(r.BranchId) ? branches[r.BranchId] : r.BranchId.ToString();
                ws.Cell(row, 5).Value = employees.ContainsKey(r.EmployeeId) ? employees[r.EmployeeId] : r.EmployeeId.ToString();
                ws.Cell(row, 6).Value = r.StartDate.ToShortDateString();
                ws.Cell(row, 7).Value = r.EndDate.ToShortDateString();
                ws.Cell(row, 8).Value = r.Quantity;
            }

            ws.Columns().AdjustToContents();

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "rentals.xlsx");
        }
    }
}