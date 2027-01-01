using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public class ItemCarrinhoVenda
    {
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; } = "";
        public decimal PrecoUnitario { get; set; }
        public int Quantidade { get; set; }
        public decimal Subtotal => PrecoUnitario * Quantidade;
    }

    // Classe de acesso a dados para operações das tabelas VENDA e ITEM_VENDA
    public static class VendaDAO
    {
        public static DataTable ListarProdutosAtivos()
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT id_produto AS Id, nome AS Nome, preco_venda AS Preco " +
                "FROM PRODUTO WHERE ativo = 1 ORDER BY nome", conexao))
            {
                var tabela = new DataTable();
                tabela.Load(cmd.ExecuteReader());
                return tabela;
            }
        }

        // Verifica se o caixa já foi fechado para uma determinada data
        public static bool CaixaEstaFechado(DateTime dataVenda)
        {
            using (var conexao = Conexao.Abrir())
            using (var cmd = new MySqlCommand(
                "SELECT COUNT(*) FROM CAIXA_FECHAMENTO WHERE data_fechamento = @data", conexao))
            {
                cmd.Parameters.AddWithValue("@data", dataVenda.Date);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Insere a VENDA e todos os registros de ITEM_VENDA em uma transação atômica no MySQL
        public static int RegistrarVenda(DateTime dataVenda, string formaPagamento, decimal valorTotal, List<ItemCarrinhoVenda> itens)
        {
            using (var conexao = Conexao.Abrir())
            using (var transacao = conexao.BeginTransaction())
            {
                try
                {
                    int idVenda;
                    using (var cmdVenda = new MySqlCommand(
                        "INSERT INTO VENDA (data_venda, forma_pagamento, valor_total, id_fechamento) " +
                        "VALUES (@data, @forma, @valor, NULL); SELECT LAST_INSERT_ID();", conexao, transacao))
                    {
                        cmdVenda.Parameters.AddWithValue("@data", dataVenda.Date);
                        cmdVenda.Parameters.AddWithValue("@forma", formaPagamento);
                        cmdVenda.Parameters.AddWithValue("@valor", valorTotal);
                        idVenda = Convert.ToInt32(cmdVenda.ExecuteScalar());
                    }

                    foreach (var item in itens)
                    {
                        using (var cmdItem = new MySqlCommand(
                            "INSERT INTO ITEM_VENDA (id_venda, id_produto, quantidade) " +
                            "VALUES (@idVenda, @idProduto, @qtd)", conexao, transacao))
                        {
                            cmdItem.Parameters.AddWithValue("@idVenda", idVenda);
                            cmdItem.Parameters.AddWithValue("@idProduto", item.IdProduto);
                            cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                            cmdItem.ExecuteNonQuery();
                        }
                    }

                    transacao.Commit();
                    return idVenda;
                }
                catch
                {
                    transacao.Rollback();
                    throw;
                }
            }
        }
    }
}
