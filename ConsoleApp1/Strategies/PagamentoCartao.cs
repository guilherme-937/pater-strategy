using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Strategies;

public class PagamentoCartao : IPagamentoStrategy
{
    public void ProcessarPagamento(double valor) =>
        Console.WriteLine($"Pagamento de R${valor} no Cartão aprovado.");
}