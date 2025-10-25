using Microsoft.EntityFrameworkCore;
using SaludLinux.web.Data;
using SaludLinux.web.Data.Repositories;


var builder = WebApplication.CreateBuilder(args);
 
// 1. Configurar el DbContext para la inyección de dependencias
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});
  
// 2. Registrar los repositorios para que puedan ser inyectados
builder.Services.AddScoped<IAfiliadoRepository, AfiliadoRepository>();
builder.Services.AddScoped<ITurnoRepository, TurnoRepository>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
  
 
builder.Services.AddControllersWithViews();
  
 
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();