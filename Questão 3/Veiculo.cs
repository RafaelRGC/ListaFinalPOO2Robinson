using System;

namespace Questão3
{
    class Veiculo
    {
        protected string Modelo;
        protected int Ano;
        protected double ValorBaseManutencao;

        public virtual void ReceberDados()
        {
            Console.Write("Modelo: ");
            Modelo = Console.ReadLine();

            Console.Write("Ano: ");
            Ano = Convert.ToInt32(Console.ReadLine());

            Console.Write("Valor Base da Manutenção: R$ ");
            ValorBaseManutencao = Convert.ToDouble(Console.ReadLine());
        }

        public virtual double CalcularCustoManutencao()
        {
            return ValorBaseManutencao;
        }

        public virtual void MostrarDados()
        {
            Console.WriteLine("\nModelo: " + Modelo);
            Console.WriteLine("Ano: " + Ano);
            Console.WriteLine("Custo da Manutenção: R$ " + CalcularCustoManutencao().ToString("F2"));
        }
    }
}
