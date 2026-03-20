using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Classes;

namespace SoldiDelivery
{
    public partial class frmEntregador : Form
    {
        DataTable dtEnt;
        private string entregador = "";
        Entregador ent;
        
        public string codigo
        {
            get { return entregador; }
            set { entregador = value; }
        }

        public frmEntregador(DataTable dat)
        {
            InitializeComponent();
            dtEnt = dat;
        }

        private void frmEntregador_Load(object sender, EventArgs e)
        {
            ent = new Entregador();
            if (ent.rs.Rows.Count > 0)
            {
                foreach (DataRow dt in ent.rs.Rows)
                {
                    dgvEntregador.Rows.Add(dt[0].ToString());
                }
            }
            txtEntregador.Focus();
        }
        private void CarregaDados(DataRow[] dtRows)
        {
        }

        //private void dgvEntregador_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    if (e.KeyChar == (char)13)
        //    {
        //        if (dgvEntregador.CurrentRow.Cells[0].Value != null)
        //        {
        //            codigo = dgvEntregador.CurrentRow.Cells[0].Value.ToString();
        //            this.Close();
        //        }
        //    }
        //    else if (e.KeyChar == (char)27)
        //    {
        //        codigo = "";
        //        e.Handled = true;
        //        this.Close();
        //    }
        //}

        private void dgvEntregador_KeyDown(object sender, KeyEventArgs e)
        {
            int novaLinha = 0;
            if (e.KeyCode == Keys.Enter)
            {
                novaLinha = dgvEntregador.CurrentCell.RowIndex;
                if (dgvEntregador.RowCount > 0)
                {
                    e.Handled = true;
                    codigo = dgvEntregador.Rows[novaLinha].Cells[0].Value.ToString();
                    this.Close();
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                codigo = "";
                e.Handled = true;
                this.Close();
            }
        }

        private void txtEntregador_TextChanged(object sender, EventArgs e)
        {
            if (txtEntregador.Text.Trim().Length > 0)
            {
                DataRow[] rows = ent.rs.Select("Nome LIKE '%" + txtEntregador.Text + "%'");
                if (rows.Length > 0)
                {
                    dgvEntregador.Rows.Clear();
                    foreach (DataRow dt in rows)
                    {
                        dgvEntregador.Rows.Add(dt[0].ToString());
                    }
                }
            }
            else
            {
                dgvEntregador.Rows.Clear();
                foreach (DataRow dt in ent.rs.Rows)
                {
                    dgvEntregador.Rows.Add(dt[0].ToString());
                }
            }
        }

        private void txtEntregador_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
            else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Enter)
            {
                dgvEntregador.Focus();
            }
        }

        private void frmEntregador_Activated(object sender, EventArgs e)
        {
            txtEntregador.Focus();
        }
    }
}
