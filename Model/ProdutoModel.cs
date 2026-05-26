using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace ProjetoProdutos.Model
{
    public class ProdutoModel
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public double Preco { get; set; }

        Conexao conexao = new Conexao();

        public void Inserir()
        {
            var conn = conexao.Conectar();

            string sql = "INSERT INTO produtos(nome, preco) VALUES(@nome, @preco)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@nome", Nome);
            cmd.Parameters.AddWithValue("@preco", Preco);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public List<ProdutoModel> Listar()
        {
            List<ProdutoModel> lista = new List<ProdutoModel>();

            var conn = conexao.Conectar();

            string sql = "SELECT * FROM produtos";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                ProdutoModel produto = new ProdutoModel();

                produto.Id = reader.GetInt32("id");

                produto.Nome = reader.GetString("nome");

                produto.Preco = reader.GetDouble("preco");

                lista.Add(produto);
            }

            conn.Close();

            return lista;
        }

        public void Alterar()
        {
            var conn = conexao.Conectar();

            string sql = "UPDATE produtos SET nome=@nome, preco=@preco WHERE id=@id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", Id);

            cmd.Parameters.AddWithValue("@nome", Nome);

            cmd.Parameters.AddWithValue("@preco", Preco);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public void Excluir()
        {
            var conn = conexao.Conectar();

            string sql = "DELETE FROM produtos WHERE id=@id";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@id", Id);

            cmd.ExecuteNonQuery();

            conn.Close();
        }

        public void Reajustar()
        {
            var conn = conexao.Conectar();

            string sql = "UPDATE produtos SET preco = preco * 0.9";

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            cmd.ExecuteNonQuery();

            conn.Close();
        }
    }
}