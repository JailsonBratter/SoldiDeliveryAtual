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
    public partial class frmPedidoManutencao : Form
    {

        public frmPedidoManutencao()
        {
            InitializeComponent();
            txtPedido.Text = Program.ped.pedido;
            switch (Program.ped.status)
            {
                case 4:
                    txtStatus.Text = "AGUARDANDO LIBERAÇÃO";
                    break;
                case 5:
                    txtStatus.Text = "TRÂNSITO";
                    break;
                case 3:
                    txtStatus.Text = "CANCELADO";
                    break;
                case 2:
                    txtStatus.Text = "ENTREGUE";
                    break;
            }
            txtCodCliente.Text = Program.cli.Codigo;
            txtNome.Text = Program.cli.Nome;
            txtDataCadastro.Text = Program.ped.data_Cadastro.ToString("dd/MM/yyyy");
            txtDataEntrega.Text = Program.ped.data_Entrega.ToString("dd/MM/yyyy");
            txtValor.Text = Program.ped.total.ToString("N2");
            txtEntregador.Text = Program.ped.entregador;



            //Carregando objetos
            //Carregando Itens
            foreach (DataRow row in Program.ped.PedidoItens.dtItens.Rows)
            {
                dgvItens.Rows.Add(imageList2.Images[0], row[7], row[2], row[11], row[3], row[5], row[6]);
            }

            foreach (DataRow row in Program.ped.PedidoPagamentos.dtPgto.Rows)
            {
                dgvRecebimento.Rows.Add(row[9], row[1], row[0], row[7]);
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnImprimePedido_Click(object sender, EventArgs e)
        {

        }

        private void frmPedidoManutencao_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            if (Global.TelaDePedido == 1)
            {
                btnEntrega.Visible = false;
                btnImprimePedido.Visible = false;
                btnRecupera.Visible = false;
            }

            dgvItens.ClearSelection();
            dgvRecebimento.ClearSelection();
            if (txtStatus.Text == "AGUARDANDO LIBERAÇÃO")
            {
                btnRecupera.Enabled = true;
            }
            else
            {
                if (Program.ped.status == 5 && !Program.ped.entrega)
                {
                    btnRecupera.Enabled = true;
                } 
                else
                {
                    btnRecupera.Enabled = false;
                }
            }
        }

        private void dgvItens_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0)
            {
                if (!Program.ped.numero_pedido_origem.Equals(""))
                {
                    MessageBox.Show("Pedido RAPPI ou MARKET PLACE, manutenção apenas pela plataforma própria.","MarketPlace", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            else if( e.ColumnIndex > 0 && e.RowIndex >= 0)
            {
                string strModo = "";
                DataRow[] row = Program.ped.PedidoItens.dtItensObs.Select("Id = " + dgvItens.Rows[e.RowIndex].Cells[1].Value.ToString());
                dgvObservacao.Rows.Clear();
                foreach (DataRow rowO in row)
                {
                    strModo = (rowO[5].Equals("C") ? "COM" : (rowO[5].Equals("S") ? "SEM" : ""));
                    dgvObservacao.Rows.Add(imageList2.Images[0], strModo, rowO[4]);
                }
                dgvObservacao.ClearSelection();
            }
        }

        private void btnRecupera_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja efetuar manutenção deste pedido?", "Manutenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Program.ped.CancelaPedido();
                frmDelivery fDelivery = new frmDelivery(true);
                fDelivery.ShowDialog();
                this.Close();
            }
        }
    }
}
