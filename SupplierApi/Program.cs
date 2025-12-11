using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<SupplierContext>(options =>
    options.UseSqlite("Data Source=supplier.db"));

// Фоновый сервис для пополнения склада и обновления статусов
builder.Services.AddHostedService<SupplierBackgroundService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Ensure DB is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SupplierContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // HTTPS редирект только для production
    app.UseHttpsRedirection();
}

// Раздача статических файлов (веб-интерфейс)
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
