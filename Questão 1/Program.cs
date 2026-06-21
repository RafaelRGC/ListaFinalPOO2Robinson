using Questão_1;
using System;

namespace EmpresaFuncionarios
{
    class Program
    {
        static void Main(string[] args)
        {
            FuncionarioCLT funcionarioCLT = new FuncionarioCLT();
            FuncionarioComissionado funcionarioComissionado = new FuncionarioComissionado();

            Console.WriteLine("=== CADASTRO FUNCIONÁRIO CLT ===");
            funcionarioCLT.ReceberDadosCLT();

            Console.WriteLine("\n=== CADASTRO FUNCIONÁRIO COMISSIONADO ===");
            funcionarioComissionado.ReceberDadosComissionado();

            Console.WriteLine("\n===============================");
            funcionarioCLT.MostrarDados();

            Console.WriteLine();
            funcionarioComissionado.MostrarDados();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}