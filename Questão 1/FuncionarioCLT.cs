using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_1
{
    internal class FuncionarioCLT : Funcionario
    {
        private double Bonus;

        public void ReceberDadosCLT()
        {
            base.ReceberDados();

            Console.Write("Bônus: ");
            Bonus = Convert.ToDouble(Console.ReadLine());
        }

        public override double CalcularSalarioFinal()
        {
            return SalarioBase + Bonus;
        }

        public override void ReceberDados()
        {
            Console.WriteLine("Nome: " + Nome);
            Console.WriteLine("Cargo: " + Cargo);
            Console.WriteLine("Salário Base: R$ " + SalarioBase.ToString("F2"));
            Console.WriteLine("Bônus: R$ " + Bonus.ToString("F2"));
            Console.WriteLine("Salário Final: R$ " + CalcularSalarioFinal().ToString("F2"));
        }
    }
}
