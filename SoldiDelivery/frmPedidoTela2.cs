using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Classes;
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmPedidoTela2 : Form
    {
        //Variaveis para controle da Paginação
        double dblPaginasDepto = 0;
        double dblPaginasProdutos = 0;
        int intPaginaDepto = 1;
        int intPaginaProdutos = 1;
        int intCorBotao = 0;
        int x = int.Parse(Global.LinhasPorColunaProdutos.ToString());
        int intLinhasPorColunaProdutos = Global.LinhasPorColunaProdutos;
        Departamento Depto = new Departamento();

        public DataGridView gridThis;
        ImageList imgThis;
        Label totalPedidoThis;

        //Variavel para controlar número máximo de fracionamento do produto (Pizza e Porções)
        int QtdeMaximaFracao = 0;

        public frmPedidoTela2(DataGridView gridDelivery, ImageList imgDelivery, Label totalPedido)
        {
            InitializeComponent();
            gridThis = gridDelivery;
            imgThis = imgDelivery;
            totalPedidoThis = totalPedido;
        }

        private void frmPedidoTela2_Load(object sender, EventArgs e)
        {
            //definindo layout do form
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            GerarBotoesGrupos(Depto.arrDepartamentos.Length / 3);
        }
        private void GerarBotoesProdutos(DataTable dtProdutos, int CorBotao)
        {

            int intColunas = 0;
            int intColuna = 0;
            int i = 0;
            // Valores de referência para linha e coluna
            // Coluna = 0
            // Linha 71
            int intLinha = 0;
            double dblNroProdutos = 0;
            int intNroProdutos = 0;

            pnlProdutos.Controls.Clear();

            dblNroProdutos = dtProdutos.Rows.Count;
            intNroProdutos = Convert.ToInt32((dblNroProdutos) / 21);
            dblPaginasProdutos = (dblNroProdutos) / 21;
            //Definir quantas páginas existem para grupos
            if (intNroProdutos > 0)
            {
                if ((dblPaginasProdutos - intNroProdutos) > 0)
                {
                    dblPaginasProdutos = intNroProdutos + 1;
                }
                else
                {
                    dblPaginasProdutos = intNroProdutos;
                }

                //txtPaginas.Text = intPaginaProdutos.ToString() + '/' + dblPaginasProdutos.ToString();
            }
            else
            {
                //txtPaginas.Text = "0/0";
            }
            //for (int i = 1; i <= intBotoes; i++)
            foreach (DataRow row in dtProdutos.Rows)
            {
                i++;
                intColunas = intColunas + 1;
                string name = "btnProd" + i.ToString().Trim().PadLeft(2, '0');
                if (!Funcoes.IsNumeric(row[0].ToString()))
                {
                    break;
                }
                //Etiqueta
                Label lblQtde = new Label();

                lblQtde.Name = "lbl" + i.ToString().PadLeft(2, '0');
                lblQtde.Text = "x00";
                lblQtde.Font = new Font(lblQtde.Font.Name, 8);
                lblQtde.BackColor = Color.FromArgb(Global.arrCores[CorBotao, 0], Global.arrCores[CorBotao, 1], Global.arrCores[CorBotao, 2]);
                lblQtde.Size = new System.Drawing.Size(30, 20);
                lblQtde.Visible = false;

                lblQtde.Location = new System.Drawing.Point(intLinha + 130, intColuna + 5);
                lblQtde.BringToFront();


                //Etiqueta Preço
                Label lblPreco = new Label();

                lblPreco.Name = "lblPreco" + i.ToString().PadLeft(2, '0');
                lblPreco.Text = Double.Parse(row["Preco"].ToString()).ToString("N2");
                lblPreco.Font = new Font(lblPreco.Font.Name, 8, FontStyle.Bold);
                lblPreco.TextAlign = ContentAlignment.BottomRight;
                lblPreco.BackColor = Color.FromArgb(Global.arrCores[CorBotao , 0], Global.arrCores[CorBotao , 1], Global.arrCores[CorBotao , 2]);
                lblPreco.Size = new System.Drawing.Size(60, 20);
                lblPreco.Visible = true;

                lblPreco.Location = new System.Drawing.Point(intLinha + 100, intColuna + 48);
                lblPreco.BringToFront();

                pnlProdutos.Controls.Add(lblPreco);


                Button btnDynamicProdutos = new Button();
                btnDynamicProdutos.Name = name;
                btnDynamicProdutos.BackColor = Color.FromArgb(Global.arrCores[CorBotao , 0], Global.arrCores[CorBotao , 1], Global.arrCores[CorBotao , 2]);
                btnDynamicProdutos.Text = row["Descricao"].ToString();
                btnDynamicProdutos.Tag = row["PLU"].ToString();

                btnDynamicProdutos.TextAlign = ContentAlignment.MiddleCenter;
                btnDynamicProdutos.Size = new System.Drawing.Size(165, 70);

                if (i > 1)
                {
                    btnDynamicProdutos.Location = new System.Drawing.Point(intLinha, intColuna);
                }
                else
                {
                    btnDynamicProdutos.Location = new System.Drawing.Point(intLinha, intColuna);
                }
                btnDynamicProdutos.Click += new EventHandler(this.btnDynamicProdutos_Click);
                pnlProdutos.Controls.Add(btnDynamicProdutos);
                pnlProdutos.Controls.Add(lblQtde); //Ultimo a ser adicionado para ficar sobre os demais

                intColuna = intColuna + 71;
                if (intColunas == intLinhasPorColunaProdutos)
                {
                    intColunas = 0;
                    intColuna = 0;
                    intLinha = intLinha + 165;
                }

                //intLinha = intLinha = 71;

            }
        }

        private void GerarBotoesGrupos(int intBotoes)
        {
            int intColunas = 0;
            int intColuna = 3;
            int intLinha = 0; //40
            // Valores de referência para linha e coluna
            // Coluna = 0
            // Linha 71
            for (int i = 0; i < intBotoes; i++)
            {
                intColunas = intColunas + 1;
                string name = "btnDepto" + i.ToString().Trim().PadLeft(2, '0');

                Button btnDepto = new Button();
                btnDepto.Name = name;
                btnDepto.Text = Depto.arrDepartamentos[(i), 1].Trim();
                btnDepto.Tag = Depto.arrDepartamentos[i, 0].Trim();
                btnDepto.BackColor = Color.FromArgb(Global.arrCores[i, 0], Global.arrCores[i, 1], Global.arrCores[i, 2]);
                btnDepto.TextAlign = ContentAlignment.MiddleCenter;
                btnDepto.Size = new System.Drawing.Size(137, 60);
                if ((i + 1) > 1)
                {
                    btnDepto.Location = new System.Drawing.Point(intLinha, intColuna);
                }
                else
                {
                    btnDepto.Location = new System.Drawing.Point(intLinha, intColuna);
                }
                btnDepto.Click += new EventHandler(this.btnDepto_Click);
                pnlDepartamentos.Controls.Add(btnDepto);

                intColuna = intColuna + 61;
                if (intColunas == 2)
                {
                    intColunas = 0;
                    intColuna = 3;
                    intLinha = intLinha + 137;
                }

                //intLinha = intLinha = 71;

            }
        }
        //Quando selecionar o departamento
        private void btnDepto_Click(object sender, EventArgs e)
        {
            Button dynamicButton = (sender as Button);
            intCorBotao = int.Parse(dynamicButton.Name.Substring(dynamicButton.Name.Length - 2, 2));
            Produto prod = new Produto();
            DataTable dtProd = prod.Produtos(dynamicButton.Tag.ToString(), true);

            txtPesquisa.Text = "";
            lblFracionamento.Text = dynamicButton.Text;

            if (Depto.arrDepartamentos[intCorBotao, 2].ToString().Equals("0"))
            {
                btnAtivarMultiplos.Visible = false;

                btnAtivarMultiplos.Text = "Ativar Multiplos";
                btnConfirmaFracionamento.Visible = false;
                btnCancelaFracionamento.Visible = false;
                Program.FracionamentoAtivo = false;
            }
            else
            {
                QtdeMaximaFracao = Program.strToInt(Depto.arrDepartamentos[intCorBotao, 2].ToString());
                btnAtivarMultiplos.Visible = true;
                btnAtivarMultiplos.Text = "Ativar Multiplos";
                btnAtivarMultiplos.BackColor = System.Drawing.Color.LightGray;
                Program.FracionamentoAtivo = false;
                Program.QtdeFracionada = 0;
            }

            LimpaBotoes();

            if (dtProd.Rows.Count > 0)
            {
                intPaginaProdutos = 1;
                GerarBotoesProdutos(dtProd, intCorBotao);
            }
        }
        //Quando clicar no botão de produtos
        private void btnDynamicProdutos_Click(object sender, EventArgs e)
        {
            string strLabel = "";
            double dblQtde = 0;
            int intRows = 0;
            int UltimoID = 0;
            bool Inserir = true;

            Button dynamicButton = (sender as Button);
            Program.pro = new Produto(dynamicButton.Tag.ToString());

            if (Program.FracionamentoAtivo)
            {
                //Se o backcolor for Branco, é sinal que foi anteriormente incluido, nesta situação, será removido o item 
                //do DataTable dtItensFracoes e voltara o botão para cor normal
                if (dynamicButton.BackColor == System.Drawing.Color.White)
                {
                    DataRow[] rowItem;
                    rowItem = Program.ped.PedidoItens.dtItensFracoes.Select("PLU = '" + Program.pro.PLU + "'");
                    foreach (DataRow row in rowItem)
                    {
                        row.Delete();
                    }
                    Program.QtdeFracionada--;
                    Inserir = false;
                    dynamicButton.BackColor = Color.FromArgb(Global.arrCores[intCorBotao , 0], Global.arrCores[intCorBotao, 1], Global.arrCores[intCorBotao, 2]);
                    dynamicButton.Font = new Font(dynamicButton.Font, FontStyle.Regular);
                }

                if (Inserir)
                {
                    //Checa se o FRACIONAMENTO já atingiu a qtde máxima permitida
                    if (Program.QtdeFracionada >= QtdeMaximaFracao)
                    {
                        MessageBox.Show("Quantidade máxima de FRACIONAMENTO foi atingido.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    //Insere item no DATATABLE fracoes
                    if (!Program.ped.PedidoItens.addItemTela2Fracoes(Program.pro.PLU, 1))
                    {
                        MessageBox.Show("Erro ao tentar incluir o produto FRACIONADO no DataTable.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    else
                    {
                        Program.QtdeFracionada++;
                        dynamicButton.Font = new Font(dynamicButton.Font, FontStyle.Bold);
                        dynamicButton.BackColor = System.Drawing.Color.White;
                    }
                }
                //Altera a descrição para determinar qual FRACAO está após o clique.
                switch (Program.QtdeFracionada)
                {
                    case 0:
                        lblFracionamento.Text = Program.pro.Departamento;
                        break;
                    case 1:
                        lblFracionamento.Text = "1 " + Program.pro.Departamento;
                        break;
                    case 2:
                        lblFracionamento.Text = "2 1/2 " + Program.pro.Departamento;
                        break;
                    case 3:
                        lblFracionamento.Text = "3 1/3 " + Program.pro.Departamento;
                        break;
                    case 4:
                        lblFracionamento.Text = "4 1/4 " + Program.pro.Departamento;
                        break;
                    case 5:
                        lblFracionamento.Text = "5 1/5 " + Program.pro.Departamento;
                        break;

                }
            }
            else
            {
                //Guarda o número de linhas contidas no GridView
                intRows = gridThis.Rows.Count;
                //Pega o último ID do pedido
                Program.pedidoUltimoID++;
                //Grava o ultimo ID 
                Program.pro.ID = Program.pedidoUltimoID;
                //Insere o item no DataTable 
                if (!Program.ped.PedidoItens.addItemTela2(Program.pro.PLU, 1, 1, Program.pro.PrecoUnitario, Program.pro.PrecoUnitario, Program.pro.ID, "", 1, 0, Program.pro.Descricao))
                {
                    MessageBox.Show("Erro ao tentar incluir o produto.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                gridThis.Rows.Add(
                    Program.pro.PLU, //PLU
                    Program.pro.Descricao, //Descrição 
                    1, //Qtde
                    Program.pro.PrecoUnitario, //Preço Unitario 
                    imgThis.Images[1], //Index da Imagem de Cancelamento
                    imgThis.Images[0], //Index da Imagem de Adicionar Observação
                    Program.pro.ID, //ID
                    Program.pro.ID.ToString().Trim().PadLeft(3, '0') + "999", //Sequencia
                    "", //PLU do Item que carregou a observação
                    "" //ID de Sequencia do Tipo de Pizza
                    );

                //gridThis.Rows[intRows].DefaultCellStyle.BackColor = dynamicButton.BackColor;
                gridThis.Rows[intRows].Height = 40;

                gridThis.Sort(gridThis.Columns[7], ListSortDirection.Descending);
                gridThis.ClearSelection();
                if (Program.pro != null)
                {
                    strLabel = "lbl" + dynamicButton.Name.ToString().Substring(dynamicButton.Name.Length - 2, 2);
                    for (int i = 0; i <= pnlProdutos.Controls.Count - 1; i++)
                    {
                        if (pnlProdutos.Controls[i].Name == strLabel)
                        {
                            dblQtde = Double.Parse(pnlProdutos.Controls[i].Text.ToString().Substring(1, 2));
                            dblQtde++;
                            pnlProdutos.Controls[i].Text = "x" + dblQtde.ToString().PadLeft(2, '0');
                            //Alterado para não apresenta a quantidade
                            pnlProdutos.Controls[i].Visible = false;
                            break;
                        }
                    }

                }
                CalculaPedido();
            }
        }

        //Função para Inserir informações na Grid
        private void InsereItensFracao()
        {
            string strLabel = "";
            double dblQtde = 0;
            int intRows = 0;
            int UltimoID = 0;
            string DescricaoProduto = "";


            foreach (DataRow rowF in Program.ped.PedidoItens.dtItensFracoes.Rows)
            {
                intRows = gridThis.Rows.Count;

                Program.pedidoUltimoID++;

                Program.pro = new Produto(rowF[0].ToString());
                Program.pro.ID = Program.pedidoUltimoID;

                dblQtde = Double.Parse((Double.Parse(rowF[1].ToString()) / Program.QtdeFracionada).ToString("N4"));
                switch (dblQtde)
                {
                    case 0.5:
                        DescricaoProduto = "1/2 " + Program.pro.Descricao.Trim();
                        break;
                    case 0.3333:
                        DescricaoProduto = "1/3 " + Program.pro.Descricao.Trim();
                        break;
                    case 0.25:
                        DescricaoProduto = "1/4 " + Program.pro.Descricao.Trim();
                        break;
                }

                if (!Program.ped.PedidoItens.addItemTela2(Program.pro.PLU, dblQtde, 1, Program.pro.PrecoUnitario, Double.Parse((dblQtde * Program.pro.PrecoUnitario).ToString("N2"))  , Program.pro.ID, "", Program.ped.IDFracao, 0, DescricaoProduto, Program.pro.Departamento))
                {
                    MessageBox.Show("Erro ao tentar incluir o produto.", "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                gridThis.Rows.Add(
                    Program.pro.PLU, //PLU
                    DescricaoProduto, //Descrição 
                    1, //Qtde
                    Double.Parse((Program.pro.PrecoUnitario * dblQtde).ToString("N2")), //Preço Unitario 
                    imgThis.Images[1], //Index da Imagem de Cancelamento
                    imgThis.Images[0], //Index da Imagem de Adicionar Observação
                    Program.pro.ID, //ID
                    Program.pro.ID.ToString().Trim().PadLeft(3, '0') + "999", //Sequencia
                    "", //PLU do Item que carregou a observação
                    Program.ped.IDFracao.ToString() //ID de Sequencia do Tipo de Pizza
                    );

                //gridThis.Rows[intRows].DefaultCellStyle.BackColor = dynamicButton.BackColor;
                gridThis.Rows[intRows].Height = 40;

                gridThis.Sort(gridThis.Columns[7], ListSortDirection.Descending);
                gridThis.ClearSelection();
            }

            CalculaPedido();
        }

        private void txtPesquisa_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                Produto prod = new Produto();
                DataTable dtProd = prod.Produtos(txtPesquisa.Text, false);
                if (dtProd.Rows.Count > 0)
                {
                    GerarBotoesProdutos(dtProd, 1);
                }
            }
        }

        private void LimpaBotoes()
        {
            //this.Close();
            int j = 0;
            while (pnlProdutos.Controls.Count > 0)
            {
                j = pnlProdutos.Controls.Count - 1;
                pnlProdutos.Controls[j].Dispose();
            }
        }
        private void CalculaPedido()
        {
            Double dblTotalPedido = 0;
            Double dblTotalLinha = 0;
            foreach (DataGridViewRow row in gridThis.Rows)
            {
                dblTotalLinha = Funcoes.strToDouble(row.Cells[3].Value.ToString());
                if (dblTotalLinha > 0)
                {
                    dblTotalPedido = dblTotalPedido + dblTotalLinha;
                }
            }
            dblTotalPedido += Program.ped.txentrega;
            totalPedidoThis.Text = dblTotalPedido.ToString("N2");
            Program.ped.total = dblTotalPedido;
        }
        //Ativar ou desativar o modo de inclusão
        private void btnAtivarMultiplos_Click(object sender, EventArgs e)
        {
            if (Program.FracionamentoAtivo)
            {
                btnAtivarMultiplos.Text = "Ativar Multiplos";
                lblFracionamento.Visible = false;
                btnAtivarMultiplos.BackColor = System.Drawing.Color.LightGray;
                btnConfirmaFracionamento.Visible = false;
                btnCancelaFracionamento.Visible = false;
                Program.FracionamentoAtivo = false;
                pnlDepartamentos.Enabled = true;
            }
            else
            {
                //Controlar o número da ID da Fração
                Program.ped.IDFracao++;

                btnAtivarMultiplos.Text = "Desativar Multiplos";
                lblFracionamento.Visible = true;
                btnAtivarMultiplos.BackColor = System.Drawing.Color.Red;
                btnConfirmaFracionamento.Visible = true;
                btnCancelaFracionamento.Visible = true;
                Program.QtdeFracionada = 0;
                Program.FracionamentoAtivo = true;
                pnlDepartamentos.Enabled = false;
            }
        }
        //Cancela inclusão de  itens fracionados
        private void btnCancelaFracionamento_Click(object sender, EventArgs e)
        {
            btnAtivarMultiplos.Text = "Ativar Multiplos";
            btnAtivarMultiplos.BackColor = System.Drawing.Color.LightGray;
            btnAtivarMultiplos.Visible = true;
            btnConfirmaFracionamento.Visible = false;
            btnCancelaFracionamento.Visible = false;
            lblFracionamento.Visible = false;
            Program.FracionamentoAtivo = false;
            pnlDepartamentos.Enabled = true;
            Program.QtdeFracionada = 0;

            //Se existe algum item selecionado, o ssitema limpa a informação
            if (Program.ped.PedidoItens != null)
            {
                Program.ped.PedidoItens.dtItensFracoes.Rows.Clear();
            }

            for (int i = 0; i <= pnlProdutos.Controls.Count - 1; i++)
            {
                if (pnlProdutos.Controls[i].Name.Substring(0,3).Equals("btn") || pnlProdutos.Controls[i].Name.Substring(0, 5).Equals("lblPr"))
                {
                    pnlProdutos.Controls[i].Font = new Font(pnlProdutos.Controls[i].Font, FontStyle.Regular);
                    pnlProdutos.Controls[i].BackColor = Color.FromArgb(Global.arrCores[intCorBotao, 0], Global.arrCores[intCorBotao, 1], Global.arrCores[intCorBotao, 2]);
                }
            }
        }

        private void btnConfirmaFracionamento_Click(object sender, EventArgs e)
        {
            InsereItensFracao();
            btnCancelaFracionamento.PerformClick();
        }
    }
}
