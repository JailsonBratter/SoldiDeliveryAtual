using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Sql;
using System.Diagnostics;
using SoldiDelivery.dao;
using SoldiDelivery.Classes;

namespace SoldiDelivery
{
    public partial class frmRecebimento : Form
    {
        frmPedido instPed; //objeto do tipo frmPedido que será usado dentro da classe
        Finalizadora fin; //Cria objeto FIN para conter informações das Finalizadoras
        Cliente cli;
        public DataTable dtPgto = new DataTable();
        public DataTable dtCheque = new DataTable();

        PedidoPagamento Pgto;

        private Double dblValorTotal = 0;
        private Double dblValorRecebido = 0;
        private Double dblValorTotalRecebido = 0;
        private Double dblTroco = 0;

        public frmRecebimento(frmPedido frmPed) //recebe por parametro um objeto do tipo Form1
        {
            InitializeComponent();
            instPed = frmPed;
            //Instancia Cliente
            cli = new Cliente();
            cli.ClienteCons(instPed.txtCodigoCliente.Text);
            //Pega dados para pagamento
            lblTotalPagar.Text = instPed.txtSubTotal.Text.ToString();
            dgvPgto = instPed.dgvPgto;
            dblValorTotal = Double.Parse(lblTotalPagar.Text); 
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (Pgto != null)
            {
                dtPgto = Pgto.dtPgto;
                dtCheque = Pgto.dtCheque;
            }
            this.Close();
        }

        private void frmRecebimento_Load(object sender, EventArgs e)
        {
            
            //dgvForma.RowHeadersVisible = false;
            DataTable rs = new DataTable(); // Criar DataTable
            rs = Conexao.GetTable("SELECT Nro_Finalizadora AS Finalizadora, Finalizadora As Nome FROM FINALIZADORA", false);
            foreach (DataRow row in rs.Rows)
            {
                dgvForma.Rows.Add(row[0], row[1]);
                //dgvForma.DataSource = rs;
                //dgvForma.Columns[0].HeaderText = "Nro";
                dgvForma.Columns[0].Width = 30;
                dgvForma.Columns[1].Width = 200;
            }
            //Instacia para recebimento
            //Pgto = new PedidoPagamento(); //Instancia Objeto
            //Pgto.NovoPagamento();
            txtForma.Focus();
        }

        private void dgvForma_KeyDown(object sender, KeyEventArgs e)
        {
            int intLinha = 0;
            if (e.KeyCode == Keys.Enter)
            {
                //Comanda abaixo impede que o sistema movimente o cursor para próxima linha, desta forma a seleção permance na linha selecionada
                e.Handled = true;
                intLinha = dgvForma.SelectedRows[0].Index;
                txtForma.Text = (dblValorTotal - dblValorTotalRecebido).ToString("N2"); // dgvForma.Rows[intLinha].Cells[0].Value.ToString();
                txtForma.Focus();
             }
        }

        private void txtForma_TextChanged(object sender, EventArgs e)
        {
            //Seleciona a linha do GRID View
            foreach (DataGridViewRow  row in dgvForma.Rows)
            {
                if (dgvForma.Rows[row.Index].Cells[0].Value.ToString().Trim() == txtForma.Text.Trim())
                {
                    dgvForma.Rows[row.Index].Selected = true;
                }
                else
                {
                    dgvForma.Rows[row.Index].Selected = false;
                }
 
            }
        }

        private void txtForma_KeyPress(object sender, KeyPressEventArgs e)
        {
            fin = new Finalizadora();
            if (e.KeyChar == 13)
            {
                //Valida se impressora existe
                if (!fin.FinalizadoraDAO(int.Parse(txtForma.Text)))
                {
                    MessageBox.Show("Finalizaodra inválida!");
                    e.Handled = true;
                    txtForma.Focus();
                }
                else
                {
                    if (fin.Nome.IndexOf("HEQUE") > 0)
                    {
                        pnlCheque.Enabled = true;
                        txtRecebido.Enabled = false;
                        txtCPFCNPJ.Focus();
                        return;
                    }
                    else
                    {
                        pnlCheque.Enabled = false;
                    }
                    txtRecebido.Text = (dblValorTotal - dblValorTotalRecebido).ToString("N2");
                    txtRecebido.Focus();
                }
            }
        }

        private void frmRecebimento_Activated(object sender, EventArgs e)
        {
            txtForma.Focus();
        }

        private void txtRecebido_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                dblValorRecebido = Double.Parse(txtRecebido.Text);

                if (dblValorRecebido > dblValorTotal && fin.Troco == false)
                {
                    MessageBox.Show("Esta finalizadora não permite TROCO!");
                    e.Handled = true;
                    return;
                }
                if (fin.Nome == "CADERNETA" && (dblValorRecebido > (cli.Limite - cli.Utilizado)))
                {
                    MessageBox.Show("Saldo insuficiente!" + (char)13 + (char)10 + "Saldo disponível: " + (cli.Limite - cli.Utilizado).ToString("N2"),"Negado",MessageBoxButtons.OK,MessageBoxIcon.Exclamation);
                    e.Handled = true;
                    return;
                }

