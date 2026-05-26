using ProjetoProdutos.Controller;
using ProjetoProdutos.Model;
using System;
using System.Collections.Generic;

namespace ProjetoProdutos.View
{
    public class ProdutoView
    {
        ProdutoController controller = new ProdutoController();

        public void Menu()
        {
            int opcao = 0;

            while (opcao != 6)
            {
                Console.WriteLine("\n--- SISTEMA DE PRODUTOS ---");

                Console.WriteLine("1 - Cadastrar");
                Console.WriteLine("2 - Listar");
                Console.WriteLine("3 - Alterar");
                Console.WriteLine("4 - Excluir");
                Console.WriteLine("5 - Reajustar (-10%)");
                Console.WriteLine("6 - Sair");

                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        CadastrarTela();
                        break;

                    case 2:
                        ListarTela();
                        break;

                    case 3:
                        AlterarTela();
                        break;

                    case 4:
                        ExcluirTela();
                        break;

                    case 5:
                        controller.Reajuste();
                        Console.WriteLine("Preços reajustados!");
                        break;
                }
            }
        }

        public void CadastrarTela()
        {
            Console.Write("Nome: ");
            string nome = Console.ReadLine();

            Console.Write("Preço: ");
            double preco = double.Parse(Console.ReadLine());

            controller.Cadastrar(nome, preco);

            Console.WriteLine("Produto cadastrado!");
        }

        public void ListarTela()
        {
            List<ProdutoModel> produtos = controller.Mostrar();

            foreach (var p in produtos)
            {
                Console.WriteLine(
                    $"ID: {p.Id} | Nome: {p.Nome} | Preço: R${p.Preco}"
                );
            }
        }

        public void AlterarTela()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Novo nome: ");
            string nome = Console.ReadLine();

            Console.Write("Novo preço: ");
            double preco = double.Parse(Console.ReadLine());

            controller.Atualizar(id, nome, preco);

            Console.WriteLine("Produto alterado!");
        }

        public void ExcluirTela()
        {
            Console.Write("ID: ");
            int id = int.Parse(Console.ReadLine());

            controller.Deletar(id);

            Console.WriteLine("Produto excluído!");
        }
    }
}