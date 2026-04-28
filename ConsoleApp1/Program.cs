using ConsoleApp1.Context;
using ConsoleApp1.Strategies;

var carrinho = new CarrinhoDeCompras();

Console.WriteLine("--- Testando Pattern Strategy ---");

// Testando com PIX
carrinho.SetStrategy(new PagamentoPix());
carrinho.FinalizarPedido(150.00);

// Testando com Cartão
carrinho.SetStrategy(new PagamentoCartao());
carrinho.FinalizarPedido(250.50);

Console.WriteLine("\nPressione qualquer tecla para sair...");
Console.ReadKey();