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
    public partial class frmLogin : Form
    {
        public Operador Operador = new Operador();
        bool soAutentica = false;
        private DateTime dtInicio, dtFim; 
        public frmLogin(bool somenteAutenticar = false)
        {
            this.soAutentica = somenteAutenticar;
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Operador.OperadorCons(txtUsuario.Text, txtSenha.Text, soAutentica))
            {
                if (!soAutentica)
                {
                    Program.user = Operador;
                }
                this.DialogResult = DialogResult.OK;

            }
            else
            {
                MessageBox.Show("Operador ou Senha inválidos!", "Operador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsuario.Focus();
                this.DialogResult = DialogResult.No;
            }
        }

        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {

                SendKeys.Send("{TAB}");
            }
        }

        private void txtSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            bool senhaDigitada = false;
            string senhaCripty = "";

            if (txtSenha.Text.Equals(""))
            {
                dtInicio = DateTime.Now;
            }

            if (e.KeyChar != 27 && e.KeyChar != 8 && e.KeyChar != 13 && (e.KeyChar < 48 && e.KeyChar >57) && e.KeyChar != 83)
            {
                e.Handled = true;
            }
            else
            {
                if (e.KeyChar == 13)
                {
                    dtFim = DateTime.Now;
                    TimeSpan timeSpan = (dtInicio - dtFim);
                    txtSenha.Text = txtSenha.Text.Replace("S", "");
                    senhaCripty = txtSenha.Text;

                    if (timeSpan.Milliseconds < -200)
                    {
                        senhaDigitada = true;
                    }

                    if (txtSenha.Text.Length == 9)
                    {
                        if (senhaDigitada)
                        {
                            MessageBox.Show("Senha inválida!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                        senhaCripty = txtSenha.Text.Substring(2, 1) + txtSenha.Text.Substring(4, 1) + txtSenha.Text.Substring(6, 1) + txtSenha.Text.Substring(8, 1);
                    }
                    else if (txtSenha.Text.Length == 8 && senhaDigitada == false)
                    {
                        senhaCripty = txtSenha.Text.Substring(1, 1) + txtSenha.Text.Substring(3, 1) + txtSenha.Text.Substring(5, 1) + txtSenha.Text.Substring(7, 1);
                    }

                    txtSenha.Text = senhaCripty;

                    try
                    {

                        if (Global.TelaDePedido != 1)
                        {
                            if (!txtSenha.Text.Equals(""))
                            {
                                Operador = new Operador(txtSenha.Text, soAutentica);
                                if (!Operador.nome.Equals(""))
                                {
                                    if (!soAutentica)
                                    {
                                        Program.user = Operador;
                                    }

                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                            }
                            if (Operador.nome.Equals(""))
                            {
                                MessageBox.Show("Operador não encontrado", "Operador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }
                            txtUsuario.Text = Operador.nome;

                        }
                        else
                        {
                            if (!txtUsuario.Text.Equals("") && !txtSenha.Text.Equals(""))
                            {
                                Operador = new Operador(txtUsuario.Text, txtSenha.Text, soAutentica);
                                if (!Operador.nome.Equals(""))
                                {
                                    if (!soAutentica)
                                    {
                                        Program.user = Operador;
                                    }
                                    this.DialogResult = DialogResult.OK;
                                    this.Close();
                                }
                            }
                            if (Operador.nome.Equals(""))
                            {
                                MessageBox.Show("Operador não encontrado", "Operador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                        btnOK.Focus();
                    }
                    catch
                    {
                        MessageBox.Show("Operador não encontrado", "Operador", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

            }

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            pictureBox1.Load(AppDomain.CurrentDomain.BaseDirectory.ToString() + "logoCupom.jpg");
            if (Global.TelaDePedido != 1)
            {
                txtUsuario.Enabled = false;
                txtSenha.Focus();
            }
            else
            {
                txtUsuario.Enabled = true;
                txtUsuario.Focus();
            }

            //Checa se há Rappi habilitado
            Program.usaRappi = !Global.RappiAPI.Equals("");
        }
    }
}
