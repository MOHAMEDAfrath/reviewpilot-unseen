using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmRelatorios : Form
    {
        private DataTable dtFinanceiro;
        private DataTable dtVendas;
        private DataTable dtCompras;

        public FrmRelatorios()
        {
            InitializeComponent();
        }

        private void FrmRelatorios_Load(object sender, EventArgs e)
        {
            // Valida o RBAC no carregamento da tela além da restrição no botão do menu
            if (!SessaoAtual.EhGerente() && !SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso negado. Apenas Gerentes e Administradores podem acessar os relatórios financeiros.",
                    "Acesso restrito", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            ConfigurarUiInicial();
            CarregarAbaAtiva();
        }

        private void ConfigurarUiInicial()
        {
            // Período padrão dos filtros (últimos 30 dias até hoje; vencimentos estendem +60 dias à frente)
            dtpFinInicio.Value = DateTime.Today.AddDays(-30);
            dtpFinFim.Value = DateTime.Today;

            dtpVendasInicio.Value = DateTime.Today.AddDays(-30);
            dtpVendasFim.Value = DateTime.Today;
            cmbVendasPagamento.Items.Clear();
            cmbVendasPagamento.Items.AddRange(new object[]
            {
                "Todas",
                "Pix",
                "Dinheiro",
                "Cartão de Crédito",
                "Cartão de Débito"
            });
            cmbVendasPagamento.SelectedIndex = 0;

            dtpComprasInicio.Value = DateTime.Today.AddDays(-30);
            dtpComprasFim.Value = DateTime.Today.AddDays(60);
            cmbComprasStatus.Items.Clear();
            cmbComprasStatus.Items.AddRange(new object[] { "Todos", "Pendente", "Pago" });
            cmbComprasStatus.SelectedIndex = 0;

            UxHelper.EstilizarGrid(dgvFinanceiro);
            UxHelper.EstilizarGrid(dgvVendas);
            UxHelper.EstilizarGrid(dgvResumoVendas);
            UxHelper.EstilizarGrid(dgvCompras);

            UxHelper.EstilizarBotaoPrimario(btnFiltrarFin);
            UxHelper.EstilizarBotaoPrimario(btnFiltrarVendas);
            UxHelper.EstilizarBotaoPrimario(btnFiltrarCompras);
            UxHelper.EstilizarBotaoSucesso(btnExportarCsv);
            UxHelper.EstilizarBotaoPrimario(btnExportarPdf);
            UxHelper.EstilizarBotaoSecundario(btnFechar);

            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarAbaAtiva);
            dgvVendas.CellFormatting += dgvVendas_CellFormatting;
        }

        // Mantém vendas divergentes destacadas mesmo quando selecionadas ou reordenadas
        private void dgvVendas_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvVendas.Columns.Contains("Situacao")) return;

            var valor = dgvVendas.Rows[e.RowIndex].Cells["Situacao"].Value;
            if (valor != null && string.Equals(valor.ToString(), "Divergente", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 243, 205);
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.SelectionBackColor = Color.FromArgb(255, 224, 150);
                e.CellStyle.SelectionForeColor = Color.DarkRed;
            }
        }

        private void tabRelatorios_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarAbaAtiva();
        }

        private void CarregarAbaAtiva()
        {
            if (tabRelatorios.SelectedTab == tabFinanceiro)
                CarregarRelatorioFinanceiro();
            else if (tabRelatorios.SelectedTab == tabVendas)
                CarregarRelatorioVendas();
            else if (tabRelatorios.SelectedTab == tabCompras)
                CarregarRelatorioCompras();
        }

        private bool ValidarIntervaloDatas(DateTime inicio, DateTime fim)
        {
            if (fim.Date < inicio.Date)
            {
                MessageBox.Show("A data final não pode ser anterior à data inicial.", "Filtro inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Aba 1: Desempenho financeiro (CAIXA_FECHAMENTO)
        private void CarregarRelatorioFinanceiro()
        {
            if (!ValidarIntervaloDatas(dtpFinInicio.Value, dtpFinFim.Value)) return;

            try
            {
                dtFinanceiro = RelatorioDAO.FluxoFinanceiroPorPeriodo(dtpFinInicio.Value, dtpFinFim.Value);
                dgvFinanceiro.DataSource = dtFinanceiro;

                UxHelper.FormatarColunasNumericas(dgvFinanceiro, "ID");
                UxHelper.FormatarColunasData(dgvFinanceiro, "Data_Fechamento");
                UxHelper.FormatarColunasMoeda(dgvFinanceiro, "Faturamento_Bruto", "Custo_Total", "Saldo_Final");

                decimal totalFat = 0m;
                decimal totalCusto = 0m;
                foreach (DataRow row in dtFinanceiro.Rows)
                {
                    totalFat += Convert.ToDecimal(row["Faturamento_Bruto"]);
                    totalCusto += Convert.ToDecimal(row["Custo_Total"]);
                }
                decimal resultadoLiquido = totalFat - totalCusto;

                lblKpiFatValor.Text = totalFat.ToString("C2");
                lblKpiCustoValor.Text = totalCusto.ToString("C2");
                lblKpiSaldoValor.Text = resultadoLiquido.ToString("C2");
                lblKpiSaldoValor.ForeColor = resultadoLiquido >= 0 ? Color.DarkGreen : Color.DarkRed;

                AtualizarStatus("Fluxo financeiro carregado: " + dtFinanceiro.Rows.Count + " fechamento(s) encontrado(s). (F5 atualiza | Esc fecha)");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro no banco de dados ao carregar fluxo financeiro:\n" + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fluxo financeiro: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Aba 2: Vendas por período e forma de pagamento (vw_conferencia_vendas)
        private void CarregarRelatorioVendas()
        {
            if (!ValidarIntervaloDatas(dtpVendasInicio.Value, dtpVendasFim.Value)) return;

            try
            {
                string forma = cmbVendasPagamento.SelectedItem != null ? cmbVendasPagamento.SelectedItem.ToString() : "Todas";
                dtVendas = RelatorioDAO.VendasPorPeriodo(dtpVendasInicio.Value, dtpVendasFim.Value, forma);
                DataTable dtResumoVendas = RelatorioDAO.ResumoVendasPorPagamento(dtpVendasInicio.Value, dtpVendasFim.Value, forma);

                dgvVendas.DataSource = dtVendas;
                dgvResumoVendas.DataSource = dtResumoVendas;

                UxHelper.FormatarColunasNumericas(dgvVendas, "ID_Venda");
                UxHelper.FormatarColunasData(dgvVendas, "Data");
                UxHelper.FormatarColunasMoeda(dgvVendas, "Valor_Registrado", "Valor_Calculado", "Diferenca");

                UxHelper.FormatarColunasNumericas(dgvResumoVendas, "Qtd_Vendas");
                UxHelper.FormatarColunasMoeda(dgvResumoVendas, "Total_Registrado", "Total_Calculado", "Total_Diferenca");
                dgvVendas.ClearSelection();

                decimal totalArrecadado = 0m;
                int qtdDivergentes = 0;
                foreach (DataRow row in dtVendas.Rows)
                {
                    totalArrecadado += Convert.ToDecimal(row["Valor_Registrado"]);
                    if (row["Situacao"].ToString() == "Divergente") qtdDivergentes++;
                }

                lblKpiVendasQtdValor.Text = dtVendas.Rows.Count.ToString();
                lblKpiVendasTotalValor.Text = totalArrecadado.ToString("C2");
                lblKpiVendasDivValor.Text = qtdDivergentes.ToString();
                lblKpiVendasDivValor.ForeColor = qtdDivergentes > 0 ? Color.DarkRed : Color.DarkGreen;

                AtualizarStatus("Relatório de vendas carregado: " + dtVendas.Rows.Count + " venda(s) no período. (F5 atualiza | Esc fecha)");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro no banco de dados ao carregar vendas:\n" + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar vendas: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Aba 3: Contas a pagar / compras por vencimento
        private void CarregarRelatorioCompras()
        {
            if (!ValidarIntervaloDatas(dtpComprasInicio.Value, dtpComprasFim.Value)) return;

            try
            {
                string status = cmbComprasStatus.SelectedItem != null ? cmbComprasStatus.SelectedItem.ToString() : "Todos";
                dtCompras = RelatorioDAO.ComprasPorVencimento(dtpComprasInicio.Value, dtpComprasFim.Value, status);
                dgvCompras.DataSource = dtCompras;

                UxHelper.FormatarColunasNumericas(dgvCompras, "ID");
                UxHelper.FormatarColunasData(dgvCompras, "Data_Compra", "Vencimento");
                UxHelper.FormatarColunasMoeda(dgvCompras, "Valor");

                decimal totalPendente = 0m;
                decimal totalPago = 0m;
                foreach (DataRow row in dtCompras.Rows)
                {
                    decimal valor = Convert.ToDecimal(row["Valor"]);
                    if (row["Status"].ToString() == "Pago")
                        totalPago += valor;
                    else
                        totalPendente += valor;
                }

                lblKpiComprasPendenteValor.Text = totalPendente.ToString("C2");
                lblKpiComprasPendenteValor.ForeColor = totalPendente > 0 ? Color.DarkRed : Color.DarkGreen;
                lblKpiComprasPagoValor.Text = totalPago.ToString("C2");
                lblKpiComprasPagoValor.ForeColor = Color.DarkGreen;

                AtualizarStatus("Contas a pagar carregadas: " + dtCompras.Rows.Count + " registro(s) no período. (F5 atualiza | Esc fecha)");
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro no banco de dados ao carregar compras:\n" + ex.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar compras: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFiltrarFin_Click(object sender, EventArgs e)
        {
            CarregarRelatorioFinanceiro();
        }

        private void btnFiltrarVendas_Click(object sender, EventArgs e)
        {
            CarregarRelatorioVendas();
        }

        private void btnFiltrarCompras_Click(object sender, EventArgs e)
        {
            CarregarRelatorioCompras();
        }

        private void btnExportarCsv_Click(object sender, EventArgs e)
        {
            ObterContextoAbaAtiva(out DataTable tabela, out string tipo, out string periodo, out string[] linhaTotais, out string resumo);
            if (tabela == null || tabela.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados na aba atual para exportar.", "Exportar CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Salvar Relatório em CSV";
                sfd.Filter = "Arquivo CSV (*.csv)|*.csv";
                sfd.FileName = "Relatorio_" + tipo.Replace(" ", "_") + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    RelatorioExporter.ExportarCsv(sfd.FileName, tabela, tipo, periodo, linhaTotais);

                    LogService.Registrar("EXPORTAR_RELATORIO", "RELATORIO",
                        tipo + " | Formato: CSV | " + periodo);

                    AtualizarStatus("CSV exportado com sucesso: " + sfd.FileName);

                    var abrir = MessageBox.Show(
                        "Relatório CSV salvo com sucesso em:\n" + sfd.FileName + "\n\nDeseja abrir o arquivo agora?",
                        "Exportação Concluída", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                    if (abrir == DialogResult.Yes)
                    {
                        Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao exportar CSV: " + ex.Message, "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExportarPdf_Click(object sender, EventArgs e)
        {
            ObterContextoAbaAtiva(out DataTable tabela, out string tipo, out string periodo, out string[] linhaTotais, out string resumo);
            if (tabela == null || tabela.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados na aba atual para imprimir ou exportar em PDF.", "Exportar PDF / Imprimir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                LogService.Registrar("EXPORTAR_RELATORIO", "RELATORIO",
                    tipo + " | Formato: PDF/Impressão | " + periodo);

                RelatorioExporter.VisualizarImpressaoOuPdf(this, tabela, tipo, periodo, resumo);
                AtualizarStatus("Pré-visualização / impressão aberta (escolha Microsoft Print to PDF para salvar em PDF).");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao preparar impressão/PDF: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ObterContextoAbaAtiva(out DataTable tabela, out string tipo, out string periodo, out string[] linhaTotais, out string resumo)
        {
            if (tabRelatorios.SelectedTab == tabFinanceiro)
            {
                tabela = dtFinanceiro;
                tipo = "Fluxo Financeiro por Período";
                periodo = dtpFinInicio.Value.ToString("dd/MM/yyyy") + " a " + dtpFinFim.Value.ToString("dd/MM/yyyy");
                linhaTotais = new[] { "TOTAIS", "", lblKpiFatValor.Text, lblKpiCustoValor.Text, lblKpiSaldoValor.Text };
                resumo = "Faturamento Bruto: " + lblKpiFatValor.Text + "   |   Custo Total: " + lblKpiCustoValor.Text +
                         "   |   Resultado Líquido: " + lblKpiSaldoValor.Text;
            }
            else if (tabRelatorios.SelectedTab == tabVendas)
            {
                tabela = dtVendas;
                tipo = "Vendas por Período e Pagamento";
                string forma = cmbVendasPagamento.SelectedItem != null ? cmbVendasPagamento.SelectedItem.ToString() : "Todas";
                periodo = dtpVendasInicio.Value.ToString("dd/MM/yyyy") + " a " + dtpVendasFim.Value.ToString("dd/MM/yyyy") + " | Pagamento: " + forma;
                linhaTotais = new[] { "TOTAIS", "", "Qtd: " + lblKpiVendasQtdValor.Text, lblKpiVendasTotalValor.Text, "", "", "Divergentes: " + lblKpiVendasDivValor.Text };
                resumo = "Qtd. Vendas: " + lblKpiVendasQtdValor.Text + "   |   Total Arrecadado: " + lblKpiVendasTotalValor.Text +
                         "   |   Divergentes: " + lblKpiVendasDivValor.Text;
            }
            else
            {
                tabela = dtCompras;
                tipo = "Contas a Pagar por Vencimento";
                string status = cmbComprasStatus.SelectedItem != null ? cmbComprasStatus.SelectedItem.ToString() : "Todos";
                periodo = "Vencimento: " + dtpComprasInicio.Value.ToString("dd/MM/yyyy") + " a " + dtpComprasFim.Value.ToString("dd/MM/yyyy") + " | Status: " + status;
                linhaTotais = new[] { "TOTAIS", "", "", "", "Pendente: " + lblKpiComprasPendenteValor.Text, "Pago: " + lblKpiComprasPagoValor.Text, "" };
                resumo = "Total Pendente: " + lblKpiComprasPendenteValor.Text + "   |   Total Pago: " + lblKpiComprasPagoValor.Text;
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AtualizarStatus(string mensagem)
        {
            lblStatusRodape.Text = mensagem;
        }
    }
}
