using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmProdutoQuantidade : Form
    {
        public double dblNovaQuantidade = 0;

        public frmProdutoQuantidade(double Qtde)
        {
            InitializeComponent();
            dblNovaQuantidade = (Qtde <= 0 ? 1 : Qtde); 
        }

        private void frmProdutoQuantidade_Load(object sender, EventArgs e)
        {
            txtQuantidade.Focus();
            txtQuantidade.Text = dblNovaQuantidade.ToString();
            txtQuantidade.SelectionLength = txtQuantidade.Text.Length;
        }

        private void txtQuantidade_KeyPress(object sender, KeyPressEventArgs e)
        {
            Double dblQtde = 0;
            int intCaracteres = 0;
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                //Testa se o conteúdo é composto por números
                if (Funcoes.strToDouble(txtQuantidade.Text) > 0)
                {
                    dblQtde = Double.Parse(txtQuantidade.Text);
                    intCaracteres = dblQtde.ToString("N3").Length ;
                    if (Program.pro.Pesado != true && dblQtde.ToString("N3").Substring((intCaracteres -3), 3) != "000"  )
                    {
                        MessageBox.Show("Não é permitido quantidade fracionada quando o produto não tem peso variável", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtQuantidade.Text = dblNovaQuantidade.ToString();
                        txtQuantidade.SelectionLength = txtQuantidade.Text.Length;
                        return;
                    }

                    dblNovaQuantidade = dblQtde;
                    this.Close();
                }
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                dblNovaQuantidade = Double.Parse(txtQuantidade.Text);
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
                if (txtQuantidade.Text.IndexOf(",", 0) > 0)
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
            else
            {
                e.Handled = false;
            }

        }
    }
}
