using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Classe de acesso a dados para operações da tabela COMPRA (RF07)
    public static class CompraDAO
    {
        public static DataTable ListarFornecedores()
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_fornecedor AS Id, nome AS Nome FROM FORNECEDOR ORDER BY nome", conexao))
            {
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        public static DataTable ListarCompras(string statusFiltro)
        {
            using (var conexao = Conexao.Abrir())
            {
                string sql =
                    "SELECT c.id_compra AS Id, f.nome AS Fornecedor, c.data_compra AS Data_Compra, " +
                    "c.data_vencimento AS Vencimento, c.valor_total AS Valor, c.status_pagamento AS Status, " +
                    "IF(c.id_fechamento IS NULL, 'Aberto', CONCAT('Fechado #', c.id_fechamento)) AS Caixa " +
                    "FROM COMPRA c " +
                    "JOIN FORNECEDOR f ON f.id_fornecedor = c.id_fornecedor ";

                if (!string.IsNullOrWhiteSpace(statusFiltro) && statusFiltro != "Todos")
                {
                    sql += "WHERE c.status_pagamento = @status ";
                }

                sql += "ORDER BY c.data_compra DESC, c.id_compra DESC";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    if (!string.IsNullOrWhiteSpace(statusFiltro) && statusFiltro != "Todos")
                    {
                        cmd.Parameters.AddWithValue("@status", statusFiltro);
                    }
                    var tabela = new DataTable();
                    tabela.Load(cmd.ExecuteReader());
                    return tabela;
                }
            }
        }

        public static int Inserir(int idFornecedor, DateTime dataCompra, DateTime dataVencimento, string statusPagamento, decimal valorTotal)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "INSERT INTO COMPRA (id_fornecedor, data_compra, data_vencimento, status_pagamento, valor_total, id_fechamento) " +
                "VALUES (@fornecedor, @dataCompra, @dataVenc, @status, @valor, NULL); SELECT LAST_INSERT_ID();", conexao))
            {
                cmd.Parameters.AddWithValue("@fornecedor", idFornecedor);
                cmd.Parameters.AddWithValue("@dataCompra", dataCompra.Date);
                cmd.Parameters.AddWithValue("@dataVenc", dataVencimento.Date);
                cmd.Parameters.AddWithValue("@status", statusPagamento);
                cmd.Parameters.AddWithValue("@valor", valorTotal);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public static void MarcarComoPago(int idCompra)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "UPDATE COMPRA SET status_pagamento = 'Pago' WHERE id_compra = @id", conexao))
            {
                cmd.Parameters.AddWithValue("@id", idCompra);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
