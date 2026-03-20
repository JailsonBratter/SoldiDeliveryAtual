using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;

using SoldiDelivery.dao;
using SoldiDelivery.Classes;
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmEntregas : Form
    {
        mdiPrincipal mdiP;
        Pedido ped = new Pedido();
        public frmEntregas(mdiPrincipal mdi)
        {
            InitializeComponent();
            mdiP = mdi;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEntregas_Load(object sender, EventArgs e)
        {

            btnRappi.Visible = Program.usaRappi;
            /*
            inImg = Image.FromFile(@"C:\JGA-INFO\Desenvolvimento\C#\SoldiDelivery\SoldiDelivery\Imagens\CirculoVermelho.png");
            imgVermelho.Image = inImg;
            
            inImg = Image.FromFile(@"C:\JGA-INFO\Desenvolvimento\C#\SoldiDelivery\SoldiDelivery\Imagens\CirculoVerde.png");
            imgVerde.Image = inImg;
            */

            if (Global.TelaDePedido == 1)
            {
                btnTransfere.Visible = false;
            }

            //dtpDataPedido.MinDate = DateTime.Now.AddDays(-15);
            dtpDataPedido.Value = DateTime.Now.AddDays(-15);
            CarregaDados();
            cmbStatus.ImageList = imageList1;
            cmbStatus.Items.Add(new ComboBoxExItem("Em Trânsito",0));
            cmbStatus.Items.Add(new ComboBoxExItem("Aguardando Liberação",1));
            cmbStatus.Items.Add(new ComboBoxExItem("Entregue",2));
            cmbStatus.Items.Add(new ComboBoxExItem("Cancelado", 3));
            cmbStatus.Items.Add(new ComboBoxExItem("Transferido Comanda", 4));
            cmbStatus.Items.Add(new ComboBoxExItem("TODOS", 5));

            this.WindowState = FormWindowState.Maximized;

        }
        public void CarregaDados(bool FiltraData = false)
        {
            string sql = "";
            DataTable dt = new DataTable();
            sql = "SELECT Status = CASE WHEN Pedido.Status = 2 THEN 'CONCLUIDO' WHEN Pedido.Status = 3 THEN 'CANCELADO' WHEN Pedido.Status = 4 THEN 'PENDENTE' WHEN Pedido.Status = 6 THEN 'COMANDA'  ELSE 'TRANSITO' END, Pedido.Pedido,";
            sql += " CodCli = Cliente.Codigo_Cliente, Cliente.Nome_Cliente, Cadastro = CONVERT(VARCHAR, Pedido.Data_Cadastro, 102), Pedido.Hora, Entrega = CONVERT(VARCHAR, Pedido.Data_Entrega, 102), Pedido.Total, Entregador = ISNULL(Pedido.Entregador, ''), StatusNro = ISNULL(Pedido.Status, 0), Operador";
            sql += ", CONVERT(NVARCHAR(MAX), Pedido.Obs) As Obs";
            sql += ", ISNULL(hora_saida, '') AS hora_saida, ISNULL(hora_baixa, '') AS hora_baixa";
            sql += ", ISNULL(Pedido.Numero_Pedido_Origem, '') AS Pedido_Origem, ISNULL(Pedido.Status_API, '') AS Statu_API";
            sql += " FROM Pedido WITH (index=[ix_filial_dtcad_status], NOLOCK) INNER JOIN Cliente WITH (NOLOCK) ON Pedido.Cliente_Fornec = Cliente.Codigo_Cliente";
            sql += " WHERE ";
            sql += " Pedido.Data_Cadastro BETWEEN '" + dtpDataPedido.Value.ToString("yyyy-MM-dd") + "' AND '" + dtpDataAte.Value.ToString("yyyy-MM-dd") + " 23:59:58'";
            sql += " AND Pedido.Tipo = 1 AND Pedido.Status in(2, 3, 4, 5, 6) ";
            //Aplicação do Filtro

            if (cmbStatus.Text == "Em Trânsito")
            {
                sql += " AND Pedido.Status = 5";
            }
            else if (cmbStatus.Text == "Aguardando Liberação")
            {
                sql += " AND Pedido.Status = 4";
            }
            else if (cmbStatus.Text == "Entregue")
            {
                sql += " AND Pedido.Status = 2";
            }
            else if (cmbStatus.Text == "Cancelado")
            {
                sql += " AND Pedido.Status = 3";
            }
            else if (cmbStatus.Text == "Transferido Comanda")
            {
                sql += " AND Pedido.Status = 6";
            }
            //else
            //{
            //    if (FiltraData)
            //    {
            //        sql += " AND CONVERT(VARCHAR, Pedido.Data_Cadastro, 102) >= '" + dtpDataPedido.Value.ToString("yyyy.MM.dd") + "'";
            //    }
            //    else
            //    {
            //        sql += " AND (CONVERT(VARCHAR, Pedido.Data_Cadastro, 102)  = CONVERT(VARCHAR, GETDATE(), 102) OR Pedido.Status IN(4, 5))";
            //    }
            //}

            //if (FiltraData)
            //{
            //    sql += " AND CONVERT(VARCHAR, Pedido.Data_Cadastro, 102) >= '" + dtpDataPedido.Value.ToString("yyyy.MM.dd") + "'";
            //}

            //Número do pedido
            if (!txtNroPedido.Text.Trim().Equals(""))
            {
                sql += " AND Pedido.Pedido = " + txtNroPedido.Text;
            }
            //Nome do Cliente
            if (!txtNome.Text.Trim().Equals(""))
            {
                sql += " AND Cliente.Nome_Cliente LIKE '%" + txtNome.Text + "%'";
            }
            //Numero de Telefone
            if (Funcoes.IsNumeric(txtTelefone.Text.Trim()) && txtTelefone.Text.Trim().Length >= 8)
            {
                sql += " AND Cliente.Codigo_Cliente = (SELECT TOP 1 c.Codigo_Cliente FROM Cliente_Contato c WHERE c.id_meio_comunicacao LIKE '%" + txtTelefone.Text.Trim() + "%')";
            }


            sql += " ORDER BY CONVERT(NUMERIC, Pedido.Pedido) DESC";


            dt = Conexao.GetTable(sql, false);
            //dgvPedidos.DataSource = dt;
            //dgvPedidos.Columns.Add(img);

            dgvPedidos.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                if (row[0].ToString().Equals("PENDENTE"))
                {
                    dgvPedidos.Rows.Add(imageList1.Images[1], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row["Obs"], row["hora_saida"], row["hora_baixa"], row["Pedido_Origem"], row["Statu_API"]);
                }
                else if (row[0].ToString().Equals("TRANSITO"))
                {
                    dgvPedidos.Rows.Add(imageList1.Images[0], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row["Obs"], row["hora_saida"], row["hora_baixa"], row["Pedido_Origem"], row["Statu_API"]);
                }
                else if (row[0].ToString().Equals("CANCELADO"))
                {
                    dgvPedidos.Rows.Add(imageList1.Images[3], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row["Obs"], row["hora_saida"], row["hora_baixa"], row["Pedido_Origem"], row["Statu_API"]);
                }
                else if (row[0].ToString().Equals("COMANDA"))
                {
                    dgvPedidos.Rows.Add(imageList1.Images[4], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row["Obs"], row["hora_saida"], row["hora_baixa"], row["Pedido_Origem"], row["Statu_API"]);
                }
                else
                {
                    dgvPedidos.Rows.Add(imageList1.Images[2], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row["Obs"], row["hora_saida"], row["hora_baixa"], row["Pedido_Origem"], row["Statu_API"]);
                }
                //dgvPedidos.Rows.Add("", "", "", "", "", "", "", "0");
                FiltraData = false;
            }

        }

        private void dgvPedidos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int intPedido = 0;
                if (dgvPedidos.RowCount == 0)
                {
                    return;
                }
                else
                {
                    e.Handled = true;
                    Program.ped = new Pedido();
                    Program.ped.CarregarPedido(dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString().Trim());
                    ChamaAnalitico();
                }
            }
        }

        private void dgvPedidos_DoubleClick(object sender, EventArgs e)
        {
            int intPedido = 0;
            if (dgvPedidos.Rows.Count > 0 )
            {
                Program.ped = new Pedido();
                if (dgvPedidos.CurrentCell.ColumnIndex == 8 && !dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[8].Value.ToString().Equals(""))
                {
                    Program.ped.CarregarPedido(dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString().Trim());
                    if (Program.ped.status == 5)
                    {
                        string strEntregador = "";
                        Entregador ent = new Entregador();
                        ent.EntregadorDAO();
                        frmEntregador f = new frmEntregador(ent.rs);
                        f.ShowDialog();
                        if (f.codigo != null)
                        {
                            if (f.codigo.Equals(""))
                            {
                                return;
                            }
                            strEntregador = f.codigo;
                            if (MessageBox.Show("Atribuir o entregador " + f.codigo + " ao pedidos selecionados?", "Entregador", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                //Código para mudar o ENTREGADOR do Pedido
                                Conexao.executarSql("UPDATE Pedido SET Entregador = '" + strEntregador + "' WHERE Pedido = " + Program.ped.pedido.ToString());

                                //Tratamento para Gravar entregador .
                                string strArquivo = Global.PastaDeArquivo + "\\Pedido" + Program.ped.pedido.ToString().Trim().PadLeft(6, '0').Trim() + ".TXT";
                                StreamWriter log = new StreamWriter(strArquivo, true);
                                log.WriteLine(DateTime.Now.ToString("dd-MM-yyyy HH:mm") + " Entregador: " + strEntregador);
                                log.Close();

                            }
                            CarregaDados();
 
                        }
                        tmrAtualizar.Enabled = true;
                    }
                }
                else
                {
                    Program.ped.CarregarPedido(dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString().Trim());
                    ChamaAnalitico();
                    CarregaDados();
                }
            }
        }

        private void ChamaAnalitico()
        {
            frmPedidoManutencao f = new frmPedidoManutencao();
            f.MdiParent = this.MdiParent;
            f.Show();
        }

        private void btnBaixar_Click(object sender, EventArgs e)
        {
            tmrAtualizar.Enabled = false;
            if (MessageBox.Show("Deseja efetuar baixa dos itens selecionados?", "Baixa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                PedidoPagamento pedPgto = new PedidoPagamento();
                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        if (dgvPedidos.Rows[i].Cells[9].Value.ToString() == "5")
                        {
                            if (pedPgto.InsereFinanceiro(dgvPedidos.Rows[i].Cells[1].Value.ToString(), int.Parse(mdiP.stsRodape.Items[3].ToString())) == false)
                            {
                                MessageBox.Show("Problemas ao Atualizar o Financeiro do pedido: " + dgvPedidos.Rows[i].Cells[1].Value.ToString());
                            }
                            else
                            {
                                //Código para mudar o Status do Pedido
                                Conexao.executarSql("UPDATE Pedido SET Status = 2, Pedido.Hora_Baixa = '" + DateTime.Now.ToString("HH:mm") + "' WHERE Pedido = " + dgvPedidos.Rows[i].Cells[1].Value.ToString());
                                //Atualiza tabela PEDIDO_CAIXA
                                string sql = "";
                                sql = "UPDATE Pedido_Caixa SET Venda_Bruta = Venda_Bruta + " + dgvPedidos.Rows[i].Cells[7].Value.ToString().Replace(',', '.') + ", Numero_Clientes = (Numero_Clientes + 1) WHERE ";
                                sql += " Operador = " + dgvPedidos.Rows[i].Cells[10].Value.ToString();
                                sql += " AND Data_Operacao = '" + dgvPedidos.Rows[i].Cells[4].Value.ToString().Replace('.', '-') + "'";
                                sql += " AND Status = 1";
                                Conexao.executarSql(sql);
                                
                            }
                        }
                        else
                        {
                            MessageBox.Show("Apenas pedidos com Status de 'TRANSITO' são permitidos o fechamento");
                        }
                    }
                }
                CarregaDados();
            }
            tmrAtualizar.Enabled = true;
        }


        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void btnEntrega_Click(object sender, EventArgs e)
        {
            tmrAtualizar.Enabled = false;

            string strEntregador = "";
            Entregador ent = new Entregador();
            ent.EntregadorDAO();
            frmEntregador f = new frmEntregador(ent.rs);
            f.ShowDialog();
            if (f.codigo != null)
            {
                if (f.codigo.Equals(""))
                {
                    return;
                }
                strEntregador = f.codigo;
                if (MessageBox.Show("Atribuir o entregador " + f.codigo + " ao pedidos selecionados?", "Entregador", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PedidoPagamento pedPgto = new PedidoPagamento();
                    for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                    {
                        if (dgvPedidos.Rows[i].Selected)
                        {
                            if (dgvPedidos.Rows[i].Cells[9].Value.ToString() == "4")
                            {
                                //Código para mudar o ENTREGADOR do Pedido
                                Conexao.executarSql("UPDATE Pedido SET Status = 5, Entregador = '" + strEntregador + "', hora_saida = '" + DateTime.Now.ToString("HH:mm") + "' WHERE Pedido = " + dgvPedidos.Rows[i].Cells[1].Value.ToString());

                                //Tratamento para Gravar entregador .
                                string strArquivo = Global.PastaDeArquivo + "\\Pedido" + dgvPedidos.Rows[i].Cells[1].Value.ToString().Trim().PadLeft(6, '0')  + ".TXT";
                                StreamWriter log = new StreamWriter(strArquivo, true);
                                log.WriteLine(DateTime.Today.ToString("dd-MM-yyyy HH:mm") + " Entregador: " + strEntregador);
                                log.Close();

                            }
                            else
                            {
                                MessageBox.Show("Apenas pedidos com Status de 'AGUARDANDO LIBERAÇÃO' são permitidos para atribuir ENTREGADOR!","Entregador", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    CarregaDados();
                }
 
            }
            tmrAtualizar.Enabled = true;
        }

        private void btnImprimePedido_Click(object sender, EventArgs e)
        {
            tmrAtualizar.Enabled = false;
             for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        if (dgvPedidos.Rows[i].Cells[1].Value.ToString() != "")
                        {
                            Program.ped = new Pedido();
                            Program.ped.CarregarPedido(dgvPedidos.Rows[i].Cells[1].Value.ToString());
                            imprime();
                        }
                    }
             }
            tmrAtualizar.Enabled = true;
        }
        private void imprime()
        {
            //Comentado para ser substituito pela geração de um arquivo texto
            //System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            //pd.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(pd_PrintPage);
            //pd.Print();
            Funcoes.gerararquivo();
        }

        private void pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = ped.obs; ;
            int intColuna = 0;
            String strCupom = "";


            strCupom = "\r\n";
            strCupom += Program.filial.fantasia.Trim().ToUpper() + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "         *** D E L I V E R Y ***" + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Atendente:" + Program.user.nome.ToString() + "   " + DateTime.Now.ToString("dd-MM-yyyy HH:MM") + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            //Dados para aumento da fonte
            strCupom += (char)27 + (char)64;
            strCupom += (char)27 + (char)51 + "1";
            strCupom += (char)27 + (char)97 + "1";
            strCupom += (char)29 + (char)33 + (char)1 + (char)2;
            strCupom += "P E D I D O: " + ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            strCupom += (char)29 + (char)33 + (char)0;
            strCupom += (char)27 + (char)97 + "0";
            strCupom += (char)10;
            strCupom += "Data do Pedido:   " + Convert.ToDateTime(ped.data_Cadastro).ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Agendado para: " + ped.data_Entrega.ToString("yyyy-MM-dd HH:MM") + "\r\n";
            //Imprimir dados do cliente.
            strCupom += "Dados de Entrega--------------------------" + "\r\n";
            if (ped.entregador.Trim().Length > 0)
            {

                strCupom += "\r\n";
                strCupom += "Entregador: " + ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            strCupom += "Nome:  " + ped.Cliente.Nome.Trim() + "\r\n";
            strCupom += "Fone:  " + ped.Cliente.Telefone.Trim() + "\r\n";
            strCupom += "Ender.:" + ped.Cliente.Endereco.Trim() + ", " + ped.Cliente.Nro.Trim() + "\r\n";
            strCupom += "Comp.: " + ped.Cliente.Complemento.Trim() + "\r\n";
            strCupom += "Bairro:" + ped.Cliente.Bairro.Trim() + "\r\n";
            strCupom += "Cidade:" + ped.Cliente.Cidade.Trim() + " CEP: " + ped.Cliente.CEP.Trim() + "\r\n";

            strCupom += "-----------------------------------------" + "\r\n";
            strCupom += "Observacoes:\r\n";
            strObservacao = ped.obs;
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

            strCupom = strCupom + "===============================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario        Total Item" + "\r\n";
            strCupom = strCupom + "-----------------------------------------------" + "\r\n";

            SizeF size = new SizeF();
            float currentUsedHeight = 0f;

            //Impressão do Logo
            Font titleFont = new Font("Arial", 10);
            //Impressão do Cabeçalho do pedido
            e.Graphics.DrawString(Program.filial.fantasia.Trim().ToUpper(), titleFont, Brushes.Black, 5, 90, new StringFormat());
            e.Graphics.DrawString("Pedido Delivery Número:" + ped.pedido.ToString().PadLeft(8, ' ') + "\r\n", titleFont, Brushes.Black, 5, 105, new StringFormat());

            dblVTotal = 0;
            //Impressão dos itens
            for (int i = 0; i <  ped.Itens.Rows.Count; i++)
            {
                strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                strCupom += ped.Itens.Rows[i][2].ToString().PadLeft(13, '0') + " ";
                strCupom += ((ped.Itens.Rows[i][11].ToString().Trim().Length > 28) ? ped.Itens.Rows[i][11].ToString().Trim().Substring(0, 28) : ped.Itens.Rows[i][11].ToString().Trim()) + "\r\n";

                dblQtde = Double.Parse(ped.Itens.Rows[i][3].ToString());
                strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                dblVUnit = Double.Parse(ped.Itens.Rows[i][5].ToString());
                strCupom += dblVUnit.ToString("N2").Trim().PadLeft(12, ' ') + "   =    ";//Unitario

                dblVTot = Double.Parse(ped.Itens.Rows[i][6].ToString());
                strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

            }
            strCupom = strCupom + "-----------------------------------------------" + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + ped.total.ToString("N2").PadLeft(16, ' ') + "\r\n" + "\r\n";

            //Impressão dos pagamento
            foreach (DataRow  row in ped.Pgto.Rows)
            {
                if (row[0].ToString() != null)
                {
                    strCupom += row[0].ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row[1].ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(16, ' ') + "\r\n";

                    dblVTotal += dblValor;
                }
            }

            //Calculo do troco
            if (dblVTotal > ped.total)
            {
                strCupom += "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - ped.total).ToString("N2").PadLeft(16, ' ') + "\r\n";
            }

            Font pdvFont = new Font("Arial", 10);
            e.Graphics.DrawString(strCupom, pdvFont, Brushes.Black, 5, 120, new StringFormat());
            size = e.Graphics.MeasureString(strCupom, pdvFont);
            currentUsedHeight += size.Height + 120;

            //Imprimir dados do cliente.
            strCupom = "Dados de Entrega---------------------------------------" + "\r\n";
            if (ped.entregador.Trim().Length > 0)
            {

                strCupom += "\r\n";
                strCupom += "Entregador: " + ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            strCupom += "Cliente: " + ped.Cliente.Nome.Trim() + "\r\n";
            strCupom += "Fone:    " + ped.Cliente.Telefone.Trim() + "\r\n";
            strCupom += "Ender.:  " + ped.Cliente.Endereco.Trim() + ", " + ped.Cliente.Nro.Trim() + "\r\n";
            strCupom += "Comp.:   " + ped.Cliente.Complemento.Trim() + "\r\n";
            strCupom += "Bairro:  " + ped.Cliente.Bairro.Trim() + "\r\n";
            strCupom += "Cidade:  " + ped.Cliente.Cidade.Trim() + " CEP: " + ped.Cliente.CEP.Trim() + "\r\n";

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
                strCupom += ped.obs + "\r\n";
            }
            e.Graphics.DrawString(strCupom, pdvFont, Brushes.Black, 5, currentUsedHeight, new StringFormat());
            size = e.Graphics.MeasureString(strCupom, pdvFont);

        }

        private void btnObs_Click(object sender, EventArgs e)
        {

        }

        private void gerararquivo()
        {

            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = ped.obs; ;
            int intColuna = 0;
            string strCupom = "";

            string endereco = "";
            string impressora = "";
            string arquivo = "";
/*
            strCupom = "VILLA GRANO\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";
            strCupom += "Pedido Delivery Numero: " + ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            strCupom += "Data da impressao:" + DateTime.Today.ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Data do Pedido:   " + Convert.ToDateTime(ped.data_Cadastro).ToString("dd-MM-yyyy") +  "\r\n";

            strCupom = strCupom + "==========================================" +   "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario   Total Item" +  "\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";

            dblVTotal = 0;
            //Impressão dos itens
            for (int i = 0; i < ped.Itens.Rows.Count; i++)
            {
                strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                strCupom += ped.Itens.Rows[i][2].ToString().PadLeft(13, '0') + " ";
                strCupom += ((ped.Itens.Rows[i][11].ToString().Trim().Length > 24) ? ped.Itens.Rows[i][11].ToString().Trim().Substring(0, 24) : ped.Itens.Rows[i][11].ToString().Trim()) + "\r\n";

                dblQtde = Double.Parse(ped.Itens.Rows[i][3].ToString());
                strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                dblVUnit = Double.Parse(ped.Itens.Rows[i][5].ToString());
                strCupom += dblVUnit.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario

                dblVTot = Double.Parse(ped.Itens.Rows[i][6].ToString());
                strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

            }
            strCupom = strCupom + "------------------------------------------" + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + ped.total.ToString("N2").PadLeft(12, ' ') + "\r\n" + "\r\n";;

            //Impressão dos pagamento
            foreach (DataRow row in ped.Pgto.Rows)
            {
                if (row[0].ToString() != null)
                {
                    strCupom += row[0].ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row[1].ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n";;

                    dblVTotal += dblValor;
                }
            }

            //Calculo do troco
            if (dblVTotal > ped.total)
            {
                strCupom +=  "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - ped.total).ToString("N2").PadLeft(12, ' ') + "\r\n";
            }

            //Imprimir dados do cliente.
            strCupom += "Dados de Entrega--------------------------" + "\r\n";
            if (ped.entregador.Trim().Length > 0)
            {

                strCupom += "\r\n";
                strCupom += "Entregador: " + ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            strCupom += "Nome:  " + ped.Cliente.Nome.Trim() + "\r\n";
            strCupom += "Fone:  " + ped.Cliente.Telefone.Trim() + "\r\n";
            strCupom += "Ender.:" + ped.Cliente.Endereco.Trim() + ", " + ped.Cliente.Nro.Trim() + "\r\n";
            strCupom += "Comp.: " + ped.Cliente.Complemento.Trim() + "\r\n";
            strCupom += "Bairro:" + ped.Cliente.Bairro.Trim() + "\r\n";
            strCupom += "Cidade:" + ped.Cliente.Cidade.Trim() + " CEP: " + ped.Cliente.CEP.Trim() + "\r\n";

            strCupom += "-----------------------------------------" + "\r\n";
            strCupom += "Observacoes:\r\n";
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
                strCupom += ped.obs + "\r\n";
            }
*/
            endereco = Global.PastaDeArquivo;
            arquivo = endereco + "\\Pedido" + ped.pedido.ToString().Trim().PadLeft(6, '0') + ".TXT";
            impressora = Global.Impressora;
            if (Funcoes.existePasta(endereco))
            {
                //StreamWriter ArqImprime = new StreamWriter(arquivo , false, Encoding.ASCII);
                //ArqImprime.Write(strCupom);
                //ArqImprime.Close();

                if (MessageBox.Show("Confirma reimpressão do pedido?","Pedido",MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    File.Copy(arquivo,impressora);
                }
            }
        }

        private void frmEntregas_Activated(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void tmrAtualizar_Tick(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            if (txtNome.Text.Trim().Length >= 3)
            {
                CarregaDados();
            }
        }

        private void txtNroPedido_TextChanged(object sender, EventArgs e)
        {
            CarregaDados();
        }

        private void btnCancelarPedido_Click(object sender, EventArgs e)
        {
            int intControle = 0;
            tmrAtualizar.Enabled = false;
            if (MessageBox.Show("Deseja efetuar o CANCELAMENTO DO PEDIDO?", "Baixa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (Program.user.nivel < 3)
                {
                    frmLogin login = new frmLogin(true);
                    login.ShowDialog();
                    if (login.Operador.nivel < 3)
                    {
                        MessageBox.Show("Usuário sem acesso ou não autorizado para executar esta operação.", "Autenticação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        intControle++;
                    }
                }

                //Permite cancelar um único pedido por vez
                if (intControle > 1)
                {
                    MessageBox.Show("A rotina de cancelamento só é permitido um pedido por vez. Favor cancelar maultipla seleção e selecionar o pedido a ser cancelado.", "Cancelamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        if ((dgvPedidos.Rows[i].Cells[9].Value.ToString() == "4" || dgvPedidos.Rows[i].Cells[9].Value.ToString() == "5") && (dgvPedidos.Rows[i].Cells[14].Value.ToString().Trim().Equals("") && dgvPedidos.Rows[i].Cells[14].Value.ToString().Trim().Equals("")))
                        {
                            frmMotivoCancelamento fMotivo = new frmMotivoCancelamento("Motivo do Cancelamento");
                            fMotivo.ShowDialog();
                            if (fMotivo.strValor.Equals(""))
                            {
                                MessageBox.Show("Informar o motivo do cancelamento é obrigatório.\n\rCANCELAMENTO NÃO EFETUADO!", "Cancelamento", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                return;
                            }
                            //Código para mudar o Status do Pedido
                            Conexao.executarSql("UPDATE Pedido SET Status = 3, Obs = '" + Funcoes.RemoverAcentos(fMotivo.strValor.Trim()) + "' WHERE Pedido = " + dgvPedidos.Rows[i].Cells[1].Value.ToString());
                        }
                        else
                        {
                            MessageBox.Show("Apenas pedidos com Status de 'AGUARDANDO LIBERAÇÃO' ou'TRANSITO' e diferentes de RAPPI são permitidos.");                            
                        }
                    }
                }
                CarregaDados();
            }
            tmrAtualizar.Enabled = true;
        }

        private void dtpDataPedido_ValueChanged(object sender, EventArgs e)
        {
            CarregaDados(true);
        }

        private void txtTelefone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CarregaDados();
            }
        }

        private void btnTransfere_Click(object sender, EventArgs e)
        {
            int intControle = 0;
            tmrAtualizar.Enabled = false;
            if (MessageBox.Show("Deseja efetuar a TRANSFERÊNCIA do pedido " + dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString() + "? ", "Transferência", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        intControle++;
                    }
                }

                //Permite cancelar um único pedido por vez
                if (intControle > 1)
                {
                    MessageBox.Show("A rotina de TRANSFERÊNCIA só é permitido um pedido por vez. Favor cancelar maultipla seleção e selecionar o pedido a ser cancelado.", "Cancelamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        if ((dgvPedidos.Rows[i].Cells[9].Value.ToString() == "4" || dgvPedidos.Rows[i].Cells[9].Value.ToString() == "5"))
                        {
                            Program.ped = new Pedido();
                            Program.ped.CarregarPedido(dgvPedidos.Rows[i].Cells[1].Value.ToString());
                            frmTransferencia FTransf = new frmTransferencia();
                            FTransf.ShowDialog();
                            if (FTransf.strValor.ToString().IndexOf("K") <= 0)
                            {
                                MessageBox.Show("TRANSFERÊNCIA NÃO FOI EFETUADA!", "Cancelamento", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                return;
                            }
                            //Código para mudar o Status do Pedido
                            string[] arrRetorno = FTransf.strValor.Split('|');
                            Conexao.executarSql("UPDATE Pedido SET Status = 6, Obs = '" + Funcoes.RemoverAcentos("Usuario Transf.:" + Program.user.nome + " - Comanda Destino:" + arrRetorno[1].ToString()) + "' WHERE Pedido = " + dgvPedidos.Rows[i].Cells[1].Value.ToString());
                        }
                        else
                        {
                            MessageBox.Show("Apenas pedidos com Status de 'AGUARDANDO LIBERAÇÃO' ou'TRANSITO' são permitidos.");
                        }
                        break;
                    }
                }
                CarregaDados();
            }
            tmrAtualizar.Enabled = true;

        }

        private void btnRappi_Click(object sender, EventArgs e)
        {

            int intControle = 0;
            string id = "";
            string statusPedido = "";
            tmrAtualizar.Enabled = false;
            if (MessageBox.Show("Deseja validar informações RAPPI?", "RAPPI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                for (int i = 0; i < dgvPedidos.Rows.Count; i++)
                {
                    if (dgvPedidos.Rows[i].Selected)
                    {
                        if (!dgvPedidos.Rows[i].Cells[14].Value.ToString().Trim().Equals(""))
                        {
                            intControle++;
                            id = dgvPedidos.Rows[i].Cells[14].Value.ToString();
                            statusPedido = dgvPedidos.Rows[i].Cells[15].Value.ToString();
                            //if (Funcoes.ConvertstrToInt(statusPedido) != 4)
                            //{
                            //    MessageBox.Show("Status NÃO PERMITE sequenciar pedido.", "RAPPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //    return;
                            //}
                        }
                    }
                }

                if (intControle <= 0)
                {
                    MessageBox.Show("Necessário selecionar um pedido RAPPI para continuar.", "RAPPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                else if (intControle > 1)
                {
                    MessageBox.Show("Só é permitido 1 pedido RAPPI por vez.", "RAPPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (Application.OpenForms.OfType<frmRappi>().Count() <= 0)
                {
                    frmRappi fRappi = new frmRappi();
                    fRappi.id = id;
                    fRappi.statusPedidoSoldi = statusPedido;
                    if (id != null)
                    {
                        fRappi.ShowDialog();
                    }
                    else
                    {
                        fRappi.Dispose();
                        MessageBox.Show("Erro ao consultar pedido RAPPI.", "RAPPI", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

            }
        }
    }
}
