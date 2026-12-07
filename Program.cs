
using Microsoft.EntityFrameworkCore;
using TiendaApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Configuración del patrón MVC.
builder.Services.AddControllersWithViews();

// Conexión a PostgreSQL.
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

var app = builder.Build();

// ============================================
// ACTIVIDAD 4: MIDDLEWARE DE MONITOREO
// ============================================

// SOLID: Principio de Responsabilidad Única.
// ODS 9: Monitoreo y eficiencia de infraestructura.

app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();

    context.Response.Headers.Append(
        "X-Server-Performance", "Tracking");

    try
    {
        await next();
    }
    finally
    {
        timer.Stop();

        Console.WriteLine(
            $"[MONITOR] {context.Request.Method} " +
            $"{context.Request.Path} - " +
            $"{timer.ElapsedMilliseconds}ms");
    }
});

// ============================================
// ACTIVIDAD 4: SITEMAP DINÁMICO
// ============================================

// ODS 9: Mejora la visibilidad digital del negocio.

app.Map("/sitemap.xml", appBuilder =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType =
            "application/xml; charset=utf-8";

        var baseUrl =
            $"{context.Request.Scheme}://" +
            $"{context.Request.Host}";

        var sitemapContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
    <url>
        <loc>{baseUrl}/</loc>
        <priority>1.0</priority>
    </url>
    <url>
        <loc>{baseUrl}/Productos</loc>
        <priority>0.8</priority>
    </url>
    <url>
        <loc>{baseUrl}/promociones-del-mes/barrio-norte</loc>
        <priority>0.9</priority>
    </url>
</urlset>";

        await context.Response.WriteAsync(sitemapContent);
    });
});

// Archivos estáticos: CSS, JavaScript e imágenes.
app.UseStaticFiles();

// Configuración de rutas.
app.UseRouting();

// Rutas por atributos.
app.MapControllers();

// Ruta convencional del CRUD.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Productos}/{action=Index}/{id?}");

app.Run();

