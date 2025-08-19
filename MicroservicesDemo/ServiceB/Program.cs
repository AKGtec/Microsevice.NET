using Microsoft.EntityFrameworkCore;
using ServiceB;
using ServiceB.Data;

var builder = WebApplication.CreateBuilder(args);

// Bind explicitly to the same port Consul advertises
builder.WebHost.UseUrls("http://127.0.0.1:7007");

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

// Consul registration disabled
// try
// {
//     app.RegisterWithConsul(app.Lifetime, app.Configuration);
// }
// catch (Exception ex)
// {
//     Console.WriteLine("❌ Consul registration failed: " + ex);
// }

// Avoid HTTPS redirect loops/port mismatch in local dev
// app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

// Health check
app.MapGet("/health", () => "Healthy");

app.Run();
