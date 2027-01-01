using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmLogin : Form
    {
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            SessaoAtual.Limpar();

            // UX: placeholders, hierarquia de botões e limpeza imediata de erro ao digitar
            UxHelper.SetPlaceholder(txtLogin, "Digite seu login (ex: admin, gerente, operador)");
            UxHelper.SetPlaceholder(txtSenha, "Digite sua senha");
            UxHelper.EstilizarBotaoPrimario(btnEntrar);
            UxHelper.EstilizarBotaoSecundario(btnSair);
            UxHelper.LimparErroAoDigitar(txtLogin, errorProvider);
            UxHelper.LimparErroAoDigitar(txtSenha, errorProvider);

            ActiveControl = txtLogin;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            UxHelper.LimparErrosCampos(errorProvider, txtLogin, txtSenha);

            string login = txtLogin.Text.Trim();
            string senha = txtSenha.Text;
            bool valido = true;

            if (string.IsNullOrWhiteSpace(login))
            {
                UxHelper.MarcarErroCampo(txtLogin, errorProvider, "Informe o login.");
                valido = false;
            }
            if (string.IsNullOrEmpty(senha))
            {
                UxHelper.MarcarErroCampo(txtSenha, errorProvider, "Informe a senha.");
                valido = false;
            }

            if (!valido)
            {
                MessageBox.Show("Informe o login e a senha para entrar.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(login)) txtLogin.Focus();
                else txtSenha.Focus();
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                Usuario usuario = UsuarioDAO.Autenticar(login, senha);

                if (usuario == null)
                {
                    UxHelper.MarcarErroCampo(txtSenha, errorProvider, "Credenciais inválidas.");
                    MessageBox.Show("Login ou senha inválidos.", "Acesso negado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSenha.Clear();
                    txtSenha.Focus();
                    return;
                }

                if (!usuario.Ativo)
                {
                    UxHelper.MarcarErroCampo(txtLogin, errorProvider, "Usuário inativo.");
                    MessageBox.Show("Este usuário está inativo e não possui permissão para acessar o sistema.",
                        "Usuário inativo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtLogin.Focus();
                    return;
                }

                SessaoAtual.IdUsuario = usuario.Id;
                SessaoAtual.Nome = usuario.Nome;
                SessaoAtual.Login = usuario.Login;
                SessaoAtual.Perfil = usuario.Perfil;

                LogService.Registrar("LOGIN", "USUARIO", "Login realizado por " + usuario.Login + " (" + usuario.Perfil + ")");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados MySQL:\n" + ex.Message,
                    "Erro de Banco de Dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado no login: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
