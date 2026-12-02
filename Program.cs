using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Profile}/{action=Index}/{id?}");
app.Run();