using Questão_2;
using System;

namespace LojaPagamentos
{
    class Program
    {
        static void Main(string[] args)
        {
            PagamentoPix pagamentoPix = new PagamentoPix();
            PagamentoCartãoCredito pagamentoCartao = new PagamentoCartãoCredito();

            Console.WriteLine("PAGAMENTO VIA PIX");
            pagamentoPix.ReceberDadosPix();
            pagamentoPix.ProcessarPagamento();
            pagamentoPix.MostrarPagamento();

            Console.WriteLine("PAGAMENTO CARTÃO DE CRÉDITO");
            pagamentoCartao.ReceberDadosCartao();
            pagamentoCartao.ProcessarPagamento();
            pagamentoCartao.MostrarPagamento();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
