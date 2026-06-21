using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Questão_1
{
    internal class Funcionario
    {
        protected string Nome;
        protected double SalarioBase;
        protected string Cargo;

        public virtual void ReceberDados()
        {
            Console.Write("Nome: ");
            Nome = Console.ReadLine();

            Console.Write("Cargo: ");
            Cargo = Console.ReadLine();

            Console.Write("Salário Base: ");
            SalarioBase = Convert.ToDouble(Console.ReadLine());
        }

        public virtual double CalcularSalarioFinal()
        {
            return SalarioBase;
        }

        public virtual void MostrarDados()
        { 
            Console.WriteLine("Nome: " + Nome);
            Console.WriteLine("Cargo: " + Cargo);
            Console.WriteLine("Salario Final: R$ " + CalcularSalarioFinal().ToString("F2"));
        }
    }
}

