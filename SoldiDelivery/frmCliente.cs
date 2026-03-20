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
using SoldiDelivery.dao;
using System.Web.Script.Serialization;
using System.Xaml;

namespace SoldiDelivery
{
    public partial class frmCliente : Form
    {

        private System.Drawing.Size fwh;
        private ImageList imgs;
        public bool ClienteSelecionado = false;
        private bool inclui, altera = false;
        private string OrigemChamada = "";
        private bool atualizarEndEntrega = false;
        private bool atualizarEntEntregaNaGrid = false;
        private Label lblEnderecoSelecionado;

        public frmCliente(System.Drawing.Size tamanhoTela, ImageList imgF, Label lblEndereco, String Origem = "")
        {
            InitializeComponent();
            fwh = tamanhoTela;
            imgs = imgF;
            OrigemChamada = Origem;
            if (OrigemChamada.Equals(""))
            {
                lblEnderecoSelecionado = lblEndereco;
            }
        }

        private void frmCliente_Activated(object sender, EventArgs e)
        {
            if (!OrigemChamada.Equals("mdi"))
            {
                this.Size = fwh;
            }
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {
            if (Global.TelaDePedido != 1)
            {
                this.FormBorderStyle = FormBorderStyle.None;
            }
            else
            {
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.ControlBox = true;
               
            }
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            //Lista de Tabelas de precos
            //Populando o combo
            cboTabelaCliente.Items.Clear();
            foreach (DataRow row in Program.TabelasCliente.Rows)
            {
                cboTabelaCliente.Items.Add(row[0]);
            }

            btnSair.Image = imgs.Images[0];
            btnNovoCliente.Image = imgs.Images[1];
            btnOK.Image = imgs.Images[5];
            if (OrigemChamada.Equals("mdi"))
            {
                btnOK.Text = "OK";
                this.WindowState = FormWindowState.Normal;
                this.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            ClienteSelecionado = false;
            this.Close();
        }

        private void txtCodigoCliente_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!txtCodigoCliente.Text.Equals(""))
                {
                    Program.cli = new Cliente(txtCodigoCliente.Text);
                    if (Program.cli.Codigo != null)
                    {
                        txtCodigoCliente.Text = Program.cli.Codigo;
                        txtNome.Text = Program.cli.Nome;
                        txtCPFCNPJ.Text = Program.cli.CPFCNPJ;
                        txtTelefone.Text = Program.cli.Telefone;
                        txtEndereco.Text = Program.cli.Endereco;
                        txtNumero.Text = Program.cli.Nro;
                        txtComplemento.Text = Program.cli.Complemento;
                        txtBairro.Text = Program.cli.Bairro;
                        txtCidade.Text = Program.cli.Cidade;
                        txtUF.Text = Program.cli.UF;
                        txtCEP.Text = Program.cli.CEP;
                        cboTabelaCliente.Text = Program.cli.Tabela;

                        dgvTelefones.Rows.Clear();

                        if (Program.cli.telefones.Rows.Count > 0)
                        {
                            foreach (DataRow row in Program.cli.telefones.Rows)
                            {
                                if (Funcoes.IsNumeric(row[0].ToString()))
                                {
                                    dgvTelefones.Rows.Add(imageList2.Images[0], row[0].ToString(), row[1].ToString());
                                }
                            }
                        }

                        dgvEnderecos.Rows.Clear();
                        if (Program.cli.enderecos.Rows.Count > 0)
                        {
                            foreach (DataRow row in Program.cli.enderecos.Rows)
                            {
                                dgvEnderecos.Rows.Add(imageList2.Images[1], imageList2.Images[0], row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[7].ToString());
                            }
                        }
                        dgvEnderecos.ClearSelection();
                        //Rotina para mostrar os pedidos anteriores do cliente
                        dgvPedidos.Rows.Clear();
                        CarregaPedidos();

                        dgvTelefones.ClearSelection();

                        //Libera obejtos para alteração
                        txtCodigoCliente.Enabled = false;
                        txtNome.Enabled = true;
                        txtCPFCNPJ.Enabled = true;
                        txtTelefone.Enabled = true;
                        txtEndereco.Enabled = true;
                        txtNumero.Enabled = true;
                        txtComplemento.Enabled = true;
                        txtBairro.Enabled = true;
                        txtCidade.Enabled = true;
                        txtUF.Enabled = true;
                        txtCEP.Enabled = true;
                        cboTabelaCliente.Enabled = true;
                        //Muda Estado da Tela e legenda do botão
                        inclui = false;
                        altera = false;
                        btnOK.Text = "Selecionar";
                        btnOK.Focus();
                    }
                    else
                    {
                        if (MessageBox.Show("Cliente não encontrado! Deseja cadastrar um novo?", "Cadastro de Clientes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            string strNumeroTelefone = txtCodigoCliente.Text;
                            btnNovoCliente.PerformClick();
                            if (Funcoes.IsNumeric(strNumeroTelefone) && strNumeroTelefone.Trim().Length >= 8 && strNumeroTelefone.Trim().Length <= 11)
                            {
                                txtTelefone.Text = strNumeroTelefone;
                            }
                            return;
                        }
                    }
                }
            }
        }

