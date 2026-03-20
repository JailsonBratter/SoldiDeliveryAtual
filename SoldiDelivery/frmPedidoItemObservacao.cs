using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using SoldiDelivery.Code;

namespace SoldiDelivery
{
    public partial class frmPedidoItemObservacao : Form
    {
        private DataGridView dgvObs;
        private ImageList imgObs;
        private System.Drawing.Size fwh;
        private List<arrObservacao> arrList = new List<arrObservacao>();
        private string[] arrObs = null;

        public class arrObservacao
        {
            public string item { get; set; }
            public string valor { get; set; }
            public string pluAD { get; set; }
        }

        public frmPedidoItemObservacao(DataGridView gridDelivery, ImageList imgDelivery, System.Drawing.Size tamanhoTela)
        {
            InitializeComponent();
            dgvObs = gridDelivery;
            imgObs = imgDelivery;
            fwh = tamanhoTela;
        }

        private void frmPedidoItemObservacao_Load(object sender, EventArgs e)
        {
            //definindo layout do form
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            btnConfirma.ImageList = imgObs;
            btnConfirma.ImageIndex = 5;

            btnSair.ImageList = imgObs;
            btnSair.ImageIndex = 0;

            label2.Text = Program.pro.Descricao;

            GerarBotoesObervacao();

        }

