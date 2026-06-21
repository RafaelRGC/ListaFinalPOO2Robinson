using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_2
{
    internal class Pagamento
    {
        protected string NomeCliente;
        protected double Valor;

        public virtual void ReceberDados()
        {
            Console.Write("Digite o nome do cliente: ");
            NomeCliente = Console.ReadLine();
            Console.Write("Digite o valor da compra: ");
            Valor = double.Parse(Console.ReadLine());
        }

        public virtual void ProcessarPagamento()
        {
            Console.WriteLine("Pagamento processado com sucesso");
        }
        public virtual void MostrarPagamento()
        {
            Console.WriteLine($"Cliente: {NomeCliente}");
            Console.WriteLine($"Valor: R${Valor.ToString("F2")}");
        }
    }
}
