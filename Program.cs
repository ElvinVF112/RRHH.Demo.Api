using Microsoft.EntityFrameworkCore;
using RRHH.Demo.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Conexion a SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Agregamos controladores
builder.Services.AddControllers();

var app = builder.Build();

// (Por ahora sin Swagger para no complicar)
app.UseHttpsRedirection();
app.UseAuthorization();

// Mapea los controladores API
app.MapControllers();

app.Run();
