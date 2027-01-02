using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmUsuarios : Form
    {
        private int idSelecionado = 0;
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public FrmUsuarios()
        {
            InitializeComponent();
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cmbPerfil.Items.Clear();
            cmbPerfil.Items.AddRange(new object[] { "Operador", "Gerente", "Admin" });
            cmbPerfil.SelectedIndex = 0;

            UxHelper.EstilizarGrid(dgvUsuarios);
            UxHelper.SetPlaceholder(txtBusca, "Pesquisar por nome ou login...");
            UxHelper.SetPlaceholder(txtNome, "Nome completo");
            UxHelper.SetPlaceholder(txtLogin, "Login sem espaços (ex: maria)");
            UxHelper.SetPlaceholder(txtSenha, "Mínimo 4 caracteres");
            UxHelper.EstilizarBotaoSecundario(btnNovo);
            UxHelper.EstilizarBotaoSucesso(btnSalvar);
            UxHelper.LimparErroAoDigitar(txtNome, errorProvider);
            UxHelper.LimparErroAoDigitar(txtLogin, errorProvider);
            UxHelper.LimparErroAoDigitar(txtSenha, errorProvider);

            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarLista,
                acaoCtrlS: () => btnSalvar.PerformClick());
            AcceptButton = btnSalvar;

            CarregarLista();
            LimparCampos();
        }

        private void CarregarLista()
        {
            try
            {
                dgvUsuarios.DataSource = UsuarioDAO.Listar(txtBusca.Text.Trim());
                UxHelper.FormatarColunasNumericas(dgvUsuarios, "Id");
                dgvUsuarios.ClearSelection();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar usuários: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar usuários: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtNome.Text = "";
            txtLogin.Text = "";
            txtSenha.Text = "";
            cmbPerfil.SelectedIndex = 0;
            chkAtivo.Checked = true;
            lblModo.Text = "Novo Usuário";
            lblSenhaHint.Text = "Senha (obrigatória para novo): *";
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtLogin, txtSenha);
            txtNome.Focus();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            CarregarLista();
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];
            idSelecionado = Convert.ToInt32(row.Cells["Id"].Value);
            txtNome.Text = row.Cells["Nome"].Value.ToString();
            txtLogin.Text = row.Cells["Login"].Value.ToString();
            txtSenha.Text = "";
            cmbPerfil.SelectedItem = row.Cells["Perfil"].Value.ToString();
            chkAtivo.Checked = Convert.ToBoolean(row.Cells["Ativo"].Value);
            lblModo.Text = "Editando Usuário #" + idSelecionado;
            lblSenhaHint.Text = "Nova Senha (deixe em branco p/ manter):";
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtLogin, txtSenha);
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtLogin, txtSenha);

            var u = new Usuario
            {
                Id = idSelecionado,
                Nome = txtNome.Text,
                Login = txtLogin.Text,
                Senha = txtSenha.Text,
                Perfil = cmbPerfil.SelectedItem != null ? cmbPerfil.SelectedItem.ToString() : "Operador",
                Ativo = chkAtivo.Checked
            };

            bool exigirSenha = idSelecionado == 0;
            var erros = u.Validar(exigirSenha);
            if (erros.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(u.Nome))
                    UxHelper.MarcarErroCampo(txtNome, errorProvider, "Informe o nome.");
                if (string.IsNullOrWhiteSpace(u.Login))
                    UxHelper.MarcarErroCampo(txtLogin, errorProvider, "Informe o login.");
                if ((exigirSenha && string.IsNullOrWhiteSpace(u.Senha)) || (!string.IsNullOrEmpty(u.Senha) && u.Senha.Length < 4))
                    UxHelper.MarcarErroCampo(txtSenha, errorProvider, "Senha deve ter ao menos 4 caracteres.");

                MessageBox.Show(string.Join("\n", erros), "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (idSelecionado == 0)
                {
                    UsuarioDAO.Inserir(u);
                    LogService.Registrar("CRIAR_USUARIO", "USUARIO",
                        "Usuário criado: " + u.Login.Trim() + " (" + u.Perfil + ")");
                }
                else
                {
                    UsuarioDAO.Atualizar(u);
                    LogService.Registrar("EDITAR_USUARIO", "USUARIO",
                        "Usuário #" + u.Id + " (" + u.Login.Trim() + ") atualizado: Perfil=" + u.Perfil + ", Ativo=" + u.Ativo);
                }

                MessageBox.Show("Usuário salvo com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarLista();
                LimparCampos();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar usuário: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
