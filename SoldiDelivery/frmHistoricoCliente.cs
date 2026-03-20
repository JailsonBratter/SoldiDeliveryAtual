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
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmHistoricoCliente : Form
    {
        public DataTable dtItensResgate = null;
        public bool Resgatar = false;

        public frmHistoricoCliente()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void CarregaDados()
        {
            string sql = "";
            DataTable dt = new DataTable();
            sql = "SELECT Status = CASE WHEN Pedido.Status = 2 THEN 'CONCLUIDO' WHEN Pedido.Status = 3 THEN 'CANCELADO' WHEN Pedido.Status = 4 THEN 'PENDENTE' ELSE 'TRANSITO' END, Pedido.Pedido,";
            sql += " Cadastro = CONVERT(VARCHAR, Pedido.Data_Cadastro, 102), Pedido.Hora, Entrega = CONVERT(VARCHAR, Pedido.Data_Entrega, 102), Pedido.Total, Entregador = ISNULL(Pedido.Entregador, ''), StatusNro = ISNULL(Pedido.Status, 0), Operador";
            sql += " FROM Pedido INNER JOIN Cliente ON Pedido.Cliente_Fornec = Cliente.Codigo_Cliente";
            sql += " WHERE Pedido.Tipo = 1 AND Pedido.Cliente_Fornec = '" + Program.cli.Codigo.ToString() + "'";

            sql += " ORDER BY CONVERT(NUMERIC, Pedido.Pedido) DESC";

            dt = Conexao.GetTable(sql, false);
            //dgvPedidos.DataSource = dt;
            //dgvPedidos.Columns.Add(img);

            dgvPedidos.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                if (!row[0].ToString().Equals("------"))
                {
                    if (row[0].ToString().Equals("PENDENTE"))
                    {
                        dgvPedidos.Rows.Add(imageList1.Images[1], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                    }
                    else if (row[0].ToString().Equals("TRANSITO"))
                    {
                        dgvPedidos.Rows.Add(imageList1.Images[0], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                    }
                    else
                    {
                        dgvPedidos.Rows.Add(imageList1.Images[2], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                    }
                }
                //dgvPedidos.Rows.Add("", "", "", "", "", "", "", "0");
            }

        }

        private void frmHistoricoCliente_Load(object sender, EventArgs e)
        {
            this.Text = Program.cli.Codigo.ToString() + " - " + Program.cli.Nome;
            btnResgata.Enabled = true;
            CarregaDados();
        }


        private void dgvPedidos_SelectionChanged(object sender, EventArgs e)
        {
            int pedido = int.Parse(dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString());
            string sql = "select i.plu, m.descricao, i.qtde, i.unitario, i.total from pedido_itens i inner join mercadoria m on i.plu = m.plu";
            sql += " where";
            sql += " i.tipo = 1 and Pedido = " + pedido.ToString() + " order by id";

            dtItensResgate  = Conexao.GetTable(sql, false);
            dgvItens.Rows.Clear();
            foreach (DataRow row in dtItensResgate.Rows)
            {
                dgvItens.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
            }
        }

        private void btnResgata_Click(object sender, EventArgs e)
        {
            Resgatar = true;
            this.Close();
        }
    }
}
