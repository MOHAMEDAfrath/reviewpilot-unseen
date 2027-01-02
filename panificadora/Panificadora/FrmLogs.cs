using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmLogs : Form
    {
        public FrmLogs()
        {
            InitializeComponent();
        }

        private void FrmLogs_Load(object sender, EventArgs e)
        {
            dtpDataInicio.Value = DateTime.Today.AddDays(-7);
            dtpDataFim.Value = DateTime.Today;
            chkFiltrarData.Checked = false;
            dtpDataInicio.Enabled = false;
            dtpDataFim.Enabled = false;

            UxHelper.EstilizarGrid(dgvLogs);
            UxHelper.SetPlaceholder(txtUsuario, "Nome ou login...");
            UxHelper.SetPlaceholder(txtAcao, "Ex: LOGIN, VENDA...");
            UxHelper.EstilizarBotaoPrimario(btnFiltrar);
            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarLogs);
            AcceptButton = btnFiltrar;

            CarregarLogs();
            ActiveControl = txtUsuario;
        }

        private void chkFiltrarData_CheckedChanged(object sender, EventArgs e)
        {
            dtpDataInicio.Enabled = chkFiltrarData.Checked;
            dtpDataFim.Enabled = chkFiltrarData.Checked;
            CarregarLogs();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CarregarLogs();
        }

        private void CarregarLogs()
        {
            try
            {
                DateTime? inicio = chkFiltrarData.Checked ? (DateTime?)dtpDataInicio.Value.Date : null;
                DateTime? fim = chkFiltrarData.Checked ? (DateTime?)dtpDataFim.Value.Date : null;

                dgvLogs.DataSource = LogService.Listar(inicio, fim, txtUsuario.Text, txtAcao.Text);

                UxHelper.FormatarColunasNumericas(dgvLogs, "Id");
                if (dgvLogs.Columns.Contains("DataHora"))
                {
                    dgvLogs.Columns["DataHora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dgvLogs.Columns["DataHora"].FillWeight = 95;
                }
                if (dgvLogs.Columns.Contains("Perfil"))
                {
                    dgvLogs.Columns["Perfil"].FillWeight = 60;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar logs de auditoria: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar logs de auditoria: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
