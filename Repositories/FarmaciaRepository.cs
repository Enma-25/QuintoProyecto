namespace QuintoProyecto.Repositories;

using QuintoProyecto.Database;
using QuintoProyecto.Models;

public class FarmaciaRepository(AppDbContext database) {
  private readonly AppDbContext _database = database;

  public List<Medicamento> FindAll() {
    return _database.Medicamentos.ToList();
  }

  public int Delete(int id) {
    var medicamento = _database.Medicamentos.FirstOrDefault(medicamento => medicamento.Id == id);

    if (medicamento is null) return 0;

    _database.Medicamentos.Remove(medicamento);

    return _database.SaveChanges();
  }

  public bool ExistOne() {
    return _database.Medicamentos.Any();
  }

  public int Create(string nombre, string descripcion, string fechaVencimiento, double precio) {
    var medicamento = new Medicamento {
      Nombre = nombre,
      Descripcion = descripcion,
      FechaVencimiento = fechaVencimiento,
      Precio = precio
    };

    _database.Medicamentos.Add(medicamento);

    return _database.SaveChanges();
  }

  public int Update(int id, string nombre, string descripcion, string fechaVencimiento, double precio) {
    var medicamento = _database.Medicamentos.FirstOrDefault(medicamento => medicamento.Id == id);

    if (medicamento is null) return 0;

    medicamento.Nombre = nombre;
    medicamento.Descripcion = descripcion;
    medicamento.FechaVencimiento = fechaVencimiento;
    medicamento.Precio = precio;

    return _database.SaveChanges();
  }
}
