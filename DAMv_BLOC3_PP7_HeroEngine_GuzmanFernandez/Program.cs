using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat;
using DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

// 1. Initialize the builder
var builder = WebApplication.CreateBuilder(args);

// 2. Configure paths to match your Project/Web/wwwroot hierarchy
// This tells the server exactly where to find your static files (CSS/JS)
builder.Environment.WebRootPath = Path.Combine(builder.Environment.ContentRootPath, "Web", "wwwroot");

// 3. Register Services
builder.Services.AddSingleton<DAMv_BLOC3_PP7_HeroEngine_GuzmanFernandez.Core.Combat.CombatEngine>();
builder.Services.AddSingleton<HeroRepository>(new HeroRepository("heroes.json"));

// Configure Razor Pages to look into your /Web/Pages folder
builder.Services.AddRazorPages()
    .WithRazorPagesRoot("/Web/Pages");

// 4. Build the application
var app = builder.Build();

// 5. Configure the HTTP request pipeline (Middleware)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// This middleware now points to Web/wwwroot thanks to the configuration above
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Map the Razor Pages defined in /Web/Pages
app.MapRazorPages();

// 6. Run the application
app.Run();