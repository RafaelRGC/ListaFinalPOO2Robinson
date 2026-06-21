using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_1
{
    internal class FuncionarioComissionado : Funcionario
    {
        private double TotalVendas;
        private double PercentualComissao;

        public void ReceberDadosComissionado()
        {
            base.ReceberDados();
            Console.Write("Total de Vendas: ");
            TotalVendas = Convert.ToDouble(Console.ReadLine());
            
            Console.Write("Percentual de Comissão: ");
            PercentualComissao = Convert.ToDouble(Console.ReadLine());
        }

        public override double CalcularSalarioFinal()
        {
            return SalarioBase + (TotalVendas * PercentualComissao / 100);
        }
        public override void MostrarDados()
        {
           Console.WriteLine("Nome:" + Nome);
           Console.WriteLine("Cargo: " + Cargo);
           Console.WriteLine("Salário Base: R$ " + SalarioBase.ToString("F2"));
           Console.WriteLine("Total de Vendas: R$ " + TotalVendas.ToString("F2"));
           Console.WriteLine("Percentual de Comissão: " + PercentualComissao.ToString("F2") + "%");
           Console.WriteLine("Salário Final: R$ " + CalcularSalarioFinal().ToString("F2"));
        }
    }
}
