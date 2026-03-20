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
using System.IO;
using SoldiDelivery.dao;

namespace SoldiDelivery
{
    public partial class frmDelivery : Form
    {
        private Boolean bolFormularioCarregado = false;
        frmPedidoTela2 fPed2;
        frmPedidoItemObservacao fPedItemObs;
        frmCliente fCliente;
        private int intRowsCount = 0;
        string sql = "";
        bool recuperaPedido = false;

        public frmDelivery(bool RecuperaPedido = false)
        {
            InitializeComponent();
            fPed2 = new frmPedidoTela2(dgvItens, imageList1, lblTotalPedido);
            recuperaPedido = RecuperaPedido;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDelivery_Load(object sender, EventArgs e)
        {
            lblDados.Text = "Bratter e Bocco (11)5078-6121 | SOLDI Delivery. Versão: " + Application.ProductVersion.ToString() + " | " +
                DateTime.Now.ToString("dd/MM/yyyy") + " Operador: " + Program.user.nome + " | Movimento: " + Program.IDMovimento.ToString();
            lblDados.Font = new Font("Century Gothic", 9, FontStyle.Bold);

            string strDataHora = "";
            this.WindowState = FormWindowState.Maximized;
            bolFormularioCarregado = true;
            intRowsCount = dgvItens.Rows.Count;

            //Rotina para recuperação do pedido.
            if (recuperaPedido)
            {
                RecuperarPedido();
                dtpEmissao.Value = Program.ped.data_Cadastro;
                dtpEntrega.Value = Program.ped.data_Entrega;
                lblCliente.Text = Program.cli.Nome;
                lblEnderecoEntrega.Text = "";
                rdbEntrega.Checked = Program.ped.entrega;
                lblNumeroPedido.Text = "Número Pedido: " + Program.ped.pedido.ToString();
                txtTxEntrega.Text = Program.ped.txentrega.ToString("N2");

                btnNovo.Text = "Finaliza";
                btnNovo.Image = imageList1.Images[2];
                btnPgto.Enabled = true;
                btnObservacao.Enabled = true;

                if (Program.ped.entrega)
                {
                    rdbBalcao.Checked = false;
                    rdbEntrega.Checked = true;
                    dtpEntrega.Enabled = true;
                    txtTxEntrega.Enabled = true;
                }
                else
                {
                    rdbBalcao.Checked = true;
                    rdbEntrega.Checked = false;
                    dtpEntrega.Enabled = false;
                }
            }
            else
            {
                //lblDados.Text = DateTime.Now.ToString("dd/MM/yyyy") + " Operador: JAILSON | Movimento: 99 | Soldi Delivery Versâo: 1.0.2 - Bratter e Bocco";

                dtpEntrega.Value = DateTime.Now;
                dtpEmissao.Value = DateTime.Now.Date;

                if (Global.EntregaComoPadrao)
                {
                    rdbBalcao.Checked = false;
                    rdbEntrega.Checked = true;
                    dtpEntrega.Enabled = true;
                }
                else
                {
                    rdbBalcao.Checked = true;
                    rdbEntrega.Checked = false;
                    dtpEntrega.Enabled = false;
                }
            }
            fPed2.Location = pnlDinamico.Location;
            fPed2.Size = pnlDinamico.Size;
            fPed2.StartPosition = FormStartPosition.Manual;
            fPed2.MdiParent = this;
            fPed2.Show();
            if (recuperaPedido)
            {
                fPed2.Enabled = true;
            }
            else
            {
                fPed2.Enabled = false;
            }

        }

        private void abrirFormularioItens()
        {
            fPed2.Location = pnlDinamico.Location;
            fPed2.Size = pnlDinamico.Size;
            fPed2.StartPosition = FormStartPosition.Manual;
            fPed2.MdiParent = this;
            fPed2.Show();

        }

        private void tmrAjustarControles_Tick(object sender, EventArgs e)
        {
            if ((Application.OpenForms.OfType<frmPedidoTela2>().Count() > 0))
            {
                if (bolFormularioCarregado)
                {
                    fPed2.Size = pnlDinamico.Size;
                    bolFormularioCarregado = false;
                    tmrAjustarControles.Enabled = false;
                }
            }
        }

        private void dgvItens_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string strObservacao = "";
            int intLinhaControleIni = 0;
            int intLinhaControleFim = 0;
            string strPLU = "";
            string strPLUObs = "";
            int intID = 0;
            try
            {
                if (e.ColumnIndex == 4 && e.RowIndex >= 0)
                {
                    //PLU não está vazio e qtde é igual a zero ou vazio
                    if (dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && Funcoes.strToDouble(dgvItens.Rows[e.RowIndex].Cells[2].Value.ToString()) <= 0)
                    {
                        strObservacao = dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString();
                        if (strObservacao.Substring(0, 1).Equals(" "))
                        {
                            MessageBox.Show("Para excluir este tipo de observação, deverá excluir o produto principal", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvItens.ClearSelection();
                            return;
                        }
                        strObservacao = strObservacao.Substring(7, strObservacao.Length - 7);
                        if (true) //Program.Comanda.F_CancelaObservacaoItem(dgvItens.Rows[e.RowIndex].Cells[8].Value.ToString(), int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString()), strObservacao))
                        {
                            dgvItens.Rows.Remove(dgvItens.CurrentRow);
                            dgvItens.Refresh();

                        }
                    }
                    //Existe PLU e tipo pizza está vazio
                    else if (!dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && dgvItens.Rows[e.RowIndex].Cells[9].Value.ToString().Equals(""))
                    {
                        strPLU = dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString();

                        intID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());
                        //Program.ProdutoAtivo = new ProdutoAtivo(strPLU, intID);

                        //Checa se não trata-se de um produto do tipo PIZZA
                        if (dgvItens.Rows[e.RowIndex].Cells[9].Value.ToString().Equals(""))
                        {
                            DataRow[] rowItem;
                            if (dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && Funcoes.strToDouble(dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString()) > 0)
                            {
                                Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[8].Value.ToString());
                                Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());

                                sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString() + " AMD Obs = '" + dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Replace("COM >> ", "").Replace("SEM >> ", "").Trim() + "'";
                                rowItem = Program.ped.PedidoItens.dtItensObs.Select(sql);

                                foreach (DataRow row in rowItem)
                                {
                                    row.Delete();
                                }
                            }
                            else
                            {
                                Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString());
                                Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());
                                //Exclusão de registros nos DATATABLE´S DtItens e DtItensObs
                                //DtItens
                                sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString();
                                rowItem = Program.ped.PedidoItens.dtItens.Select(sql);
                                foreach (DataRow row in rowItem)
                                {
                                    row.Delete();
                                }
                                rowItem = null;
                                sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString();
                                rowItem = Program.ped.PedidoItens.dtItensObs.Select(sql);
                                foreach (DataRow row in rowItem)
                                {
                                    row.Delete();
                                }

                            }

                            if ((e.RowIndex + 1) == dgvItens.Rows.Count)
                            {
                                dgvItens.Rows.Remove(dgvItens.CurrentRow);
                                dgvItens.Refresh();
                            }
                            else
                            {
                                if (dgvItens.Rows[e.RowIndex + 1].Cells[0].Value.ToString().Equals(""))
                                {
                                    intLinhaControleIni = e.RowIndex;
                                    intLinhaControleFim = e.RowIndex;
                                    while (strPLUObs.Equals(""))
                                    {
                                        intLinhaControleFim++;
                                        if (intLinhaControleFim >= dgvItens.Rows.Count)
                                        {
                                            break;
                                        }
                                        strPLUObs = dgvItens.Rows[intLinhaControleFim].Cells[0].Value.ToString();
                                    }
                                    intLinhaControleFim--;
                                    for (int i = intLinhaControleFim; i >= intLinhaControleIni; i--)
                                    {
                                        dgvItens.Rows.Remove(dgvItens.Rows[i]);
                                    }
                                    dgvItens.Refresh();
                                    dgvItens.ClearSelection();
                                }
                                else
                                {
                                    dgvItens.Rows.Remove(dgvItens.Rows[e.RowIndex]);
                                    dgvItens.Refresh();
                                    dgvItens.ClearSelection();
                                }
                            }
                        }
                    }
                    //Trata-se de uma observação. PLU vazio
                    else if (dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && !dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Equals(""))
                    {
                        DataRow[] rowItem;
                        if (dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && !dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Equals(""))
                        {
                            rowItem = null;
                            Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[8].Value.ToString());
                            Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());

