public class Conta
{
    private int numero;
    private double saldo;

    public int Numero
    {
        get { return numero; }
        protected set { numero = value; }
    }

    public double Saldo
    {
        get { return saldo; }
        protected set { saldo = value; }
    }

    public virtual bool Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo += (double)valor;
            return true;
        }
        return false;
    }

    public virtual bool Sacar(decimal valor)
    {
        if (valor > 0 && (double)valor <= Saldo)
        {
            Saldo -= (double)valor;
            return true;
        }
        return false;
    }

    public double ConsultarSaldo()
    {
        return Saldo;
    }


    public void Transferir(Conta destino, decimal valor)
    {
        
        this.Sacar(valor);

        
        destino.Depositar(valor);

        
        Console.WriteLine("Transferência feita com sucesso");
    }
}


public class ContaCorrente : Conta
{
    public double Limite { get; set; }

    public ContaCorrente(int numero, decimal limite)
    {
        Numero = numero;
        Limite = (double)limite;
    }

    public override bool Sacar(decimal valor)
    {
        if (valor > 0 && (double)valor <= Saldo + Limite)
        {
            Saldo -= (double)valor;
            return true;
        }
        return false;
    }
}


public class ContaPoupanca : Conta
{
    public double Taxajuros { get; set; }

    public ContaPoupanca(int numero, decimal taxaJuros)
    {
        Numero = numero;
        Taxajuros = (double)taxaJuros;
    }

    public decimal CalcularRendimento()
    {
        return (decimal)(Saldo * (Taxajuros / 100));
    }
}


public class Cliente
{
    private string nome;
    private string cpf;
    private List<Conta> contas;

    public string Nome
    {
        get { return nome; }
        set
        {
            if (!string.IsNullOrEmpty(value))
                nome = value;
        }
    }

    public string CPF
    {
        get { return cpf; }
        private set
        {
            if (value.Length == 11)
                cpf = value;
        }
    }

    public Cliente(string nome, string cpf)
    {
        Nome = nome;
        CPF = cpf;
        contas = new List<Conta>();
    }

    public void AdicionarConta(Conta conta)
    {
        contas.Add(conta);
    }

    public List<Conta> ObterContas()
    {
        return new List<Conta>(contas);
    }
}


public class Program
{
    public static void Main()
    {
        Cliente cliente = new Cliente("Maria Silva", "12345678901");

        ContaCorrente cc = new ContaCorrente(1001, 500m);
        ContaPoupanca cp = new ContaPoupanca(2001, 0.5m);

        cliente.AdicionarConta(cc);
        cliente.AdicionarConta(cp);

        cc.Depositar(1000m);
        cp.Depositar(2000m);

        List<Conta> contas = cliente.ObterContas();
        foreach (Conta c in contas)
        {
            Console.WriteLine($"Conta: {c.Numero}, Saldo: {c.Saldo}");
            c.Sacar(300m);
            Console.WriteLine($"Após saque: {c.Saldo}");
        }

        if (contas[1] is ContaPoupanca contaPoupanca)
        {
            decimal rendimento = contaPoupanca.CalcularRendimento();
            Console.WriteLine($"Rendimento: {rendimento}");
        }


        // Exercicio proposto pelo Abraham
        cc.Transferir(cp, 500000m);
        Console.WriteLine($"Saldo Conta Corrente: {cc.Saldo}");
        Console.WriteLine($"Saldo Poupança: {cp.Saldo}");

    }
}