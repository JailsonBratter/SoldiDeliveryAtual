using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.dao;
using SoldiDelivery.Classes;
using System.Data.SqlClient;
using System.Collections;
using System.IO;

using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmPedido : Form
    {
        //Objetos
        //Cliente cli;
        //Produto pro;
        //Pedido ped;
        Entregador ent = new Entregador();
        PedidoItens pedItem;
        //PedidoPagamento pedPgto = new PedidoPagamento();


        //Variaveis
        Double dblSubTotal = 0;
        Boolean bolAltera = false;
        Boolean bolIncluirCliente = false;
        Boolean bolIncluirPedido = false;

        Double dblTotalItem = 0;
        Double dblQtde = 0;
        Double dblPreco = 0;

        //Imagen
        Graphics g;

        int varBalancaCodigoDe = Global.BalancaCodigoDe;
        int varBalancaCodigoColunas = Global.BalancaCodigoColunas;
        int varBalancaValorDe = Global.BalancaValorInicio;
        int varBalancaValorColunas = Global.BalancaValorColunas;
        bool varEtiquetaPeso = Global.BalancaEtiquetaPeso;

        string strCupom = "";
        int Linhacupom = 53;

        mdiPrincipal mdi;

        //public frmPedido(mdiPrincipal mdiOrig)
        public frmPedido()
        {
            InitializeComponent();
            // mdi = mdiOrig;
        }

        private void btnSair_Click(object sender, EventArgs e) //Fecha formulário
        {
            if (MessageBox.Show("Tem certeza que deseja fechar a tela de pedido?", "Ferchar?", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //Application.Exit();
                this.Close();
            }
        }

        private void frmPedido_Load(object sender, EventArgs e)
        {
            //definindo layout do form
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            pctLogo.Load(AppDomain.CurrentDomain.BaseDirectory.ToString() + "logo.JPG");
            ToolTip toolTip1 = new ToolTip();
            toolTip1.SetToolTip(this.btnSair, "Fecha a janela atual");
            toolTip1.SetToolTip(this.btnOK, "Salva a INCLUSÃO ou ALTERAÇÃO do cliente");
            toolTip1.SetToolTip(this.btnNovoCliente, "Cadastra um novo Cliente");
            toolTip1.SetToolTip(this.btnConsulta, "Consulta cadastro de clientes");
            toolTip1.SetToolTip(this.btnCancela, "Cancela processo de INCLUSÃO ou ALTERAÇÃO do cliente");
            toolTip1.SetToolTip(this.btnAnalise, "Visualiza pedidos anteriores do cliente");
            toolTip1.SetToolTip(this.btnNovoPedido, "Incluir NOVO PEDIDO para o cliente");
            toolTip1.SetToolTip(this.btnCancelaPedido, "Cancela inclusão do pedido atual");
            toolTip1.SetToolTip(this.btnRecebimento, "Salva pedido e incia recebimento");
            toolTip1.SetToolTip(this.btnImprimePedido, "Envia pedido para impressora");
            ent.EntregadorDAO();
        }

        private void frmPedido_KeyDown(object sender, KeyEventArgs e) //Método para identificar o pressionamento de alguma tecla
        {
            if (e.KeyCode == Keys.F7)
            {
                //
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNovoCliente_Click(object sender, EventArgs e)
        {
            //Habilitar TEXTBOX´S para receber informações
            Program.cli = new Cliente();
            txtNome.Enabled = true;
            txtCPFCNPJ.Enabled = true;
            txtTelefone.Enabled = true;
            txtEndereco.Enabled = true;
            txtNumero.Enabled = true;
            txtComplemento.Enabled = true;
            txtBairro.Enabled = true;
            txtCidade.Enabled = true;
            txtUF.Enabled = true;
            txtCEP.Enabled = true;
            //Botões disponiveis para inclusão
            btnOK.Enabled = true;
            btnCancela.Enabled = true;
            //Botões bloqueados durante inclusão
            btnAnalise.Enabled = false;
            btnSair.Enabled = false;
            btnConsulta.Enabled = false;
            btnNovoCliente.Enabled = false;
            //Alterar variavel para validar a inclusão
            bolIncluirCliente = true;
            //Atribui valores default
            txtCidade.Text = Global.strCidadeDefault;
            txtUF.Text = Global.strUFDefault;
            txtNome.Focus();
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void PreencheCupom(int intImpressao)
        {
            // //***Codigo Anterior
            //Graphics g = pictureBox1.CreateGraphics();
            //Font myFont = new Font("Courier New", 8);
            //if (intImpressao == 1) //Se for para imprimir cupom
            //{
            //    strCupom = Program.pedItem.dtItens.Rows.Count.ToString().Trim().PadLeft(3, '0') + ' ' + pro.PLU.PadLeft(13, '0') + " " + ((txtDescricao.Text.Length > 37) ? txtDescricao.Text.Substring(0, 37) : txtDescricao.Text) + "\r\n";
            //    strCupom = strCupom + txtQtde.Text.Trim().PadLeft(9, ' ') + "   X   " + txtUnitario.Text.Trim().PadLeft(12, ' ') + "   =    " + txtTotalItem.Text.Trim().PadLeft(12, ' ') + "\r\n";
            //}
            //else if (intImpressao == 2) //Se for para imprimir pagamentos
            //{
            //    Double dblValor = 0;
            //    //Escreve valor total do cupom com font maior
            //    //EscreveCupom("Total R$             " + txtSubTotal.Text, 8);
            //    strCupom = "";
            //    foreach (DataGridViewRow row in dgvPgto.Rows)
            //    {
            //        if (row.Cells[0].Value != null)
            //        {
            //            strCupom += row.Cells[1].Value.ToString().PadRight(30, ' ');
            //            dblValor = Double.Parse(row.Cells[0].Value.ToString());
            //            strCupom += dblValor.ToString("N2").PadLeft(18, ' ') + "\r\n";
            //            //EscreveCupom(strImpressao, 8);
            //        }
            //    }
            //    strCupom += "\r\n";
            //}
            //else
            //{
            //    strCupom = "=======================================================\r\n";
            //    strCupom += "\r\n";
            //}
            //pictureBox1.Height = pictureBox1.Height + 30;
            //pictureBox1.Top = pictureBox1.Top - 30;
            //Linhacupom = Linhacupom + 30;

            if (intImpressao == 1) //Se for para imprimir cupom
            {
                strCupom = Program.ped.PedidoItens.dtItens.Rows.Count.ToString().Trim().PadLeft(3, '0') + ' ' + Program.pro.PLU.PadLeft(13, '0') + " " + ((txtDescricao.Text.Length > 37) ? txtDescricao.Text.Substring(0, 37) : txtDescricao.Text) + (char)13 + (char)10;
                strCupom = strCupom + txtQtde.Text.Trim().PadLeft(9, ' ') + "   X   " + txtUnitario.Text.Trim().PadLeft(12, ' ') + "   =    " + txtTotalItem.Text.Trim().PadLeft(12, ' '); // +"\r\n";
                dgvCupom.Rows.Add(strCupom);
                dgvCupom.Rows[dgvCupom.Rows.Count - 1].Height = 60;
                dgvCupom.CurrentCell = dgvCupom.Rows[dgvCupom.Rows.Count - 1].Cells[0];
                //dgvCupom.Rows[dgvCupom.Rows.Count - 1].
            }
            else if (intImpressao == 2) //Se for para imprimir pagamentos
            {
                Double dblValor = 0;
                //Escreve valor total do cupom com font maior
                //EscreveCupom("Total R$             " + txtSubTotal.Text, 8);
                strCupom = "";
                foreach (DataGridViewRow row in dgvPgto.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        strCupom += row.Cells[1].Value.ToString().PadRight(30, ' ');
                        dblValor = Double.Parse(row.Cells[0].Value.ToString());
                        strCupom += dblValor.ToString("N2").PadLeft(18, ' ') + "\r\n";
                        //EscreveCupom(strImpressao, 8);
                    }
                }
                strCupom += "\r\n";
            }
            else
            {
                strCupom = "=======================================================\r\n";
                strCupom += "\r\n";
            }

        }

        private void EscrevePgto()
        {
            //Função temporariamente desativada
            //Graphics g = pictureBox1.CreateGraphics();
            Font myFont = new Font("Courier New", 8);

        }

        private void txtCodigoCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtCodigoCliente.Text.Trim().Length > 0)
                {
                    Program.cli = new Cliente();
                    Program.cli.ClienteCons(txtCodigoCliente.Text);
                    if (Program.cli.Nome != null && !Program.cli.Nome.Equals(""))
                    {
                        bolIncluirCliente = false;
                        carregarDados();
                        //Habilita|Desabilita objetos
                        Botoes_HD_PesquisaCliente();
                    }
                    else
                    {
                        //if (txtCodigoCliente.Text.Length >= 8 && txtCodigoCliente.Text.Length <= 11)
                        //{
                        //    txtTelefone.Text = txtCodigoCliente.Text;
                        //}
                        btnNovoCliente.PerformClick();
                    }
                }
            }
        }
        private void carregarDados() //Carregar TEXTBOX´S do cadastro de cliente
        {
            txtCodigoCliente.Text = Program.cli.Codigo.ToString();
            txtNome.Text = Program.cli.Nome.ToString();
            txtCPFCNPJ.Text = Program.cli.CPFCNPJ.ToString();
            txtTelefone.Text = Program.cli.Telefone.ToString();
            txtEndereco.Text = Program.cli.Endereco.ToString();
            txtNumero.Text = Program.cli.Nro.ToString();
            txtComplemento.Text = Program.cli.Complemento.ToString();
            txtBairro.Text = Program.cli.Bairro.ToString();
            txtCidade.Text = Program.cli.Cidade.ToString();
            txtUF.Text = Program.cli.UF.ToString();
            txtCEP.Text = Program.cli.CEP.ToString();
        }

        private void limpaDados()
        {
            txtCodigoCliente.Text = "";
            txtNome.Text = "";
            txtCPFCNPJ.Text = "";
            txtTelefone.Text = "";
            txtEndereco.Text = "";
            txtNumero.Text = "";
            txtComplemento.Text = "";
            txtBairro.Text = "";
            txtCidade.Text = "";
            txtUF.Text = "";
            txtCEP.Text = "";

            //Desabilita
            txtCodigoCliente.Enabled = true;
            txtNome.Enabled = false;
            txtCPFCNPJ.Enabled = false;
            txtTelefone.Enabled = false;
            txtEndereco.Enabled = false;
            txtNumero.Enabled = false;
            txtComplemento.Enabled = false;
            txtBairro.Enabled = false;
            txtCidade.Enabled = false;
            txtUF.Enabled = false;
            txtCEP.Enabled = false;
            //Habilita/Desabilita botões
            //Habilitar
            btnOK.Enabled = false;
            btnSair.Enabled = true;
            btnCancela.Enabled = false;
            btnNovoPedido.Enabled = false;
            btnAnalise.Enabled = false;
            //Desabilitar
            btnConsulta.Enabled = true;
            btnNovoCliente.Enabled = true;
            btnCancelaPedido.Enabled = false;
            btnRecebimento.Enabled = false;
            dtpEntrega.Enabled = false;
            btnObs.Enabled = false;

        }

        private void btnNovoPedido_Click(object sender, EventArgs e)//Habilita/Desabilita objetos
        {
            //Havilita|Desabilita objetos
            Botoes_HD_NovoPedido();
            //Pega próxima sequencia de pedido e cria novo objeto
            Program.ped = new Pedido();
            Program.ped.NovoPedido(txtCodigoCliente.Text, Program.user.nome, Program.user.codigo, Program.IDMovimento);

            txtNroPedido.Text = Program.ped.pedido.PadLeft(6, '0');
            dtpEntrega.Value = DateTime.Now;
            dudHora.Text = DateTime.Now.Hour.ToString().PadLeft(2, '0');
            dudMinuto.Text = DateTime.Now.Minute.ToString().PadLeft(2, '0');

            // Prrenche cabeçalho do cupom

            //strCupom = "                         SPLIT" + "\r\n";
            //strCupom = strCupom + "                   PEDIDO DELIVERY:" + Program.ped.pedido + "\r\n";
            //strCupom = "=======================================================" +"\r\n";
            //strCupom = strCupom + "Item Codigo     Descricao";// +"\r\n";
            //dgvCupom.Rows.Add(strCupom);
            //strCupom = "   qtde         Prc Unitario                Total Item" + "\r\n";
            //strCupom = strCupom + "-------------------------------------------------------" + "\r\n";
            //dgvCupom.Rows.Add(strCupom);
            //Graphics g = pictureBox1.CreateGraphics();
            //Font myFont = new Font("Courier New",8);
            //g.DrawString(strCupom, myFont, Brushes.Navy, new Point(0,8));
            //Cria o DataTable que vai receber os itens


            //Program.pedItem = new PedidoItens();
            //Program.pedItem.NovoPedido();
            //Program.pedItem.NovoItemObs();

            //Altera Variavel para definir que está em processo de inclusão
            Global.PedRecebido = false;
            //Ativa objeto txtCodigo e seta o focu
            txtCodigo.Enabled = true;
            txtCodigo.Focus();

        }

        private void btnCancelaPedido_Click(object sender, EventArgs e)
        {
            // Zera variaves
            dblSubTotal = 0;
            bolAltera = false;
            dgvCupom.Rows.Clear();
            bolIncluirPedido = false;
            txtQtde.Text = "1,000";
            txtCodigo.Text = "";
            txtDescricao.Text = "";
            txtUnitario.Text = "0,00";
            txtSubTotal.Text = "0,00";
            txtTotalItem.Text = "0,00";
            pnlCliente.Enabled = true;
            //Deixa objetos no estado após pesquisa de clientes
            Botoes_HD_PesquisaCliente();
            btnCancela.Focus();
        }

        private void Botoes_HD_PesquisaCliente()
        {
            //Habilita controles
            txtCodigoCliente.Enabled = false;
            txtNome.Enabled = true;
            txtCPFCNPJ.Enabled = true;
            txtTelefone.Enabled = true;
            txtEndereco.Enabled = true;
            txtNumero.Enabled = true;
            txtComplemento.Enabled = true;
            txtBairro.Enabled = true;
            txtCidade.Enabled = true;
            txtUF.Enabled = true;
            txtCEP.Enabled = true;
            //Habilita/Desabilita botões
            //Habilitar
            btnOK.Enabled = true;
            btnSair.Enabled = true;
            btnCancela.Enabled = true;
            btnNovoPedido.Enabled = true;
            btnAnalise.Enabled = true;
            //Desabilitar
            btnConsulta.Enabled = false;
            btnNovoCliente.Enabled = false;
            btnCancelaPedido.Enabled = false;
            btnRecebimento.Enabled = false;
            dtpEntrega.Enabled = false;
            btnObs.Enabled = false;
            //Focu
            btnNovoPedido.Focus();
        }
        private void Botoes_HD_NovoPedido()
        {
            //Desabilitar
            //TEXTBOX´S

            pnlLcto.Enabled = true;
            txtCodigo.Enabled = false;
            txtNome.Enabled = false;
            txtCPFCNPJ.Enabled = false;
            txtTelefone.Enabled = false;
            txtEndereco.Enabled = false;
            txtNumero.Enabled = false;
            txtComplemento.Enabled = false;
            txtBairro.Enabled = false;
            txtCidade.Enabled = false;
            txtUF.Enabled = false;
            txtCEP.Enabled = false;
            //Botões
            btnOK.Enabled = false;
            btnSair.Enabled = false;
            btnCancela.Enabled = false;
            btnNovoPedido.Enabled = false;
            btnAnalise.Enabled = false;
            btnConsulta.Enabled = false;
            btnNovoCliente.Enabled = false;
            //Habilitar
            dtpEntrega.Enabled = true;
            btnRecebimento.Enabled = true;
            btnCancelaPedido.Enabled = true;
            btnObs.Enabled = true;
        }
        private void Cliente_HD_Alteracao()
        {
            //Botões disponiveis para inclusão
            btnOK.Enabled = true;
            btnCancela.Enabled = true;
            btnNovoPedido.Enabled = false;
            //Botões bloqueados durante inclusão
            btnAnalise.Enabled = false;
            btnSair.Enabled = false;
            btnConsulta.Enabled = false;
            btnNovoCliente.Enabled = false;
        }

        private void Inicio()
        {
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtCPFCNPJ_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtTelefone_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtEndereco_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtComplemento_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtBairro_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtCidade_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtUF_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
        }

        private void txtCEP_TextChanged(object sender, EventArgs e)
        {
            if (bolIncluirCliente != true)
            {
                bolAltera = true;
                Cliente_HD_Alteracao();
            }
            //else
            //{
            //    if (txtCEP.Text.Length == 8)
            //    {
            //        WSCEP CEP = new WSCEP(txtCEP.Text);
            //        if (!CEP.logradouro.Equals(""))
            //        {
            //            txtEndereco.Text = CEP.logradouro;
            //            txtBairro.Text = CEP.bairro;
            //            txtCidade.Text = CEP.localidade;
            //            txtUF.Text = CEP.uf;
            //            txtNome.Focus();
            //        }
            //    }
            //}
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            //Carrega objetos
            Program.cli.Nome = txtNome.Text;
            Program.cli.Telefone = txtTelefone.Text;
            Program.cli.Endereco = txtEndereco.Text;
            Program.cli.Nro = txtNumero.Text;
            Program.cli.Complemento = txtComplemento.Text;
            Program.cli.Bairro = txtBairro.Text;
            Program.cli.Cidade = txtCidade.Text;
            Program.cli.UF = txtUF.Text;
            Program.cli.CEP = txtCEP.Text;
            Program.cli.CPFCNPJ = txtCPFCNPJ.Text;

            if (bolIncluirCliente)
            {
                if (Program.cli.Insert())
                {
                    txtCodigoCliente.Text = Program.cli.Codigo;
                    //Habilita|Desabilita objetos
                    Botoes_HD_PesquisaCliente();
                }
            }
            //Se ao clicar em OK o sistema está em modo de INCLUSÃO
            else if (bolAltera)
            {
                if (Program.cli.Update())
                {
                    Botoes_HD_PesquisaCliente();
                }
            }
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            System.Drawing.Size tamanho = new Size(796, 598);
            frmConsultaCliente f = new frmConsultaCliente(tamanho, null, "");
            f.ShowDialog();
            if (f.codigoCli != null)
            {
                if (f.codigoCli.Trim().Length > 0)
                {
                    txtCodigoCliente.Text = f.codigoCli;
                    txtCodigoCliente.Focus();
                }
            }

        }

        private void btnRecebimento_Click(object sender, EventArgs e)
        {
            frmRecebimento f = new frmRecebimento(this);
            f.ShowDialog();
            //Program.ped.PedidoPagamentos.dtPgto = f.dtPgto;
            //Program.ped.PedidoPagamentos.dtCheque = f.dtCheque;
            if (Global.PedRecebido == true)
            {
                //PreencheCupom(2);
                //Faz o questionamento se o pedido já será liberado para entrega
                DialogResult result = MessageBox.Show("Liberar pedido para Entrega?", "Entrega", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    frmEntregador fe = new frmEntregador(ent.rs);
                    fe.ShowDialog();
                    Program.ped.entregador = fe.codigo;
                }
                else
                {
                    Program.ped.entregador = "";
                }

                //Definir STATUS do pedido
                if (Program.ped.entregador.Trim().Length > 0)
                {
                    Program.ped.status = 5;
                }
                else
                {
                    Program.ped.status = 4;
                }
                //Total do Pedido
                Program.ped.total = Double.Parse(txtSubTotal.Text);
                Program.ped.data_Entrega = Convert.ToDateTime(dtpEntrega.Value.ToString("yyyy-MM-dd") + " " + dudHora.Text + ":" + dudMinuto.Text.Trim().PadLeft(2, '0') + ":00.000");

                if (salvar())
                {
                    //Habilita botões para tratamento após fechamento do pedido
                    pnlCliente.Enabled = false;
                    btnObs.Enabled = false;
                    btnImprimePedido.Enabled = false;
                    btnRecebimento.Enabled = false;
                    btnCancelaPedido.Focus();
                    pnlLcto.Enabled = false;
                    for (int i = 1; i <= Global.pedNroVias; i++)
                    {
                        imprime();
                    }
                }
                else
                {
                    return;
                }
            }
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e) //Checa teclas que foram pressionadas
        {

            dblTotalItem = 0;
            dblQtde = 0;
            dblPreco = 0;

            //Teclas de atalho programada
            // [* = 42] Altera a quantidade do produto a ser lido
            // [/ = 47] Ativa funções
            // [13 + /] Consulta produtos
            if (e.KeyChar == 13) //Se pressionou o ENTER
            {
                if (Double.Parse(txtSubTotal.Text) > 0 && txtCodigo.Text.Trim().Length == 0)
                {
                    //
                    //if (Program.ped.insert() == true)
                    //{
                    //    Program.pedItem.insert();
                    btnRecebimento.PerformClick();
                    //}
                }
                else
                {
                    //Checa se não refere-se a etiqueta de balança
                    if (txtCodigo.Text.Trim().Length == 13 && txtCodigo.Text.Substring(0, 1) == "2")
                    {
                        etiquetaBalanca(txtCodigo.Text.Trim());
                    }
                    else
                    {
                        //Checa se a quantidade está zerada. Se estive com valor menor ou igual a zero assume 1, senão, assume o valor contidu no txtQtde
                        if (Convert.ToDouble(txtQtde.Text) <= 0)
                        {
                            dblQtde = 1;
                        }
                        else
                        {
                            dblQtde = Convert.ToDouble(txtQtde.Text);
                        }
                        //Criar Objeto prod
                        Program.pro = new Produto(txtCodigo.Text);

                        if (Program.pro.Descricao != null)
                        {
                            int valorInteiro = 0;
                            if (!int.TryParse(Double.Parse(txtQtde.Text).ToString(), out valorInteiro) && !Program.pro.Pesado)
                            {
                                MessageBox.Show("Produto não pode ser vendido fracionado!", "Produto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                            vendeItem();
                            if (Global.ObservacaoItem)
                            {
                                frmItensDadosAdicionais frmItens = new frmItensDadosAdicionais(false, 0);
                                frmItens.ShowDialog();
                            }
                            //Limpa o objeto txtCodigo e mantem o focu
                            txtQtde.Text = "1,000";
                            txtCodigo.Text = "";
                            txtCodigo.Focus();
                        }
                        else
                        {
                            MessageBox.Show("Produto não cadastrado!", "Produto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            else if (e.KeyChar == 42) //Se pressionou o asterisco
            {
                if (Convert.ToDouble(txtCodigo.Text) > 0)
                {
                    //Testa se foi digitado um valor maior que 99 para quantidade
                    if (Convert.ToDouble(txtCodigo.Text) > 999)
                    {
                        MessageBox.Show("Quantidade não pode ser superior a 999.", "Quantidade inválida", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtCodigo.Text = "";
                        e.Handled = true;
                        txtCodigo.Focus();
                    }
                    else
                    {
                        dblQtde = Double.Parse(txtCodigo.Text);
                        txtQtde.Text = dblQtde.ToString("N3");
                        txtCodigo.Text = "";
                        e.Handled = true;
                    }
                }
            }
            else if (e.KeyChar == 47)
            {
                if (txtCodigo.Text == "13")
                {
                    txtCodigo.Text = "";
                    e.Handled = true;
                    frmConsultaProdutos f = new frmConsultaProdutos(this);
                    f.ShowDialog();
                    if (f.codigo.Trim().Length > 0)
                    {
                        txtCodigo.Text = f.codigo;
                    }
                }
            }
            //Caso o usuario digite duas letras o sistema interpretara que está tentando lançar um produto
            else if (((e.KeyChar >= 65 && e.KeyChar <= 90) || (e.KeyChar >= 97 && e.KeyChar <= 122)) && txtCodigo.Text.Trim().Length >= 2)
            {
                e.Handled = true;
                frmConsultaProdutos f = new frmConsultaProdutos(this);
                f.ShowDialog();
                if (f.codigo == null)
                {
                    txtCodigo.Text = "";
                }
                else if (f.codigo.Trim().Length > 0)
                {
                    txtCodigo.Text = f.codigo;
                }
                else
                {
                    txtCodigo.Text = "";
                }

            }
            else if (e.KeyChar == 39 || e.KeyChar == 34)
            {
                e.Handled = true;
            }
        }

        private bool salvar()
        {
            string sql = "";

            try
            {
                if (!Program.ped.insert())
                {
                    //Program.pedItem.insert();
                    ////Inserindo recebimento.

                    //if (dgvPgto.Rows.Count > 0)
                    //{
                    //    for (int i = 0; i < dgvPgto.Rows.Count; i++)
                    //    {
                    //        sql = "sp_ins_Pedido_Pagamento ";

                    //        sql += "'" + Convert.ToDateTime(dgvPgto.Rows[i].Cells[6].Value.ToString()).ToString("yyyy-MM-dd") + "', "; //Vencimento
                    //        sql += "'" + dgvPgto.Rows[i].Cells[5].Value.ToString() + "', "; //Filial
                    //        sql += dgvPgto.Rows[i].Cells[4].Value.ToString() + ", "; //Pedido
                    //        sql += "'" + dgvPgto.Rows[i].Cells[3].Value.ToString().Trim() + "', "; //Cliente_Fornecedor
                    //        sql += dgvPgto.Rows[i].Cells[2].Value.ToString() + ", ";//Tipo
                    //        sql += "'" + dgvPgto.Rows[i].Cells[1].Value.ToString() + "', ";//Tipo_Pagamento
                    //        sql += dgvPgto.Rows[i].Cells[0].Value.ToString().Replace(",", ".") + ", ";//Valor
                    //        sql += dgvPgto.Rows[i].Cells[7].Value.ToString().Replace(",", ".") + ", ";
                    //        sql += dgvPgto.Rows[i].Cells[8].Value.ToString() + ", "; //Ordem
                    //        sql += dgvPgto.Rows[i].Cells[9].Value.ToString();
                    //        Conexao.executarSql(sql);
                    //    }
                    //    //Insercção do Cheque
                    //    if (Program.ped.PedidoPagamentos.dtCheque.Rows.Count > 0)
                    //    {
                    //        foreach (DataRow row in Program.ped.PedidoPagamentos.dtCheque.Rows)
                    //        {
                    //            //codigo_cliente, 
                    //            //Emissao_Cheque, 
                    //            //Deposito_Cheque, 
                    //            //Banco_Cheque, 
                    //            //Agencia_Cheque, 
                    //            //Numero_Cheque, 
                    //            //Documento_Cheque, 
                    //            //Total_Cheque, 
                    //            //Origem

                    //            sql = "sp_ins_Cheque ";
                    //            sql += " '" + Program.ped.cliente_Fornec.Trim() + "', ";
                    //            sql += " '" + Convert.ToDateTime(row[1].ToString()).ToString("yyyyMMdd") + "',";
                    //            sql += " '" + Convert.ToDateTime(row[2].ToString()).ToString("yyyyMMdd") + "',";
                    //            sql += " '" + row[3].ToString() + "', ";
                    //            sql += " '" + row[4].ToString() + "', ";
                    //            sql += " '" + row[5].ToString() + "', ";
                    //            sql += " '" + Program.ped.pedido.ToString() + "', ";
                    //            sql += row[7].ToString().Replace(",", ".") + ", ";
                    //            sql += "'PED'";
                    //            Conexao.executarSql(sql);
                    //        }
                    //    }

                    //    return true;
                    //}

                    Funcoes.GravarLog("Erro ao inserir pedido: " + Program.ped.pedido.ToString());

                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnImprimePedido_Click(object sender, EventArgs e)
        {
            imprime();
        }

        private void imprime()
        {
            gerararquivo();
            //var pd = new System.Drawing.Printing.PrintDocument();
            
            //    pd.PrinterSettings.PrinterName = Global.Impressora;
            //    pd.PrintPage += pd_PrintPage;
            //    pd.Print();
        }

        private void pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {

            //using (var font = new Font("Courier New", 10))
            //using (var brush = new SolidBrush(Color.Black))
            //e.Graphics.DrawString(strCupom, font, brush, e.MarginBounds);


            
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = Program.ped.obs; ;
            int intColuna = 0;

            System.Drawing.Font titleFont = new System.Drawing.Font("Arial", 12f, FontStyle.Regular);
            System.Drawing.Font pdvFont = new System.Drawing.Font("Courier New", 7f, FontStyle.Regular);
            System.Drawing.Font obsFont = new System.Drawing.Font("Arial", 6f, FontStyle.Regular);

            strCupom = "\r\n" + "Data:" + DateTime.Today.ToString("dd-MM-yyyy") + "\r\n";

            strCupom = strCupom + "===============================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario        Total Item" + "\r\n";
            strCupom = strCupom + "-----------------------------------------------" + "\r\n";


            SizeF size = new SizeF();
            float currentUsedHeight = 0f;

            //Impressão do Logo
            e.Graphics.DrawImage(pctLogo.Image, 70, 0);

            //Impressão do Cabeçalho do pedido
            e.Graphics.DrawString("Split", titleFont, Brushes.Black, 5, 90, new StringFormat());
            e.Graphics.DrawString("Pedido Delivery Número:" + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n", titleFont, Brushes.Black, 5, 105, new StringFormat());

            dblVTotal = 0;
            //Impressão dos itens
            for (int i = 0; i < Program.pedItem.dtItens.Rows.Count; i++)
            {
                strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                strCupom += Program.pedItem.dtItens.Rows[i][2].ToString().PadLeft(13, '0') + " ";
                strCupom += ((Program.pedItem.dtItens.Rows[i][11].ToString().Trim().Length > 28) ? Program.pedItem.dtItens.Rows[i][11].ToString().Trim().Substring(0, 28) : Program.pedItem.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                dblQtde = Double.Parse(Program.pedItem.dtItens.Rows[i][3].ToString());
                strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                dblVUnit = Double.Parse(Program.pedItem.dtItens.Rows[i][5].ToString());
                strCupom += dblVUnit.ToString("N2").Trim().PadLeft(12, ' ') + "   =    ";//Unitario

                dblVTot = Double.Parse(Program.pedItem.dtItens.Rows[i][6].ToString());
                strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

            }
            strCupom = strCupom + "-----------------------------------------------" + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + Program.ped.total.ToString("N2").PadLeft(16, ' ') + "\r\n" + "\r\n";

            //Impressão dos pagamento
            foreach (DataGridViewRow row in dgvPgto.Rows)
            {
                if (row.Cells[0].Value != null)
                {
                    strCupom += row.Cells[1].Value.ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row.Cells[0].Value.ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(16, ' ') + "\r\n";

                    dblVTotal += dblValor;
                }
            }

            //Calculo do troco
            if (dblVTotal > Program.ped.total)
            {
                strCupom += "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - Program.ped.total).ToString("N2").PadLeft(16, ' ') + "\r\n";
            }

            e.Graphics.DrawString(strCupom, pdvFont, Brushes.Black, 5, 120, new StringFormat());
            size = e.Graphics.MeasureString(strCupom, pdvFont);
            currentUsedHeight += size.Height + 120;

            //Imprimir dados do cliente.
            strCupom = "Dados de Entrega---------------------------------------" + "\r\n";
            if (Program.ped.entregador.Trim().Length > 0)
            {

                strCupom += "\r\n";
                strCupom += "Entregador: " + Program.ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            strCupom += "Cliente: " + Program.cli.Nome.Trim() + "\r\n";
            strCupom += "Fone:    " + Program.cli.Telefone.Trim() + "\r\n";
            strCupom += "Ender.:  " + Program.cli.Endereco.Trim() + ", " + Program.cli.Nro.Trim() + "\r\n";
            strCupom += "Compl.:  " + Program.cli.Complemento.Trim() + "\r\n";
            strCupom += "Bairro:  " + Program.cli.Bairro.Trim() + "\r\n";
            strCupom += "Cidade:  " + Program.cli.Cidade.Trim() + " CEP: " + Program.cli.CEP.Trim() + "\r\n";

            e.Graphics.DrawString(strCupom, pdvFont, Brushes.Black, 5, currentUsedHeight, new StringFormat());
            size = e.Graphics.MeasureString(strCupom, pdvFont);
            currentUsedHeight += size.Height + 80;

            strCupom = "-------------------------------------------------------" + "\r\n";
            strCupom += "Observações:\r\n";
            if (strObservacao.Trim().Length > 45)
            {
                while (strObservacao.Trim().Length > 0)
                {
                    strCupom += strObservacao.Trim().Substring(0, (strObservacao.Length > 46) ? 45 : strObservacao.Length - 1) + "\r\n";
                    intColuna = (strObservacao.Length > 45) ? 45 : strObservacao.Length;
                    if (intColuna >= 45)
                    {
                        strObservacao = strObservacao.Trim().Substring(intColuna, strObservacao.Length - intColuna);
                    }
                    else
                    {
                        strObservacao = "";
                    }
                }
            }
            else
            {
                strCupom += Program.ped.obs + "\r\n";
            }
            e.Graphics.DrawString(strCupom, pdvFont, Brushes.Black, 5, currentUsedHeight, new StringFormat());
            size = e.Graphics.MeasureString(strCupom, pdvFont);
            
             



        }

        private void btnObs_Click(object sender, EventArgs e)
        {
            //Abre a tela de observação
            frmObservacao fo = new frmObservacao(Program.ped.obs);
            fo.Parent = this.Parent;
            fo.ShowDialog();
            Program.ped.obs = fo.strObservacao;
        }

        private void btnCancela_Click(object sender, EventArgs e)
        {
            Entregador ent = new Entregador();
            PedidoPagamento pedPgto = new PedidoPagamento();

            //Variaveis
            Double dblSubTotal = 0;
            Boolean bolAltera = false;
            Boolean bolIncluirCliente = false;
            Boolean bolIncluirPedido = false;

            limpaDados();
            txtCodigoCliente.Focus();
        }

        private void dgvCupom_KeyDown(object sender, KeyEventArgs e)
        {
            int intLinha = 0;
            if (e.KeyCode == Keys.Delete)
            {
                //MessageBox.Show(dgvCupom.CurrentRow.ToString());
                if (MessageBox.Show("Deseja excluir o item: " + (char)13 + (char)10 + dgvCupom.CurrentRow.Cells[0].Value.ToString(), "Excluir Item", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    intLinha = dgvCupom.CurrentRow.Index;
                    dgvCupom.Rows.RemoveAt(intLinha);
                    dblSubTotal = dblSubTotal - Double.Parse(Program.ped.PedidoItens.dtItens.Rows[intLinha][6].ToString());
                    Program.ped.PedidoItens.dtItens.Rows.RemoveAt(intLinha);
                    txtSubTotal.Text = dblSubTotal.ToString("N2");
                }
            }
        }

        private void etiquetaBalanca(string strEtiquetaBalanca)
        {
            //Variavel que recebera o valor da etiqueta
            Double intValor = 0;
            //'** Checa se a Etiqueta de Balança é por peso
            if (varEtiquetaPeso == false)
            {
                //'** Checa se na etiqueta contem informações no código
                if (int.Parse(strEtiquetaBalanca.Substring(varBalancaCodigoDe - 1, varBalancaCodigoColunas)) > 0)
                {
                    //'** Grava no objeto o Codigo do Produto
                    this.txtCodigo.Text = int.Parse(strEtiquetaBalanca.Substring(varBalancaCodigoDe - 1, varBalancaCodigoColunas)).ToString();
                    //'** Pesquisa o produto e abandona se não achar
                    Program.pro = new Produto(this.txtCodigo.Text);
                    if (Program.pro == null)
                    {
                        MessageBox.Show("Produto não encontrado!!", "Não Encontrado", MessageBoxButtons.OK);
                        this.txtCodigo.Text = "";
                        this.txtCodigo.Focus();
                        return;
                    }
                    //'** Checa o preço do produto para calcular a qtde. Se não tem informação ele assume a quantidade 1
                    if (int.Parse(strEtiquetaBalanca.Substring(varBalancaValorDe - 1, varBalancaValorColunas)) > 0)
                    {
                        intValor = int.Parse(strEtiquetaBalanca.Substring(varBalancaValorDe - 1, varBalancaValorColunas));
                        this.txtQtde.Text = ((intValor / 100) / Program.pro.PrecoUnitario).ToString("N3");
                    }
                    else
                    {
                        this.txtQtde.Text = "1";
                    }
                }
            }
            else
            {
                //Pega o peso que está impresso na etiqueta
                if (int.Parse(strEtiquetaBalanca.Substring(varBalancaValorDe, varBalancaValorColunas)) > 0)
                {
                    intValor = int.Parse(strEtiquetaBalanca.Substring(varBalancaValorDe, varBalancaValorColunas));
                    this.txtQtde.Text = (intValor / 1000).ToString("N3");
                }
                else
                {
                    this.txtQtde.Text = "1";
                }
                //Busca o código do produto 
                if (int.Parse(strEtiquetaBalanca.Substring(varBalancaCodigoDe, varBalancaCodigoColunas)) > 0)
                {
                    //'** Grava no objeto o Codigo do Produto
                    this.txtCodigo.Text = int.Parse(strEtiquetaBalanca.Substring(varBalancaCodigoDe, varBalancaCodigoColunas)).ToString();
                }
                Program.pro = new Produto(this.txtCodigo.Text);
            }

            if (Program.pro.Descricao != null)
            {
                vendeItem();
                //Limpa o objeto txtCodigo e mantem o focu
                txtQtde.Text = "1,000";
                txtCodigo.Text = "";
                txtCodigo.Focus();
            }

        }

        private void vendeItem()
        {
            //Atribui valores aos TEXT´s e as variaveis
            dblPreco = Program.pro.PrecoUnitario;
            dblQtde = Double.Parse(txtQtde.Text);
            txtDescricao.Text = Program.pro.Descricao;
            txtUnitario.Text = Program.pro.PrecoUnitario.ToString("N2");
            // Calculos
            dblTotalItem = Double.Parse((dblPreco * dblQtde).ToString("N2"));
            dblSubTotal = dblSubTotal + dblTotalItem;
            // Apresentação
            txtTotalItem.Text = dblTotalItem.ToString("N2");
            txtSubTotal.Text = dblSubTotal.ToString("N2");

            Program.ped.PedidoItens.filial = Program.ped.filial;
            Program.ped.PedidoItens.pedido = Program.ped.pedido;
            Program.ped.PedidoItens.plu = Program.pro.PLU;
            Program.ped.PedidoItens.ean = Program.pro.EAN;
            Program.ped.PedidoItens.qtde = dblQtde;
            Program.ped.PedidoItens.unitario = Program.pro.PrecoUnitario;
            Program.ped.PedidoItens.total = dblTotalItem;
            Program.ped.PedidoItens.descricao = Program.pro.Descricao;
            Program.ped.PedidoItens.embalagem = 1;
            Program.ped.PedidoItens.id = Program.ped.PedidoItens.dtItens.Rows.Count + 1;
            Program.ped.PedidoItens.tipo = 1;
            Program.ped.PedidoItens.desconto = 0;
            //Insere item no Array do objeto

            Program.ped.PedidoItens.addItem(); //Adiciona item no [DataTable] do objeto [pedItem]
            PreencheCupom(1);
        }
        private void gerararquivo()
        {
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = Program.ped.obs;
            int intColuna = 0;
            string strCupom = "";

            string endereco = "";
            string impressora = "";
            string arquivo = "";

            Program.ped.CarregarPedido(Program.ped.pedido);
            if (Global.TelaDePedido == 1)
            {
                Program.ped.Cliente = Program.cli;
                Program.ped.Itens = Program.ped.PedidoItens.dtItens;
                Program.ped.Pgto = Program.ped.PedidoPagamentos.dtPgto;
            }

            strCupom = "\r\n";
            strCupom += Program.filial.fantasia.Trim().ToUpper() + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "         *** D E L I V E R Y ***" + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Atendente:" + Program.user.nome.ToString() + "   " + DateTime.Now.ToString("dd-MM-yyyy HH:MM") + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "P E D I D O: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            strCupom += "Data do Pedido:   " + Convert.ToDateTime(Program.ped.data_Cadastro).ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Agendado para: " + Program.ped.data_Entrega.ToString("yyyy-MM-dd HH:MM") + "\r\n";
            //Imprimir dados do cliente.
            strCupom += "Dados de Entrega--------------------------" + "\r\n";
            if (Program.ped.entregador.Trim().Length > 0)
            {

                strCupom += "\r\n";
                strCupom += "Entregador: " + Program.ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            strCupom += "Nome:  " + Program.ped.Cliente.Nome.Trim() + "\r\n";
            strCupom += "Fone:  " + Program.ped.Cliente.Telefone.Trim() + "\r\n";
            strCupom += "Ender.:" + Program.ped.Cliente.Endereco.Trim() + ", " + Program.ped.Cliente.Nro.Trim() + "\r\n";
            strCupom += "Comp.: " + Program.ped.Cliente.Complemento.Trim() + "\r\n";
            strCupom += "Bairro:" + Program.ped.Cliente.Bairro.Trim() + "\r\n";
            strCupom += "Cidade:" + Program.ped.Cliente.Cidade.Trim() + " CEP: " + Program.ped.Cliente.CEP.Trim() + "\r\n";

            strCupom += "-----------------------------------------" + "\r\n";
            strCupom += "Observacoes:\r\n";
            strObservacao = Program.ped.obs;
            if (strObservacao.Trim().Length > 45)
            {
                while (strObservacao.Trim().Length > 0)
                {
                    strCupom += strObservacao.Trim().Substring(0, (strObservacao.Length > 46) ? 45 : strObservacao.Length - 1) + "\r\n";
                    intColuna = (strObservacao.Length > 45) ? 45 : strObservacao.Length;
                    if (intColuna >= 45)
                    {
                        strObservacao = strObservacao.Trim().Substring(intColuna, strObservacao.Length - intColuna);
                    }
                    else
                    {
                        strObservacao = "";
                    }
                }
            }
            else
            {
                strCupom += strObservacao + "\r\n";
            }

            strCupom = strCupom + "==========================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario   Total Item" + "\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";

            dblVTotal = 0;
            //Impressão dos itens
            for (int i = 0; i < Program.ped.Itens.Rows.Count; i++)
            {
                strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                strCupom += Program.ped.Itens.Rows[i][2].ToString().PadLeft(13, '0') + " ";
                strCupom += ((Program.ped.Itens.Rows[i][11].ToString().Trim().Length > 24) ? Program.ped.Itens.Rows[i][11].ToString().Trim().Substring(0, 24) : Program.ped.Itens.Rows[i][11].ToString().Trim()) + "\r\n";

                dblQtde = Double.Parse(Program.ped.Itens.Rows[i][3].ToString());
                strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                dblVUnit = Double.Parse(Program.ped.Itens.Rows[i][5].ToString());
                strCupom += dblVUnit.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario

                dblVTot = Double.Parse(Program.ped.Itens.Rows[i][6].ToString());
                strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

                if (Global.TelaDePedido != 1)
                {
                    foreach (DataRow row in Program.pedItem.dtItensObs.Rows)
                    {
                        if (row[3].ToString() == Program.ped.Itens.Rows[i][7].ToString())
                        {
                            strCupom += "Obs:" + row[4].ToString() + "\r\n";
                        }
                    }
                }

                strCupom = strCupom + "------------------------------------------" + "\r\n";

            }
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + Program.ped.total.ToString("N2").PadLeft(12, ' ') + "\r\n" + "\r\n";

            //Impressão dos pagamento
            foreach (DataRow row in Program.ped.Pgto.Rows)
            {
                if (Global.TelaDePedido != 1)
                {
                    if (row[0].ToString() != null)
                    {
                        strCupom += row[0].ToString().PadLeft(30, ' ');
                        dblValor = Double.Parse(row[1].ToString());
                        strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n"; ;

                        dblVTotal += dblValor;
                    }
                }
                else
                {
                    if (row["Tipo_Pagamento"].ToString() != null)
                    {
                        strCupom += row["Tipo_Pagamento"].ToString().PadLeft(30, ' ');
                        dblValor = Double.Parse(row[0].ToString());
                        strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n";

                        dblVTotal += dblValor;
                    }
                }
            }

            //Calculo do troco
            if (dblVTotal > Program.ped.total)
            {
                strCupom += "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - Program.ped.total).ToString("N2").PadLeft(12, ' ') + "\r\n";
            }
            strCupom = strCupom + "==========================================" + "\r\n";

            //Linhas a mais no final da impressão
            strCupom += "\r\n\r\n\r\n";

            //strCupom += (char)29 + (char)86 + (char)0;

            string GS = Convert.ToString((char)29);

            string comando = "";
            comando += GS + "V" + (char)0;
            strCupom += comando;

            endereco = Global.PastaDeArquivo;
            arquivo = endereco + "\\Pedido" + Program.ped.pedido.Trim().ToString().PadLeft(8, '0') + ".TXT";

            //arquivo = endereco + "\\Pedido" + Program.ped.pedido.ToString().PadLeft(5, ' ');
            impressora = Global.Impressora;
            if (Funcoes.existePasta(endereco))
            {

                StreamWriter ArqImprime = new StreamWriter(arquivo, false, Encoding.ASCII);
                ArqImprime.Write(strCupom);
                ArqImprime.Close();
                //if (MessageBox.Show("Confirma Impressão do pedido?", "Pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                File.Copy(@arquivo, @impressora);
                //string comandoShell = "TYPE " + arquivo + " > " + impressora;
                // System.Diagnostics.Process.Start("CMD.exe", @comandoShell).WaitForExit();

                //}
            }

        }

        private void dgvCupom_DoubleClick(object sender, EventArgs e)
        {
            if (Global.ObservacaoItem)
            {
                int intLinha = 0;
                if (dgvCupom.CurrentRow.Cells[0].Value.ToString().Length > 15)
                {
                    intLinha = Program.strToInt(dgvCupom.CurrentRow.Cells[0].Value.ToString().Substring(0, 3));
                    frmItensDadosAdicionais frmA = new frmItensDadosAdicionais(true, intLinha);
                    frmA.ShowDialog();

                }
            }
        }

        private void btnAnalise_Click(object sender, EventArgs e)
        {
            frmHistoricoCliente fH = new frmHistoricoCliente();
            fH.ShowDialog();
            if (fH.Resgatar && fH.dtItensResgate != null)
            {
                if (fH.dtItensResgate.Rows.Count > 0)
                {
                    DataTable dtResgate = fH.dtItensResgate;
                    //Havilita|Desabilita objetos
                    Botoes_HD_NovoPedido();
                    //Pega próxima sequencia de pedido e cria novo objeto
                    Program.ped = new Pedido();
                    Program.ped.NovoPedido(txtCodigoCliente.Text, Program.user.nome, Program.user.codigo, Program.IDMovimento);

                    txtNroPedido.Text = Program.ped.pedido.PadLeft(6, '0');
                    dtpEntrega.Value = DateTime.Now;
                    dudHora.Text = DateTime.Now.Hour.ToString().PadLeft(2, '0');
                    dudMinuto.Text = DateTime.Now.Minute.ToString().PadLeft(2, '0');

                    Program.pedItem = new PedidoItens();
                    //Program.pedItem.NovoPedido();
                    //Program.pedItem.NovoItemObs();
                    //Altera Variavel para definir que está em processo de inclusão
                    Global.PedRecebido = false;

                    foreach (DataRow row in dtResgate.Rows)
                    {
                        Program.pro = new Produto(row[0].ToString());
                        txtQtde.Text = row[2].ToString();
                        vendeItem();
                    }
                    txtCodigo.Enabled = true;
                    txtCodigo.Focus();
                }
            }
        }

        private void frmPedido_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show("Data e hora atual:" + DateTime.Now.ToString("yyyyMMddHHmm"));
        }

        private void txtCEP_Validated(object sender, EventArgs e)
        {
            if (txtCEP.Text.Length == 8 && txtEndereco.Text.Equals("") && txtBairro.Text.Equals(""))
            {
                WSCEP CEP = new WSCEP(txtCEP.Text);
                if (!CEP.logradouro.Equals(""))
                {
                    txtEndereco.Text = CEP.logradouro;
                    txtBairro.Text = CEP.bairro;
                    txtCidade.Text = CEP.localidade;
                    txtUF.Text = CEP.uf;
                    txtNome.Focus();
                }
            }

        }
    }
}
