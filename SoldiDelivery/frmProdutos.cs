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
    public partial class frmProdutos : Form
    {
        public frmProdutos()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            if (!txtPesquisa.Text.Trim().Equals(""))
            {
                Produto prod = new Produto();
                DataTable dtProd = prod.Produtos(txtPesquisa.Text, false);
                if (dtProd != null)
                {
                    if (dtProd.Rows.Count > 0)
                    {
                        CarregaDados(dtProd);
                    }
                    else
                    {
                        dgvProdutos.Rows.Clear();
                    }
                }
                else
                {
                    dgvProdutos.Rows.Clear();
                }
            }

        }
        private void CarregaDados(DataTable dt)
        {
            dgvProdutos.Rows.Clear();
            foreach (DataRow row in dt.Rows)
            {
                dgvProdutos.Rows.Add(row["PLU"].ToString(), row["EAN"], row["Descricao"], row["Preco"], (row["Peso_Variavel"].ToString().Equals("PESO") ? "KG" : "UN"), row["Departamento"]);
            }
            dgvProdutos.ClearSelection();

        }

        private void frmProdutos_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
