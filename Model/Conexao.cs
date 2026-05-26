using MySql.Data.MySqlClient;

namespace ProjetoProdutos.Model
{
    public class Conexao
    {
        private string conexaoString =
            "server=localhost;database=produtos_db;user=root;password=etec266";

        public MySqlConnection Conectar()
        {
            MySqlConnection conexao = new MySqlConnection(conexaoString);

            conexao.Open();

            return conexao;
        }
    }
}