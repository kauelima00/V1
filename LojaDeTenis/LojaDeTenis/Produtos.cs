using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LojaDeTenis
{
    internal class Produtos
    {
        public string Nome;
        public decimal Preco;
        public int Estoque;
        public string Marca;
        public string Codigo;

        public void CadastrarProduto()
        {
            Console.WriteLine("Nome:");
            Nome = Console.ReadLine();

            Console.WriteLine("Preço:");
            Preco = decimal.Parse(Console.ReadLine());

            Console.WriteLine("Estoque:");
            Estoque = int.Parse(Console.ReadLine());

            Console.WriteLine("Marca:");
            Marca = Console.ReadLine();

            Console.WriteLine("Código");
            Codigo = Console.ReadLine();

            Console.WriteLine("\nProduto Cadastro com Sucesso!");
        }
        public void AtualizarEstoque()
        {
            Console.WriteLine("Estoque Atual:{0}",Estoque);
            Console.Write("Nova Quantidade:  ");
            Estoque = int.Parse(Console.ReadLine());

            Console.WriteLine("Estoque Atualizado com Sucesso!");
        }
        public void AlterarPreco()
        {
            Console.WriteLine("Preço Atual:{0}",Preco);
            Console.Write("Novo Preço:  ");
            Preco = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Preço atualizado para:  ", Preco);
        }
        public void ExibirProdutos()
        {
            Console.WriteLine("\n=====> Produto <=====");
            Console.WriteLine("Código:  ",Codigo);
            Console.WriteLine("Nome:  ",Nome);
            Console.WriteLine("Marca:  ",Marca);
            Console.WriteLine("Preco:  ",Preco);
        }
    }
}
