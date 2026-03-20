using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Classes;
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmTransferencia : Form
    {
        public string strValor = "";
        private bool comandaValidada = false;
        private Comanda Comanda = new Comanda();
        
        private int comandaNumero = 0;

        public frmTransferencia()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirma_Click(object sender, EventArgs e)
        {
            btnConfirma.Enabled = false;
            comandaNumero = Funcoes.strToInt(txtComanda.Text.Trim());

            //Validação para não permitir lançamento com TX com valor 0
            if (chkEntrega.CheckState == CheckState.Checked && Funcoes.ConvertstrToDecimal(txtTaxaEntrega.Text) <= 0)
            {
                MessageBox.Show("Valor da taxa de entrega não pode ser menor ou igual a 0 (ZERO)","Transferência de comanda", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            switch (Comanda.F_Status(comandaNumero.ToString()))
            {
                case 0:
                case 2:
                    if (Comanda.F_Comanda(comandaNumero.ToString()))
                    {
                        comandaValidada = true;
                    }
                    else
                    {
                        comandaValidada = false;
                    }
                    break;
                case 99:
                    lblResultado.Text = "Resultado: Comanda não encontrada";
                    lblResultado.ForeColor = System.Drawing.Color.Red;
                    MessageBox.Show("Comanda não encontrada!.", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    comandaValidada = false;
                    break;

            }
            if (comandaValidada)
            {
                try
                {
                    foreach (DataRow row in Program.ped.PedidoItens.dtItens.Rows)
                    {
                        if (!Comanda.F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", row[2].ToString(), double.Parse(row[3].ToString()), double.Parse(row[5].ToString()), 97))
                        {
                            MessageBox.Show("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                            Funcoes.GravarLog("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                        }
                    }
                    //Rotina para inclusão da tx de entrega
                    if (chkEntrega.CheckState == CheckState.Checked)
                    {

                        if (!Comanda.F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", Global.PLUTaxaEntrega, 1, Funcoes.strToDouble(txtTaxaEntrega.Text), 97))
                        {
                            MessageBox.Show("Erro ao tentar transferir o produto: " + Global.PLUTaxaEntrega + " - TAXA DE ENTREGA" );
                            Funcoes.GravarLog("Erro ao tentar transferir o produto: " + Global.PLUTaxaEntrega + " - TAXA DE ENTREGA");
                        }
                    }

                    Comanda.F_Confirma(comandaNumero);
                    lblResultado.Text = "Resultado: Comanda transferida com sucesso!";
                    lblResultado.ForeColor = System.Drawing.Color.Blue;
                    //Salvar pedido
                    //Qdo tratar-se de uma TRANSFERÊNCIA DE COMANDA.
                    if (!(Program.ped.PedidoPagamentos.dtPgto.Rows.Count > 0))
                    {
                        Program.ped.obs = "** COMANDA: " + txtComanda.Text.Trim() + " **";
                        if (!Program.ped.insert())
                        {
                            MessageBox.Show("Erro na INCLUSÃO DO PEDIDO.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            return;
                        }
                    }

                    strValor = "OK|" + txtComanda.Text.Trim();
                    Global.bolPedRecebido = true;
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(2000);
                    btnSair.PerformClick();
                }
                catch (Exception er)
                {
                    MessageBox.Show("Erro ao tentar TRANSFERIR A COMANDA!.\n\r" + er.Message.ToString(), "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                btnConfirma.Enabled = true;
            }

        }

        private void txtComanda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtComanda.Text.Trim().Length == 0)
                {
                    e.Handled = true;
                }
                else
                {
                    if (Global.ObrigaLeituraComanda)
                    {
                        if (txtComanda.Text.ToUpper().Substring(0, 1) != "W")
                        {
                            MessageBox.Show("Leitura da Comanda Obrigatória", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            txtComanda.Text = "";
                            return;
                        }
                        else
                        {
                            txtComanda.Text = txtComanda.Text.Replace("W", "").Replace("w","");
                            txtComanda.ForeColor = System.Drawing.Color.Black;
                        }
                    }
                    //txtComanda.Text = txtComanda.Text.Replace("W", "");
                    if (Funcoes.IsNumeric(txtComanda.Text))
                    {
                        lblResultado.Text = "Aguarde.. transferindo para comanda.";
                        btnConfirma.PerformClick();
                        btnSair.Focus();
                    }
                }
            }
        }

        private void frmTransferencia_Load(object sender, EventArgs e)
        {
            if (Global.ObrigaLeituraComanda)
            {
                txtComanda.ForeColor = System.Drawing.Color.White;
            }
            else
            {
                txtComanda.ForeColor = System.Drawing.Color.Black;
            }
            txtComanda.Focus();
        }

        private void frmTransferencia_Activated(object sender, EventArgs e)
        {
            txtComanda.Focus();
        }

        private void chkEntrega_CheckStateChanged(object sender, EventArgs e)
        {
            if (chkEntrega.CheckState == CheckState.Checked)
            {
                txtTaxaEntrega.Enabled = true;
                txtTaxaEntrega.Text = Global.TaxaEntrega.ToString("N2");
                txtTaxaEntrega.Focus();
            }
            else
            {
                txtTaxaEntrega.Enabled = false;
                txtTaxaEntrega.Text = "0,00";
            }
        }

        private void chkEntrega_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEntrega.CheckState == CheckState.Checked)
            {
                txtTaxaEntrega.Enabled = true;
                txtTaxaEntrega.Text = Global.TaxaEntrega.ToString("N2");
                txtTaxaEntrega.Focus();
            }

        }
    }
}
