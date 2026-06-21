using Questão3;
using System;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OficinaVeiculos
{
    class Caminhao : Veiculo
    {
        private double CapacidadeCarga;

        public void ReceberDadosCaminhao()
        {
            base.ReceberDados();

            Console.Write("Capacidade de Carga (toneladas): ");
            CapacidadeCarga = Convert.ToDouble(Console.ReadLine());
        }

        public override double CalcularCustoManutencao()
        {
            return ValorBaseManutencao + 500;
        }

        public override void MostrarDados()
        {
            Console.WriteLine("\n===== CAMINHÃO =====");
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Ano: " + Ano);
            Console.WriteLine("Capacidade de Carga: " + CapacidadeCarga + " toneladas");
            Console.WriteLine("Custo da Manutenção: R$ " + CalcularCustoManutencao().ToString("F2"));
        }
    }
}