using Backend.Models;
using Microsoft.EntityFrameworkCore;
var  MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy  =>
                      {
                          policy.WithOrigins("http://localhost:5173")
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                      });
});

//services
builder.Services.AddControllers();

string connetionString = builder.Configuration.GetConnectionString
("Default") ?? throw new ArgumentNullException("connectionString is null");
builder.Services.AddDbContext<AppDbContext>(op=>op.UseSqlite(connetionString));

var app = builder.Build();
app.UseCors(MyAllowSpecificOrigins);

//middlewares - solicitacao e resposta
app.MapControllers();


app.Run();
