using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public static class FornecedorDAO
    {
        public static DataTable Listar(string busca)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_fornecedor AS Id, nome AS Nome, contato AS Contato " +
                "FROM FORNECEDOR WHERE nome LIKE @busca OR contato LIKE @busca ORDER BY nome", conexao))
            {
                cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        public static void Inserir(Fornecedor f)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "INSERT INTO FORNECEDOR (nome, contato) VALUES (@nome, @contato)", conexao))
            {
                cmd.Parameters.AddWithValue("@nome", f.Nome.Trim());
                cmd.Parameters.AddWithValue("@contato", f.Contato.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        public static void Atualizar(Fornecedor f)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "UPDATE FORNECEDOR SET nome = @nome, contato = @contato WHERE id_fornecedor = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@nome", f.Nome.Trim());
                cmd.Parameters.AddWithValue("@contato", f.Contato.Trim());
                cmd.Parameters.AddWithValue("@id", f.Id);
                cmd.ExecuteNonQuery();
            }
        }

        // Fornecedores com compras vinculadas não podem ser excluídos devido à chave estrangeira (erro 1451)
        public static void Excluir(int id)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand("DELETE FROM FORNECEDOR WHERE id_fornecedor = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
