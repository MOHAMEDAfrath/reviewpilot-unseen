using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmFornecedores : Form
    {
        // 0 = novo fornecedor; maior que 0 = editando fornecedor selecionado
        private int idSelecionado = 0;
        private readonly ErrorProvider errorProvider = new ErrorProvider();

        public FrmFornecedores()
        {
            InitializeComponent();
        }

        private void FrmFornecedores_Load(object sender, EventArgs e)
        {
            UxHelper.EstilizarGrid(dgvFornecedores);
            UxHelper.SetPlaceholder(txtBusca, "Buscar por nome ou contato...");
            UxHelper.SetPlaceholder(txtNome, "Ex: Moinho Trigo Bom");
            UxHelper.SetPlaceholder(txtContato, "Ex: (67) 99999-1234 ou vendas@empresa.com");
            UxHelper.EstilizarBotaoSecundario(btnNovo);
            UxHelper.EstilizarBotaoSucesso(btnSalvar);
            UxHelper.EstilizarBotaoPerigo(btnExcluir);
            UxHelper.LimparErroAoDigitar(txtNome, errorProvider);
            UxHelper.LimparErroAoDigitar(txtContato, errorProvider);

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
                dgvFornecedores.DataSource = FornecedorDAO.Listar(txtBusca.Text.Trim());
                UxHelper.FormatarColunasNumericas(dgvFornecedores, "Id");
                dgvFornecedores.ClearSelection();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Erro ao carregar fornecedores: " + ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar fornecedores: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparCampos()
        {
            idSelecionado = 0;
            txtNome.Text = "";
            txtContato.Text = "";
            lblModo.Text = "Novo fornecedor";
            btnExcluir.Enabled = false;
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtContato);
            txtNome.Focus();
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            CarregarLista();
        }

        private void dgvFornecedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = dgvFornecedores.Rows[e.RowIndex];
            idSelecionado = Convert.ToInt32(linha.Cells["Id"].Value);
            txtNome.Text = linha.Cells["Nome"].Value.ToString();
            txtContato.Text = linha.Cells["Contato"].Value != DBNull.Value ? linha.Cells["Contato"].Value.ToString() : "";
            lblModo.Text = "Editando fornecedor #" + idSelecionado;
            btnExcluir.Enabled = true;
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtContato);
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            UxHelper.LimparErrosCampos(errorProvider, txtNome, txtContato);

            var fornecedor = new Fornecedor
            {
                Id = idSelecionado,
                Nome = txtNome.Text,
                Contato = txtContato.Text
            };

            var erros = fornecedor.Validar();
            if (erros.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(fornecedor.Nome) || fornecedor.Nome.Trim().Length > 100)
                    UxHelper.MarcarErroCampo(txtNome, errorProvider, "Informe o nome do fornecedor.");
                string contatoTrim = (fornecedor.Contato ?? "").Trim();
                if (contatoTrim.Length == 0 || (!Fornecedor.EhEmail(contatoTrim) && !Fornecedor.EhTelefone(contatoTrim)))
                    UxHelper.MarcarErroCampo(txtContato, errorProvider, "Informe um telefone com DDD ou e-mail válido.");

                MessageBox.Show(string.Join("\n", erros), "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (idSelecionado == 0)
                {
                    FornecedorDAO.Inserir(fornecedor);
                    LogService.Registrar("CRIAR_FORNECEDOR", "FORNECEDOR",
                        "Fornecedor criado: " + fornecedor.Nome.Trim());
                }
                else
                {
                    FornecedorDAO.Atualizar(fornecedor);
                    LogService.Registrar("EDITAR_FORNECEDOR", "FORNECEDOR",
                        "Fornecedor #" + fornecedor.Id + " atualizado: " + fornecedor.Nome.Trim());
                }

                MessageBox.Show("Fornecedor salvo com sucesso!", "Sucesso",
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

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idSelecionado == 0) return;

            var resposta = MessageBox.Show("Deseja excluir o fornecedor \"" + txtNome.Text + "\"?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta != DialogResult.Yes) return;

            try
            {
                FornecedorDAO.Excluir(idSelecionado);
                LogService.Registrar("EXCLUIR_FORNECEDOR", "FORNECEDOR",
                    "Fornecedor #" + idSelecionado + " (" + txtNome.Text.Trim() + ") excluído");

                MessageBox.Show("Fornecedor excluído.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CarregarLista();
                LimparCampos();
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                // Erro 1451 = violação de chave estrangeira (fornecedor possui compras vinculadas)
                MessageBox.Show("Este fornecedor possui compras registradas e não pode ser excluído.",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao excluir: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
