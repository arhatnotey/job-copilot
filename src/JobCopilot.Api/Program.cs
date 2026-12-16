var b = WebApplication.CreateBuilder(args);
b.Services.AddControllers();
b.Services.AddCors(o=>o.AddDefaultPolicy(p=>p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
var app = b.Build(); app.UseCors(); app.MapControllers(); app.Run();
