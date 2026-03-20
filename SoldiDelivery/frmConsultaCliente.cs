using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using SoldiDelivery.Classes;
using SoldiDelivery.dao;


namespace SoldiDelivery
{
    public partial class frmConsultaCliente : Form
    {
        public string codigoCli;
        private System.Drawing.Size fwh;
        private ImageList imgs;
        private string OrigemChamada = "";

        public frmConsultaCliente(System.Drawing.Size tamanhoTela, ImageList imgF, string Origem = "")
        {
            InitializeComponent();
            imgs = imgF;
            fwh = tamanhoTela;
            OrigemChamada = Origem;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            String sql = "SELECT CODIGO = Cliente.Codigo_Cliente, CNPJ = ISNULL(CNPJ, ''), Telefone = ISNULL(id_Meio_Comunicacao, ''), ";
            sql += " NOME = ISNULL(Nome_Cliente, ''), ENDERECO = ISNULL(RTRIM(LTRIM(Endereco)), '') + ' '+ ";
            sql += " ISNULL(Endereco_Nro, ''), BAIRRO = ISNULL(Bairro, ''), CIDADE = ISNULL(Cidade, '') ";
            sql += " FROM Cliente LEFT OUTER JOIN Cliente_Contato ON Cliente.Codigo_Cliente = Cliente_Contato.Codigo_Cliente ";
            sql += " AND(Cliente_Contato.Meio_Comunicacao LIKE '%FONE%' ";
            sql += " OR Cliente_Contato.Meio_Comunicacao LIKE '%CELU%')";
            sql += " WHERE Cliente.Nome_Cliente IS NOT NULL ";

            //Caso tenha digitado algo no codigo
            if (txtCodigo.Text.Trim().Length > 0)
            {
                sql += " AND (REPLACE(REPLACE(REPLACE(Cliente.CNPJ, '.', ''), '/', ''), '-', '') LIKE '%" + txtCodigo.Text.Trim() + "%'";
                sql += " OR Cliente_Contato.id_Meio_Comunicacao LIKE '%" + txtCodigo.Text.Trim() + "%')";
            }
            //Caso tenha digitado algo na descricao
            if (!txtNome.Equals(""))
            {
                sql += " AND Cliente.Nome_Cliente LIKE '%" + txtNome.Text.Trim() + "%'";
            }

            if (txtCodigo.Equals("") && txtNome.Equals(""))
            {
                dgvDados.DataSource = null;
            }
            else
            {
                DataTable rs = Conexao.GetTable(sql, false);
                if (rs.Rows.Count > 0)
                {
                    dgvDados.DataSource = null;
                    dgvDados.DataSource = rs;
                    dgvDados.Columns[0].Width = 60;
                    dgvDados.Columns[1].Width = 100;
                    dgvDados.Columns[2].Width = 90;
                    dgvDados.Columns[3].Width = 300;
                    dgvDados.Columns[4].Width = 300;
                    dgvDados.Columns[5].Width = 200;
                    dgvDados.Columns[6].Width = 100;
                }
            }


        }

        private void dgvDados_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (dgvDados.Rows.Count > 0)
                {
                    codigoCli = dgvDados.CurrentRow.Cells[0].Value.ToString();
                    this.Close();
                }
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            String sql = "SELECT CODIGO = Cliente.Codigo_Cliente, CNPJ = ISNULL(CNPJ, ''), Telefone = ISNULL(id_Meio_Comunicacao, ''), ";
            sql += " NOME = ISNULL(Nome_Cliente, ''), ENDERECO = ISNULL(RTRIM(LTRIM(Endereco)), '') + ' '+ ";
            sql += " ISNULL(Endereco_Nro, ''), BAIRRO = ISNULL(Bairro, ''), CIDADE = ISNULL(Cidade, '') ";
            sql += " FROM Cliente LEFT OUTER JOIN Cliente_Contato ON Cliente.Codigo_Cliente = Cliente_Contato.Codigo_Cliente ";
            sql += " AND(Cliente_Contato.Meio_Comunicacao LIKE '%FONE%' ";
            sql += " OR Cliente_Contato.Meio_Comunicacao LIKE '%CELU%')";
            sql += " WHERE Cliente.Nome_Cliente IS NOT NULL ";

            //Caso tenha digitado algo no codigo
            if (txtCodigo.Text.Trim().Length > 0)
            {
                sql += " AND (REPLACE(REPLACE(REPLACE(Cliente.CNPJ, '.', ''), '/', ''), '-', '') LIKE '%" + txtCodigo.Text.Trim() + "%'";
                sql += " OR Cliente_Contato.id_Meio_Comunicacao LIKE '%" + txtCodigo.Text.Trim() + "%')";
            }
            //Caso tenha digitado algo na descricao
            if (!txtNome.Equals(""))
            {
                sql += " AND Cliente.Nome_Cliente LIKE '%" + txtNome.Text.Trim() + "%'";
            }

            if (txtCodigo.Equals("") && txtNome.Equals(""))
            {
                dgvDados.DataSource = null;
            }
            else
            {
                DataTable rs = Conexao.GetTable(sql, false);
                if (rs.Rows.Count > 0)
                {
                    dgvDados.DataSource = null;
                    dgvDados.DataSource = rs;
                    dgvDados.Columns[0].Width = 60;
                    dgvDados.Columns[1].Width = 100;
                    dgvDados.Columns[2].Width = 90;
                    dgvDados.Columns[3].Width = 300;
                    dgvDados.Columns[4].Width = 300;
                    dgvDados.Columns[5].Width = 200;
                    dgvDados.Columns[6].Width = 100;
                    //dgvDados.Columns[7].Width = 300;
                }
                else
                {
                    dgvDados.DataSource = null;

                }
            }

        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvDados.RowCount > 0)
            {
                dgvDados.Focus();
            }
        }

        private void txtNome_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvDados.RowCount > 0)
            {
                dgvDados.Focus();
            }
        }

        private void frmConsultaCliente_Load(object sender, EventArgs e)
        {
            if (Global.TelaDePedido == 1)
            {
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.ControlBox = true;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.None;
            }
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            if (Global.TelaDePedido != 1)
            {
                btnSair.Image = imgs.Images[0];
            }
            txtNome.Focus();
            if (OrigemChamada.Equals("mdi"))
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void frmConsultaCliente_Activated(object sender, EventArgs e)
        {
            this.Size = fwh;
            txtNome.Focus();
        }

        private void dgvDados_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvDados.Rows.Count > 0)
            {
                codigoCli = dgvDados.CurrentRow.Cells[0].Value.ToString();
                this.Close();
            }

        }
    }
}
