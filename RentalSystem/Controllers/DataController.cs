using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using RentalSystem.Data;
using RentalSystem.Models;

namespace RentalSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : ControllerBase
    {
        private readonly AppDbContext _db;

        public DataController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("products")]
        public IActionResult GetProducts()
        {
            return Ok(_db.Products.ToList());
        }

        [HttpPost("products")]
        public IActionResult AddProduct(Product p)
        {
            _db.Products.Add(p);
            _db.SaveChanges();
            return Ok(p);
        }

        [HttpDelete("products/{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var p = _db.Products.Find(id);
            if (p != null)
            {
                _db.Products.Remove(p);
                _db.SaveChanges();
            }
            return Ok();
        }

        [HttpGet("customers")]
        public IActionResult GetCustomers()
        {
            return Ok(_db.Customers.ToList());
        }

        [HttpGet("employees")]
        public IActionResult GetEmployees()
        {
            return Ok(_db.Employees.ToList());
        }

        [HttpGet("branches")]
        public IActionResult GetBranches()
        {
            return Ok(_db.Branches.ToList());
        }

        [HttpGet("rentals")]
        public IActionResult GetRentals()
        {
            return Ok(_db.Rentals.ToList());
        }

        [HttpGet("excel")]
        public IActionResult ExportExcel()
        {
            var rentals = _db.Rentals.ToList();
            var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Аренды");

            ws.Cell(1, 1).Value = "ID";
            ws.Cell(1, 2).Value = "Товар ID";
            ws.Cell(1, 3).Value = "Покупатель ID";
            ws.Cell(1, 4).Value = "Начало";
            ws.Cell(1, 5).Value = "Конец";
            ws.Cell(1, 6).Value = "Кол-во";

            for (int i = 0; i < rentals.Count; i++)
            {
                var r = rentals[i];
                ws.Cell(i + 2, 1).Value = r.Id;
                ws.Cell(i + 2, 2).Value = r.ProductId;
                ws.Cell(i + 2, 3).Value = r.CustomerId;
                ws.Cell(i + 2, 4).Value = r.StartDate.ToShortDateString();
                ws.Cell(i + 2, 5).Value = r.EndDate.ToShortDateString();
                ws.Cell(i + 2, 6).Value = r.Quantity;
            }

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return File(ms.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "rentals.xlsx");
        }
    }
}