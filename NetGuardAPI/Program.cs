using Microsoft.EntityFrameworkCore;
using NetGuardAPI.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=netguard.db"));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


app.UseAuthorization();


app.MapControllers();

app.Run();