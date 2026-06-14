using System.Globalization;

namespace ContaCorrente
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Simulador de conta corrente");
            Console.WriteLine();

            Conta conta = new(
                LerTexto("Digite o nome do titular: "),
                LerTexto("Digite o CPF do titular: "),
                limiteCredito: 5000.00
            );

            double valorDeposito = LerValor("Digite o valor que deseja depositar: ");
            conta.Depositar(valorDeposito);

            double valorSaque = LerValor("Digite o valor que deseja sacar: ");
            conta.Sacar(valorSaque);

            Console.WriteLine();
            conta.ExibirSaldo();
        }

        static string LerTexto(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(entrada))
                {
                    return entrada.Trim();
                }

                Console.WriteLine("Informe um valor valido.");
            }
        }

        static double LerValor(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                bool valorValido = double.TryParse(
                    entrada?.Replace(',', '.'),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out double valor
                );

                if (valorValido && valor > 0)
                {
                    return valor;
                }

                Console.WriteLine("Informe um valor numerico maior que zero.");
            }
        }
    }
}
