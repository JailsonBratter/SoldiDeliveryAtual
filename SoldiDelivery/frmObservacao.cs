using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SoldiDelivery
{
    public partial class frmObservacao : Form
    {
        public string strObservacao = "";
        public frmObservacao(string strObs)
        {
            InitializeComponent();
            txtObservacao.Text  = strObs;
        }

        private void txtObservacao_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Se pressionar a tecla ENTER ou TAB
            if (e.KeyChar == 13 || e.KeyChar == 9)
            {
                e.Handled = true;
                Program.ped.obs += txtObservacao.Text.Trim();
                this.strObservacao = Program.ped.obs;
                this.Close();
            }
            // Se pressionar a tecla ESC
            else if (e.KeyChar == 27)
            {
                e.Handled = true;
                this.Close();
            }
            // Se pressionar a tecla ' OU "
            else if (e.KeyChar == 34 || e.KeyChar == 39)
            {
                e.Handled = true;
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Program.ped.obs = txtObservacao.Text.Trim();
            this.Close();
        }
    }
}
