using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SoldiDelivery
{
    public partial class frmItensDadosAdicionais : Form
    {
        private bool Altera;
        private int ID;
        public frmItensDadosAdicionais(Boolean recAltera, int recID)
        {
            InitializeComponent();
            Altera = recAltera;
            ID = recID;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbProducao.Checked)
            {
                dateTimePicker1.Enabled = true;
                dudHora.Enabled = true;
                dudMinuto.Enabled = true;
            }
            else
            {
                dateTimePicker1.Enabled = false;
                dudHora.Enabled = false;
                dudMinuto.Enabled = false;
            }
        }

        private void frmItensDadosAdicionais_Load(object sender, EventArgs e)
        {
            label2.Text = Program.pro.Descricao;
            dudHora.Enabled = false;
            dudMinuto.Enabled = false;

            dateTimePicker1.Enabled = false;
            dudHora.Items.Clear();

            for (int i = 0; i < 24; i++)
            {
                dudHora.Items.Add((24 - i).ToString().PadLeft(2,'0'));
            }
            dudMinuto.Items.Clear();
            for (int i = 0; i < 60; i++)
            {
                dudMinuto.Items.Add((60 - i).ToString().PadLeft(2,'0'));
            }

            if (Altera)
            {
                foreach (DataRow row in Program.pedItem.dtItensObs.Rows)
                {
                    if (row[3].ToString() == ID.ToString())
                    {
                        txtObservacao.Text = row[4].ToString();
                    }
                }
            }

            btnOK.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Altera != true && txtObservacao.Text.Trim().Length <= 0)
            {
                //Program.pedItem.addItemObs(Altera, ID, txtObservacao.Text.Trim(), (rdbProducao.Checked ? 1 : 0), (rdbProducao.Checked ? dateTimePicker1.Value.ToString("yyyy-MM-dd HH:MM") : ""));
                this.Close();
            }
            else
            {
                //Program.pedItem.addItemObs(Altera, Program.pedItem.id, txtObservacao.Text.Trim(), (rdbProducao.Checked ? 1 : 0), (rdbProducao.Checked ? dateTimePicker1.Value.ToString("yyyy-MM-dd HH:MM") : ""));
                this.Close();
            }
        }
    }
}
