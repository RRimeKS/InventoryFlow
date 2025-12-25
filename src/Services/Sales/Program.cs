using InventoryFlow.Sales.Api.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System.Reflection; // <--- Assembly için bu gerekli

var builder = WebApplication.CreateBuilder(args);

// --- 1. Veritabaný Ayarý (inventory_sales) ---
var connectionString = "Server=localhost;Port=3306;Database=inventory_sales;User=root;Password=e1e2e3e4;";
builder.Services.AddDbContext<SalesDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- 2. MediatR (EKSÝK OLAN KISIM MUHTEMELEN BURASIYDI) ---
// Bu satýr olmazsa Controller IMediator'ý bulamaz ve hata verir.
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// --- 3. RabbitMQ (MassTransit) ---
builder.Services.AddMassTransit(x =>
{
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(context);
    });
});

// --- 4. Controller ve Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// Otomatik DB Oluþturma
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SalesDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();