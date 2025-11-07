using Microsoft.EntityFrameworkCore;
using Simple_Student_Management_System.Data;
using Simple_Student_Management_System.Models;
using System.Linq;
using System.Collections.Generic;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add EF Core DbContext
builder.Services.AddDbContext<Simple_Student_Management_System.Data.ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    if (!db.Students.Any())
    {
        var students = new List<Student>
        {
            new Student { Name = "Alice Johnson", Email = "alice.johnson@example.com", Department = "Computer Science" },
            new Student { Name = "Bob Smith", Email = "bob.smith@example.com", Department = "Mathematics" },
            new Student { Name = "Carol Lee", Email = "carol.lee@example.com", Department = "Physics" },
            new Student { Name = "David Kim", Email = "david.kim@example.com", Department = "Chemistry" },
            new Student { Name = "Eva Brown", Email = "eva.brown@example.com", Department = "Biology" },
            new Student { Name = "Frank Green", Email = "frank.green@example.com", Department = "Engineering" },
            new Student { Name = "Grace Hall", Email = "grace.hall@example.com", Department = "English" },
            new Student { Name = "Henry Young", Email = "henry.young@example.com", Department = "History" },
            new Student { Name = "Ivy Walker", Email = "ivy.walker@example.com", Department = "Economics" },
            new Student { Name = "Jack Turner", Email = "jack.turner@example.com", Department = "Philosophy" }
        };

        db.Students.AddRange(students);
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
