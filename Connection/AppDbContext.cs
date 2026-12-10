using QuintoProyecto.Models;
using Microsoft.EntityFrameworkCore;

namespace QuintoProyecto.Database;

public class AppDbContext(string dbPath) : DbContext {
  private readonly string _dbPath = dbPath;

  public DbSet<Medicamento> Medicamentos => Set<Medicamento>();

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
    optionsBuilder.UseSqlite($"Data Source={_dbPath}");
  }
}
    