using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_2
{
    internal class PagamentoCartãoCredito : Pagamento
    {
        private int QuantidadeParcelas;
        private double ValorParcelas;

        public void ReceberDadosCartao()
        {
            base.ReceberDados();
            Console.Write("Digite a quantidade de parcelas: ");
            QuantidadeParcelas =Convert.ToInt32(Console.ReadLine());

            if (QuantidadeParcelas <= 0)
            {
                QuantidadeParcelas = 1;
            }
        }

        public override void ProcessarPagamento()
        {
            ValorParcelas = Valor / QuantidadeParcelas;
            Console.WriteLine("\nPagamento via cartão de crédito processado com sucesso");
        }

        public override void MostrarPagamento()
        {
            Console.WriteLine("Cliente: " + NomeCliente);
            Console.WriteLine("Valor total: R$" + Valor.ToString("F2"));
            Console.WriteLine("Qauntidade de parcelas: " + QuantidadeParcelas);
            Console.WriteLine("Valor de cada parcela: R$" + ValorParcelas.ToString("F2"));
            Console.WriteLine("Pagamento Aprovado");
        }
    }
}
