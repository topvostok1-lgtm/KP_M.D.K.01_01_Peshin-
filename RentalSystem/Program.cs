using Microsoft.EntityFrameworkCore;
using RentalSystem.Data;
using RentalSystem.Models;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(conn, ServerVersion.AutoDetect(conn)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Employees.Any())
    {
        var admin = new Employee { FullName = "Админ", Position = "Директор", BirthDate = new DateTime(1990, 1, 1), Login = "admin", Password = "123", Role = "Admin" };
        var manager = new Employee { FullName = "Иванов Иван", Position = "Менеджер", BirthDate = new DateTime(1985, 5, 5), Login = "manager", Password = "123", Role = "Manager" };
        db.Employees.AddRange(admin, manager);
        db.SaveChanges();

        var prod = new Product { Name = "Ноутбук", Genre = "Техника", Price = 1000, Quantity = 5, Description = "Рабочий ноутбук" };
        db.Products.Add(prod);

        var cust = new Customer { Name = "ООО Ромашка", ShortName = "Ромашка", TeacherId = manager.Id };
        db.Customers.Add(cust);

        var branch = new Branch { Name = "Филиал 1", StudentCount = 50, TeacherId = manager.Id };
        db.Branches.Add(branch);
        db.SaveChanges();

        db.Rentals.Add(new Rental { ProductId = prod.Id, CustomerId = cust.Id, BranchId = branch.Id, EmployeeId = manager.Id, StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(3), Quantity = 1 });
        db.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run();