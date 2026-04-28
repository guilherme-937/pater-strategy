using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Strategies;

public class PagamentoPix : IPagamentoStrategy // Adicione o 'public' aqui
{
    public void ProcessarPagamento(double valor) =>
        Console.WriteLine($"Pagamento de R${valor} realizado via Pix.");
}