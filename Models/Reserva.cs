using System;
using System.Collections.Generic;

namespace SistemaHotel.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva()
        {
            Hospedes = new List<Pessoa>();
            Suite = null;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if (Suite == null)
            {
                throw new Exception("A suíte deve ser cadastrada antes de adicionar hóspedes.");
            }

            if (hospedes.Count > Suite.Capacidade)
            {
                throw new Exception("Quantidade de hóspedes excede a capacidade da suíte!");
            }

            Hospedes = hospedes;
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            decimal valor = DiasReservados * Suite.ValorDiaria;

            if (DiasReservados >= 10)
                valor *= 0.90m; // desconto 10%

            return valor;
        }
    }
}
