using Questão3;
using System;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OficinaVeiculos
{
    class Moto : Veiculo
    {
        private int Cilindradas;

        public void ReceberDadosMoto()
        {
            base.ReceberDados();

            Console.Write("Cilindradas: ");
            Cilindradas = Convert.ToInt32(Console.ReadLine());
        }

        public override double CalcularCustoManutencao()
        {
            return ValorBaseManutencao + 100;
        }

        public override void MostrarDados()
        {
            Console.WriteLine("\n===== MOTO =====");
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Ano: " + Ano);
            Console.WriteLine("Cilindradas: " + Cilindradas + " cc");
            Console.WriteLine("Custo da Manutenção: R$ " + CalcularCustoManutencao().ToString("F2"));
        }
    }
}