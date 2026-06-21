using System;

namespace OficinaVeiculos
{
    class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            Moto moto = new Moto();
            Caminhao caminhao = new Caminhao();

            Console.WriteLine("=== CADASTRO DO CARRO ===");
            carro.ReceberDadosCarro();

            Console.WriteLine("\n=== CADASTRO DA MOTO ===");
            moto.ReceberDadosMoto();

            Console.WriteLine("\n=== CADASTRO DO CAMINHÃO ===");
            caminhao.ReceberDadosCaminhao();

            Console.WriteLine("\n==============================");

            carro.MostrarDados();
            moto.MostrarDados();
            caminhao.MostrarDados();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}