using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.dao;

namespace SoldiDelivery
{
    public partial class frmMotivoCancelamento : Form
    {
        public string strValor = "";
        string strLegenda = "";

        public frmMotivoCancelamento(string Legenda)
        {
            InitializeComponent();
            strLegenda = Legenda;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            strValor = "";
            this.Close();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            strValor = txtTexto.Text.Trim();
            this.Close();
        }

        private void frmMotivoCancelamento_Load(object sender, EventArgs e)
        {
            lblLegenda.Text = strLegenda;
            txtTexto.Focus();
        }

        private void txtTexto_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Valida())
                {
                    strValor = txtTexto.Text.Trim();
                    this.Close();
                }
                else
                {
                    e.Handled = true;
                    return;
                }
            }
        }
        private bool Valida()
        {
            try
            {
                if (txtTexto.Text.Trim().Length < 4)
                {
                    MessageBox.Show("É necessário no mínimo 4 caracteres para o motivo", "Texto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        private void frmMotivoCancelamento_Activated(object sender, EventArgs e)
        {
            txtTexto.Focus();
        }
    }
}
