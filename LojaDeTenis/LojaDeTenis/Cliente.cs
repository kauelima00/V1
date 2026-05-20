using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    public class Cliente 
    {
        public string Nome;
        public string CPF;
        public string Email;
        public string Telefone;
        

        public void Menu()
        {
            int opcao = -1;
            while (opcao != 0)
            {
                Console.WriteLine("\n======CLIENTE======");
                Console.WriteLine("-------------------------");
                Console.WriteLine("[1] - Cadastrar Cliente");
                Console.WriteLine("[2] - Exibir Cliente");
                Console.WriteLine("[3] - Editar Dados");
                Console.WriteLine("[4] - Realizar Compra");
                Console.WriteLine("[0] - Voltar");
                Console.WriteLine("-------------------------");
                Console.Write("Escolha uma opção: ");

                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    CadastrarCliente();
                }
                else if (opcao == 2)
                {
                    ExibirCliente();
                }
                else if (opcao == 3)
                {
                    EditarDados();
                }
                
                else if (opcao == 0)
                {
                    Console.WriteLine("Voltando...");
                }
                else
                {
                    Console.WriteLine("");
                    Console.WriteLine("Opção inválida!");
                    Console.WriteLine("");
                }
            }
        }

        public void CadastrarCliente()
        {
            Console.Write("Nome: ");
            Nome = Console.ReadLine();
            Console.Write("CPF: ");
            CPF = Console.ReadLine();
            Console.Write("Email: ");
            Email = Console.ReadLine();
            Console.Write("Telefone: ");
            Telefone = Console.ReadLine();
            Console.WriteLine("");
            Console.WriteLine("Cliente cadastrado com sucesso!");
            Console.WriteLine("");
        }

        public void ExibirCliente()
        {
            Console.WriteLine("");
            Console.WriteLine("======CLIENTE======");
            Console.WriteLine("Nome:     {0}",Nome);
            Console.WriteLine("CPF:      {0}",CPF);
            Console.WriteLine("Email:    {0}",Email);
            Console.WriteLine("Telefone: {0}",Telefone);
            Console.WriteLine("===================");
            Console.WriteLine("");
        }

        public void EditarDados()
        {
            if (Nome == null)
            {
                Console.WriteLine("");
                Console.WriteLine("Nenhum cliente cadastrado!");
                Console.WriteLine("");
                return;
            }

            ExibirCliente();

            Console.WriteLine("[1] - Editar Nome");
            Console.WriteLine("[2] - Editar CPF");
            Console.WriteLine("[3] - Editar Email");
            Console.WriteLine("[4] - Editar Telefone");
            Console.Write("Escolha o que deseja editar: ");

            int opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                Console.Write("Novo Nome: ");
                Nome = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("Nome alterado com sucesso!");
                Console.WriteLine("");
            }
            else if (opcao == 2)
            {
                Console.Write("Novo CPF: ");
                CPF = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("CPF alterado com sucesso!");
                Console.WriteLine("");
            }
            else if (opcao == 3)
            {
                Console.Write("Novo Email: ");
                Email = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("Email alterado com sucesso!");
                Console.WriteLine("");
            }
            else if (opcao == 4)
            {
                Console.Write("Novo Telefone: ");
                Telefone = Console.ReadLine();
                Console.WriteLine("");
                Console.WriteLine("Telefone alterado com sucesso!");
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine("Opção inválida!");
                Console.WriteLine("");
            }
        }
            
        
    }
}
