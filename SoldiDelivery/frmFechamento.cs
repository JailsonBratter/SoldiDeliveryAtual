using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using SoldiDelivery.Classes;
using SoldiDelivery.dao;
using System.Collections;
using System.Drawing;

namespace SoldiDelivery
{
    public partial class frmFechamento : Form
    {
        int intColCupom = Global.ColunasCupom;
        string strOperadores = "", strIDPperadores = "";
        int intDivisao, intLength, intSelecionados = 0;
        int intAbaSelecionada = 0;

        mdiPrincipal mdi;
        public frmFechamento(mdiPrincipal mdiP)
        {
            InitializeComponent();
            mdi = mdiP;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmFechamento_Load(object sender, EventArgs e)
        {
            CarregaDados();
            cmbStatus.ImageList = imageList1;
            cmbStatus.Items.Add(new ComboBoxExItem("ABERTO", 0));
            cmbStatus.Items.Add(new ComboBoxExItem("FECHADO", 1));

            dtpDe.Format = DateTimePickerFormat.Custom;
            dtpDe.CustomFormat = "dd-MM-yyyy HH:mm";

            dtpAte.Format = DateTimePickerFormat.Custom;
            dtpAte.CustomFormat = "dd-MM-yyyy HH:mm";

            dtpDe.Value = DateTime.Now;
            dtpAte.Value = DateTime.Now;

            Operador oper = new Operador();
            ltbOperadores.Items.Clear();

            strOperadores = "";
            strIDPperadores = "";
            foreach (DataRow row in oper.dtOperadores.Rows)
            {
                ltbOperadores.Items.Add(row[1].ToString() + "|" + row[0].ToString());
            }
        }

        private void CarregaDados()
        {
            string sql = "";
            DataTable dt = new DataTable();
            sql = "SELECT NStatus = CASE WHEN Pedido_Caixa.Status = 2 THEN 'FECHADO' ELSE 'ABERTO' END,";
            sql += " Data = CONVERT(VARCHAR, Pedido_Caixa.Data_Operacao, 102),";
            sql += " CodOper = Operador, Operador = (SELECT Operadores.Nome FROM Operadores WHERE Operadores.ID_Operador = Pedido_Caixa.Operador), ";
            sql += " HR_Abertura = Pedido_Caixa.Hora_Abertura, HR_Fechamento = Pedido_Caixa.Hora_Fechamento, ";
            sql += " Pedido_Caixa.Venda_Bruta, Clientes = Pedido_Caixa.Numero_Clientes, Cancelados = Pedido_Caixa.Numero_Cancelamentos, Vlr_Cancelado = Pedido_Caixa.Valor_Cancelamentos, ";
            sql += " Fundo = Pedido_Caixa.Fundo_Troco, Pedido_Caixa.Reforco, Pedido_Caixa.Sangria, Pedido_Caixa.Status, Pedido_Caixa.ID_Movimento";
            sql += " FROM Pedido_Caixa";
            sql += " WHERE Pedido_Caixa.Operador = " + mdi.stsRodape.Items[3].ToString();
            //Aplicação do Filtro
            if (cmbStatus.Text == "ABERTO")
            {
                sql += " AND Pedido_Caixa.Status = 1";
            }
            else if (cmbStatus.Text == "FECHADO")
            {
                sql += " AND Pedido.Status = 2";
            }
            else
            {
                sql += " AND Pedido_Caixa.Data_Operacao >= DATEADD(DAY, -30, GETDATE())";
            }

            sql += " ORDER BY Pedido_Caixa.Data_Operacao DESC";


            dt = Conexao.GetTable(sql, false);
            //dgvPedidos.DataSource = dt;
            //dgvPedidos.Columns.Add(img);

            dgvFechamento.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                if (row[0].ToString().Equals("ABERTO"))
                {
                    dgvFechamento.Rows.Add(imageList1.Images[0], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row[11].ToString(), row[12].ToString(), row[13].ToString(), row[14].ToString());
                }
                else
                {
                    dgvFechamento.Rows.Add(imageList1.Images[1], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString(), row[9].ToString(), row[10].ToString(), row[11].ToString(), row[12].ToString(), row[13].ToString(), row[14].ToString());
                }
            }
        }

