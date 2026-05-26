using ProjetoProdutos.Model;
using System.Collections.Generic;

namespace ProjetoProdutos.Controller
{
    public class ProdutoController
    {
        ProdutoModel model = new ProdutoModel();
        public void Cadastrar(string nome, double preco)
        {
            model.Nome = nome;
            model.Preco = preco;

            model.Inserir();
        }
        public List<ProdutoModel> Mostrar()
        {
            return model.Listar();
        }

        public void Atualizar(int id, string nome, double preco)
        {
            model.Id = id;
            model.Nome = nome;
            model.Preco = preco;

            model.Alterar();
        }
        public void Deletar(int id)
        {
            model.Id = id;

            model.Excluir();
        }
        public void Reajuste()
        {
            model.Reajustar();
        }
    }
}