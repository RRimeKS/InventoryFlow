using InventoryFlow.Procurement.Api.Data;
using InventoryFlow.Procurement.Api.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Veritabaný Ayarý (MySQL) ---
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ProcurementDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// --- 2. Repository ve MediatR ---
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// --- 3. RabbitMQ (MassTransit) ---
// DÜZELTME: Bu blok app.Build() satýrýndan ÖNCE olmalý!
builder.Services.AddMassTransit(x =>
{
    // Default RabbitMQ ayarlarý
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

// --- BÝNAYI ÝNÞA ET (Build) ---
var app = builder.Build();

// --- 5. Pipeline (HTTP Ýstek Yönetimi) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

// --- 6. Otomatik Migration ---
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();