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
    public partial class mdiPrincipal : Form
    {
        Operador Operador = new Operador();
        public static Caixa Caixa = new Caixa();

        public mdiPrincipal()
        {
            InitializeComponent();
            stsOperador.Text = Program.user.nome;
            stsCodigoOperador.Text = Program.user.codigo.ToString();
            Operador = Program.user;
            stsData.Text = "Data: " + DateTime.Today.ToString("dd-MM-yyyy");
            //Checa se o STATUS aberto
            if (Caixa.Aberto(Operador.codigo))
            {
                stsStatus.Text = "Status: ABERTO";
                stsStatus.ForeColor = System.Drawing.Color.Green;
                stsMovimento.Text = Caixa.ID_Movimento.ToString();
            }
            else
            {
                stsStatus.Text = "Status do caixa: FECHADO";
                stsStatus.ForeColor = System.Drawing.Color.Red;
                stsMovimento.Text = Caixa.ID_Movimento.ToString();
            }
            //Habilitar
            checaPedido1.timer.Enabled = true;
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (Global.TelaDePedido > 1)
            {
                if (Application.OpenForms.OfType<frmDelivery>().Count() <= 0)
                {
                    //Checa se o caixa está aberto
                    if (Caixa.status != 1)
                    {
                        if (MessageBox.Show("Caixa está fechado! Deseja efetuar abertura?", "Abertura", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            toolStrip.Items[3].PerformClick();
                            if (Caixa.Aberto(Operador.codigo))
                            {
                                stsStatus.Text = "Status: ABERTO";
                                stsStatus.ForeColor = System.Drawing.Color.Green;
                                stsMovimento.Text = Caixa.ID_Movimento.ToString();
                            }
                            else
                            {
                                stsStatus.Text = "Status do caixa: FECHADO";
                                stsStatus.ForeColor = System.Drawing.Color.Red;
                                stsMovimento.Text = Caixa.ID_Movimento.ToString();
                            }
                        }
                        else
                        {
                            return;
                        }
                        Program.IDMovimento = Caixa.ID_Movimento;
                    }

                    Program.IDMovimento = Caixa.ID_Movimento;

                    toolStrip.Visible = false;
                    //frmPedido novaForm = new frmPedido(this);
                    //novaForm.MdiParent = this;
                    //this.Close();
                    frmDelivery novaForm = new frmDelivery();
                    novaForm.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Formulario está ativo na memória.");
                }
            }
            else
            {
                if (Application.OpenForms.OfType<frmPedido>().Count() <= 0)
                {
                    //Checa se o caixa está aberto
                    if (Caixa.status != 1)
                    {
                        if (MessageBox.Show("Caixa está fechado! Deseja efetuar abertura?", "Abertura", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            toolStrip.Items[3].PerformClick();
                            if (Caixa.Aberto(Operador.codigo))
                            {
                                stsStatus.Text = "Status: ABERTO";
                                stsStatus.ForeColor = System.Drawing.Color.Green;
                                stsMovimento.Text = Caixa.ID_Movimento.ToString();
                            }
                            else
                            {
                                stsStatus.Text = "Status do caixa: FECHADO";
                                stsStatus.ForeColor = System.Drawing.Color.Red;
                                stsMovimento.Text = Caixa.ID_Movimento.ToString();
                            }
                        }
                        else
                        {
                            return;
                        }
                        Program.IDMovimento = Caixa.ID_Movimento;
                    }

                    Program.IDMovimento = Caixa.ID_Movimento;

                    toolStrip.Visible = false;
                    //frmPedido novaForm = new frmPedido(this);
                    //novaForm.MdiParent = this;
                    //this.Close();
                    frmPedido novaForm = new frmPedido();
                    //novaForm.ShowDialog();
                    novaForm.ShowDialog();

                }
                else
                {
                    MessageBox.Show("Formulario está ativo na memória.");
                }

            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmEntregas>().Count() <= 0)
            {
                frmEntregas f = new frmEntregas(this);
                f.MdiParent = this;
                f.Show();
            }
        }

        private void mdiPrincipal_Activated(object sender, EventArgs e)
        {
            if (toolStrip.Visible == false && Application.OpenForms.OfType<frmPedido>().Count() <= 0)
            {
                toolStrip.Visible = true;
            }
            toolStrip.Visible = true;
            //Checa se o STATUS aberto
            if (Caixa.Aberto(Operador.codigo))
            {
                stsStatus.Text = "Status: ABERTO";
                stsStatus.ForeColor = System.Drawing.Color.Green;
                stsMovimento.Text = Caixa.ID_Movimento.ToString();
                Caixa.status = 1;
            }
            else
            {
                stsStatus.Text = "Status do caixa: FECHADO";
                stsStatus.ForeColor = System.Drawing.Color.Red;
                stsMovimento.Text = Caixa.ID_Movimento.ToString();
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
            if (e.KeyChar == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmAbertura>().Count() <= 0)
            {
                if (Caixa.Aberto(Operador.codigo))
                {
                    Caixa.status = 1;
                    MessageBox.Show("Caixa aberto! Favor fechar movimento antes de iniciar abertura de um novo.", "Abertura", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
                frmAbertura abertura = new frmAbertura(this);
                abertura.ShowDialog();
                if (Caixa.Aberto(Operador.codigo))
                { }
                //Caixa.status = abertura.status;
                if (Caixa.status == 1)
                {
                    stsStatus.Text = "Status: ABERTO";
                    stsStatus.ForeColor = System.Drawing.Color.Green;
                    stsMovimento.Text = Caixa.ID_Movimento.ToString();
                }
                else
                {
                    stsStatus.Text = "Status do caixa: FECHADO";
                    stsStatus.ForeColor = System.Drawing.Color.Red;
                    stsMovimento.Text = Caixa.ID_Movimento.ToString();
                }
            }
        }
        //Reforço de caixa.
        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmReforco>().Count() <= 0)
            {
                if (!Caixa.Aberto(Operador.codigo))
                {
                    Caixa.status = 0;
                    MessageBox.Show("Caixa Fechado! Esta rotina só pode ser executada com o caixa aberto.", "Reforço", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                frmReforco reforco = new frmReforco(this);
                reforco.ShowDialog();
            }


        }
        //Sangria
        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmFechamento>().Count() <= 0)
            {
                frmFechamento f = new frmFechamento(this);
                f.MdiParent = this;
                f.Show();
            }
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmCliente>().Count() <= 0)
            {
                frmCliente fClienteCad = new frmCliente(this.Size, imageList2, null, "mdi");
                //fCliente.MdiParent = this;
                fClienteCad.ShowDialog();
            }
        }

        private void tspProdutos_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<frmProdutos>().Count() <= 0)
            {
                frmProdutos fProd = new frmProdutos();
                fProd.MdiParent = this;
                fProd.Show();
            }
        }

        private void mdiPrincipal_Load(object sender, EventArgs e)
        {
            if (Global.TelaDePedido == 1)
            {
                toolStripButton8.Enabled = false;
            }
            //''
            this.Text = "SOLDI Delivery. Versão: " + Application.ProductVersion.ToString() + " | Bratter e Bocco(11)5078-6121";
        }

        private void toolStripButton9_Click(object sender, EventArgs e)
        {
            frmConfigurador fConfig = new frmConfigurador();
            fConfig.ShowDialog();
        }
    }
}
