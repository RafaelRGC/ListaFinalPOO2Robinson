using Questão3;
using System;
using System.Reflection;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OficinaVeiculos
{
    class Carro : Veiculo
    {
        private int QuantidadePortas;

        public void ReceberDadosCarro()
        {
            base.ReceberDados();

            Console.Write("Quantidade de Portas: ");
            QuantidadePortas = Convert.ToInt32(Console.ReadLine());
        }

        public override double CalcularCustoManutencao()
        {
            return ValorBaseManutencao + 200;
        }

        public override void MostrarDados()
        {
            Console.WriteLine("\n===== CARRO =====");
            Console.WriteLine("Modelo: " + Modelo);
            Console.WriteLine("Ano: " + Ano);
            Console.WriteLine("Quantidade de Portas: " + QuantidadePortas);
            Console.WriteLine("Custo da Manutenção: R$ " + CalcularCustoManutencao().ToString("F2"));
        }
    }
}
