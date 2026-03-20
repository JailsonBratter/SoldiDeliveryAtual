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
    public partial class frmReforco : Form
    {
        Caixa caixa = new Caixa();
        mdiPrincipal mdiP;

        public frmReforco(mdiPrincipal mdi)
        {
            InitializeComponent();
            mdiP = mdi;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            double reforco = 0;
            reforco = Double.Parse(txtReforco.Text);
            if (!caixa.Reforco(int.Parse(mdiP.stsRodape.Items[3].Text), reforco))
            {
                MessageBox.Show("Erro ao registrar reforço!", "Reforço", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                /*
                printPreviewDialog1.Document = printDocument1;
                printPreviewDialog1.PrintPreviewControl.Zoom = 1.0;
                printPreviewDialog1.ShowDialog();
                */
                txtReforco.Enabled = false;
                btnOK.Enabled = false;
                btnSair.Focus();
            }
        }

        private void txtReforco_KeyPress(object sender, KeyPressEventArgs e)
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
                if (txtReforco.Text.IndexOf(",", 0) > 0)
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

        private void frmReforco_Load(object sender, EventArgs e)
        {
            txtReforco.Focus();
        }

        private void frmAReforco_Activated(object sender, EventArgs e)
        {
            txtReforco.Focus();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string strReforco = "";
            Graphics  g = e.Graphics;
            Font Font = new Font("Arial", 12, FontStyle.Bold );

            strReforco = "SPLIT" + "\r\n";
            strReforco += "COMPROVANTE DE REFORCO" + "\r\n";
            strReforco += "Valor: " + txtReforco.Text + "\r\n";
            g.DrawString(strReforco, Font, Brushes.Blue, 0, 0);
        }

    }
}
