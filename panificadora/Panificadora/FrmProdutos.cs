using System;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmProdutos : Form
    {
        // 0 = novo produto; maior que 0 = editando produto existente com este ID
        private int idSelecionado = 0;
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public FrmProdutos()
        {
            InitializeComponent();
        }

        private void FrmProdutos_Load(object sender, EventArgs e)
        {
            UxHelper.EstilizarGrid(dgvProdutos);
            UxHelper.SetPlaceholder(txtBusca, "Pesquisar produto pelo nome...");
            UxHelper.SetPlaceholder(txtNome, "Ex: Pão de Queijo");
            UxHelper.SetPlaceholder(txtPreco, "Ex: 3,50");
            UxHelper.EstilizarBotaoSecundario(btnNovo);
            UxHelper.EstilizarBotaoSucesso(btnSalvar);
            UxHelper.EstilizarBotaoPerigo(btnInativar);
            UxHelper.LimparErroAoDigitar(txtNome, errorProvider);
            UxHelper.LimparErroAoDigitar(txtPreco, errorProvider);

            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarLista,
                acaoCtrlS: () => { if (btnSalvar.Enabled) btnSalvar.PerformClick(); });

            CarregarLista();
            LimparCampos();
            AplicarPermissoesPerfil();
        }

        // Operador possui acesso somente leitura; Gerente e Admin podem cadastrar, editar e inativar
        private void AplicarPermissoesPerfil()
        {
            bool podeEditar = SessaoAtual.EhGerente() || SessaoAtual.EhAdmin();
            txtNome.ReadOnly = !podeEditar;
            txtPreco.ReadOnly = !podeEditar;
            chkAtivo.Enabled = podeEditar;
            btnNovo.Enabled = podeEditar;
            btnSalvar.Enabled = podeEditar;
            if (!podeEditar)
            {
                btnInativar.Enabled = false;
                lblModo.Text = "Modo Consulta (Operador)";
                ActiveControl = txtBusca;
            }
            else
            {
                AcceptButton = btnSalvar;
                ActiveControl = txtNome;
            }
        }

        private void CarregarLista()
        {
            try
            {
                dgvProdutos.DataSource = ProdutoDAO.Listar(txtBusca.Text.Trim());
                UxHelper.FormatarColunasNumericas(dgvProdutos, "Id");
                UxHelper.FormatarColunasMoeda(dgvProdutos, "Preco");
                dgvProdutos.ClearSelection();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtNome.Text = "";
            txtPreco.Text = "";
            chkAtivo.Checked = true;
            lblModo.Text = SessaoAtual.EhOperador() ? "Modo Consulta (Operador)" : "Novo produto";
            btnInativar.Enabled = false;
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtPreco);
            txtNome.Focus();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            CarregarLista();
        }

        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = dgvProdutos.Rows[e.RowIndex];
            idSelecionado = Convert.ToInt32(linha.Cells["Id"].Value);
            txtNome.Text = linha.Cells["Nome"].Value.ToString();
            txtPreco.Text = Convert.ToDecimal(linha.Cells["Preco"].Value).ToString("N2");
            chkAtivo.Checked = Convert.ToBoolean(linha.Cells["Ativo"].Value);
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtPreco);

            if (SessaoAtual.EhOperador())
            {
                lblModo.Text = "Visualizando produto #" + idSelecionado;
                btnInativar.Enabled = false;
            }
            else
            {
                lblModo.Text = "Editando produto #" + idSelecionado;
                btnInativar.Enabled = chkAtivo.Checked;
            }
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (SessaoAtual.EhOperador())
            {
                MessageBox.Show("Operadores possuem acesso somente leitura aos produtos.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtPreco);

            var produto = new Produto
            {
                Id = idSelecionado,
                Nome = txtNome.Text,
                PrecoVenda = LerPreco(txtPreco.Text),
                Ativo = chkAtivo.Checked
            };

            var erros = produto.Validar();
            if (erros.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(produto.Nome) || produto.Nome.Trim().Length > 100)
                    UxHelper.MarcarErroCampo(txtNome, errorProvider, "Informe um nome válido (até 100 caracteres).");
                if (produto.PrecoVenda <= 0)
                    UxHelper.MarcarErroCampo(txtPreco, errorProvider, "Informe um preço maior que zero.");

                MessageBox.Show(string.Join("\n", erros), "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (idSelecionado == 0)
                {
                    ProdutoDAO.Inserir(produto);
                    LogService.Registrar("CRIAR_PRODUTO", "PRODUTO",
                        "Produto criado: " + produto.Nome.Trim() + " (R$ " + produto.PrecoVenda.ToString("N2") + ")");
                }
                else
                {
                    ProdutoDAO.Atualizar(produto);
                    LogService.Registrar("EDITAR_PRODUTO", "PRODUTO",
                        "Produto #" + produto.Id + " atualizado: " + produto.Nome.Trim() + " (Ativo=" + produto.Ativo + ")");
                }

                MessageBox.Show("Produto salvo com sucesso!", "Sucesso",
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
                MessageBox.Show("Erro ao salvar: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInativar_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0 || SessaoAtual.EhOperador()) return;

            var resposta = MessageBox.Show("Deseja inativar o produto \"" + txtNome.Text + "\"?\n" +
                "Ele deixa de aparecer nas vendas, mas o histórico é mantido.",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes) return;

            try
            {
                ProdutoDAO.Inativar(idSelecionado);
                LogService.Registrar("INATIVAR_PRODUTO", "PRODUTO",
                    "Produto #" + idSelecionado + " (" + txtNome.Text.Trim() + ") inativado");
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
                MessageBox.Show("Erro ao inativar: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static decimal LerPreco(string texto)
        {
            texto = texto.Trim().Replace("R$", "").Trim();
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, new CultureInfo("pt-BR"), out decimal valor))
                return valor;
            if (decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor))
                return valor;
            return 0;
        }
    }
}
