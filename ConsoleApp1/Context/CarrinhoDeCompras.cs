using ConsoleApp1.Interfaces;

namespace ConsoleApp1.Context;

public class CarrinhoDeCompras
{
    private IPagamentoStrategy _strategy;
    public void SetStrategy(IPagamentoStrategy strategy) => _strategy = strategy;

    public void FinalizarPedido(double valor)
    {
        _strategy?.ProcessarPagamento(valor);
    }
}