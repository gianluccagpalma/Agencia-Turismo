using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AgenciaTurismoContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("AgenciaTurismoContext")));

builder.Services.AddScoped<AgenciaService>();
builder.Services.AddSingleton<NotaService>();
builder.Services.AddSingleton<RegistroOperacoes>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => options.LoginPath = "/Login");
builder.Services.AddAuthorization();

var app = builder.Build();

// Cria o banco na primeira execução e aplica as migrations pendentes.
Directory.CreateDirectory(Path.Combine(app.Environment.ContentRootPath, "App_Data"));
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AgenciaTurismoContext>();
    context.Database.Migrate();
}

// As anotações são lidas pela página protegida ViewNotes.
app.UseWhen(context => context.Request.Path.StartsWithSegments("/css") ||
                       context.Request.Path.StartsWithSegments("/images"),
    arquivos => arquivos.UseStaticFiles());
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.Run();