        private void btnConsulta_Click(object sender, EventArgs e)
        {
            frmConsultaCliente fConsCli = new frmConsultaCliente(this.Size, this.imgs);
            if (OrigemChamada.Equals("mdi"))
            {
                fConsCli.StartPosition = FormStartPosition.CenterParent;
                // fConsCli.MdiParent = this.MdiParent;
                fConsCli.ShowDialog();
            }
            else
            {
                fConsCli.Location = this.Location;
                fConsCli.Size = this.Size;
                fConsCli.StartPosition = FormStartPosition.Manual;
                fConsCli.ShowDialog();
            }
            if (!inclui)
            {
                if (fConsCli.codigoCli != null)
                {
                    this.txtCodigoCliente.Text = fConsCli.codigoCli;
                    this.txtCodigoCliente.Focus();
                    if (!fConsCli.codigoCli.Equals(""))
                    {
                        SendKeys.Send("{ENTER}");

                    }
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (inclui)
            {
                if (txtNome.Text.Trim().Length <= 3)
                {
                    MessageBox.Show("Dados inconsistentes. Favor preencher informações.", "CLIENTE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                Cliente cliente = new Cliente();
                //Pega próximo codigo do cliente
                cliente.Codigo = Funcoes.sequencia("CLIENTE.CODIGO_CLIENTE");
                Funcoes.salvaProximaSequencia("CLIENTE.CODIGO_CLIENTE");

                cliente.Nome = txtNome.Text.ToUpper().Trim();
                cliente.CPFCNPJ = txtCPFCNPJ.Text;
                cliente.Endereco = txtEndereco.Text.ToUpper().Trim();
                cliente.Nro = txtNumero.Text.Trim();
                cliente.Complemento = txtComplemento.Text.ToUpper().Trim();
                cliente.Bairro = txtBairro.Text.ToUpper().Trim();
                cliente.Cidade = txtCidade.Text.ToUpper().Trim();
                cliente.UF = txtUF.Text.ToUpper().Trim();
                cliente.CEP = txtCEP.Text.ToUpper().Trim().Replace("-", "").Replace(" ", "");
                cliente.Tabela = cboTabelaCliente.Text.ToUpper().Trim();

                //Se não existem telefones o sistema insere
                if (cliente.telefones.Rows.Count <= 0 && !txtTelefone.Text.Trim().Equals(""))
                {
                    cliente.telefones.Rows.Add(txtTelefone.Text.Trim(), "");
                    cliente.Telefone = txtTelefone.Text.Trim();
                }

                if (cliente.Insert())
                {
                    cliente.limparEnderecos();

                    foreach (DataGridViewRow row in dgvEnderecos.Rows)
                    {
                        cliente.insertEnderecos(row.Cells[2].Value.ToString().ToUpper(), row.Cells[3].Value.ToString().ToUpper(), row.Cells[4].Value.ToString().ToUpper(), row.Cells[5].Value.ToString().ToUpper(), row.Cells[6].Value.ToString().ToUpper(), row.Cells[7].Value.ToString().ToUpper(), Program.cli.UF.ToUpper(), row.Cells[8].Value.ToString());
                    }

                    inclui = false;
                    altera = false;
                    Program.cli = cliente;
                    MessageBox.Show("Cliente cadastrado com sucesso.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnOK.Text = "Selecionar";
                }
            }
            if (altera)
            {
                //Cliente cliente = new Cliente();

                Program.cli.Nome = txtNome.Text.ToUpper().Trim();
                Program.cli.CPFCNPJ = txtCPFCNPJ.Text;
                Program.cli.Endereco = txtEndereco.Text.ToUpper().Trim();
                Program.cli.Nro = txtNumero.Text.Trim();
                Program.cli.Complemento = txtComplemento.Text.ToUpper().Trim();
                Program.cli.Bairro = txtBairro.Text.ToUpper().Trim(); 
                Program.cli.Cidade = txtCidade.Text.ToUpper().Trim();
                Program.cli.UF = txtUF.Text.ToUpper().Trim();
                Program.cli.CEP = txtCEP.Text.ToUpper().Trim().Replace("-", "").Replace(" ", "");
                Program.cli.Tabela = cboTabelaCliente.Text.ToUpper().Trim();
                //Se não existem telefones o sistema insere
                if (Program.cli.telefones.Rows.Count <= 0 && !txtTelefone.Text.Trim().Equals(""))
                {
                    Program.cli.telefones.Rows.Add(txtTelefone.Text.Trim(), "");
                }

                if (Program.cli.Update())
                {
                    Program.cli.limparEnderecos();

                    foreach (DataGridViewRow row in dgvEnderecos.Rows)
                    {
                        Program.cli.insertEnderecos(row.Cells[2].Value.ToString(), row.Cells[3].Value.ToString(), row.Cells[4].Value.ToString(), row.Cells[5].Value.ToString(), row.Cells[6].Value.ToString(), row.Cells[7].Value.ToString(), Program.cli.UF, row.Cells[8].Value.ToString());
                    }

                    inclui = false;
                    altera = false;
                    MessageBox.Show("Cliente ALTERADO com sucesso.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnOK.Text = "Selecionar";
                    btnOK.Focus();
                }

            }

            if (Program.cli == null)
            {
                MessageBox.Show("Favor selecionar um clientes antes.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (Program.cli.Codigo.Equals(""))
            {
                MessageBox.Show("Favor selecionar um clientes antes.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            ClienteSelecionado = true;
            if (Program.ped != null)
            {
                Program.ped.cliente_Fornec = Program.cli.Codigo;
            }
            this.Close();
        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtCPFCNPJ_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtEndereco_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtNumero_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtComplemento_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtBairro_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtCidade_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtUF_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void txtCEP_TextChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void btnNovoCliente_Click(object sender, EventArgs e)
        {
            txtCodigoCliente.Text = "";
            txtNome.Text = "";
            txtCPFCNPJ.Text = "";
            txtTelefone.Text = "";
            txtEndereco.Text = "";
            txtNumero.Text = "";
            txtComplemento.Text = "";
            txtBairro.Text = "";
            txtCidade.Text = Global.strCidadeDefault;
            txtUF.Text = Global.strUFDefault;
            txtCEP.Text = "";
            cboTabelaCliente.Text = "";

            //Liberando controles
            txtCodigoCliente.Enabled = false;
            txtNome.Enabled = true;
            txtCPFCNPJ.Enabled = true;
            txtTelefone.Enabled = true;
            txtEndereco.Enabled = true;
            txtNumero.Enabled = true;
            txtComplemento.Enabled = true;
            txtBairro.Enabled = true;
            txtCidade.Enabled = true;
            txtUF.Enabled = true;
            txtCEP.Enabled = true;
            cboTabelaCliente.Enabled = true;
            txtNome.Focus();
            Program.cli = new Cliente();

            //Muda Estado da Tela e legenda do botão
            inclui = true;
            altera = false;
            btnConsulta.Enabled = false;
            btnOK.Text = "Salvar";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double distancia = 0;
            double duracao = 0;
            CalcularDistanciaEDuracao("04703004", "04814530", out distancia, out duracao);
        }

        private void btnEndAdicional_Click(object sender, EventArgs e)
        {
            if (Program.cli != null)
            {
                if (atualizarEndEntrega)
                {
                    txtEntLugar.Enabled = false;
                    txtEntLogradouro.Enabled = false;
                    txtEntNumero.Enabled = false;
                    txtEntComplemento.Enabled = false;
                    txtEntBairro.Enabled = false;
                    txtEntCidade.Enabled = false;
                    txtEntCEP.Enabled = false;
                    btnEndAdicional.Image = imageList1.Images[1];
                    atualizarEndEntrega = false;
                    if (!txtEntLugar.Text.Equals("") || !txtEntLogradouro.Text.Equals(""))
                    {
                        dgvEnderecos.Rows.Add(imageList2.Images[1], imageList2.Images[0], txtEntLugar.Text, txtEntLogradouro.Text, txtEntNumero.Text, txtEntComplemento.Text, txtEntBairro.Text, txtEntCidade.Text, txtEntCEP.Text);
                    }
                    txtEntLugar.Text = "";
                    txtEntLogradouro.Text = "";
                    txtEntNumero.Text = "";
                    txtEntComplemento.Text = "";
                    txtEntBairro.Text = "";
                    txtEntCidade.Text = "";
                    txtEntCEP.Text = "";
                }
                else
                {
                    if (!inclui)
                    {
                        altera = true;
                    }

                    txtEntLugar.Enabled = true;
                    txtEntLogradouro.Enabled = true;
                    txtEntNumero.Enabled = true;
                    txtEntComplemento.Enabled = true;
                    txtEntBairro.Enabled = true;
                    txtEntCidade.Enabled = true;
                    txtEntCEP.Enabled = true;
                    txtEntLugar.Focus();
                    btnEndAdicional.Image = imageList1.Images[0];
                    atualizarEndEntrega = true;
                }
            }

        }

        private void dgvEnderecos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (Program.cli != null)
            {
                if (e.ColumnIndex ==1 && e.RowIndex >= 0)
                {
                    if (MessageBox.Show("Deseja EXCLUIR o endereço selecionado? " + dgvEnderecos.Rows[e.RowIndex].Cells[2].Value.ToString(), "EXCLUIR ENDEREÇO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dgvEnderecos.Rows.Remove(dgvEnderecos.Rows[e.RowIndex]);
                        dgvEnderecos.ClearSelection();
                        dgvEnderecos.Refresh();
                    }
                }
                else if (e.ColumnIndex == 0 && e.RowIndex >= 0)
                {
                    if (OrigemChamada.Equals(""))
                    {
                        if (dgvEnderecos.Rows[e.RowIndex].Cells[2].Value.ToString() == Program.ped.EnderecoEntrega)
                        {
                            if (MessageBox.Show("Deseja CANCELAR SELEÇÃO do endereço de ENTREGA " + dgvEnderecos.Rows[e.RowIndex].Cells[2].Value.ToString() + "?", "CANCELAR ENDEREÇO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                Program.ped.EnderecoEntrega = "";
                                lblEnderecoSelecionado.Text = "";
                            }
                        }
                        else
                        {
                            if (MessageBox.Show("Deseja SELECIONAR o endereço de ENTREGA " + dgvEnderecos.Rows[e.RowIndex].Cells[2].Value.ToString() + "?", "SELECIONAR ENDEREÇO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                Program.ped.EnderecoEntrega = dgvEnderecos.Rows[e.RowIndex].Cells[2].Value.ToString();
                                lblEnderecoSelecionado.Text = "End. Entrega: " + Program.ped.EnderecoEntrega + " - " + dgvEnderecos.Rows[e.RowIndex].Cells[3].Value.ToString();
                            }
                        }
                    }
                }
            }
        }

        private void btnAtualizaTelefone_Click(object sender, EventArgs e)
        {
            if (!txtTelefone.Text.Equals("") && txtTelefone.Text.Length >= 8)
            {
                DataRow[] rowTel = Program.cli.telefones.Select("Numero LIKE '%" + txtTelefone.Text.Substring(txtTelefone.Text.Length - 8) + "%'");
                if (rowTel.Length == 0)
                {
                    if (!inclui)
                    {
                        altera = true;
                    }

                    Program.cli.telefones.Rows.Add(txtTelefone.Text, "");
                    dgvTelefones.Rows.Add(imageList2.Images[0], txtTelefone.Text, "");
                    dgvTelefones.ClearSelection();
                }

            }
        }

        private void dgvTelefones_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                if (MessageBox.Show("Deseja excluir o número de telefone " + dgvTelefones.Rows[e.RowIndex].Cells[1].Value.ToString() + "?", "EXCLUIR TELEFONE", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataRow[] rowTel = Program.cli.telefones.Select("Numero LIKE '" + dgvTelefones.Rows[e.RowIndex].Cells[1].Value.ToString() + "%'");
                    foreach (DataRow row in rowTel)
                    {
                        row.Delete();
                    }
                    dgvTelefones.Rows.Remove(dgvTelefones.Rows[e.RowIndex]);
                }
            }
            dgvTelefones.Refresh();
        }

        private void txtTelefone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                btnAtualizaTelefone.PerformClick();
            }
        }

        private bool CalcularDistanciaEDuracao(string origem, string destino, out double distancia, out double duracao)
        {
            bool sucesso = false;
            distancia = duracao = 0;

            try
            {
                string url = string.Format(
                    "http://maps.googleapis.com/maps/api/directions/json?origin={0}&destination={1}&sensor=false",
                    origem, destino);
                System.Net.WebRequest request = System.Net.HttpWebRequest.Create(url);
                System.Net.WebResponse response = request.GetResponse();
                using (var reader = new System.IO.StreamReader(response.GetResponseStream()))
                {
                    System.Web.Script.Serialization.JavaScriptSerializer parser = new System.Web.Script.Serialization.JavaScriptSerializer();
                    string responseString = reader.ReadToEnd();
                    DistanceAPIClasses.RootObject responseData = parser.Deserialize<DistanceAPIClasses.RootObject>(responseString);
                    if (responseData != null)
                    {
                        double distanciaRetornada = responseData.routes.Sum(r => r.legs.Sum(l => l.distance.value));
                        double duracaoRetornada = responseData.routes.Sum(r => r.legs.Sum(l => l.duration.value));
                        if (distanciaRetornada != 0)
                        {
                            sucesso = true;
                            distancia = distanciaRetornada;
                            duracao = duracaoRetornada;
                        }
                    }
                }
            }
            catch { }

            return sucesso;
        }

        private void cboTabelaCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!inclui)
            {
                altera = true;
            }
        }

        private void dgvPedidos_DoubleClick(object sender, EventArgs e)
        {
            int intPedido = 0;
            if (dgvPedidos.Rows.Count > 0)
            {
                Program.ped = new Pedido();
                Program.ped.CarregarPedido(dgvPedidos.Rows[dgvPedidos.CurrentRow.Index].Cells[1].Value.ToString().Trim());
                ChamaAnalitico();

            }
        }
        private void ChamaAnalitico()
        {
            frmPedidoManutencao f = new frmPedidoManutencao();
            f.MdiParent = this.MdiParent;
            f.Show();
        }

        public void CarregaPedidos()
        {
            string sql = "";
            DataTable dt = new DataTable();
            sql = "SELECT Status = CASE WHEN Pedido.Status = 2 THEN 'CONCLUIDO' WHEN Pedido.Status = 3 THEN 'CANCELADO' WHEN Pedido.Status = 4 THEN 'PENDENTE' ELSE 'TRANSITO' END, Pedido.Pedido,";
            sql += " Cadastro = CONVERT(VARCHAR, Pedido.Data_Cadastro, 102), Pedido.Hora, Entrega = CONVERT(VARCHAR, Pedido.Data_Entrega, 102), Pedido.Total, Entregador = ISNULL(Pedido.Entregador, ''), StatusNro = ISNULL(Pedido.Status, 0), Operador";
            sql += " FROM Pedido INNER JOIN Cliente ON Pedido.Cliente_Fornec = Cliente.Codigo_Cliente";
            sql += " WHERE Pedido.Tipo = 1 AND Pedido.Status in(2, 3, 4, 5) ";
            sql += " AND Pedido.Cliente_Fornec = '" + txtCodigoCliente.Text.Trim() + "'";
            sql += " ORDER BY CONVERT(NUMERIC, Pedido.Pedido) DESC";

            dt = Conexao.GetTable(sql, false);
            //dgvPedidos.DataSource = dt;
            //dgvPedidos.Columns.Add(img);

            dgvPedidos.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                if (row[0].ToString().Equals("PENDENTE"))
                {
                    dgvPedidos.Rows.Add(imageList2.Images[4], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                }
                else if (row[0].ToString().Equals("TRANSITO"))
                {
                    dgvPedidos.Rows.Add(imageList2.Images[2], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                }
                else if (row[0].ToString().Equals("CANCELADO"))
                {
                    dgvPedidos.Rows.Add(imageList2.Images[3], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                }
                else
                {
                    dgvPedidos.Rows.Add(imageList2.Images[5], row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString(), row[5].ToString(), row[6].ToString(), row[7].ToString(), row[8].ToString());
                }
                //dgvPedidos.Rows.Add("", "", "", "", "", "", "", "0");
            }
            dgvPedidos.ClearSelection();
        }
    }
}
