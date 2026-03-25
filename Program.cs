using System;

abstract class Veiculo
{
    private string placa;
    private string marca;
    private string modelo;

    protected DateTime entrada;
    protected DateTime saida;

    public Veiculo(string placa, string marca, string modelo)
    {
        this.placa = placa;
        this.marca = marca;
        this.modelo = modelo;
    }

    public void RegistrarEntrada()
    {
        entrada = DateTime.Now;
    }

    public void RegistrarSaida()
    {
        saida = DateTime.Now;
    }

    public abstract double CalcularValor();
}

class Carro : Veiculo
{
    public Carro(string placa, string marca, string modelo)
        : base(placa, marca, modelo) { }

    public override double CalcularValor()
    {
        double horas = Math.Ceiling((saida - entrada).TotalHours);
        if (horas <= 1)
            return 12.0;
        else
            return 12.0 + (horas - 1) * 3.0;
    }
}

class Moto : Veiculo
{
    public Moto(string placa, string marca, string modelo)
        : base(placa, marca, modelo) { }

    public override double CalcularValor()
    {
        double horas = Math.Ceiling((saida - entrada).TotalHours);
        if (horas <= 1)
            return 7.0;
        else
            return 7.0 + (horas - 1) * 3.0;
    }
}

interface IMetodoPagamento
{
    void FinalizarPagamento(double valor);
}

class PagamentoCartao : IMetodoPagamento
{
    private const double TAXA = 0.02;

    public void FinalizarPagamento(double valor)
    {
        double valorFinal = valor + (valor * TAXA);
        Console.WriteLine("Pagamento Cartão");
        Console.WriteLine($"Valor final com taxa: R$ {valorFinal:F2}");
    }
}

class PagamentoDinheiro : IMetodoPagamento
{
    public void FinalizarPagamento(double valor)
    {
        Console.WriteLine("Pagamento Dinheiro");
        Console.Write($"Valor da compra: R$ {valor:F2} | Pago: R$ ");
        double pago = Convert.ToDouble(Console.ReadLine());

        if (pago < valor)
            Console.WriteLine("Valor insuficiente");
        else
            Console.WriteLine($"Troco: R$ {(pago - valor):F2}");
    }
}

class PagamentoPix : IMetodoPagamento
{
    public void FinalizarPagamento(double valor)
    {
        string chave = Guid.NewGuid().ToString();
        Console.WriteLine("Pagamento PIX");
        Console.WriteLine($"Valor: R$ {valor:F2}");
        Console.WriteLine($"Chave PIX: {chave}");
    }
}

class FechamentoFinanceiro
{
    public void Processar(IMetodoPagamento metodo, double valor)
    {
        metodo.FinalizarPagamento(valor);
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Escolha o tipo de veículo:");
        Console.WriteLine("1 - Carro");
        Console.WriteLine("2 - Moto");
        Console.Write("Opção: ");
        int tipo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Placa: ");
        string placa = Console.ReadLine();

        Console.Write("Marca: ");
        string marca = Console.ReadLine();

        Console.Write("Modelo: ");
        string modelo = Console.ReadLine();

        Veiculo veiculo;

        if (tipo == 1)
            veiculo = new Carro(placa, marca, modelo);
        else
            veiculo = new Moto(placa, marca, modelo);

        veiculo.RegistrarEntrada();
        Console.WriteLine("Veículo entrou... pressione ENTER para saída");
        Console.ReadLine();

        veiculo.RegistrarSaida();

        double valor = veiculo.CalcularValor();
        Console.WriteLine($"Valor a pagar: R$ {valor:F2}");

        Console.WriteLine("Escolha o método de pagamento:");
        Console.WriteLine("1 - Cartão");
        Console.WriteLine("2 - Dinheiro");
        Console.WriteLine("3 - PIX");
        Console.Write("Opção: ");

        int opcao = Convert.ToInt32(Console.ReadLine());

        IMetodoPagamento metodo;

        switch (opcao)
        {
            case 1:
                metodo = new PagamentoCartao();
                break;
            case 2:
                metodo = new PagamentoDinheiro();
                break;
            case 3:
                metodo = new PagamentoPix();
                break;
            default:
                Console.WriteLine("Opção inválida");
                return;
        }

        FechamentoFinanceiro fechamento = new FechamentoFinanceiro();
        fechamento.Processar(metodo, valor);

        Console.WriteLine("Pressione ENTER para finalizar...");
        Console.ReadLine();
    }
}