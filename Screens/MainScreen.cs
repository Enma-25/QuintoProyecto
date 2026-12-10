using QuintoProyecto.Services;
using Spectre.Console;

namespace QuintoProyecto.Screens;

public class MainScreen(MedicamentoService medicamentoService) {
  private readonly MedicamentoService _medicamentoService = medicamentoService;

  private readonly (string Label, int Value)[] choices = [
    ("1. Mostrar Medicamentos", 1),
    ("2. Elimina un Medicamento", 2),
    ("3. Inserta un Medicamento", 3),
    ("4. Actualiza un Medicamento", 4),
    ("5. Salir", 0)
  ];

  public void ShowScreen() {
    AnsiConsole.Clear();

    var banner = new FigletText("Farmacia @app") {
      Color = Color.Green,
      Justification = Justify.Center
    };

    AnsiConsole.Write(banner);

    while (true) {
      var prompts = new SelectionPrompt<(string Label, int Value)>()
        .Title("Indica la acción a realizar: ")
        .HighlightStyle(Color.Green)
        .AddChoices(choices)
        .WrapAround()
        .UseConverter(c => $"{c.Label}");

      var option = AnsiConsole.Prompt(prompts);

      switch (option.Value) {
        case 1:
          AnsiConsole.Clear();

          if (!_medicamentoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay medicamentos para mostrar[/]");
            break;
          }

          var medicamentos = _medicamentoService.FindAll();

          var table = new Table()
            .Title("Lista de medicamentos")
            .BorderColor(Color.Yellow)
            .RoundedBorder();

          table.AddColumn("Id");
          table.AddColumn("Nombre");
          table.AddColumn("Descripción");
          table.AddColumn("Fecha Vencimiento");
          table.AddColumn("Precio");

          foreach (var medicamento in medicamentos) {
            table.AddRow(
              medicamento.Id.ToString(),
              medicamento.Nombre,
              medicamento.Descripcion,
              medicamento.FechaVencimiento,
              medicamento.Precio.ToString("0.00")
            );
          }

          AnsiConsole.Write(table);
          break;

        case 2:
          AnsiConsole.Clear();

          if (!_medicamentoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay medicamentos para eliminar[/]");
            break;
          }

          var id = AnsiConsole.Ask<int>("Indica el id del medicamento a eliminar:");
          AnsiConsole.WriteLine();

          var confirm = AnsiConsole.Confirm("¿Estás seguro que deseas eliminarlo?:");

          if (confirm) {
            var deleted = _medicamentoService.Delete(id);

            if (deleted > 0) {
              AnsiConsole.MarkupLine("\n[green]¡Medicamento eliminado![/]\n");
              break;
            }

            AnsiConsole.MarkupLine("\n[red]¡Medicamento no encontrado![/]\n");
            break;
          }

          AnsiConsole.MarkupLine("\n[red]Operación cancelada[/]\n");
          break;

        case 3:
          AnsiConsole.Clear();

          string nombre = AnsiConsole
            .Ask<string>("[DarkGoldenrod]Indica el nombre de medicamento: [/]");
          string descripcion = AnsiConsole
            .Ask<string>("[DarkGoldenrod]Indica la descripción del medicamento: [/]");
          double precio = AnsiConsole.
            Ask<double>("[DarkGoldenrod]Indica el precio del medicamento: [/]");
          string fechaVencimiento = AnsiConsole
            .Ask<string>("[DarkGoldenrod]Indica la fecha de vencimiento (yyyy-mm-dd): [/]");

          AnsiConsole.WriteLine();
          var confirmedCreate = AnsiConsole.Confirm("¿Estás seguro?");

          if (!confirmedCreate) {
            AnsiConsole.MarkupLine("\n[yellow]Operación cancelada![/]\n");
            break;
          }

          var created = _medicamentoService.Create(nombre, descripcion, fechaVencimiento, precio);

          if (created > 0) {
            AnsiConsole.MarkupLine("\n[Green]Medicamento agregado.[/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[red]No se pudo agregar el medicamento.[/]\n");
          }
          break;

        case 4:
          AnsiConsole.Clear();

          if (!_medicamentoService.ExistOne()) {
            AnsiConsole.MarkupLine("[DarkOrange]No hay medicamentos para actualizar[/]");
            break;
          }

          int idActualizar = AnsiConsole.Ask<int>("[DarkGoldenrod]Indica el id del medicamento a actualizar: [/]");
          string nuevoNombre = AnsiConsole.Ask<string>("[DarkGoldenrod]Nuevo nombre: [/]");
          string nuevaDescripcion = AnsiConsole.Ask<string>("[DarkGoldenrod]Nueva descripción: [/]");
          double nuevoPrecio = AnsiConsole.Ask<double>("[DarkGoldenrod]Nuevo precio: [/]");
          string nuevaFecha = AnsiConsole.Ask<string>("[DarkGoldenrod]Nueva fecha de vencimiento (yyyy-mm-dd): [/]");

          var updated = _medicamentoService.Update(idActualizar, nuevoNombre, nuevaDescripcion, nuevaFecha, nuevoPrecio);

          if (updated > 0) {
            AnsiConsole.MarkupLine("\n[green]¡Medicamento actualizado![/]\n");
          }
          else {
            AnsiConsole.MarkupLine("\n[red]¡Medicamento no encontrado![/]\n");
          }
          break;

        case 0:
          AnsiConsole.Clear();
          AnsiConsole.MarkupLine("[green]Fin de la aplicación.[/]");
          return;
      }
    }
  }
}