using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    // Classe de acesso a dados para relatórios gerenciais (RF07, RF10, RF11, RF14)
    public static class RelatorioDAO
    {
        // Aba 1: Desempenho financeiro da tabela CAIXA_FECHAMENTO por período
        public static DataTable FluxoFinanceiroPorPeriodo(DateTime dataInicio, DateTime dataFim)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_fechamento AS ID, " +
                "data_fechamento AS Data_Fechamento, " +
                "faturamento_bruto AS Faturamento_Bruto, " +
                "custo_total AS Custo_Total, " +
                "saldo_final AS Saldo_Final " +
                "FROM CAIXA_FECHAMENTO " +
                "WHERE data_fechamento BETWEEN @inicio AND @fim " +
                "ORDER BY data_fechamento ASC", conexao))
            {
                cmd.Parameters.AddWithValue("@inicio", dataInicio.Date);
                cmd.Parameters.AddWithValue("@fim", dataFim.Date);
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        // Aba 2 (Detalhamento): Vendas da view vw_conferencia_vendas filtradas por período e pagamento
        public static DataTable VendasPorPeriodo(DateTime dataInicio, DateTime dataFim, string formaPagamento)
        {
            using (var conexao = Conexao.Abrir())
            {
                string sql =
                    "SELECT id_venda AS ID_Venda, " +
                    "data_venda AS Data, " +
                    "forma_pagamento AS Forma_Pagamento, " +
                    "valor_registrado AS Valor_Registrado, " +
                    "valor_calculado AS Valor_Calculado, " +
                    "diferenca AS Diferenca, " +
                    "situacao AS Situacao " +
                    "FROM vw_conferencia_vendas " +
                    "WHERE data_venda BETWEEN @inicio AND @fim ";

                bool filtrarPagamento = !string.IsNullOrWhiteSpace(formaPagamento) && formaPagamento != "Todas";
                if (filtrarPagamento)
                {
                    sql += "AND forma_pagamento = @forma ";
                }

                sql += "ORDER BY data_venda ASC, id_venda ASC";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@inicio", dataInicio.Date);
                    cmd.Parameters.AddWithValue("@fim", dataFim.Date);
                    if (filtrarPagamento)
                    {
                        cmd.Parameters.AddWithValue("@forma", formaPagamento);
                    }
                    var tabela = new DataTable();
                    tabela.Load(cmd.ExecuteReader());
                    return tabela;
                }
            }
        }

        // Aba 2 (Resumo): Totais de vendas agrupados por forma de pagamento
        public static DataTable ResumoVendasPorPagamento(DateTime dataInicio, DateTime dataFim, string formaPagamento)
        {
            using (var conexao = Conexao.Abrir())
            {
                string sql =
                    "SELECT forma_pagamento AS Forma_Pagamento, " +
                    "COUNT(*) AS Qtd_Vendas, " +
                    "SUM(valor_registrado) AS Total_Registrado, " +
                    "SUM(valor_calculado) AS Total_Calculado, " +
                    "SUM(diferenca) AS Total_Diferenca " +
                    "FROM vw_conferencia_vendas " +
                    "WHERE data_venda BETWEEN @inicio AND @fim ";

                bool filtrarPagamento = !string.IsNullOrWhiteSpace(formaPagamento) && formaPagamento != "Todas";
                if (filtrarPagamento)
                {
                    sql += "AND forma_pagamento = @forma ";
                }

                sql += "GROUP BY forma_pagamento ORDER BY Total_Registrado DESC";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@inicio", dataInicio.Date);
                    cmd.Parameters.AddWithValue("@fim", dataFim.Date);
                    if (filtrarPagamento)
                    {
                        cmd.Parameters.AddWithValue("@forma", formaPagamento);
                    }
                    var tabela = new DataTable();
                    tabela.Load(cmd.ExecuteReader());
                    return tabela;
                }
            }
        }

        // Aba 3: Contas a pagar / compras filtradas por período de vencimento e status
        public static DataTable ComprasPorVencimento(DateTime vencInicio, DateTime vencFim, string status)
        {
            using (var conexao = Conexao.Abrir())
            {
                string sql =
                    "SELECT c.id_compra AS ID, " +
                    "f.nome AS Fornecedor, " +
                    "c.data_compra AS Data_Compra, " +
                    "c.data_vencimento AS Vencimento, " +
                    "c.status_pagamento AS Status, " +
                    "c.valor_total AS Valor, " +
                    "IF(c.id_fechamento IS NULL, 'Aberto', CONCAT('Fechado #', c.id_fechamento)) AS Fechamento " +
                    "FROM COMPRA c " +
                    "JOIN FORNECEDOR f ON f.id_fornecedor = c.id_fornecedor " +
                    "WHERE c.data_vencimento BETWEEN @inicio AND @fim ";

                bool filtrarStatus = !string.IsNullOrWhiteSpace(status) && status != "Todos";
                if (filtrarStatus)
                {
                    sql += "AND c.status_pagamento = @status ";
                }

                sql += "ORDER BY c.data_vencimento ASC, c.id_compra ASC";

                using (var cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@inicio", vencInicio.Date);
                    cmd.Parameters.AddWithValue("@fim", vencFim.Date);
                    if (filtrarStatus)
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                    }
                    var tabela = new DataTable();
                    tabela.Load(cmd.ExecuteReader());
                    return tabela;
                }
            }
        }
    }
}
