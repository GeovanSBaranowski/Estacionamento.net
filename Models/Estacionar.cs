using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace Estacionar.Models
{
    public class Estacionamento
    {
        private readonly decimal PrecoInicial = 0;
        private readonly decimal PrecoHora = 0;

        List<string> placas = new List<string>();

        public Estacionamento(decimal PrecoInicial, decimal PrecoHora)
        {
            this.PrecoInicial = PrecoInicial;
            this.PrecoHora = PrecoHora;
        }

        public void AdicionarVeiculo()
        {

            Console.WriteLine("Digite a Placa do Veiculo: ");
            string? placa = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("O campo precisa ser preenchido!");
            }
            else
            {
                placas.Add(placa);
            }
        }

        public void RemoverVeiculo()
        {
            Console.WriteLine("Remocao de veeiculos");
            Console.WriteLine("Digite a placa do veiculo: ");
            string? placa = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(placa))
            {
                Console.WriteLine("O campo precisa ser preenchido!");
            }

            bool existe = placas.Any(x => string.Equals(x, placa, StringComparison.OrdinalIgnoreCase));

            if (!existe)
            {
                Console.WriteLine("Vaiculo nao encontrado!");
                return;
            }
            Console.WriteLine("Horas de estacionamento do veiculo: ");

            if (!int.TryParse(Console.ReadLine(), out int horas))
            {
                Console.WriteLine("Quantidade de horas invalidas!");
                return;
            }
            decimal valorTotal = PrecoInicial + (PrecoHora * horas);

            placas.RemoveAll(x => string.Equals(x, placa, StringComparison.OrdinalIgnoreCase));


            Console.WriteLine($"A veiculo de placa {placa} foi devidamente removido");
            Console.WriteLine($"O valor do estacionamento ficou em: R${valorTotal}");
        }

        public void ListarVeiculos()
        {
            if (placas.Any())
            {
                Console.WriteLine("Lista de veiculos estacionados: ");
                foreach (var veiculo in placas)
                {
                    Console.WriteLine(veiculo);
                }
            }
            else
            {
                Console.WriteLine("Nao ha veiculos estacionados no momento");
            }
        }
    }
}