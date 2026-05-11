using HotelReservationSystemV3.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// DI Konteynerine Infrastructure katmanını kaydediyoruz
builder.Services.AddInfrastructure(builder.Configuration);

// Eğer Application katmanın varsa onu da ekle
// builder.Services.AddApplication();

builder.Services.AddControllers();
builder.Services.AddOpenApi(); // .NET 10 (veya 9) standart OpenAPI

var app = builder.Build();

app.MapControllers();
app.Run();