using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OnlineNotesPortal.Core.Enums;
using OnlineNotesPortal.Core.Models;
using OnlineNotesPortal.Data;
using OnlineNotesPortal.Web;

var builder = WebApplication.CreateBuilder(args);

// ✅ 1. Register EF Core + SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// ✅ 2. Add ASP.NET Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();


var app = builder.Build();
// seed admin user and role
using (var scope = app.Services.CreateScope())
{
    await DataSeeder.SeedAdminAsync(scope.ServiceProvider);
}


// ✅ 3. Standard middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();



// ✅ 4. Map routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ✅ 5. --- Seed sample data on first run ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();

    if (!db.Notes.Any())
    {
        db.Notes.AddRange(
            new Note
            {
                Title = "C# Fundamentals",
                Description = "Intro to C# basics and OOP concepts.",
                Subject = "C#",
                Tags = "C#,OOP,Programming",
                FilePath = "/uploads/notes/CSharp_Fundamentals.pdf",
                Status = NoteStatus.Approved
            },
            new Note
            {
                Title = "ASP.NET Intro",
                Description = "Understanding MVC structure and controllers.",
                Subject = "ASP.NET",
                Tags = "ASP.NET,Web,Programming",
                FilePath = "/uploads/notes/ASPNet_Intro.pdf",
                Status = NoteStatus.Pending
            }
        );
        db.SaveChanges();
    }
}
app.MapRazorPages();


app.Run();
