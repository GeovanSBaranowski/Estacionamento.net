using System.Text;
using Estacionar.Models;

decimal PrecoIncial = 0;
decimal PrecoHora = 0;

Console.WriteLine("Estacionamento DIO. Bem vindo!");
Console.WriteLine("Qual o preco inicial do estacionamento no dia atual?");
PrecoIncial = Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Agora informe o valor por hora do estacionamento: ");
PrecoHora = Convert.ToDecimal(Console.ReadLine());

Estacionamento es = new Estacionamento(PrecoIncial, PrecoHora);

string opcao = string.Empty;
bool exibirMenu = true;

while (exibirMenu)
{
    Console.Clear();
    Console.WriteLine("Selecione a operacao: ");
    Console.WriteLine("1- Cadastrar veiculo");
    Console.WriteLine("2 - Remover veiculo");
    Console.WriteLine("3 - Listar veiculo");
    Console.WriteLine("4 - Encerrar aplicacao");

    switch (Console.ReadLine())
    {
        case "1":
            es.AdicionarVeiculo();
            break;

        case "2":
            es.RemoverVeiculo();
            break;

        case "3":
            es.ListarVeiculos();
            break;

        case "4":
            exibirMenu = false;
            break;

        default:
            Console.WriteLine("Opcao Invalida!");
            break;
    }

    Console.WriteLine("Pressiona alguma tecla para continuar");
    Console.ReadLine();
}

Console.WriteLine("Aplicacao Encerrada!");