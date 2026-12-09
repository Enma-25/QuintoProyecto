using QuintoProyecto.Database;
using QuintoProyecto.Repositories;
using QuintoProyecto.Screens;
using QuintoProyecto.Services;

var db = new Database("Database/farmacia.db");
var repository = new FarmaciaRepository(db);
var service = new MedicamentoService(repository);
var screen = new MainScreen(service);

screen.ShowScreen();
