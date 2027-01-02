using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Chama as procedures e views do MySQL para operações de caixa diário
    public static class CaixaDAO
    {
        private static DataTable Consultar(string sql, DateTime? data)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(sql, conexao))
            {
                if (data.HasValue) cmd.Parameters.AddWithValue("@data", data.Value.Date);
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        public static DataTable VendasDoDia(DateTime data)
        {
            return Consultar(
                "SELECT v.id_venda AS Venda, v.forma_pagamento AS Pagamento, v.valor_total AS Valor, " +
                "IF(v.id_fechamento IS NULL, 'Aberto', CONCAT('Fechado #', v.id_fechamento)) AS Caixa, " +
                "c.situacao AS Conferencia " +
                "FROM VENDA v JOIN vw_conferencia_vendas c ON c.id_venda = v.id_venda " +
                "WHERE v.data_venda = @data ORDER BY v.id_venda", data);
        }

        // RF14 - chama a procedure sp_conferencia_caixa
        public static DataTable Conferencia(DateTime data)
        {
            return Consultar("CALL sp_conferencia_caixa(@data)", data);
        }

        // RF09/RF10/RF11 - chama a procedure sp_fechar_caixa e retorna 1 linha de resumo
        public static DataTable FecharCaixa(DateTime data)
        {
            return Consultar("CALL sp_fechar_caixa(@data)", data);
        }

        // Reabre um fechamento de caixa diário anterior (somente Admin/Gerente)
        public static void ReabrirCaixa(DateTime data)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand("CALL sp_reabrir_caixa(@data)", conexao))
            {
                cmd.Parameters.AddWithValue("@data", data.Date);
                cmd.ExecuteNonQuery();
            }
        }

        // RF15 - chama a procedure sp_cancelar_venda
        public static void CancelarVenda(int idVenda)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand("CALL sp_cancelar_venda(@id)", conexao))
            {
                cmd.Parameters.AddWithValue("@id", idVenda);
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable Fechamentos()
        {
            return Consultar(
                "SELECT id_fechamento AS Id, data_fechamento AS Data, faturamento_bruto AS Faturamento, " +
                "custo_total AS Custo, saldo_final AS Saldo FROM CAIXA_FECHAMENTO ORDER BY data_fechamento DESC",
                null);
        }
    }
}
