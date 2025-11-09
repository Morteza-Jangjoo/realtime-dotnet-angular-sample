using RealtimeDemo.Hubs;
using RealtimeDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSignalR();
builder.Services.AddHostedService<PriceSimulator>();

var app = builder.Build();
app.MapControllers();
app.MapHub<PriceHub>("/priceHub");
app.Run();