                            sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString() + " AND Obs = '" + dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Replace("COM >> ", "").Replace("SEM >> ", "").Trim() + "'";
                            rowItem = Program.ped.PedidoItens.dtItensObs.Select(sql);

                            foreach (DataRow row in rowItem)
                            {
                                row.Delete();
                            }
                            dgvItens.Rows.Remove(dgvItens.CurrentRow);
                            //***CancelaItens(dgvItens.Rows[e.RowIndex].Cells[9].Value.ToString(), true);
                        }
                    }
                    //Trata-se de um produto vendido por fração.
                    else if ((!dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && Program.strToInt(dgvItens.Rows[e.RowIndex].Cells[9].Value.ToString()) > 0))
                    {
                        intID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[9].Value.ToString());
                        DataRow[] rowItem;
                        rowItem = Program.ped.PedidoItens.dtItens.Select("Tipo = " + intID.ToString());
                        foreach (DataRow row in rowItem)
                        {
                            DataRow[] rowItemObs = Program.ped.PedidoItens.dtItensObs.Select("PLU = '" + row[2].ToString() + "' AND Id = " + row[7].ToString());
                            foreach (DataRow rowObs in rowItemObs)
                            {
                                rowObs.Delete(); //Deleta a observação do item
                            }
                            row.Delete(); //Deleta o Item
                        }

                        //Faz um laço invertido, assim, faço da ultima l
                        for (int z = (dgvItens.Rows.Count - 1); z >= 0; z--)
                        {
                            if (dgvItens.Rows[z].Cells[9].Value.ToString() == intID.ToString())
                            {
                                dgvItens.Rows.Remove(dgvItens.Rows[z]);
                            }
                        }
                    }
                    dgvItens.Refresh();
                    dgvItens.ClearSelection();
                    CalculaPedido();
                    //MessageBox.Show(e.RowIndex.ToString());              
                    //MessageBox.Show("Clique DELETAR");
                }
                else if (e.ColumnIndex == 5 && e.RowIndex >= 0 && !dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals(""))
                {
                    tmrAjustarControles.Enabled = true;

                    Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString());
                    Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());
                    //Program.intTela = 1;

                    frmPedidoItemObservacao frmObs = new frmPedidoItemObservacao(dgvItens, imageList2, pnlDinamico.Size);
                    frmObs.Location = pnlDinamico.Location;
                    frmObs.Size = pnlDinamico.Size;
                    frmObs.StartPosition = FormStartPosition.Manual;
                    //frmObs.MdiParent = this;

                    frmObs.ShowDialog();

                    //Limpa a grid antes de incluir
                    for (int i = dgvItens.Rows.Count - 1; i >= 0; i--)
                    {
                        if (dgvItens.Rows[i].Cells[0].Value.ToString().Equals("") &&
                            Program.strToInt(dgvItens.Rows[i].Cells[6].Value.ToString()) == Program.pro.ID &&
                            dgvItens.Rows[i].Cells[7].Value.ToString() == Program.pro.ID.ToString().Trim().PadLeft(3, '0') + "097" &&
                            dgvItens.Rows[i].Cells[8].Value.ToString() == Program.pro.PLU)
                        {
                            dgvItens.Rows.Remove(dgvItens.Rows[i]);
                        }
                    }

                    dgvItens.ClearSelection();

                    if (Program.ped.PedidoItens.dtItensObs != null)
                    {
                        string expression = "PLU = '" + Program.pro.PLU + "' AND ID = " + Program.pro.ID.ToString();
                        DataRow[] rowFiltradas = Program.ped.PedidoItens.dtItensObs.Select(expression);

                        foreach (DataRow row in rowFiltradas)
                        {
                            //Checa qual é o modificador
                            if (row[5].Equals("C"))
                            {
                                strObservacao = "COM >> " + row[4].ToString();
                            }
                            else
                            {
                                strObservacao = "SEM >> " + row[4].ToString();
                            }
                            //Insere na Grid
                            insereGridObs(strObservacao, int.Parse(row[3].ToString()), 97, row[8].ToString(), Double.Parse(row[9].ToString()), Double.Parse(row[10].ToString()));
                            //Insere no DB
                            //Program.Comanda.F_InsereItensComandaObs(row[4].ToString(), row[5].ToString());
                        }
                    }

                    dgvItens.Sort(dgvItens.Columns[7], ListSortDirection.Descending);
                    dgvItens.ClearSelection();
                    CalculaPedido();
                }
                else if (e.ColumnIndex == 2 && e.RowIndex >= 0 && (!dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") || !dgvItens.Rows[e.RowIndex].Cells[2].Value.ToString().Equals("")))
                {
                    if (dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Substring(0, 3).Equals("1/2") ||
                        dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Substring(0, 3).Equals("1/3") ||
                        dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString().Substring(0, 3).Equals("1/4"))
                    {
                        return;
                    }

                    int x = Form.MousePosition.X;
                    int y = Form.MousePosition.Y;
                    Double dblQuantidade = 0;
                    Double dblPrecoObs = 0;

                    tmrAjustarControles.Enabled = true;
                    Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString());
                    Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());
                    dblQuantidade = Double.Parse(dgvItens.Rows[e.RowIndex].Cells[2].Value.ToString());
                    if (Funcoes.strToDouble(dgvItens.Rows[e.RowIndex].Cells[3].Value.ToString()) > 0)
                    {
                        dblPrecoObs = Funcoes.strToDouble(dgvItens.Rows[e.RowIndex].Cells[3].Value.ToString());
                    }

                    frmProdutoQuantidade fProdQ = new frmProdutoQuantidade(dblQuantidade);
                    fProdQ.StartPosition = FormStartPosition.Manual;
                    fProdQ.Location = new Point(x, y);
                    fProdQ.ShowDialog();
                    dblQuantidade = fProdQ.dblNovaQuantidade;

                    if (dblQuantidade > 0 && !dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals(""))
                    {
                        dgvItens.Rows[e.RowIndex].Cells[2].Value = dblQuantidade;
                        dgvItens.Rows[e.RowIndex].Cells[3].Value = Double.Parse((dblQuantidade * Program.pro.PrecoUnitario).ToString("N2"));
                    }
                    else if (dblQuantidade > 0 && dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && dblPrecoObs > 0)
                    {
                        dgvItens.Rows[e.RowIndex].Cells[2].Value = dblQuantidade;
                        dgvItens.Rows[e.RowIndex].Cells[3].Value = Double.Parse((dblQuantidade * dblPrecoObs).ToString("N2"));
                    }
                    dgvItens.ClearSelection();
                    CalculaPedido();

                    //Alterar valores do DATATABLE´S dtItens e dtItensObs
                    //dtItens
                    if (!dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals(""))
                    {
                        sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString();
                        DataRow[] rowItem = Program.ped.PedidoItens.dtItens.Select(sql);
                        foreach (DataRow row in rowItem)
                        {
                            row[3] = dblQuantidade;
                            row[6] = Double.Parse((dblQuantidade * Program.pro.PrecoUnitario).ToString("N2"));
                        }
                    }
                    //dtItensObs
                    if (dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Equals("") && Funcoes.strToDouble(dgvItens.Rows[e.RowIndex].Cells[2].Value.ToString()) > 0)
                    {
                        Program.pro = new Produto(dgvItens.Rows[e.RowIndex].Cells[8].Value.ToString());
                        Program.pro.ID = int.Parse(dgvItens.Rows[e.RowIndex].Cells[6].Value.ToString());

                        sql = "Plu = '" + Program.pro.PLU + "' AND Id = " + Program.pro.ID.ToString() + " AND Obs = '" + dgvItens.Rows[e.RowIndex].Cells[0].Value.ToString().Replace("COM >> ", "").Replace("SEM >> ", "").Trim() + "'";
                        DataRow[] rowItem = Program.ped.PedidoItens.dtItensObs.Select(sql);
                        foreach (DataRow row in rowItem)
                        {
                            row[9] = dblQuantidade;
                        }
                    }
                }
                else
                {
                    return;
                }
            }
            catch (Exception E)
            {
                MessageBox.Show("Erro: " + E.Message);
            }
        }

        private void brtnNovo_Click(object sender, EventArgs e)
        {
            if (btnNovo.Text == "Novo")
            {

                dtpEntrega.Value = DateTime.Now;
                dtpEmissao.Value = DateTime.Now.Date;

                if (Global.EntregaComoPadrao)
                {
                    rdbBalcao.Checked = false;
                    rdbEntrega.Checked = true;
                    dtpEntrega.Enabled = true;
                }
                else
                {
                    rdbBalcao.Checked = true;
                    rdbEntrega.Checked = false;
                    dtpEntrega.Enabled = false;
                }

                //Program.ped = new Pedido();
                Program.cli = new Cliente();
                Program.cli.Codigo = "";
                Program.ped = new Pedido();
                if (Program.cli != null && !Program.cli.Codigo.Equals(""))
                {
                    Program.ped.NovoPedido(Program.cli.Codigo, Program.user.nome, Program.user.codigo, Program.IDMovimento);
                }
                else
                {
                    if (rdbEntrega.Checked == true)
                    {
                        if (Program.cli.Codigo.Equals(""))
                        {
                            fCliente = new frmCliente(pnlDinamico.Size, imageList2, lblEnderecoEntrega);
                            fCliente.Location = pnlDinamico.Location;
                            fCliente.Size = pnlDinamico.Size;
                            fCliente.StartPosition = FormStartPosition.Manual;

                            fCliente.ShowDialog();
                            if (!fCliente.ClienteSelecionado)
                            {
                                MessageBox.Show("É necessário selecionar um cliente.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            lblCliente.Text = Program.cli.Nome;
                            Program.ped.NovoPedido(Program.cli.Codigo, Program.user.nome, Program.user.codigo, Program.IDMovimento);
                        }
                    }
                    else
                    {
                        Program.ped.NovoPedido(Global.ClientePadrao.ToString(), Program.user.nome, Program.user.codigo, Program.IDMovimento);
                    }
                }
                lblNumeroPedido.Text = "Número Pedido: " + Program.ped.pedido.ToString();
                txtTxEntrega.Text = Program.ped.txentrega.ToString("N2");

                if (rdbBalcao.Checked == true)
                {
                    Program.ped.entrega = false;
                    txtTxEntrega.Enabled = false;
                }
                else
                {
                    Program.ped.entrega = true;
                    txtTxEntrega.Enabled = true;
                }
                CalculaPedido();
                btnNovo.Text = "Finaliza";
                btnNovo.Image = imageList1.Images[2];
                btnPgto.Enabled = true;
                //btnObservacao.Enabled = true;
                fPed2.Enabled = true;
                fPed2.Focus();
            }
            else if (btnNovo.Text == "Finaliza")
            {
                btnPgto.PerformClick();
            }

        }

        private void btnCliente_Click(object sender, EventArgs e)
        {
            frmCliente fCli = new frmCliente(pnlDinamico.Size, imageList2, lblEnderecoEntrega);
            fCli.Location = pnlDinamico.Location;
            fCli.Size = pnlDinamico.Size;
            fCli.StartPosition = FormStartPosition.Manual;
            //frmObs.MdiParent = this;

            fCli.ShowDialog();
            if (fCli.ClienteSelecionado)
            {
                if (Program.ped != null)
                {
                    lblCliente.Text = Program.cli.Nome;
                    Program.ped.txentrega = Program.cli.TaxaEntrega;
                    txtTxEntrega.Text = Program.ped.txentrega.ToString("N2");
                    Program.ped.cliente_Fornec = Program.cli.Codigo;
                    CalculaPedido();
                }
                btnNovo.Focus();
            }
        }

        private void insereGridObs(string strObservacao, int intID, int intIDSeq, string PLUAD = "", Double qtdePLUAD = 0, Double precoPLUAD = 0)
        {
            int intRows = dgvItens.Rows.Count;
            string TipoPizza = "";
            DataRow[] rowItem = Program.ped.PedidoItens.dtItens.Select("Id = " + intID.ToString());
            foreach (DataRow row in rowItem)
            {
                TipoPizza = row[9].ToString();
            }

            if (qtdePLUAD > 0)
            {
                dgvItens.Rows.Add("", strObservacao, qtdePLUAD, Double.Parse((qtdePLUAD * precoPLUAD).ToString("N2")), imageList3.Images[0], imageList3.Images[1], intID, intID.ToString().Trim().PadLeft(3, '0') + intIDSeq.ToString().Trim().PadLeft(3, '0'), Program.pro.PLU, TipoPizza);
                dgvItens.Rows[intRows].Cells[2].Style.ForeColor = System.Drawing.Color.Red;
                dgvItens.Rows[intRows].Cells[3].Style.ForeColor = System.Drawing.Color.Red;
            }
            else
            {
                dgvItens.Rows.Add("", strObservacao, 1, Double.Parse("0"), imageList3.Images[0], imageList3.Images[1], intID, intID.ToString().Trim().PadLeft(3, '0') + intIDSeq.ToString().Trim().PadLeft(3, '0'), Program.pro.PLU, TipoPizza);
                dgvItens.Rows[intRows].Cells[2].Style.ForeColor = System.Drawing.Color.White;
                dgvItens.Rows[intRows].Cells[3].Style.ForeColor = System.Drawing.Color.White;
            }
            dgvItens.Rows[intRows].Height = 25;
            dgvItens.Rows[intRows].DefaultCellStyle.Font = new Font(this.Font, FontStyle.Bold);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja cancelar TODO O PEDIDO?", "Cancelamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaObjetos();
            }
        }

        private void LimpaObjetos()
        {
            Program.ped = null;
            Program.pro = null;
            Program.cli = null;
            Program.pedidoUltimoID = 0;
            fPed2.Enabled = false;
            dgvItens.Rows.Clear();
            btnNovo.Text = "Novo";
            btnNovo.Image = imageList2.Images[1];
            lblCliente.Text = "";
            lblEnderecoEntrega.Text = "";
            lblNumeroPedido.Text = "Número Pedido:";
            lblTotalPedido.Text = "0,00";
            btnNovo.Focus();
        }

        private void CalculaPedido()
        {
            Double dblTotalPedido = 0;
            Double dblTotalLinha = 0;

            Program.ped.txentrega = Program.strToDouble(txtTxEntrega.Text);

            foreach (DataGridViewRow row in dgvItens.Rows)
            {
                dblTotalLinha = Funcoes.strToDouble(row.Cells[3].Value.ToString());
                if (dblTotalLinha > 0)
                {
                    dblTotalPedido = dblTotalPedido + dblTotalLinha;
                }
            }
            dblTotalPedido += +Program.ped.txentrega;
            Program.ped.total = dblTotalPedido;
            lblTotalPedido.Text = dblTotalPedido.ToString("N2");
        }

        private void frmDelivery_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                    if (btnNovo.Text.Equals("Finaliza"))
                    {
                        if (MessageBox.Show("Confirma fechamento do PEDIDO?", "Delivery", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        {
                            return;
                        }
                    }
                    btnNovo.PerformClick();
                    break;
                case Keys.F3:
                    btnCancelar.PerformClick();
                    break;
                case Keys.F4:
                    //btnObservacao.PerformClick();
                    break;
                case Keys.F5:
                    btnPgto.PerformClick();
                    break;
                case Keys.F6:
                    btnCliente.PerformClick();
                    break;
                case Keys.F7:
                    btnSair.PerformClick();
                    break;
            }
        }

        private void btnPgto_Click(object sender, EventArgs e)
        {
            if (Program.ped.total > 0 && Program.ped.PedidoItens.dtItens.Rows.Count > 0)
            {
                if (rdbEntrega.Checked == true)
                {
                    if (Program.cli == null)
                    {
                        fCliente = new frmCliente(pnlDinamico.Size, imageList2, lblEnderecoEntrega);
                        fCliente.Location = pnlDinamico.Location;
                        fCliente.Size = pnlDinamico.Size;
                        fCliente.StartPosition = FormStartPosition.Manual;

                        fCliente.ShowDialog();
                        if (!fCliente.ClienteSelecionado)
                        {
                            MessageBox.Show("É necessário selecionar um cliente.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                        lblCliente.Text = Program.cli.Nome;
                    }
                }
                else
                {
                    if (Program.ped.PedidoItens.dtItens.Rows.Count <= 0)
                    {
                        Program.cli = new Cliente(Global.ClientePadrao.ToString());
                        lblCliente.Text = Program.cli.Nome;
                    }
                }

                //Nova rotina para finalização do pedido
                if (!Program.ped.entrega)
                {
                    SoldiDelivery.Imagens.frmFinalizacaoPedido fFechamento = new SoldiDelivery.Imagens.frmFinalizacaoPedido();
                    fFechamento.StartPosition = FormStartPosition.CenterScreen;
                    fFechamento.ShowDialog();

                    if (fFechamento.tela == 1)
                    {
                        frmTransferencia fTransf = new frmTransferencia();
                        fTransf.ShowDialog();
                        if (Global.PedRecebido)
                        {
                            gerararquivo();
                            string[] arrRetorno = fTransf.strValor.Split('|');
                            string sqlAulixar = "UPDATE Pedido SET Status = 6, Obs = CONVERt(NVARCHAR(MAX), Obs) + 'Usuario Transf.:";
                            sqlAulixar += Program.user.nome + " - Comanda Destino:" + arrRetorno[1].ToString() + "' WHERE Pedido = " + Program.ped.pedido.ToString();
                            Conexao.executarSql(sqlAulixar);

                            LimpaObjetos();
                            btnNovo.PerformClick();

                        }

                        //Gera impressão dos pedidos


                    }
                    else if(fFechamento.tela == 2)
                    {
                        frmPagamento fPgto = new frmPagamento(imageList2, pnlDinamico.Size);
                        fPgto.Location = pnlDinamico.Location;
                        fPgto.Size = pnlDinamico.Size;
                        fPgto.StartPosition = FormStartPosition.Manual;
                        fPgto.ShowDialog();

                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    frmPagamento fPgto = new frmPagamento(imageList2, pnlDinamico.Size);
                    fPgto.Location = pnlDinamico.Location;
                    fPgto.Size = pnlDinamico.Size;
                    fPgto.StartPosition = FormStartPosition.Manual;

                    fPgto.ShowDialog();
                }

                if (Global.PedRecebido)
                {
                    LimpaObjetos();
                    if (recuperaPedido)
                    {
                        this.Close();
                    }
                    else
                    {
                        btnNovo.PerformClick();
                    }
                }
            }
            else
            {
                MessageBox.Show("Não existem itens lançados para este pedido.", "Pedido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }

        private void rdbEntrega_CheckedChanged(object sender, EventArgs e)
        {
            if (!recuperaPedido)
            {

                if (rdbBalcao.Checked == true)
                {
                    dtpEntrega.Enabled = false;
                    txtTxEntrega.Text = "0,00";
                    txtTxEntrega.Enabled = true;
                    dtpEntrega.Enabled = false;
                    if (Program.ped != null)
                    {
                        Program.ped.txentrega = 8;
                        Program.ped.entrega = false;
                    }
                }
                else
                {
                    //Program.ped.txentrega = 8;
                    txtTxEntrega.Text = "8,00";
                    dtpEntrega.Enabled = true;
                    if (btnNovo.Text.Equals("Finaliza"))
                    {
                        txtTxEntrega.Enabled = true;
                    }
                    if (Program.ped != null)
                    {
                        Program.ped.entrega = true;
                    }
                }
            }
        }

        private void btnObservacao_Click(object sender, EventArgs e)
        {
            //frmComanda fComanda = new frmComanda();
            //fComanda.ShowDialog();
            //if (Program.ped.NumeroCoomanda > 0)
            //{
            //    lblComanda.Text = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
            //}
        }

        private void dtpEntrega_ValueChanged(object sender, EventArgs e)
        {
            if (Program.ped != null)
            {
                Program.ped.data_Entrega = dtpEntrega.Value;
                Program.ped.hora_Fim = dtpEntrega.Value.ToString("HH:mm");
            }
        }

        //Função responsável por popular o DataGridView
        private void RecuperarPedido()
        {
            string strObservacao = "";
            string strDescricaoItem = "";
            double dblQtde = 0;

            //ID dos ITENS no pedido
            Program.pedidoUltimoID = 0;


            Program.ped.obs = "Pedido Original " + Program.ped.pedido + ". " + Program.ped.obs;
            Program.ped.pedido = Funcoes.sequencia("PEDIDO.PEDIDO");
            //Campos que devem assumir processo padrão.
            Program.ped.entregador = "";
            Program.ped.status = 4;
            Funcoes.salvaProximaSequencia("PEDIDO.PEDIDO");
            Program.ped.PedidoPagamentos.dtPgto.Rows.Clear();

            dgvItens.Rows.Clear();
            //Carrega os itens principais
            foreach (DataRow row in Program.ped.PedidoItens.dtItens.Rows)
            {
                //Valida o número do ID e atribui ao ULTIMOID
                if (Program.pedidoUltimoID < int.Parse(row["ID"].ToString()))
                {
                    Program.pedidoUltimoID = int.Parse(row["ID"].ToString());
                }

                dblQtde = Program.strToDouble(row[3].ToString());
                switch (dblQtde)
                {
                    case 0.5:
                        strDescricaoItem = "1/2 " + row[11].ToString();
                        break;
                    case 0.33:
                        strDescricaoItem = "1/3 " + row[11].ToString();
                        break;
                    case 0.25:
                        strDescricaoItem = "1/4 " + row[11].ToString();
                        break;
                    default:
                        strDescricaoItem = row[11].ToString();
                        break;
                }


                dgvItens.Rows.Add(row[2], strDescricaoItem, (row[9].Equals("") ? row[3] : "1"), row[6], imageList1.Images[1], imageList1.Images[0], row[7].ToString(), row[7].ToString().PadLeft(3, '0') + "999", "", "");
                dgvItens.Rows[dgvItens.Rows.Count - 1].Height = 40;
            }
            //Carrega as observações dos itens
            foreach (DataRow rowObs in Program.ped.PedidoItens.dtItensObs.Rows)
            {
                Program.pro = new Produto(rowObs[2].ToString());
                //Checa qual é o modificador
                if (rowObs[5].Equals("C"))
                {
                    strObservacao = "COM >> " + rowObs[4].ToString();
                }
                else
                {
                    strObservacao = "SEM >> " + rowObs[4].ToString();
                }
                //Insere na Grid
                insereGridObs(strObservacao, int.Parse(rowObs[3].ToString()), 97, rowObs[8].ToString(), Double.Parse(rowObs[9].ToString()), Double.Parse(rowObs[10].ToString()));
            }

            dgvItens.Sort(dgvItens.Columns[7], ListSortDirection.Descending);
            dgvItens.ClearSelection();
            CalculaPedido();
        }

        private void txtTxEntrega_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                try
                {
                    Program.ped.txentrega = Program.strToDouble(txtTxEntrega.Text);
                    txtTxEntrega.Text = Program.ped.txentrega.ToString("N2");
                    Program.cli.AtualizaTaxaEntrega(Program.ped.txentrega, Program.ped.EnderecoEntrega);
                    CalculaPedido();
                    fPed2.Focus();
                }
                catch
                {

                }
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {

            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //caso a entrada de dados seja . ou , o sistema assume ,
            else if (e.KeyChar == 46 || e.KeyChar == 44)
            {
                //Checa se já existe uma VIRGULA no textbox
                if (txtTxEntrega.Text.IndexOf(",", 0) > 0)
                {
                    e.Handled = true;
                }
                else
                {
                    e.KeyChar = (char)44;
                }
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }


        }

        private void rdbBalcao_Click(object sender, EventArgs e)
        {
            if (Program.ped != null)
            {
                if (rdbBalcao.Checked)
                {
                    Program.ped.txentrega = 0;
                    txtTxEntrega.Text = "0,00";
                    txtTxEntrega.Enabled = false;
                    //frmComanda fComanda = new frmComanda();
                    //fComanda.ShowDialog();
                    //if (Program.ped.NumeroCoomanda > 0)
                    //{
                    //    lblComanda.Text = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //    Program.ped.obs = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //}
                    //else
                    //{
                    //    lblComanda.Text = "";
                    //    Program.ped.obs = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //}

                }
                else
                {
                    Program.ped.txentrega = 8;
                    txtTxEntrega.Text = "8,00";
                    txtTxEntrega.Enabled = true;
                }
            }
            else
            {
                if (rdbBalcao.Checked)
                {
                    txtTxEntrega.Text = "0,00";
                    txtTxEntrega.Enabled = false;
                    //frmComanda fComanda = new frmComanda();
                    //fComanda.ShowDialog();
                    //if (Program.ped.NumeroCoomanda > 0)
                    //{
                    //    lblComanda.Text = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //    Program.ped.obs = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //}
                    //else
                    //{
                    //    lblComanda.Text = "";
                    //    Program.ped.obs = "Coomanda: " + Program.ped.NumeroCoomanda.ToString();
                    //}
                }
                else
                {
                    txtTxEntrega.Text = "8,00";
                    txtTxEntrega.Enabled = true;
                }
            }

        }

        private void txtTxEntrega_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtTxEntrega_Validating(object sender, CancelEventArgs e)
        {
            if (Program.ped != null)
            {
                Program.ped.txentrega = Program.strToDouble(txtTxEntrega.Text);
                if (Program.ped.EnderecoEntrega.Equals(""))
                {
                    Program.cli.AtualizaTaxaEntrega(Program.ped.txentrega);
                }
                else
                {
                    Program.cli.AtualizaTaxaEntrega(Program.ped.txentrega, Program.ped.EnderecoEntrega);
                }
                CalculaPedido();
            }
        }

        private void lblTotalPedido_TextChanged(object sender, EventArgs e)
        {
            label1.Text = (Funcoes.ConvertstrToDecimal(lblTotalPedido.Text.ToString().Replace(".", "")) - Funcoes.ConvertstrToDecimal(txtTxEntrega.Text.ToString().Replace(".", ""))).ToString("N2");
        }

        private void rdbBalcao_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gerararquivo(int via = 1)
        {
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            string documentoImpressoraCabecalho = "";
            string documentoImpressoraNumero = "";
            string documentoImpressoraResto = "";

            //Para uso na impressão da observação
            String strObservacao = Program.ped.obs;
            int intColuna = 0;
            string strCupom = "";

            string endereco = "";
            string impressora = "";
            string arquivo = "";

            //Program.ped.CarregarPedido(Program.ped.pedido);

            strCupom = "\r\n";
            strCupom += Program.filial.fantasia + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "         *** D E L I V E R Y ***" + "\r\n";
            }
            else
            {
                strCupom += "         ***   B A L C A O   ***" + "\r\n";
            }
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Atendente:" + Program.user.nome.ToString() + "   " + DateTime.Now.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            //strCupom += "P E D I D O: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            //Dados para aumento da fonte


            documentoImpressoraCabecalho = strCupom;

            string fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "1" + (char)29 + (char)33 + (char)1 + (char)2;
            strCupom += fonte;
            strCupom += "PEDIDO: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";

            documentoImpressoraNumero = "PEDIDO: " + Program.ped.pedido.ToString();


            fonte = "" + (char)29 + (char)33 + (char)0 + (char)27 + (char)97 + "0" + (char)10;
            strCupom += fonte;

            strCupom += "Data do Pedido:   " + Convert.ToDateTime(Program.ped.data_Cadastro).ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Agendado para: " + Program.ped.data_Entrega.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            //Imprimir dados do cliente.
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Dados de Entrega:" + "\r\n";
            if (Program.ped.entregador.Trim().Length > 0)
            {
                strCupom += "\r\n";
                strCupom += "Entregador: " + Program.ped.entregador + "\r\n";
                strCupom += "Cliente: " + Program.cli.Nome + "\r\n";
            }
            strCupom += "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "Nome..: " + Program.RemoverAcentos(Program.cli.Nome.Trim()) + "\r\n";
                if (!Program.ped.EnderecoEntrega.Equals(""))
                {
                    DataTable dtEndLocalEntrega = Program.cli.dtLocalEntrega(Program.ped.EnderecoEntrega);
                    if (dtEndLocalEntrega.Rows.Count > 0)
                    {
                        strCupom += "LOCAL.: " + Program.ped.EnderecoEntrega + "\r\n";
                        strCupom += "Ender.: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][0].ToString().Trim()) + ", " + dtEndLocalEntrega.Rows[0][1].ToString().Trim() + "\r\n";
                        strCupom += "Comp.:  " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][2].ToString().Trim()) + "\r\n";
                        strCupom += "Bairro: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][3].ToString().Trim()) + "\r\n";
                        strCupom += "Cidade: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][4].ToString().Trim()) + " CEP: " + dtEndLocalEntrega.Rows[0][6].ToString().Trim() + "\r\n";
                    }
                }
                else
                {
                    strCupom += "Ender.: " + Program.RemoverAcentos(Program.cli.Endereco.Trim()) + ", " + Program.cli.Nro.Trim() + "\r\n";
                    strCupom += "Comp.:  " + Program.RemoverAcentos(Program.cli.Complemento.Trim()) + "\r\n";
                    strCupom += "Bairro: " + Program.RemoverAcentos(Program.cli.Bairro.Trim()) + "\r\n";
                    strCupom += "Cidade: " + Program.RemoverAcentos(Program.cli.Cidade.Trim()) + " CEP: " + Program.cli.CEP.Trim() + "\r\n";
                }
                //Imprimir TODOS OS TELEFONES cadastrados
                strCupom += "Fone..: ";
                foreach (DataRow row in Program.cli.telefones.Rows)
                {
                    strCupom += " " + row[0].ToString();
                }
                strCupom += "\r\n";
            }
            strCupom += "-----------------------------------------" + "\r\n";

            strCupom += "OBSERVACOES:\r\n\r\n";
            strObservacao = Program.ped.obs;

            if (strObservacao.Trim().Length > 45)
            {
                try
                {
                    //Só altera a fonte se o pedido for resultado de uma alteração
                    if (Program.ped.obs.IndexOf("edido Original") > 0)
                    {
                        fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "0" + (char)29 + (char)33 + (char)1 + (char)2;
                        strCupom += fonte;
                    }

                    while (strObservacao.Trim().Length > 0)
                    {
                        strCupom += Program.RemoverAcentos(strObservacao.Trim().Substring(0, (strObservacao.Length > 46) ? 45 : strObservacao.Length - 1)) + "\r\n";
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
                catch (Exception e)
                {
                    strCupom += Program.RemoverAcentos(strObservacao.Trim()) + "\r\n";
                }
            }
            else
            {
                //Só altera a fonte se o pedido for resultado de uma alteração
                if (Program.ped.obs.IndexOf("edido Original") > 0)
                {
                    fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "0" + (char)29 + (char)33 + (char)1 + (char)2;
                    strCupom += fonte;
                }
                strCupom += Program.RemoverAcentos(strObservacao) + "\r\n";
            }
            //Checa se trata-se de um pedido criado a partir do cancelamento de outro.
            if (Program.ped.obs.IndexOf("edido Original") > 0)
            {
                fonte = "" + (char)29 + (char)33 + (char)0 + (char)27 + (char)97 + "0" + (char)10;
                strCupom += fonte;
            }
            strCupom = strCupom + "==========================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario   Total Item" + "\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";

            dblVTotal = 0;
            //Impressão dos itens

            string IDFracaoAtual = "";
            string IDFracaoAnt = "";
            string strLinhaProduto = "";
            int intQTdeProduto = 1;
            double dblVlrFracao = 0;
            string strImpressaoFracao = "";
            bool bolFracaoImpressa = true;

            for (int i = 0; i < Program.ped.PedidoItens.dtItens.Rows.Count; i++)
            {
                //strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                //Checa se o produto trata de um produto do TIPO VENDA EM FRAÇÃO (PIZZA, PORÇÃO)

                if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual && !IDFracaoAtual.Equals(""))
                {
                    strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                    strCupom += strLinhaProduto + strImpressaoFracao;
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                    strLinhaProduto = "";
                    strImpressaoFracao = "";
                    bolFracaoImpressa = true;
                    IDFracaoAtual = "";
                    dblVlrFracao = 0;
                }

                if (Program.strToInt(Program.ped.PedidoItens.dtItens.Rows[i][9].ToString()) > 99)
                {
                    bolFracaoImpressa = false;
                    if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual)
                    {
                        strLinhaProduto = Program.ped.PedidoItens.dtItens.Rows[i][12].ToString() + "\r\n";
                    }
                    IDFracaoAtual = Program.ped.PedidoItens.dtItens.Rows[i][9].ToString();
                    dblVlrFracao += Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());

                    strImpressaoFracao += "   ";
                    strImpressaoFracao += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sqlFracao = "";
                    sqlFracao = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObsF = Program.ped.PedidoItens.dtItensObs.Select(sqlFracao);
                    foreach (DataRow row in rowObsF)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }

                }
                else
                {
                    dblQtde = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][3].ToString());
                    strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                    dblVUnit = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][5].ToString());
                    strCupom += dblVUnit.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario

                    dblVTot = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());
                    strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

                    strCupom += Program.ped.PedidoItens.dtItens.Rows[i][2].ToString().PadLeft(6, '0') + " ";
                    strCupom += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sql = "";
                    sql = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObs = Program.ped.PedidoItens.dtItensObs.Select(sql);
                    foreach (DataRow row in rowObs)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                }
            }
            if (!bolFracaoImpressa)
            {
                strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                strCupom += strLinhaProduto + strImpressaoFracao;
                strCupom = strCupom + "------------------------------------------" + "\r\n";
                bolFracaoImpressa = true;
            }
            strCupom = strCupom + "Taxa de Entrega R$".PadLeft(30, ' ') + Program.ped.txentrega.ToString("N2").PadLeft(12, ' ') + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + Program.ped.total.ToString("N2").PadLeft(12, ' ') + "\r\n" + "\r\n";

            //Impressão dos pagamento
            foreach (DataRow row in Program.ped.PedidoPagamentos.dtPgto.Rows)
            {
                if (row[0].ToString() != null)
                {
                    strCupom += row[1].ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row[0].ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n";

                    dblVTotal += dblValor;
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


            documentoImpressoraResto = strCupom;


            endereco = Global.PastaDeArquivo;
            arquivo = endereco + "\\Pedido" + Program.ped.pedido.ToString().PadLeft(6, '0').Trim() + ".TXT";

            if (via == 2)
            {
                impressora = Global.Impressora2;
            }
            else
            {
                impressora = Global.Impressora;
            }
            if (Funcoes.existePasta(endereco))
            {

                StreamWriter ArqImprime = new StreamWriter(arquivo, false, Encoding.ASCII);
                ArqImprime.Write(strCupom);
                ArqImprime.Close();
                //if (MessageBox.Show("Confirma Impressão do pedido?", "Pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{

                //documentoImpressora = strCupom;
                //imprimeComprovante();

                File.Copy(arquivo, impressora);
                //}
            }

        }
    }
}
