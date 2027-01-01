using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Panificadora
{
    public partial class FrmVendas : Form
    {
        private readonly List<ItemCarrinhoVenda> carrinho = new List<ItemCarrinhoVenda>();
        private readonly ErrorProvider errorProvider = new ErrorProvider();
        private DataTable tabelaProdutos;

        public FrmVendas()
        {
            InitializeComponent();
        }

        private void FrmVendas_Load(object sender, EventArgs e)
        {
            // Nunca permite datas futuras; Operador fica travado na data de hoje
            dtpDataVenda.MaxDate = DateTime.Today;
            dtpDataVenda.Value = DateTime.Today;
            dtpDataVenda.Enabled = SessaoAtual.EhGerente() || SessaoAtual.EhAdmin();
            cmbFormaPagamento.Items.Clear();
            cmbFormaPagamento.Items.AddRange(new object[]
            {
                "Pix",
                "Dinheiro",
                "Cartão de Crédito",
                "Cartão de Débito"
            });
            cmbFormaPagamento.SelectedIndex = 0;

            // Melhorias de UX: estilo da grade, placeholders, hierarquia de botões e atalhos de teclado
            UxHelper.EstilizarGrid(dgvCarrinho);
            UxHelper.SetPlaceholder(txtValorTotalFinal, "Ex: 25,00");
            UxHelper.EstilizarBotaoPrimario(btnAdicionarItem);
            UxHelper.EstilizarBotaoPerigo(btnRemoverItem);
            UxHelper.EstilizarBotaoSucesso(btnFinalizarVenda);
            UxHelper.LimparErroAoDigitar(txtValorTotalFinal, errorProvider);
            UxHelper.ConfigurarAtalhos(this, fecharComEsc: true, acaoF5: CarregarProdutosAtivos,
                acaoCtrlS: () => btnFinalizarVenda.PerformClick());

            AcceptButton = btnAdicionarItem;

            CarregarProdutosAtivos();
            AtualizarGradeCarrinho();
            ActiveControl = cmbProduto;
        }

        private void CarregarProdutosAtivos()
        {
            try
            {
                tabelaProdutos = VendaDAO.ListarProdutosAtivos();
                cmbProduto.DataSource = tabelaProdutos;
                cmbProduto.DisplayMember = "Nome";
                cmbProduto.ValueMember = "Id";
                AtualizarPrecoProdutoSelecionado();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar produtos ativos: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarPrecoProdutoSelecionado();
        }

        private void AtualizarPrecoProdutoSelecionado()
        {
            if (cmbProduto.SelectedItem is DataRowView drv)
            {
                decimal preco = Convert.ToDecimal(drv["Preco"]);
                lblPrecoUnitarioValor.Text = preco.ToString("C2");
            }
            else
            {
                lblPrecoUnitarioValor.Text = "R$ 0,00";
            }
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (!(cmbProduto.SelectedItem is DataRowView drv))
            {
                MessageBox.Show("Selecione um produto ativo.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qtd = (int)nudQuantidade.Value;
            if (qtd <= 0)
            {
                MessageBox.Show("A quantidade deve ser maior que zero.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProd = Convert.ToInt32(drv["Id"]);
            string nomeProd = drv["Nome"].ToString();
            decimal precoProd = Convert.ToDecimal(drv["Preco"]);

            var existente = carrinho.FirstOrDefault(i => i.IdProduto == idProd);
            if (existente != null)
            {
                existente.Quantidade += qtd;
            }
            else
            {
                carrinho.Add(new ItemCarrinhoVenda
                {
                    IdProduto = idProd,
                    NomeProduto = nomeProd,
                    PrecoUnitario = precoProd,
                    Quantidade = qtd
                });
            }

            nudQuantidade.Value = 1;
            AtualizarGradeCarrinho();
            cmbProduto.Focus();
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvCarrinho.CurrentRow == null || dgvCarrinho.CurrentRow.Index < 0)
            {
                MessageBox.Show("Selecione um item no carrinho para remover.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvCarrinho.CurrentRow.Index;
            if (index >= 0 && index < carrinho.Count)
            {
                carrinho.RemoveAt(index);
                AtualizarGradeCarrinho();
            }
        }

        private void AtualizarGradeCarrinho()
        {
            var dt = new DataTable();
            dt.Columns.Add("IdProduto", typeof(int));
            dt.Columns.Add("Produto", typeof(string));
            dt.Columns.Add("Preco_Unitario", typeof(decimal));
            dt.Columns.Add("Quantidade", typeof(int));
            dt.Columns.Add("Subtotal", typeof(decimal));

            foreach (var item in carrinho)
            {
                dt.Rows.Add(item.IdProduto, item.NomeProduto, item.PrecoUnitario, item.Quantidade, item.Subtotal);
            }

            dgvCarrinho.DataSource = dt;
            UxHelper.FormatarColunasNumericas(dgvCarrinho, "IdProduto", "Quantidade");
            UxHelper.FormatarColunasMoeda(dgvCarrinho, "Preco_Unitario", "Subtotal");

            decimal subtotalCalculado = carrinho.Sum(i => i.Subtotal);
            lblSubtotalCalculadoValor.Text = subtotalCalculado.ToString("C2");
            txtValorTotalFinal.Text = subtotalCalculado.ToString("N2");
            UxHelper.LimparErrosCampos(errorProvider, txtValorTotalFinal);
        }

        private void btnFinalizarVenda_Click(object sender, EventArgs e)
        {
            UxHelper.LimparErrosCampos(errorProvider, txtValorTotalFinal);

            if (carrinho.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um item ao carrinho antes de finalizar a venda.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbProduto.Focus();
                return;
            }

            if (cmbFormaPagamento.SelectedItem == null)
            {
                MessageBox.Show("Selecione a forma de pagamento.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbFormaPagamento.Focus();
                return;
            }

            decimal valorTotal = LerDecimal(txtValorTotalFinal.Text);
            if (valorTotal <= 0)
            {
                UxHelper.MarcarErroCampo(txtValorTotalFinal, errorProvider, "Informe um valor maior que zero.");
                MessageBox.Show("O valor total da venda deve ser maior que zero.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtValorTotalFinal.Focus();
                return;
            }

            string formaPagamento = cmbFormaPagamento.SelectedItem.ToString();
            DateTime dataVenda = dtpDataVenda.Value.Date;

            if (dataVenda > DateTime.Today)
            {
                MessageBox.Show("Não é permitido registrar vendas em datas futuras.", "Data inválida",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDataVenda.Value = DateTime.Today;
                return;
            }

            if (SessaoAtual.EhOperador() && dataVenda != DateTime.Today)
            {
                MessageBox.Show("Operadores só podem registrar vendas na data atual.", "Acesso negado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDataVenda.Value = DateTime.Today;
                return;
            }

            try
            {
                if (VendaDAO.CaixaEstaFechado(dataVenda))
                {
                    MessageBox.Show("O caixa do dia " + dataVenda.ToString("dd/MM/yyyy") +
                        " já foi fechado. Não é possível registrar novas vendas nesta data.",
                        "Caixa já fechado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao validar status do caixa: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal subtotalCalculado = carrinho.Sum(i => i.Subtotal);

            if (valorTotal != subtotalCalculado)
            {
                var confirma = MessageBox.Show(
                    "O valor final informado (" + valorTotal.ToString("C2") + ") é diferente do subtotal calculado (" +
                    subtotalCalculado.ToString("C2") + ").\nEssa venda ficará sinalizada como \"Divergente\" na conferência de caixa.\n\nDeseja confirmar mesmo assim?",
                    "Ajuste Manual de Valor (RF13)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirma != DialogResult.Yes) return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                int idVenda = VendaDAO.RegistrarVenda(dataVenda, formaPagamento, valorTotal, carrinho);

                LogService.Registrar("CRIAR_VENDA", "VENDA",
                    "Venda #" + idVenda + " (" + formaPagamento + ") Total: R$ " + valorTotal.ToString("N2"));

                MessageBox.Show("Venda #" + idVenda + " registrada com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                carrinho.Clear();
                AtualizarGradeCarrinho();
                cmbProduto.Focus();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao registrar venda: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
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
