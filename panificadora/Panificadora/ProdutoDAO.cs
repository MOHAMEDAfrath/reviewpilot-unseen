using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public static class ProdutoDAO
    {
        public static DataTable Listar(string busca)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_produto AS Id, nome AS Nome, preco_venda AS Preco, ativo AS Ativo " +
                "FROM PRODUTO WHERE nome LIKE @busca ORDER BY nome", conexao))
            {
                cmd.Parameters.AddWithValue("@busca", "%" + busca + "%");
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        public static void Inserir(Produto p)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "INSERT INTO PRODUTO (nome, preco_venda, ativo) VALUES (@nome, @preco, @ativo)", conexao))
            {
                cmd.Parameters.AddWithValue("@nome", p.Nome.Trim());
                cmd.Parameters.AddWithValue("@preco", p.PrecoVenda);
                cmd.Parameters.AddWithValue("@ativo", p.Ativo);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Atualizar(Produto p)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "UPDATE PRODUTO SET nome = @nome, preco_venda = @preco, ativo = @ativo " +
                "WHERE id_produto = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@nome", p.Nome.Trim());
                cmd.Parameters.AddWithValue("@preco", p.PrecoVenda);
                cmd.Parameters.AddWithValue("@ativo", p.Ativo);
                cmd.Parameters.AddWithValue("@id", p.Id);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Inativar(int id)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand("UPDATE PRODUTO SET ativo = 0 WHERE id_produto = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
