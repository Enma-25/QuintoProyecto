namespace QuintoProyecto.Repositories;

using QuintoProyecto.Database;
using QuintoProyecto.Models;

public class FarmaciaRepository(Database database) {
  private readonly Database _database = database;

  public List<Medicamento> FindAll() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "SELECT id_producto, nombre, descripcion, fecha_vencimiento, precio FROM producto";

    using var reader = command.ExecuteReader();

    List<Medicamento> medicamentos = [];

    while (reader.Read()) {
      medicamentos.Add(
        new Medicamento {
          Id = reader.GetInt32(0),
          Nombre = reader.GetString(1),
          Descripcion = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
          FechaVencimiento = reader.GetString(3),
          Precio = reader.GetDouble(4)
        }
      );
    }

    return medicamentos;
  }

  public int Delete(int id) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "DELETE FROM producto WHERE id_producto = @id";
    command.Parameters.AddWithValue("@id", id);

    return command.ExecuteNonQuery();
  }

  public bool ExistOne() {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = "SELECT EXISTS(SELECT 1 FROM producto)";

    return Convert.ToBoolean(command.ExecuteScalar());
  }

  public int Create(string nombre, string descripcion, string fechaVencimiento, double precio) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = """
      INSERT INTO producto(nombre, descripcion, fecha_vencimiento, precio)
      VALUES(@nombre, @descripcion, @fecha_vencimiento, @precio)
    """;

    command.Parameters.AddWithValue("@nombre", nombre);
    command.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(descripcion) ? DBNull.Value : descripcion);
    command.Parameters.AddWithValue("@fecha_vencimiento", fechaVencimiento);
    command.Parameters.AddWithValue("@precio", precio);

    return command.ExecuteNonQuery();
  }

  public int Update(int id, string nombre, string descripcion, string fechaVencimiento, double precio) {
    using var connection = _database.GetConnection();
    using var command = connection.CreateCommand();

    command.CommandText = """
      UPDATE producto SET
        nombre = @nombre,
        descripcion = @descripcion,
        fecha_vencimiento = @fecha_vencimiento,
        precio = @precio
      WHERE id_producto = @id
    """;

    command.Parameters.AddWithValue("@id", id);
    command.Parameters.AddWithValue("@nombre", nombre);
    command.Parameters.AddWithValue("@descripcion", string.IsNullOrWhiteSpace(descripcion) ? DBNull.Value : descripcion);
    command.Parameters.AddWithValue("@fecha_vencimiento", fechaVencimiento);
    command.Parameters.AddWithValue("@precio", precio);

    return command.ExecuteNonQuery();
  }
}