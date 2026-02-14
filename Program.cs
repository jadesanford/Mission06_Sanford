using Microsoft.EntityFrameworkCore;
using Mission6Assignment.Data;
using Mission6Assignment.Models;

var builder = WebApplication.CreateBuilder(args);

// add MVC services
builder.Services.AddControllersWithViews();

// add database content for sqlite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=movies.db"));

var app = builder.Build();


// middleware
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// the default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();