using System;
using System.Windows.Forms;

namespace Panificadora
{
    public partial class Form1 : Form
    {
        private bool encerrandoPorLogout = false;

        public Form1()
        {
            InitializeComponent();
            FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AplicarPermissoesPerfil();
            ConfigurarUx();
        }

        private void ConfigurarUx()
        {
            UxHelper.EstilizarBotaoSecundario(btnVendas);
            UxHelper.EstilizarBotaoSecundario(btnCaixa);
            UxHelper.EstilizarBotaoSecundario(btnProdutos);
            UxHelper.EstilizarBotaoSecundario(btnFornecedores);
            UxHelper.EstilizarBotaoSecundario(btnCompras);
            UxHelper.EstilizarBotaoSecundario(btnRelatorios);
            UxHelper.EstilizarBotaoSecundario(btnLogs);
            UxHelper.EstilizarBotaoSecundario(btnUsuarios);
            UxHelper.EstilizarBotaoPerigo(btnLogout);

            // Mantém atalhos ativos sem fechar abruptamente o menu principal
            KeyPreview = true;
            ActiveControl = btnVendas;
        }

        // Aplica as regras de Controle de Acesso por Perfil (RBAC) nos botões e cabeçalho
        private void AplicarPermissoesPerfil()
        {
            lblUsuarioLogado.Text = "Usuário: " + SessaoAtual.Nome + " (" + SessaoAtual.Login + ")  |  Perfil: " + SessaoAtual.Perfil;

            bool ehAdmin = SessaoAtual.EhAdmin();
            bool ehGerenteOuAdmin = SessaoAtual.EhGerente() || ehAdmin;

            // Operador, Gerente e Admin acessam Vendas, Produtos (somente leitura p/ Operador) e Caixa (conferência p/ Operador)
            btnVendas.Enabled = true;
            btnProdutos.Enabled = true;
            btnCaixa.Enabled = true;

            // Somente Gerente e Admin acessam Fornecedores, Compras, Relatórios Financeiros e Logs
            btnFornecedores.Enabled = ehGerenteOuAdmin;
            btnCompras.Enabled = ehGerenteOuAdmin;
            btnRelatorios.Enabled = ehGerenteOuAdmin;
            btnLogs.Enabled = ehGerenteOuAdmin;

            // Somente Admin gerencia Usuários e Perfis
            btnUsuarios.Enabled = ehAdmin;

            if (SessaoAtual.EhOperador())
            {
                btnProdutos.Text = "Produtos (Consulta)";
                btnCaixa.Text = "Caixa (Conferência)";
            }
            else
            {
                btnProdutos.Text = "Produtos";
                btnCaixa.Text = "Caixa e Fechamento";
            }
        }

        private void btnVendas_Click(object sender, EventArgs e)
        {
            using (var tela = new FrmVendas()) tela.ShowDialog(this);
        }

        private void btnProdutos_Click(object sender, EventArgs e)
        {
            using (var tela = new FrmProdutos()) tela.ShowDialog(this);
        }

        private void btnCaixa_Click(object sender, EventArgs e)
        {
            using (var tela = new FrmCaixa()) tela.ShowDialog(this);
        }

        private void btnFornecedores_Click(object sender, EventArgs e)
        {
            if (!SessaoAtual.EhGerente() && !SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso restrito à Gerência e Administração.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var tela = new FrmFornecedores()) tela.ShowDialog(this);
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            if (!SessaoAtual.EhGerente() && !SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso restrito à Gerência e Administração.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var tela = new FrmCompras()) tela.ShowDialog(this);
        }

        private void btnRelatorios_Click(object sender, EventArgs e)
        {
            if (!SessaoAtual.EhGerente() && !SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso restrito à Gerência e Administração.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var tela = new FrmRelatorios()) tela.ShowDialog(this);
        }

        private void btnLogs_Click(object sender, EventArgs e)
        {
            if (!SessaoAtual.EhGerente() && !SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso restrito à Gerência e Administração.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var tela = new FrmLogs()) tela.ShowDialog(this);
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            if (!SessaoAtual.EhAdmin())
            {
                MessageBox.Show("Acesso restrito ao perfil Administrador.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            using (var tela = new FrmUsuarios()) tela.ShowDialog(this);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("Deseja encerrar a sessão atual e trocar de usuário?",
                "Trocar Usuário / Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes) return;

            LogService.Registrar("LOGOUT", "USUARIO", "Logout realizado por " + SessaoAtual.Login);
            SessaoAtual.Limpar();
            encerrandoPorLogout = true;
            DialogResult = DialogResult.Retry;
            Close();
        }

        // Solicita confirmação quando o usuário clica no botão fechar (X) da janela
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (encerrandoPorLogout || e.CloseReason != CloseReason.UserClosing)
                return;

            var resp = MessageBox.Show("Deseja realmente sair e fechar o sistema?",
                "Confirmar saída", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resp != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
