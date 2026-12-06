// Modified by Antim Saha Mugdho - ICT272 Week 6 GitHub activity
var builder = WebApplication.CreateBuilder(args);

// Add MVC services (controllers and views) to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Redirect all HTTP requests to HTTPS for security
app.UseHttpsRedirection();
app.UseRouting();
// Enable authorization so only allowed users can access pages
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
