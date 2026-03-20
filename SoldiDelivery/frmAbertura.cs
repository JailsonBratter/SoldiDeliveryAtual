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
    public partial class frmAbertura : Form
    {
        Caixa caixa = new Caixa();
        mdiPrincipal mdiP;
        public int status = 0;

        public frmAbertura(mdiPrincipal mdi)
        {
            InitializeComponent();
            mdiP = mdi;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            status = 0;
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            double fundo = 0;
            fundo = Double.Parse(txtFundo.Text);
            if (caixa.AbreDia(int.Parse(mdiP.stsRodape.Items[3].Text), DateTime.Today, fundo))
            {
                status = 1;
                txtFundo.Enabled = false;
                btnOK.Enabled = false;
                btnSair.Focus();                
            }
        }

        private void txtFundo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnOK.Focus();
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                this.Close();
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
                if (txtFundo.Text.IndexOf(",", 0) > 0)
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

        private void frmAbertura_Load(object sender, EventArgs e)
        {
            txtFundo.Focus();
        }

        private void frmAbertura_Activated(object sender, EventArgs e)
        {
            txtFundo.Focus();
        }
    }
}
