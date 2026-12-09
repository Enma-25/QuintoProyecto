using QuintoProyecto.Models;
using QuintoProyecto.Repositories;

namespace QuintoProyecto.Services;

public class MedicamentoService(FarmaciaRepository farmaciaRepository) {
  private readonly FarmaciaRepository _farmaciaRepository = farmaciaRepository;

  public List<Medicamento> FindAll() {
    return _farmaciaRepository.FindAll();
  }

  public int Delete(int id) {
    return _farmaciaRepository.Delete(id);
  }

  public bool ExistOne() {
    return _farmaciaRepository.ExistOne();
  }

  public int Create(string nombre, string descripcion, string fechaVencimiento, double precio) {
    return _farmaciaRepository.Create(nombre, descripcion, fechaVencimiento, precio);
  }

  public int Update(int idProducto, string nombre, string descripcion, string fechaVencimiento, double precio) {
    return _farmaciaRepository.Update(idProducto, nombre, descripcion, fechaVencimiento, precio);
  }
}