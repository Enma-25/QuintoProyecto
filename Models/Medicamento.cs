using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuintoProyecto.Models;

[Table("producto")]
public class Medicamento {

  [Key]
  [Column("id_producto")]
  public int Id { get; set; }

  [Column("nombre")]
  public required string Nombre { get; set; }

  [Column("descripcion")]
  public string Descripcion { get; set; } = string.Empty;

  [Column("fecha_vencimiento")]
  public required string FechaVencimiento { get; set; }

  [Column("precio")]
  public double Precio { get; set; }
}
