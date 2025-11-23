using SistemaHotel.Models;

// Criando hóspedes
Pessoa p1 = new Pessoa("Lana", "Silva");
Pessoa p2 = new Pessoa("Jonathan", "Souza");

List<Pessoa> hospedes = new List<Pessoa>() { p1, p2 };

// Criando a suíte
Suite suite = new Suite("Premium", 2, 150m);

// Criando a reserva
Reserva reserva = new Reserva();

// ⚠️ Primeiro cadastrar a suíte
reserva.CadastrarSuite(suite);

// ⚠️ Depois cadastrar os hóspedes
reserva.CadastrarHospedes(hospedes);

// Definir dias de reserva
reserva.DiasReservados = 12;

// Mostrar resultados
Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor da diária total: {reserva.CalcularValorDiaria()}m");
