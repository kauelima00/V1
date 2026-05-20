using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    internal class Tenis : Produtos
    {
        public int Numeracao;
        public string Cor;
        public string Material;
        public bool TipoEsportivo;

        public void Menu()
        {
            int opcao = -1;
            while (opcao != 0)
            {
                Console.WriteLine("\n======TENIS======");
                Console.WriteLine("-------------------------");
                Console.WriteLine("[1] - Cadastrar Tênis");
                Console.WriteLine("[2] - Exibir Tênis");
                Console.WriteLine("[3] - Atualizar Estoque");
                Console.WriteLine("[4] - Alterar Preço");
                Console.WriteLine("[5] - Verificar Numeração");
                Console.WriteLine("[0] - Voltar");
                Console.WriteLine("-------------------------");
                Console.Write("Escolha uma opção: ");

                opcao = int.Parse(Console.ReadLine());

                if (opcao == 1)
                {
                    CadastrarProduto();
                }
                else if (opcao == 2)
                {
                    ExibirProduto();
                }
                else if (opcao == 3)
                {
                    AtualizarEstoque();
                }
                else if (opcao == 4)
                {
                    AlterarPreco();
                }
                else if (opcao == 5)
                {
                    VerificarNumeracao();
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

        public void CadastrarProduto()
        {
            Console.Write("Nome: ");
            Nome = Console.ReadLine();
            Console.Write("Preço: ");
            Preco = decimal.Parse(Console.ReadLine());
            Console.Write("Estoque: ");
            Estoque = int.Parse(Console.ReadLine());
            Console.Write("Marca: ");
            Marca = Console.ReadLine();
            Console.Write("Código: ");
            Codigo = Console.ReadLine();
            Console.Write("Numeração: ");
            Numeracao = int.Parse(Console.ReadLine());
            Console.Write("Cor: ");
            Cor = Console.ReadLine();
            Console.Write("Material: ");
            Material = Console.ReadLine();
            Console.Write("Tipo Esportivo (true/false): ");
            TipoEsportivo = bool.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine("Tênis cadastrado com sucesso!");
            Console.WriteLine("");
        }

        public void ExibirProduto()
        {
            Console.WriteLine("");
            Console.WriteLine("======TENIS======");
            Console.WriteLine($"Código:         {Codigo}");
            Console.WriteLine($"Nome:           {Nome}");
            Console.WriteLine($"Marca:          {Marca}");
            Console.WriteLine($"Preço:          {Preco:C}");
            Console.WriteLine($"Estoque:        {Estoque} unidades");
            Console.WriteLine($"Numeração:      {Numeracao}");
            Console.WriteLine($"Cor:            {Cor}");
            Console.WriteLine($"Material:       {Material}");
            Console.WriteLine($"Tipo Esportivo: {(TipoEsportivo ? "Sim" : "Não")}");
            Console.WriteLine("=================");
            Console.WriteLine("");
        }

        public void AtualizarEstoque()
        {
            Console.WriteLine($"Estoque atual: {Estoque}");
            Console.Write("Nova quantidade: ");
            Estoque = int.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine("Estoque atualizado!");
            Console.WriteLine("");
        }

        public void AlterarPreco()
        {
            Console.WriteLine("Preço atual: {0}",Preco);
            Console.Write("Novo preço: ");
            Preco = decimal.Parse(Console.ReadLine());
            Console.WriteLine("");
            Console.WriteLine("Preço atualizado para: {0}",Preco);
            Console.WriteLine("");
        }

        public void VerificarNumeracao()
        {
            Console.Write("Informe a numeração desejada: ");
            int num = int.Parse(Console.ReadLine());

            if (num == Numeracao)
            {
                Console.WriteLine("");
                Console.WriteLine("Numeração disponível!");
                Console.WriteLine("");
            }
            else
            {
                Console.WriteLine("");
                Console.WriteLine($"Numeração indisponível. Temos apenas: {Numeracao}");
                Console.WriteLine("");
            }
        }
    }
}
    
