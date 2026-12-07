using Microsoft.EntityFrameworkCore;
using TiendaApp.Models;
namespace TiendaApp.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options) {
 public DbSet<Producto> Productos => Set<Producto>();
}
