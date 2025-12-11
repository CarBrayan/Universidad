using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UniversitySchedulerApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register our custom services for managing entities and generating schedules.
builder.Services.AddSingleton<DataService>();
builder.Services.AddTransient<SchedulerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.  In development we serve
// detailed error pages.  In production we enforce HTTPS and serve
// friendly error pages.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();