        private void frmPedidoItemObservacao_Activated(object sender, EventArgs e)
        {
            this.Size = fwh;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GerarBotoesObervacao()
        {

            string sql = "";
            int intColunas = 0;
            int intColuna = 0;
            int i = 0;
            // Valores de referência para linha e coluna
            // Coluna = 0
            // Linha 71
            int intLinha = 0; //65
            double dblNroProdutos = 0;
            int intNroProdutos = 0;

            if (Program.pro.Obs.drObs.Rows.Count > 0)
            {
                if (!Program.pro.Obs.drObs.Rows[0][0].ToString().Equals(""))
                {

                    dblNroProdutos = Program.pro.Obs.drObs.Rows.Count;
                    intNroProdutos = Convert.ToInt32((dblNroProdutos) / 21);
                    //for (int i = 1; i <= intBotoes; i++)
                    foreach (DataRow row in Program.pro.Obs.drObs.Rows)
                    {
                        i++;
                        intColunas = intColunas + 1;
                        string name = "btnProd" + i.ToString().Trim().PadLeft(3, '0');

                        arrList.Add(new arrObservacao() { item = i.ToString().Trim().PadLeft(3, '0'), valor = "" });

                        Label lblDynamicLabel = new Label();
                        lblDynamicLabel.Name = name.Replace("btn", "lbl");
                        lblDynamicLabel.Text = Double.Parse(row[2].ToString()).ToString("N2");
                        lblDynamicLabel.TextAlign = ContentAlignment.MiddleRight;
                        lblDynamicLabel.Size = new System.Drawing.Size(40, 15);                        
                        lblDynamicLabel.Visible = false;
                        lblDynamicLabel.BringToFront();

                        Button btnDynamicButton = new Button();
                        btnDynamicButton.Name = name;
                        //btnDynamicButton.BackColor = Color.FromArgb(Program.arrCores[CorBotao - 1, 0], Program.arrCores[CorBotao - 1, 1], Program.arrCores[CorBotao - 1, 2]);
                        btnDynamicButton.Text = row[0].ToString();
                        btnDynamicButton.Tag = row[1].ToString();
                        btnDynamicButton.BackColor = System.Drawing.Color.Gray;
                        btnDynamicButton.TextAlign = ContentAlignment.MiddleCenter;
                        btnDynamicButton.Size = new System.Drawing.Size(141, 70);

                        Label lblDynamicLblQtde = new Label();
                        lblDynamicLblQtde.Name = name.Replace("btn", "lblQ");
                        lblDynamicLblQtde.BackColor = btnDynamicButton.BackColor;
                        lblDynamicLblQtde.Text = ""; // Double.Parse(row[2].ToString()).ToString("N2");
                        lblDynamicLblQtde.TextAlign = ContentAlignment.MiddleRight;
                        lblDynamicLblQtde.Size = new System.Drawing.Size(45, 15);
                        lblDynamicLblQtde.TextAlign = ContentAlignment.MiddleCenter;
                        lblDynamicLblQtde.Visible = true;
                        lblDynamicLblQtde.BringToFront();

                        Label lblPLUAD = new Label();
                        lblPLUAD.Name = name.Replace("btn", "PLUAD");
                        lblPLUAD.Text = row[1].ToString();
                        lblPLUAD.TextAlign = ContentAlignment.MiddleRight;
                        lblPLUAD.Size = new System.Drawing.Size(40, 15);
                        lblPLUAD.Visible = false;

                        btnDynamicButton.Location = new System.Drawing.Point(intLinha, intColuna);
                        lblDynamicLabel.Location = new System.Drawing.Point(intLinha + 95, intColuna + 48);
                        lblDynamicLblQtde.Location = new System.Drawing.Point(intLinha + 92, intColuna + 6);

                        if (Double.Parse(row[2].ToString()) > 0)
                        {
                            btnDynamicButton.BackColor = System.Drawing.Color.LightCoral;
                            lblDynamicLabel.BackColor = System.Drawing.Color.LightCoral;
                            lblDynamicLabel.Visible = true;
                            lblDynamicLblQtde.Text = "0";
                            lblDynamicLblQtde.Visible = false;
                        }


                        //                }
                        //                else
                        //                {
                        //                    btnDynamicButton.Location = new System.Drawing.Point(intLinha, intColuna);
                        //                }

                        //Adicionando evento ao botão
                        btnDynamicButton.Click += new EventHandler(this.btnDynamicButton_Click);

                        //Adicionando buttons e labels criadas no panel
                        pnlProdutos.Controls.Add(lblDynamicLabel);
                        pnlProdutos.Controls.Add(lblDynamicLblQtde);
                        pnlProdutos.Controls.Add(btnDynamicButton);
                        pnlProdutos.Controls.Add(lblPLUAD);

                        intColuna = intColuna + 71;
                        if (intColunas == 5)
                        {
                            intColunas = 0;
                            intColuna = 0;
                            intLinha = intLinha + 141;
                        }

                        //intLinha = intLinha = 71;
                    }
                }
            }
        }

        private void btnDynamicButton_Click(object sender, EventArgs e)
        {
            Button botao = sender as Button;
            int numCaracteres = botao.Name.Length - 3;
            int numObjeto = int.Parse(botao.Name.ToString().Substring(numCaracteres, 3));
            string nomeObjeto = "lblQProd" + numObjeto.ToString().ToString().PadLeft(3, '0');
            string nomeObjetoV = "lblProd" + numObjeto.ToString().ToString().PadLeft(3, '0');
            Label lbl = (Label)pnlProdutos.Controls[nomeObjeto];
            Label lblV = (Label)pnlProdutos.Controls[nomeObjetoV];
            if (Double.Parse(lblV.Text) <= 0)
            {
                if (lbl.Text.Equals(""))
                {
                    lbl.Text = "Com";
                    lbl.BackColor = System.Drawing.Color.Green;
                    lbl.ForeColor = System.Drawing.Color.White;
                }
                else if (lbl.Text.Equals("Com"))
                {
                    lbl.Text = "Sem";
                    lbl.BackColor = System.Drawing.Color.Red;
                    lbl.ForeColor = System.Drawing.Color.White;
                }
                else if (lbl.Text.Equals("Sem"))
                {
                    lbl.Text = "";
                    lbl.BackColor = System.Drawing.Color.Gray;
                }
            }
            else
            {
                if (lbl.Text.Equals("") || lbl.Visible == false)
                {
                    lbl.Text = "1";
                    lbl.BackColor = System.Drawing.Color.White;
                    lbl.ForeColor = System.Drawing.Color.Black;
                    lbl.Visible = true;
                }
                else 
                {
                    lbl.Text = "";
                    lbl.BackColor = System.Drawing.Color.Gray;
                    lbl.Visible = false;
                }

            }
        }

        private void btnConfirma_Click(object sender, EventArgs e)
        {           
            int numeroControles = 0;
            if (pnlProdutos.Controls.Count > 0)
            {
                numeroControles = pnlProdutos.Controls.Count / 4;
            }
            //Preparando para deletar itens de observações
            //Alterado para não mais excluir observação.
            //Program.ped.PedidoItens.dtItensObs.AcceptChanges();
            //foreach (DataRow dr in Program.ped.PedidoItens.dtItensObs.Rows)
            //{
            //    if (dr[2].ToString() == Program.pro.PLU.ToString() && dr[3].ToString() == Program.pro.ID.ToString())
            //    {
            //        dr.Delete();
            //    }
            //}
            //Program.ped.PedidoItens.dtItensObs.AcceptChanges();

            //Inserir OBSERVAÇÃO ADICIONAL
            if (!txtObservacoesAdicionais.Text.Trim().Equals(""))
            {
                Program.ped.PedidoItens.addItemObs(false, Program.pro.ID, txtObservacoesAdicionais.Text.ToString(), "C", 0, "");
            }
            //Inserir todas as observações onde os controles (Botões) estão marcados
            for (int i = 1; i <= numeroControles; i++)
            {
                //Definindo variáveis para receber os nomes dos controles
                string nomeObjeto = "lblQProd" + i.ToString().ToString().PadLeft(3, '0');
                string nomeObjetoV = "lblProd" + i.ToString().ToString().PadLeft(3, '0');
                string nomeObjetoBtn = "btnProd" + i.ToString().ToString().PadLeft(3, '0');
                string nomeObjetoPLU = "PLUADProd" + i.ToString().ToString().PadLeft(3, '0');
                //Definindo controles para tratamento de seleção
                Label lbl = (Label)pnlProdutos.Controls[nomeObjeto];
                Label lblV = (Label)pnlProdutos.Controls[nomeObjetoV];
                Label lblPLUAD = (Label)pnlProdutos.Controls[nomeObjetoPLU];
                Button btn = (Button)pnlProdutos.Controls[nomeObjetoBtn];

                //Checa se trata de uma observação com valor
                if (Double.Parse(lblV.Text) <= 0)
                {
                    if (lbl.Text.Equals("Com"))
                    {
                        Program.ped.PedidoItens.addItemObs(false, Program.pro.ID, btn.Text.ToString(), "C", 0, "");
                    }
                    else if (lbl.Text.Equals("Sem"))
                    {
                        Program.ped.PedidoItens.addItemObs(false, Program.pro.ID, btn.Text.ToString(), "S", 0, "");
                    }
                }
                else
                {
                    if (Funcoes.IsNumeric(lbl.Text))
                    {
                        if (Double.Parse(lbl.Text) > 0)
                        {
                            Program.ped.PedidoItens.addItemObs(false, Program.pro.ID, btn.Text.ToString(), "C", 0, "", lblPLUAD.Text, Double.Parse(lbl.Text), Double.Parse(lblV.Text));
                        }
                    }
                }

            }
            this.Close();

        }

        private void txtObservacoesAdicionais_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13 && txtObservacoesAdicionais.Text.Trim().Length > 3) 
            {
                btnConfirma.PerformClick();
            }
        }
    }
}
