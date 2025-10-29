using Microsoft.EntityFrameworkCore;
using QualityCheck.API.Data;
using QualityCheck.API.Services;

var builder = WebApplication.CreateBuilder(args);

// =======================
// permitir el front local
// =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Postgres
var conn = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(conn));

// DI
builder.Services.AddScoped<QualityService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}



app.UseRouting();            
app.UseCors("Frontend");     

app.MapControllers();

app.Run();

