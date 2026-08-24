using IrongridApi.Data;
using IrongridApi.Repositories;
using IrongridApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString =
    builder.Configuration.GetConnectionString("MySql")
        ?? throw new InvalidOperationException("Connection string"
        + "'MySql' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<AssetsRepository>();
builder.Services.AddScoped<AssetsStatusRepository>();
builder.Services.AddScoped<UnitsRepository>();
builder.Services.AddScoped<OperationsReportsService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
