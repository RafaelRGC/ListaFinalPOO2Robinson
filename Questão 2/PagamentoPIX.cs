using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_2
{
    internal class PagamentoPix : Pagamento
    {

        private string ChavePix;
        public void ReceberDadosPix()
        {
            base.ReceberDados();
            Console.Write("Digite a chave PIX: ");
            ChavePix = Console.ReadLine();
        }

        public override void ProcessarPagamento()
        {
            Console.WriteLine("Pagamento via PIX processado com sucesso");
        }

        public override void MostrarPagamento()
        {
            Console.WriteLine($"Cliente: {NomeCliente}");
            Console.WriteLine($"Valor: R${Valor.ToString("F2")}");
            Console.WriteLine("Chave PIX: " + ChavePix);
            Console.WriteLine("Pagamento Aprovado");
        }
    }
}
