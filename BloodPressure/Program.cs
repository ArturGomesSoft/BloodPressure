using BloodPressure.Components;
using BloodPressure.Infrastructure.Models;
using BloodPressure.Infrastructure.Repositories;
using BloodPressure.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<BloodPressureContext>(options =>
    options.UseSqlServer(cs));

// Add MudBlazor services
builder.Services.AddMudServices();

// Add repository and service registrations
builder.Services.AddScoped<IBloodPressureRepository, BloodPressureRepository>();
builder.Services.AddScoped<BloodPressureService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
