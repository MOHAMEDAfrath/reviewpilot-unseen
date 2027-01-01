using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmCompras : Form
    {
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public FrmCompras()
        {
            InitializeComponent();
        }

        private void FrmCompras_Load(object sender, EventArgs e)
        {
            dtpDataCompra.Value = DateTime.Today;
            dtpDataVencimento.Value = DateTime.Today;

            cmbStatusNovo.Items.Clear();
            cmbStatusNovo.Items.AddRange(new object[] { "Pendente", "Pago" });
            cmbStatusNovo.SelectedIndex = 0;

            cmbFiltroStatus.Items.Clear();
            cmbFiltroStatus.Items.AddRange(new object[] { "Todos", "Pendente", "Pago" });
            cmbFiltroStatus.SelectedIndex = 0;

            UxHelper.EstilizarGrid(dgvCompras);
            UxHelper.SetPlaceholder(txtValorTotal, "Ex: 180,00");
            UxHelper.EstilizarBotaoSucesso(btnSalvarCompra);
            UxHelper.EstilizarBotaoPrimario(btnMarcarComoPago);
            UxHelper.LimparErroAoDigitar(txtValorTotal, errorProvider);
            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarCompras,
                acaoCtrlS: () => btnSalvarCompra.PerformClick());
            AcceptButton = btnSalvarCompra;

            CarregarFornecedores();
            CarregarCompras();
            ActiveControl = cmbFornecedor;
        }

        private void CarregarFornecedores()
        {
            try
            {
                DataTable fornecedores = CompraDAO.ListarFornecedores();
                cmbFornecedor.DataSource = fornecedores;
                cmbFornecedor.DisplayMember = "Nome";
                cmbFornecedor.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fornecedores: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarCompras()
        {
            try
            {
                string filtro = cmbFiltroStatus.SelectedItem != null ? cmbFiltroStatus.SelectedItem.ToString() : "Todos";
                dgvCompras.DataSource = CompraDAO.ListarCompras(filtro);
                UxHelper.FormatarColunasNumericas(dgvCompras, "Id");
                UxHelper.FormatarColunasData(dgvCompras, "Data_Compra", "Vencimento");
                UxHelper.FormatarColunasMoeda(dgvCompras, "Valor");

                foreach (DataGridViewRow row in dgvCompras.Rows)
                {
                    if (dgvCompras.Columns.Contains("Status") && row.Cells["Status"].Value != null)
                    {
                        if (row.Cells["Status"].Value.ToString() == "Pendente")
                            row.Cells["Status"].Style.ForeColor = Color.DarkRed;
                        else
                            row.Cells["Status"].Style.ForeColor = Color.DarkGreen;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar compras: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar compras: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbFiltroStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarCompras();
        }

        private void btnSalvarCompra_Click(object sender, EventArgs e)
        {
            UxHelper.LimparErrosCampos(errorProvider, txtValorTotal);

            if (cmbFornecedor.SelectedValue == null)
            {
                MessageBox.Show("Selecione um fornecedor.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime dataCompra = dtpDataCompra.Value.Date;
            DateTime dataVencimento = dtpDataVencimento.Value.Date;
            if (dataVencimento < dataCompra)
            {
                MessageBox.Show("A data de vencimento não pode ser anterior à data da compra.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDataVencimento.Focus();
                return;
            }

            decimal valorTotal = LerDecimal(txtValorTotal.Text);
            if (valorTotal <= 0)
            {
                UxHelper.MarcarErroCampo(txtValorTotal, errorProvider, "Informe um valor maior que zero.");
                MessageBox.Show("O valor total da compra deve ser maior que zero.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValorTotal.Focus();
                return;
            }

            int idFornecedor = Convert.ToInt32(cmbFornecedor.SelectedValue);
            string status = cmbStatusNovo.SelectedItem != null ? cmbStatusNovo.SelectedItem.ToString() : "Pendente";

            try
            {
                int idCompra = CompraDAO.Inserir(idFornecedor, dataCompra, dataVencimento, status, valorTotal);

                LogService.Registrar("CRIAR_COMPRA", "COMPRA",
                    "Compra #" + idCompra + " Fornecedor #" + idFornecedor + " Valor: R$ " + valorTotal.ToString("N2") + " (" + status + ")");

                MessageBox.Show("Compra #" + idCompra + " registrada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtValorTotal.Clear();
                CarregarCompras();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar compra: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMarcarComoPago_Click(object sender, EventArgs e)
        {
            if (dgvCompras.CurrentRow == null)
            {
                MessageBox.Show("Selecione uma compra na tabela.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCompra = Convert.ToInt32(dgvCompras.CurrentRow.Cells["Id"].Value);
            string statusAtual = dgvCompras.CurrentRow.Cells["Status"].Value.ToString();

            if (statusAtual == "Pago")
            {
                MessageBox.Show("Esta compra já está marcada como Paga.", "Informação",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirma = MessageBox.Show("Confirmar pagamento da compra #" + idCompra + "?\n" +
                "Compras pagas entram no custo total do próximo fechamento de caixa.",
                "Pagar Compra", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirma != DialogResult.Yes) return;

            try
            {
                CompraDAO.MarcarComoPago(idCompra);
                LogService.Registrar("PAGAR_COMPRA", "COMPRA", "Compra #" + idCompra + " marcada como Pago");

                MessageBox.Show("Compra #" + idCompra + " marcada como Paga!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarCompras();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao atualizar compra: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static decimal LerDecimal(string texto)
        {
            texto = (texto ?? "").Trim().Replace("R$", "").Trim();
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, new CultureInfo("pt-BR"), out decimal valor))
                return valor;
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor))
                return valor;
            return 0m;
        }
    }
}
