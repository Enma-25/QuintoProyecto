namespace QuintoProyecto.Models;

public class Medicamento {
  public int Id { get; set; }
  public required string Nombre { get; set; }
  public string Descripcion { get; set; } = string.Empty;
  public required string FechaVencimiento { get; set; }
  public double Precio { get; set; }
}