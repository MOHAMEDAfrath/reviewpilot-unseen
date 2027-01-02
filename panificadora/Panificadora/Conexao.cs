using System.Configuration;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Fornece conexões MySQL lendo do App.config com fallback local seguro
    public static class Conexao
    {
        private const string FallbackConexao =
            "Server=localhost;Port=3306;Database=panificadora;Uid=root;Pwd=root;";

        public static string ObterStringConexao()
        {
            var setting = ConfigurationManager.ConnectionStrings["PanificadoraDb"];
            if (setting != null && !string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                return setting.ConnectionString;
            }
            return FallbackConexao;
        }

        public static MySqlConnection Abrir()
        {
            var conexao = new MySqlConnection(ObterStringConexao());
            conexao.Open();
            return conexao;
        }
    }
}
