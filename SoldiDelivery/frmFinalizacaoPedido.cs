using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SoldiDelivery.Imagens
{
    public partial class frmFinalizacaoPedido : Form
    {
        public int tela = 0;

        public frmFinalizacaoPedido()
        {
            InitializeComponent();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            tela = 0;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirma transferência do pedido: " + Program.ped.pedido.ToString() + " para comanda?","Transferência",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tela = 1;
                this.Close();
            }
            else
            {
                return;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tela = 2;
            this.Close();
        }

        private void frmFinalizacaoPedido_Load(object sender, EventArgs e)
        {
            btnCancelar.Focus();
        }
    }
}
