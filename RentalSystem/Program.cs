using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using RentalSystem.Data;
using RentalSystem.Models;

var builder = WebApplication.CreateBuilder(args);

var conn = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(o => o.UseMySql(conn, ServerVersion.AutoDetect(conn)));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "super-secret-key-for-course-project-2025-very-long";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "RentalSystem",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "RentalSystemWpf",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Employees.Any())
    {
        var admin = new Employee { FullName = "Пешин Григорий Евгеньевич", Position = "Администратор", BirthDate = new DateTime(2005, 3, 14), Login = "admin", Password = "123", Role = "Admin" };
        var manager = new Employee { FullName = "Иванов Иван Иванович", Position = "Менеджер", BirthDate = new DateTime(1985, 5, 10), Login = "manager", Password = "123", Role = "Manager" };
        db.Employees.AddRange(admin, manager);
        db.SaveChanges();

        var p1 = new Product { Name = "Ноутбук Lenovo", Genre = "Электроника", Price = 4500, Quantity = 10, Description = "Рабочий ноутбук" };
        var p2 = new Product { Name = "Проектор Epson", Genre = "Оборудование", Price = 3000, Quantity = 5, Description = "HD проектор" };
        db.Products.AddRange(p1, p2);

        var c1 = new Customer { Name = "ООО Ромашка", ShortName = "Ромашка", TeacherId = manager.Id };
        db.Customers.Add(c1);

        var b1 = new Branch { Name = "Главный филиал", StudentCount = 120, TeacherId = manager.Id };
        db.Branches.Add(b1);
        db.SaveChanges();

        db.Rentals.Add(new Rental { ProductId = p1.Id, CustomerId = c1.Id, BranchId = b1.Id, EmployeeId = manager.Id, StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(7), Quantity = 2 });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();