                //Atualiza variaveis
                dblValorRecebido = Double.Parse(txtRecebido.Text);
                dblValorTotalRecebido += dblValorRecebido;
                //dblValorTotal = dblValorTotal - dblValorRecebido;
                lblTotalRecebido.Text = dblValorTotalRecebido.ToString("N2");

                Program.ped.PedidoPagamentos.vencimento = DateTime.Now.Date;
                Program.ped.PedidoPagamentos.filial = "MATRIZ";
                Program.ped.PedidoPagamentos.pedido = instPed.txtNroPedido.Text;
                Program.ped.PedidoPagamentos.cliente_fornecec = instPed.txtCodigoCliente.Text;
                Program.ped.PedidoPagamentos.tipo = 1;
                Program.ped.PedidoPagamentos.tipo_pagamento = fin.Nome;
                Program.ped.PedidoPagamentos.valor = Double.Parse(txtRecebido.Text);
                //Checa a finalizadora vai gerar troco
                if ((dblValorTotal - dblValorTotalRecebido) <= 0)
                {
                    Program.ped.PedidoPagamentos.troco = ((dblValorTotal - dblValorTotalRecebido) * -1);
                }
                Program.ped.PedidoPagamentos.finalizadora = fin.Nro;
                //Se o pagamento for efetuado em cheque
                if (fin.Nome.IndexOf("HEQUE") > 0)
                {
                    Program.ped.PedidoPagamentos.banco = txtBanco.Text;
                    Program.ped.PedidoPagamentos.agencia = txtAgencia.Text;
                    Program.ped.PedidoPagamentos.numero = txtNumero.Text;
                    Program.ped.PedidoPagamentos.documento = instPed.txtNroPedido.Text;
                    Program.ped.PedidoPagamentos.emissao = DateTime.Now;
                    Program.ped.PedidoPagamentos.deposito = dtpDeposito.Value;
                }



                Program.ped.PedidoPagamentos.addItem();
                //Atualiza GRID da tela Recebimento
                dgvPagamentos.DataSource = Program.ped.PedidoPagamentos.dtPgto;
                
                //Atualiza GRID da tela que é compartilhada com a tela de Pedido
                dgvPgto.DataSource = Program.ped.PedidoPagamentos.dtPgto;

                if ((dblValorTotal - dblValorTotalRecebido) <= 0)
                {
                    dblTroco = ((dblValorTotal - dblValorTotalRecebido) * -1);
                    lblTroco.Text = dblTroco.ToString("N2");
                    txtRecebido.Text = "0,00";
                    txtForma.Enabled = false;
                    txtRecebido.Enabled = false;
                    Global.PedRecebido = true;
                    btnOK.Focus();
                }
                else
                {
                    txtRecebido.Text = (dblValorTotal - dblValorTotalRecebido) .ToString("N2");
                    txtForma.Focus();
                }


            }
                //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
 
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
                if (txtRecebido.Text.IndexOf(",", 0) > 0)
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            dtPgto = Program.ped.PedidoPagamentos.dtPgto;
            dtCheque = Program.ped.PedidoPagamentos.dtCheque;
            this.Close();
        }

        private void txtBanco_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void txtAgencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void txtConta_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void txtNumero_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void txtValor_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //caso a entrada de dados seja . ou , o sistema assume ,
            else if (e.KeyChar == 46 || e.KeyChar == 44)
            {
                e.KeyChar = (char)44;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void txtCPFCNPJ_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 27)
            {
                e.KeyChar = (char)27;
            }
            //Caso tenha pressionada o ESC
            else if (e.KeyChar == 8)
            {
                e.KeyChar = (char)8;
            }
            //Checa se foi digitado alguma outra letra que não um numero
            else if (e.KeyChar < 48 || e.KeyChar > 57)
            {
                e.Handled = true;
            }
        }

        private void btnCancela_Click(object sender, EventArgs e)
        {
            dtPgto.Clear();
        }

        private void txtObservacao_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                //Validação campo CPF/CNPJ
                if (txtCPFCNPJ.Text.Trim().Length < 11 || txtCPFCNPJ.Text.Trim().Length > 14)
                {
                    MessageBox.Show("O Numero digitado no campo CPF/CNPJ é inválido.");
                    return;
                }
                //Validação Banco, Agencia, Conta e Numero
                if (txtBanco.Text.Trim().Length <= 0 || txtAgencia.Text.Trim().Length <= 0 || txtConta.Text.Trim().Length <= 0 || txtNumero.Text.Trim().Length <= 0)
                {
                    MessageBox.Show("O Numero digitado em algum dos campos BANCO/AGENCIA/CONTA/NUMERO é inválido.");
                    return;
                }
                //Validação campo VALOR
                if (Double.Parse(txtValor.Text) <= 0)
                {
                    MessageBox.Show("O Valor do Cheque está com um campo inválido.");
                    return;
                }

                txtRecebido.Enabled = true;
                txtRecebido.Text = txtValor.Text;
                txtRecebido.Focus();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtRecebido_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvForma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvForma.Rows[e.RowIndex].Cells[0].Value.Equals(""))
            {
                txtForma.Text = dgvForma.Rows[e.RowIndex].Cells[0].Value.ToString();
            }

        }

        private void dgvForma_Click(object sender, EventArgs e)
        {

        }
    }
}
