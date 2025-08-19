using ServiceA.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Bind explicitly to the same port used by the gateway downstream config
builder.WebHost.UseUrls("http://127.0.0.1:7030");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Keep HTTPS redirection disabled for local gateway HTTP routing
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

// Health check endpoint for liveness
app.MapGet("/health", () => "Healthy");

app.Run();