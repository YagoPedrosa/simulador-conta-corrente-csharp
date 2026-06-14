namespace ContaCorrente
{
    public class Conta
    {
        public Conta(string titular, string cpf, double limiteCredito)
        {
            Titular = titular;
            Cpf = cpf;
            LimiteCredito = limiteCredito;
        }

        public string Titular { get; }
        public string Cpf { get; }
        public double LimiteCredito { get; }
        public double Saldo { get; private set; }
        public bool Negativada { get; private set; }

        public void Depositar(double valor)
        {
            Saldo += valor;
            Console.WriteLine($"Deposito realizado com sucesso. Saldo atual: R$ {Saldo:F2}");
        }

        public void Sacar(double valor)
        {
            if (valor <= Saldo)
            {
                Saldo -= valor;
                Console.WriteLine($"Saque realizado com sucesso. Saldo atual: R$ {Saldo:F2}");
                return;
            }

            Negativada = true;
            Console.WriteLine("Saldo insuficiente para o saque. Conta marcada como negativada.");
        }

        public void ExibirSaldo()
        {
            Console.WriteLine($"Titular: {Titular}");
            Console.WriteLine($"CPF: {Cpf}");
            Console.WriteLine($"Limite de credito: R$ {LimiteCredito:F2}");
            Console.WriteLine($"Saldo atual: R$ {Saldo:F2}");
            Console.WriteLine($"Conta negativada: {(Negativada ? "sim" : "nao")}");
        }
    }
}