        private void btnImprime_Click(object sender, EventArgs e)
        {
            System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
            pd.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(pd_PrintPage);
            printPreviewDialog1.Document = pd;
            printPreviewDialog1.PrintPreviewControl.Zoom = 1.0;
            printPreviewDialog1.ShowDialog();
            //pd.Print();
        }

        private void pd_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string sql = "";
            string CRLF = "\r\n";
            string strFechamento = "";

            double dblVenda = 0;
            double dblFundo = 0;
            double dblSangria = 0;
            double dblReforco = 0;
            double dblRegistros = 0;
            double dblTotal = 0;

            double dblVlrRecebimento = 0;

            if (intAbaSelecionada == 0)
            {

                SqlDataReader rs;
                strFechamento = adicionaespaco(".", intColCupom) + CRLF;
                strFechamento += adicionaespaco("     RELATORIO DE FECHAMENTO", intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Data            " + DateTime.Today.ToString("yyyy.MM.dd"), intColCupom) + CRLF;
                strFechamento += adicionaespaco("Operador:       " + mdi.stsRodape.Items[3].ToString() + "-" + mdi.stsRodape.Items[1].ToString(), intColCupom) + CRLF;
                for (int i = 0; i < dgvFechamento.Rows.Count; i++)
                {
                    if (dgvFechamento.Rows[i].Selected)
                    {
                        dblVenda = Double.Parse(dgvFechamento.Rows[i].Cells[6].Value.ToString());
                        dblFundo = Double.Parse(dgvFechamento.Rows[i].Cells[10].Value.ToString());
                        dblReforco = Double.Parse(dgvFechamento.Rows[i].Cells[11].Value.ToString());
                        dblSangria = Double.Parse(dgvFechamento.Rows[i].Cells[12].Value.ToString());

                        strFechamento += adicionaespaco(".", intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Data Movimento: " + dgvFechamento.Rows[i].Cells[1].Value.ToString(), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Abertura:       " + dgvFechamento.Rows[i].Cells[4].Value.ToString(), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Fechamento:     " + dgvFechamento.Rows[i].Cells[5].Value.ToString(), intColCupom) + CRLF;

                        strFechamento += adicionaespaco(".", 92) + CRLF + CRLF;
                        strFechamento += adicionaespaco(".                  Qtde       Valor", intColCupom) + CRLF;
                        strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Vendas          " + dgvFechamento.Rows[i].Cells[7].Value.ToString().Trim().PadLeft(9, ' ') + dblVenda.ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Fundo           " + "".PadLeft(9, ' ') + dblFundo.ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Reforço         " + "".PadLeft(9, ' ') + dblReforco.ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Sangria         " + "".PadLeft(9, ' ') + dblSangria.ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                        strFechamento += adicionaespaco(".", intColCupom) + CRLF;
                        strFechamento += adicionaespaco("TOTAL GAVETA    " + "".PadLeft(9, ' ') + (dblVenda + dblFundo + dblReforco - dblSangria).ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                        strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                        strFechamento += adicionaespaco("Recebimentos", intColCupom) + CRLF;
                        strFechamento += adicionaespaco(".", intColCupom) + CRLF;
                        try
                        {
                            sql = "SELECT Pedido_Pagamento.Tipo_Pagamento, Qtde = COUNT(*), Total = SUM(Pedido_Pagamento.Valor - Pedido_Pagamento.Troco) ";
                            sql += "FROM Pedido_Caixa ";
                            sql += "INNER JOIN Pedido ON CONVERT(VARCHAR, Pedido_Caixa.Data_Operacao, 112) = CONVERT(VARCHAR, Pedido.Data_Cadastro, 112)  AND Pedido_Caixa.Operador = Pedido.Operador AND Pedido.ID_Movimento = Pedido_Caixa.ID_Movimento AND Pedido.Tipo = 1 ";
                            sql += "INNER JOIN Pedido_Pagamento ON Pedido_Pagamento.Pedido = Pedido.Pedido WHERE ";
                            sql += "Pedido_Caixa.Data_Operacao = '" + dgvFechamento.Rows[i].Cells[1].Value.ToString().Replace('.', '-') + "'";
                            sql += " AND Pedido_Caixa.Operador = " + dgvFechamento.Rows[i].Cells[2].Value.ToString();
                            sql += " AND Pedido_Caixa.ID_Movimento = " + dgvFechamento.Rows[i].Cells[14].Value.ToString();
                            sql += " GROUP BY Pedido_Pagamento.Tipo_Pagamento";
                            rs = Conexao.consulta(sql, false);

                            while (rs.Read())
                            {
                                strFechamento += adicionaespaco(rs["Tipo_Pagamento"].ToString().PadRight(20, ' ') + Double.Parse(rs["Total"].ToString()).ToString("N2").PadLeft(17, ' '), intColCupom) + CRLF;
                                dblVlrRecebimento += Double.Parse(rs["Total"].ToString());
                            }
                            strFechamento += adicionaespaco(".", intColCupom) + CRLF;
                            strFechamento += adicionaespaco("TOTAL RECEBIMENTOS" + "".PadLeft(7, ' ') + dblVlrRecebimento.ToString("N2").Trim().PadLeft(12, ' '), intColCupom) + CRLF;
                            strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                        }
                        catch
                        {
                            MessageBox.Show("Erro");
                        }
                    }
                }
            }
            else
            {
                strFechamento = adicionaespaco(".", intColCupom) + CRLF;
                strFechamento += adicionaespaco("     RELATORIO DE FECHAMENTO", intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Data            " + DateTime.Today.ToString("yyyy.MM.dd"), intColCupom) + CRLF;
                strFechamento += adicionaespaco("Operador:       " + mdi.stsRodape.Items[3].ToString() + "-" + mdi.stsRodape.Items[1].ToString(), intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Filtros.:", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Data:" + dtpDe.Value.ToString("dd-MM-yyyy HH:mm") + " até " + dtpAte.Value.ToString("dd-MM-yyyy HH:mm"), intColCupom) + CRLF;
                if (intSelecionados > 0)
                {
                    strFechamento += adicionaespaco("Operadores:", intColCupom) + CRLF;
                    strFechamento += adicionaespaco(strOperadores, intColCupom) + CRLF;
                    strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                }
                //Todos os pedidos
                strFechamento += adicionaespaco(".", 92) + CRLF + CRLF;
                strFechamento += adicionaespaco(lblTodos.Text, intColCupom) + CRLF;
                strFechamento += adicionaespaco("Status                Vlr       Reg", intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                foreach (DataGridViewRow row in  dgvRelatorio.Rows)
                {
                    dblVenda = Double.Parse(row.Cells[1].Value.ToString());
                    strFechamento += adicionaespaco(row.Cells[0].Value.ToString().Trim().PadRight(20, ' ') + dblVenda.ToString("N2").Trim().PadLeft(12, ' ') + row.Cells[2].Value.ToString().PadLeft(5,' '), intColCupom) + CRLF;
                    dblTotal += dblVenda;
                    dblRegistros += Double.Parse(row.Cells[2].Value.ToString());
                }
                strFechamento += adicionaespaco("Total -->" + dblTotal.ToString("N2").PadLeft(23, ' ') + dblRegistros.ToString().PadLeft(5, ' '), intColCupom) +  CRLF;

                dblTotal = 0;
                dblRegistros = 0;
                //Pagamentos recebidos
                strFechamento += adicionaespaco(".", 92) + CRLF + CRLF;
                strFechamento += adicionaespaco("Valor total recebido", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Status: TRÂNSITO e ENTREGUE", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Pagamento              Vlr       Reg", intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                foreach (DataGridViewRow row in dgvPagamentos.Rows)
                {
                    dblVenda = Double.Parse(row.Cells[1].Value.ToString());
                    strFechamento += adicionaespaco(row.Cells[0].Value.ToString().Trim().PadRight(20, ' ') + dblVenda.ToString("N2").Trim().PadLeft(12, ' ') + row.Cells[2].Value.ToString().PadLeft(5, ' '), intColCupom) + CRLF;
                    dblTotal += dblVenda;
                    dblRegistros += Double.Parse(row.Cells[2].Value.ToString());
                }
                strFechamento += adicionaespaco("Total -->" + dblTotal.ToString("N2").PadLeft(23, ' ') + dblRegistros.ToString().PadLeft(5, ' '), intColCupom) + CRLF;

                dblTotal = 0;
                dblRegistros = 0;
                //Pagamentos recebidos
                strFechamento += adicionaespaco(".", 92) + CRLF + CRLF;
                strFechamento += adicionaespaco("Valor por Tipo de Pedido", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Status: TRÂNSITO e ENTREGUE", intColCupom) + CRLF;
                strFechamento += adicionaespaco("Tipo                   Vlr       Reg", intColCupom) + CRLF;
                strFechamento += adicionaespaco("-------------------------------------", intColCupom) + CRLF;
                foreach (DataGridViewRow row in dgvTipo.Rows)
                {
                    dblVenda = Double.Parse(row.Cells[1].Value.ToString());
                    strFechamento += adicionaespaco(row.Cells[0].Value.ToString().Trim().PadRight(20, ' ') + dblVenda.ToString("N2").Trim().PadLeft(12, ' ') + row.Cells[2].Value.ToString().PadLeft(5, ' '), intColCupom) + CRLF;
                    dblTotal += dblVenda;
                    dblRegistros += Double.Parse(row.Cells[2].Value.ToString());
                }
                strFechamento += adicionaespaco("Total -->" + dblTotal.ToString("N2").PadLeft(23, ' ') + dblRegistros.ToString().PadLeft(5, ' '), intColCupom) + CRLF;

            }
            Font font = new Font("Courier New", 8, FontStyle.Regular);
            e.Graphics.DrawString(strFechamento, font, Brushes.Black, 10, 0);
        }

        private void tabFechamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabFechamento.SelectedIndex == 1)
            {
                cmbStatus.Enabled = false;
                intAbaSelecionada = 1;
            }
            else
            {
                cmbStatus.Enabled = true;
                intAbaSelecionada = 0;
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja efetuar fechamento do caixa?", "Fechamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "";
                try
                {
                    if (dgvFechamento.CurrentRow.Selected)
                    {
                        if (dgvFechamento.CurrentRow.Cells[13].Value.ToString() == "1")
                        {
                            sql = "UPDATE Pedido_Caixa SET Pedido_Caixa.Status = 2, Hora_Fechamento = '" + DateTime.Now.Hour.ToString().PadLeft(2, '0') + ":" + DateTime.Now.Minute.ToString().PadLeft(2, '0') + "' WHERE";
                            sql += " Pedido_Caixa.Data_Operacao = '" + dgvFechamento.CurrentRow.Cells[1].Value.ToString().Replace('.', '-') + "'";
                            sql += " AND Pedido_Caixa.Operador = " + mdi.stsRodape.Items[3].ToString();
                            sql += " AND Pedido_Caixa.Status = 1";
                            Conexao.executarSql(sql);
                        }
                        else
                        {
                            MessageBox.Show("Movimento já está fechado.", "Fechamento", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }
                    CarregaDados();
                }
                catch (Exception err)
                {
                    MessageBox.Show("Erro: " + err.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private string adicionaespaco(string strColocaEspaco, int intEspacos)
        {
            if (strColocaEspaco.Trim().Length < intEspacos)
            {
                strColocaEspaco = strColocaEspaco.Trim().ToString().PadRight(intEspacos, ' ');
            }
            return strColocaEspaco;
        }

        private void btnFiltro_Click(object sender, EventArgs e)
        {
            string sql = "";
            DataTable dt = new DataTable();
            strIDPperadores = "";
            strIDPperadores = "";
            try
            {
                for (int i = 0; i < ltbOperadores.Items.Count; i++)
                {
                    if (ltbOperadores.GetSelected(i))
                    {
                        intSelecionados++;
                        intLength = ltbOperadores.Items[i].ToString().Trim().Length;
                        intDivisao = ltbOperadores.Items[i].ToString().IndexOf("|");
                        strOperadores += (strOperadores.Trim().Length > 0 ? "," : "") + ltbOperadores.Items[i].ToString().Substring(0, intDivisao);
                        strIDPperadores += (strIDPperadores.Trim().Length > 0 ? "," : "") + ltbOperadores.Items[i].ToString().Substring((intDivisao + 1), (intLength - intDivisao) - 1);
                    }
                }

                sql = "SELECT CASE ";
                sql += " WHEN Pedido.Status = 4 THEN 'AGUARDANDO LIBERACAO'";
                sql += " WHEN Pedido.Status = 5 THEN 'TRANSITO'";
                sql += " WHEN Pedido.Status = 6 THEN 'TRANSFERIDO COMANDA'";
                sql += " WHEN Pedido.Status = 2 THEN 'ENTREGUE'";
                sql += " WHEN Pedido.Status = 3 THEN 'CANCELADO' END AS Status,";
                sql += " SUM(Pedido.Total) AS Valor, count(*) AS Reg";
                sql += " FROM pedido";
                sql += " INNER JOIN PEDIDO_PAGAMENTO PG ON PEDIDO.PEDIDO = PG.PEDIDO";
                sql += " LEFT OUTER JOIN Operadores OP ON OP.ID_Operador = PEDIDO.OPERADOR";
                sql += " WHERE";
                sql += " Pedido.Data_cadastro BETWEEN '" + dtpDe.Value.ToString("yyyy-MM-dd HH:mm") + ":00.000' AND '" + dtpAte.Value.ToString("yyyy-MM-dd HH:mm") + ":59.998'";
                sql += " AND CONVERT(NVARCHAR(MAX), Pedido.Obs) NOT LIKE 'Manutencao de Pedido.%'";
                if (intSelecionados > 0)
                {
                    sql += " AND Pedido.Operador IN(" + strIDPperadores.ToString() + ")";
                }

                sql += " GROUP BY Pedido.Status";

                //Agrupado por Status
                dt = Conexao.GetTable(sql, false);
                dgvRelatorio.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvRelatorio.Rows.Add(row[0], row[1], row[2]);
                }
                dgvRelatorio.ClearSelection();

                //Agrupado por pagamentos
                sql = "SELECT ";
                sql += "PG.Tipo_Pagamento,";
                sql += " SUM(PG.VALOR - PG.TROCO) AS Valor, count(*) AS Reg";
                sql += " FROM pedido";
                sql += " INNER JOIN PEDIDO_PAGAMENTO PG ON PEDIDO.PEDIDO = PG.PEDIDO";
                sql += " LEFT OUTER JOIN Operadores OP ON OP.ID_Operador = PEDIDO.OPERADOR";
                sql += " WHERE Pedido.Status IN(2, 5)";
                if (intSelecionados > 0)
                {
                    sql += " AND Pedido.Operador IN(" + strIDPperadores.ToString() + ")";
                }
                sql += " AND Pedido.Data_cadastro BETWEEN '" + dtpDe.Value.ToString("yyyy-MM-dd HH:mm") + ":00.000' AND '" + dtpAte.Value.ToString("yyyy-MM-dd HH:mm") + ":59.998'";
                sql += " GROUP BY PG.Tipo_Pagamento";

                //Agrupado por Status
                dt = Conexao.GetTable(sql, false);
                dgvPagamentos.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvPagamentos.Rows.Add(row[0], row[1], row[2]);
                }
                dgvPagamentos.ClearSelection();

                //Agrupado por Tipo
                sql = "SELECT ";
                sql += "CASE WHEN ISNULL(Pedido.Entrega, 1) = 1 THEN 'ENTREGA' ELSE 'BALCAO' END AS Tipo,";
                sql += " SUM(PG.VALOR - PG.TROCO) AS Valor, count(*) AS Reg";
                sql += " FROM pedido";
                sql += " INNER JOIN PEDIDO_PAGAMENTO PG ON PEDIDO.PEDIDO = PG.PEDIDO";
                sql += " LEFT OUTER JOIN Operadores OP ON OP.ID_Operador = PEDIDO.OPERADOR";
                sql += " WHERE Pedido.Status IN(2, 5)";
                if (intSelecionados > 0)
                {
                    sql += " AND Pedido.Operador IN(" + strIDPperadores.ToString() + ")";
                }
                sql += " AND Pedido.Data_cadastro BETWEEN '" + dtpDe.Value.ToString("yyyy-MM-dd HH:mm") + ":00.000' AND '" + dtpAte.Value.ToString("yyyy-MM-dd HH:mm") + ":59.998'";
                sql += " GROUP BY Pedido.Entrega";

                //Agrupado por tipo de pedido
                dt = Conexao.GetTable(sql, false);
                dgvTipo.Rows.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    dgvTipo.Rows.Add(row[0], row[1], row[2]);
                }
                dgvTipo.ClearSelection();

            }
            catch
            {

            }
        }
    }
}
