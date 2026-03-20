using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Code;
using SoldiDelivery.Classes;

namespace SoldiDelivery
{
    public partial class frmComanda : Form
    {
        public frmComanda()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtComanda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (Global.ObrigaLeituraComanda)
                {
                    if (txtComanda.Text.Substring(0,1) != "W")
                    {
                        MessageBox.Show("Leitura da Comanda Obrigatória", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtComanda.Text = "";
                        return;
                    }
                    else
                    {
                        txtComanda.Text = txtComanda.Text.Replace("W", "");
                        txtComanda.ForeColor = System.Drawing.Color.Black;
                    }
                }

                if (txtComanda.Text.Trim().Length == 0)
                {
                    e.Handled = true;
                }
                else
                {
                    if (Funcoes.IsNumeric(txtComanda.Text))
                    {
                        Comanda cmd = new Comanda();
                        switch (cmd.F_Status(txtComanda.Text))
                        {
                            case 0:
                            case 2:
                                btnConfirma.PerformClick();
                                btnSair.Focus();
                                break;
                            case 3:
                            case 4:
                                MessageBox.Show("Comanda BLOQUEADA. Favor avisar responsável.", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                Program.ped.NumeroCoomanda = 0;
                                txtComanda.Focus();
                                break;
                            case 99:
                                MessageBox.Show("Comanda inválida.", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                                Program.ped.NumeroCoomanda = 0;
                                txtComanda.Focus();
                                break;
                        }
                    }
                }
            }

        }

        private void btnConfirma_Click(object sender, EventArgs e)
        {
            if (!txtComanda.Text.Equals(""))
            {
                Program.ped.NumeroCoomanda = Funcoes.strToInt(txtComanda.Text);
                this.Close();
            }
        }

        private void frmComanda_Load(object sender, EventArgs e)
        {
            this.Location = new Point(150, 170);
            txtComanda.Focus();
        }

        private void txtComanda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!e.KeyChar.ToString().Equals("\b") && !e.KeyChar.ToString().Equals("\r"))
            {
                //KeysConverter converter = new KeysConverter();
                //if ("0123456789".IndexOf(e.KeyChar) < 0)
                //{
                //    e.Handled = true;
                //    // return;
                //}
                //else
                //{
                //    Program.ped.NumeroCoomanda = Funcoes.strToInt(txtComanda.Text);
                //}
            }

        }

        private void frmComanda_Activated(object sender, EventArgs e)
        {
            txtComanda.Focus();
            if (Global.ObrigaLeituraComanda)
            {
                txtComanda.ForeColor = System.Drawing.Color.White;
            }
        }
    }
}
