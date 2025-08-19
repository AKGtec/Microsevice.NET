using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Consul;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:7000");


// Load ocelot.json
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// Add Ocelot & Consul support
builder.Services.AddOcelot().AddConsul();

var app = builder.Build();

await app.UseOcelot(); // Enable Ocelot routing
app.Run();
