using System;
using System.Collections.Generic;
using DesafioProjetoHospedagem.Models;

class Program
{
    static void Main(string[] args)
    {
        // Cria hóspedes
        Pessoa hospede1 = new Pessoa("João", "Silva");
        Pessoa hospede2 = new Pessoa("Maria", "Souza");

        List<Pessoa> listaHospedes = new List<Pessoa> { hospede1, hospede2 };

        // Cria suíte
        Suite suite = new Suite("Premium", 2, 350.0M);

        // Cria reserva
        Reserva reserva = new Reserva(12); // 12 dias reservados
        reserva.CadastrarSuite(suite);
        reserva.CadastrarHospedes(listaHospedes);

        // Exibir informações
        Console.WriteLine($"Quantidade de hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor total da diária: R$ {reserva.CalcularValorDiaria():F2}");
    }
}
