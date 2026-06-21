using Questão4;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CadastroAlunos
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Aluno> alunos = new List<Aluno>();
            int opcao;

            do
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1 - Cadastrar aluno");
                Console.WriteLine("2 - Listar alunos");
                Console.WriteLine("3 - Alterar aluno");
                Console.WriteLine("4 - Remover aluno");
                Console.WriteLine("5 - Sair");
                Console.Write("Opção: ");

                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        Console.Write("RA: ");
                        string ra = Console.ReadLine();

                        if (alunos.Exists(a => a.RA == ra))
                        {
                            Console.WriteLine("RA já cadastrado!");
                            break;
                        }

                        Aluno aluno = new Aluno();

                        aluno.RA = ra;

                        Console.Write("Nome: ");
                        aluno.Nome = Console.ReadLine();

                        Console.Write("Idade: ");
                        aluno.Idade = Convert.ToInt32(Console.ReadLine());

                        alunos.Add(aluno);

                        Console.WriteLine("Aluno cadastrado!");
                        break;

                    case 2:

                        if (alunos.Count == 0)
                        {
                            Console.WriteLine("Nenhum aluno cadastrado.");
                        }
                        else
                        {
                            foreach (Aluno a in alunos)
                            {
                                Console.WriteLine($"{a.RA} - {a.Nome} - {a.Idade} anos");
                            }
                        }

                        break;

                    case 3:

                        Console.Write("Informe o RA: ");
                        ra = Console.ReadLine();

                        Aluno alterar = alunos.Find(a => a.RA == ra);

                        if (alterar != null)
                        {
                            Console.Write("Novo Nome: ");
                            alterar.Nome = Console.ReadLine();

                            Console.Write("Nova Idade: ");
                            alterar.Idade = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("Aluno alterado!");
                        }
                        else
                        {
                            Console.WriteLine("Aluno não encontrado.");
                        }

                        break;

                    case 4:

                        Console.Write("Informe o RA: ");
                        ra = Console.ReadLine();

                        Aluno remover = alunos.Find(a => a.RA == ra);

                        if (remover != null)
                        {
                            alunos.Remove(remover);
                            Console.WriteLine("Aluno removido!");
                        }
                        else
                        {
                            Console.WriteLine("Aluno não encontrado.");
                        }

                        break;
                }

            } while (opcao != 5);
        }
    }
}