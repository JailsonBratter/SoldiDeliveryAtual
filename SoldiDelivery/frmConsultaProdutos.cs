using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Classes;
using SoldiDelivery.dao;

namespace SoldiDelivery
{
    public partial class frmConsultaProdutos : Form
    {
        frmPedido instPed;
        private string codigoProd;

        public frmConsultaProdutos(frmPedido frmPed)
        {
            InitializeComponent();
            instPed = frmPed;
            txtDescricao.Text = instPed.txtCodigo.Text;
        }
        public string codigo
        {
            get { return codigoProd; }
            set { codigoProd = value; }
        }

        private void frmConsultaProdutos_Load(object sender, EventArgs e)
        {
            txtDescricao.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDescricao_TextChanged(object sender, EventArgs e)
        {
            String sql = "SELECT Mercadoria.PLU, EAN = ISNULL(EAN.EAN, ''), Descricao, Preco, Peso_Variavel FROM Mercadoria LEFT OUTER JOIN EAN ON Mercadoria.PLU = EAN.PLU WHERE LEN(RTRIM(LTRIM(Mercadoria.PLU))) > 0 ";
            //Caso tenha digitado algo no codigo
            if (txtCodigo.Text.Trim().Length > 0)
            {
                sql += " AND (Mercadoria.PLU = '" + txtCodigo.Text.Trim() + "'";
                if (txtCodigo.Text.Trim().Length > 6 || txtDescricao.Text.Trim().Length > 0)
                {
                    sql += " OR EAN.EAN LIKE '%" + txtCodigo.Text.Trim() + "%'";
                }
                sql += ")";
            }
            //Caso tenha digitado algo na descricao
            if (txtDescricao.Text.Trim().Length > 0)
            {
                sql += " AND Mercadoria.Descricao LIKE '%" + txtDescricao.Text.Trim().Replace(' ', '%') + "%'";
            }

            if (txtCodigo.Text.Trim().Length <= 0  && txtDescricao.Text.Trim().Length <= 0)
            {
                dgvDados.DataSource = null;
            }
            else
            {
                DataTable rs = Conexao.GetTable(sql, false);
                if (rs != null)
                {
                    dgvDados.DataSource = null;
                    dgvDados.DataSource = rs;
                    if (rs.Rows.Count > 0)
                    {
                        dgvDados.Columns[2].Width = 300;
                    }
                    //dgvDados.DataB
                }
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            String sql = "SELECT Mercadoria.PLU, EAN = ISNULL(EAN.EAN, ''), Descricao, Preco, Peso_Variavel FROM Mercadoria LEFT OUTER JOIN EAN ON Mercadoria.PLU = EAN.PLU WHERE LEN(RTRIM(LTRIM(Mercadoria.PLU))) > 0 ";
            //Caso tenha digitado algo no codigo
            if (txtCodigo.Text.Trim().Length > 0)
            {
                sql += " AND (Mercadoria.PLU = '" + txtCodigo.Text.Trim() + "'";
                if (txtCodigo.Text.Trim().Length > 6 || txtDescricao.Text.Trim().Length > 0)
                {
                    sql += " OR EAN.EAN LIKE '%" + txtCodigo.Text.Trim() + "%'";
                }
                sql += ")";
            }
            //Caso tenha digitado algo na descricao
            if (!txtDescricao.Equals(""))
            {
                sql += " AND Mercadoria.Descricao LIKE '%" + txtDescricao.Text.Trim() + "%'";
            }

            if (txtCodigo.Equals("") && txtDescricao.Equals(""))
            {
                dgvDados.DataSource = null;
            }
            else
            {
                DataTable rs = Conexao.GetTable(sql, false);
                if (rs != null)
                {
                    dgvDados.DataSource = null;
                    dgvDados.DataSource = rs;
                    dgvDados.Columns[2].Width = 300;
                    dgvDados.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    //dgvDados.DataB
                }
            }

        }

        private void txtDescricao_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvDados.RowCount > 0)
            {
                dgvDados.Focus();
            }
        }

        private void frmConsultaProdutos_Activated(object sender, EventArgs e)
        {
            txtDescricao.Focus();
        }

        private void dgvDados_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (dgvDados.Rows.Count > 0)
                {
                    codigo = dgvDados.CurrentRow.Cells[0].Value.ToString();
                    this.Close();
                }
            }
        }


    }
}
