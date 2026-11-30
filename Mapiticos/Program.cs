using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Mapiticos.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Mapiticos.Filtros;
using Mapiticos.Repositorios;
using Mapiticos.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false) // aprobación de correo para permitir login (de momento desactivado)
    .AddRoles<IdentityRole>()
    .AddUserManager<GestorUsuarios>() // asigna el rol "Usuario" a toda cuenta nueva
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews(options =>
{
    // Toda la app requiere iniciar sesión, salvo lo marcado con [AllowAnonymous]
    var politica = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(politica));

    // Quien inició sesión pero todavía no eligió su @usuario va a Perfil/ElegirUsuario
    options.Filters.Add<RequiereNombreUsuarioFiltro>();
});

// Repositorios (acceso a datos con ADO.NET)
builder.Services.AddScoped<IPerfilRepositorio, PerfilRepositorio>();
builder.Services.AddScoped<IMapaRepositorio, MapaRepositorio>();
builder.Services.AddScoped<ILugarRepositorio, LugarRepositorio>();
builder.Services.AddScoped<IEventoRepositorio, EventoRepositorio>();
builder.Services.AddScoped<IAmigosRepositorio, AmigosRepositorio>();
builder.Services.AddScoped<INotificacionRepositorio, NotificacionRepositorio>();

// Servicios
// Servicios
builder.Services.AddScoped<IAlmacenFotos, AlmacenFotosLocal>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITemaServicio, TemaServicio>();

// Buscador de lugares externo: singleton para que el lÃ­mite de peticiones sea de toda la app
builder.Services.AddHttpClient(BuscadorNominatim.NombreCliente, cliente =>
{
    cliente.Timeout = TimeSpan.FromSeconds(8);
    cliente.MaxResponseContentBufferSize = 1024 * 1024;
    cliente.DefaultRequestHeaders.UserAgent.ParseAdd("Mapiticos/1.0");   // Nominatim exige identificar la app
}).RemoveAllLoggers();   // que lo que busca la gente no quede en los logs
builder.Services.AddSingleton<IBuscadorLugares, BuscadorNominatim>();


var app = builder.Build();

// Crea la BD y las tablas de Identity si no existen, y luego los roles "Usuario" y "Admin"
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    await InicializadorRoles.CrearRolesAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// El registro de Identity (en inglés y sin @usuario) se reemplaza por el de la
// página de inicio, que sí pide el @usuario. Cualquier link viejo cae ahí.
app.Use(async (contexto, siguiente) =>
{
    if (contexto.Request.Path.StartsWithSegments("/Identity/Account/Register"))
    {
        contexto.Response.Redirect("/#registro");
        return;
    }
    await siguiente();
});

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run(); 