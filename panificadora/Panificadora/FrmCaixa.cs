using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmCaixa : Form
    {
        public FrmCaixa()
        {
            InitializeComponent();
        }

        private void FrmCaixa_Load(object sender, EventArgs e)
        {
            dtpData.Value = DateTime.Today;

            UxHelper.EstilizarGrid(dgvVendas);
            UxHelper.EstilizarGrid(dgvConferencia);
            UxHelper.EstilizarGrid(dgvFechamentos);

            UxHelper.EstilizarBotaoPrimario(btnConferir);
            UxHelper.EstilizarBotaoSucesso(btnFecharCaixa);
            UxHelper.EstilizarBotaoSecundario(btnReabrirCaixa);
            UxHelper.EstilizarBotaoPerigo(btnCancelarVenda);
            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: AtualizarTela);

            dgvVendas.CellFormatting += dgvVendas_CellFormatting;

            AplicarPermissoesPerfil();
            AtualizarTela();
        }

        // Garante que vendas divergentes permaneçam destacadas mesmo selecionadas ou ordenadas
        private void dgvVendas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvVendas.Columns.Contains("Conferencia")) return;

            var valor = dgvVendas.Rows[e.RowIndex].Cells["Conferencia"].Value;
            if (valor != null && string.Equals(valor.ToString(), "Divergente", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 205);
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.SelectionBackColor = Color.FromArgb(255, 224, 150);
                e.CellStyle.SelectionForeColor = Color.DarkRed;
            }
        }

        // Restringe fechamento, reabertura de caixa e cancelamento de vendas para o perfil Operador
        private void AplicarPermissoesPerfil()
        {
            bool podeGerenciarCaixa = SessaoAtual.EhGerente() || SessaoAtual.EhAdmin();
            btnFecharCaixa.Enabled = podeGerenciarCaixa;
            btnReabrirCaixa.Enabled = podeGerenciarCaixa;
            btnCancelarVenda.Enabled = podeGerenciarCaixa;
        }

        private void dtpData_ValueChanged(object sender, EventArgs e)
        {
            AtualizarTela();
        }

        private void AtualizarTela()
        {
            try
            {
                DateTime data = dtpData.Value.Date;
                dgvVendas.DataSource = CaixaDAO.VendasDoDia(data);
                dgvConferencia.DataSource = CaixaDAO.Conferencia(data);
                dgvFechamentos.DataSource = CaixaDAO.Fechamentos();

                UxHelper.FormatarColunasNumericas(dgvVendas, "Venda");
                UxHelper.FormatarColunasMoeda(dgvVendas, "Valor");

                UxHelper.FormatarColunasNumericas(dgvConferencia, "Qtd_Vendas");
                UxHelper.FormatarColunasMoeda(dgvConferencia, "Valor_Registrado", "Valor_Calculado", "Diferenca");

                UxHelper.FormatarColunasNumericas(dgvFechamentos, "Id");
                UxHelper.FormatarColunasData(dgvFechamentos, "Data");
                UxHelper.FormatarColunasMoeda(dgvFechamentos, "Faturamento", "Custo", "Saldo");
                dgvVendas.ClearSelection();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar o caixa: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar o caixa: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnConferir_Click(object sender, EventArgs e)
        {
            AtualizarTela();
            MessageBox.Show("Conferência atualizada. Vendas com diferença aparecem destacadas como \"Divergente\".",
                "Conferência", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFecharCaixa_Click(object sender, EventArgs e)
        {
            if (SessaoAtual.EhOperador())
            {
                MessageBox.Show("Operadores não têm permissão para fechar o caixa.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime data = dtpData.Value.Date;
            var resposta = MessageBox.Show("Fechar o caixa do dia " + data.ToString("dd/MM/yyyy") + "?\n" +
                "Depois de fechado, as vendas deste dia não podem mais ser alteradas ou canceladas.",
                "Fechar caixa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable resultado = CaixaDAO.FecharCaixa(data);
                DataRow r = resultado.Rows[0];
                decimal faturamento = Convert.ToDecimal(r["faturamento_bruto"]);
                decimal custo = Convert.ToDecimal(r["custo_total"]);
                decimal saldo = Convert.ToDecimal(r["saldo_final"]);

                LogService.Registrar("FECHAR_CAIXA", "CAIXA_FECHAMENTO",
                    "Data: " + data.ToString("yyyy-MM-dd") + " | Fat: R$ " + faturamento.ToString("N2") +
                    " | Custo: R$ " + custo.ToString("N2") + " | Saldo: R$ " + saldo.ToString("N2"));

                MessageBox.Show(
                    "Caixa fechado com sucesso!\n\n" +
                    "Vendas: " + r["qtd_vendas"] + "\n" +
                    "Faturamento bruto: " + faturamento.ToString("C2") + "\n" +
                    "Compras pagas: " + r["qtd_compras"] + "\n" +
                    "Custo total: " + custo.ToString("C2") + "\n" +
                    "Saldo final: " + saldo.ToString("C2"),
                    "Fechamento de caixa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarTela();
            }
            catch (MySqlException ex)
            {
                // Exibe mensagens personalizadas das regras de negócio disparadas pelo MySQL (SIGNAL SQLSTATE '45000')
                MessageBox.Show(ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnReabrirCaixa_Click(object sender, EventArgs e)
        {
            if (SessaoAtual.EhOperador())
            {
                MessageBox.Show("Apenas Gerentes e Administradores têm permissão para reabrir o caixa.",
                    "Acesso negado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime data = dtpData.Value.Date;
            var resposta = MessageBox.Show(
                "Deseja realmente REABRIR o caixa do dia " + data.ToString("dd/MM/yyyy") + "?\n\n" +
                "As vendas e compras vinculadas a este fechamento voltarão ao status \"Aberto\" " +
                "e esta operação ficará registrada nos logs de auditoria.",
                "Reabrir caixa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (resposta != DialogResult.Yes) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                CaixaDAO.ReabrirCaixa(data);
                LogService.Registrar("REABRIR_CAIXA", "CAIXA_FECHAMENTO",
                    "Caixa do dia " + data.ToString("yyyy-MM-dd") + " reaberto por " + SessaoAtual.Login);

                MessageBox.Show("Caixa do dia " + data.ToString("dd/MM/yyyy") + " reaberto com sucesso!",
                    "Caixa reaberto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarTela();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao reabrir caixa: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnCancelarVenda_Click(object sender, EventArgs e)
        {
            if (SessaoAtual.EhOperador())
            {
                MessageBox.Show("Operadores não têm permissão para cancelar vendas.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvVendas.CurrentRow == null)
            {
                MessageBox.Show("Selecione uma venda na lista.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idVenda = Convert.ToInt32(dgvVendas.CurrentRow.Cells["Venda"].Value);
            var resposta = MessageBox.Show("Cancelar a venda #" + idVenda + "?\nA venda e seus itens serão excluídos.",
                "Cancelar venda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes) return;

            try
            {
                Cursor = Cursors.WaitCursor;
                CaixaDAO.CancelarVenda(idVenda);
                LogService.Registrar("CANCELAR_VENDA", "VENDA", "Venda #" + idVenda + " cancelada");

                MessageBox.Show("Venda #" + idVenda + " cancelada.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                AtualizarTela();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
