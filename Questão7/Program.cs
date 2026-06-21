using System;
using System.Collections.Generic;

namespace CadastroClientes
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Cliente> clientes = new List<Cliente>();
            int opcao;

            do
            {
                Console.WriteLine("\n===== MENU DE CLIENTES =====");
                Console.WriteLine("1 - Cadastrar cliente");
                Console.WriteLine("2 - Listar clientes");
                Console.WriteLine("3 - Buscar cliente por nome");
                Console.WriteLine("4 - Remover cliente");
                Console.WriteLine("5 - Sair");
                Console.Write("Escolha uma opção: ");

                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1:

                        Cliente cliente = new Cliente();

                        do
                        {
                            Console.Write("Nome: ");
                            cliente.Nome = Console.ReadLine();

                            if (string.IsNullOrWhiteSpace(cliente.Nome))
                            {
                                Console.WriteLine("O nome não pode ficar vazio.");
                            }

                        } while (string.IsNullOrWhiteSpace(cliente.Nome));

                        Console.Write("Telefone: ");
                        cliente.Telefone = Console.ReadLine();

                        Console.Write("Cidade: ");
                        cliente.Cidade = Console.ReadLine();

                        clientes.Add(cliente);

                        Console.WriteLine("Cliente cadastrado com sucesso!");
                        break;

                    case 2:

                        if (clientes.Count == 0)
                        {
                            Console.WriteLine("Nenhum cliente cadastrado.");
                        }
                        else
                        {
                            Console.WriteLine("\nClientes cadastrados:");

                            foreach (Cliente c in clientes)
                            {
                                Console.WriteLine("----------------------------");
                                Console.WriteLine("Nome: " + c.Nome);
                                Console.WriteLine("Telefone: " + c.Telefone);
                                Console.WriteLine("Cidade: " + c.Cidade);
                            }
                        }

                        break;

                    case 3:

                        Console.Write("Digite o nome do cliente: ");
                        string nomeBusca = Console.ReadLine();

                        Cliente encontrado = clientes.Find(c => c.Nome.Equals(nomeBusca, StringComparison.OrdinalIgnoreCase));

                        if (encontrado != null)
                        {
                            Console.WriteLine("\nCliente encontrado:");
                            Console.WriteLine("Nome: " + encontrado.Nome);
                            Console.WriteLine("Telefone: " + encontrado.Telefone);
                            Console.WriteLine("Cidade: " + encontrado.Cidade);
                        }
                        else
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }

                        break;

                    case 4:

                        Console.Write("Digite o nome do cliente que deseja remover: ");
                        string nomeRemover = Console.ReadLine();

                        Cliente remover = clientes.Find(c => c.Nome.Equals(nomeRemover, StringComparison.OrdinalIgnoreCase));

                        if (remover != null)
                        {
                            clientes.Remove(remover);
                            Console.WriteLine("Cliente removido com sucesso!");
                        }
                        else
                        {
                            Console.WriteLine("Cliente não encontrado.");
                        }

                        break;

                    case 5:

                        Console.WriteLine("Programa encerrado.");
                        break;

                    default:

                        Console.WriteLine("Opção inválida.");
                        break;
                }

            } while (opcao != 5);

            Console.ReadKey();
        }
    }
}