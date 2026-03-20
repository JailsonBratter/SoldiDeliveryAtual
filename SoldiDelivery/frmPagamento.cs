using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SoldiDelivery.Code;
using SoldiDelivery.Classes;
using System.IO;
using System.Diagnostics;
using System.Drawing.Printing;

namespace SoldiDelivery
{
    public partial class frmPagamento : Form
    {
        ImageList imgThis;
        private System.Drawing.Size fwh;
        Finalizadora finalizadora;
        Double dblValorTotal, dblValorTotalRecebido, dblValorRecebido, dblTroco = 0;
        string documentoImpressora = "";
        string documentoImpressoraNumero = "";
        string documentoImpressoraCabecalho = "";
        string documentoImpressoraResto = "";


        public frmPagamento(ImageList imgDelivery, System.Drawing.Size tamanhoTela)
        {
            InitializeComponent();
            imgThis = imgDelivery;
            fwh = tamanhoTela;
            dblValorTotal = Program.strToDouble(Program.ped.total.ToString("N2"));
        }

        private void frmPagamento_Load(object sender, EventArgs e)
        {
            //definindo layout do form
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            btnSair.Image = imgThis.Images[0];
            btnImprimir.Image = imgThis.Images[2];

            txtObservacao.Text = Program.ped.obs;
            lblTotalPagar.Text = Program.ped.total.ToString("N2");
            GerarBotoesFinalizadoras();
            txtForma.Text = "";
            txtForma.Focus();
        }

        private void GerarBotoesFinalizadoras()
        {
            dgvForma.Rows.Clear();
            finalizadora = new Finalizadora();
            foreach (DataRow row in finalizadora.dtFinalizadoras.Rows)
            {
                dgvForma.Rows.Add(row[0], row[1]);
                dgvForma.Columns[0].Width = 30;
                dgvForma.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvForma.Columns[1].Width = 220;
                dgvForma.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
            foreach (DataGridViewRow row in dgvForma.Rows)
            {
                row.Height = 30;
                row.DefaultCellStyle.Font = new Font("Arial", 12);

            }
        }

        private void frmPagamento_Activated(object sender, EventArgs e)
        {
            this.Size = fwh;
            selecionaPgtoGrid();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtForma_TextChanged(object sender, EventArgs e)
        {
            selecionaPgtoGrid();
        }

        private void txtForma_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                //Valida se impressora existe
                if (!finalizadora.FinalizadoraDAO(int.Parse(txtForma.Text)))
                {
                    MessageBox.Show("Finalizaodra inválida!");
                    e.Handled = true;
                    txtForma.Focus();
                }
                else
                {
                    txtRecebido.Text = (dblValorTotal - dblValorTotalRecebido).ToString("N2");
                    txtRecebido.Focus();
                }
            }
            else if (e.KeyChar == 27)
            {
                if (Program.ped.PedidoPagamentos.dtPgto.Rows.Count > 0)
                {
                    Program.ped.PedidoPagamentos.dtPgto.Rows.Clear();
                }
                this.Close();
            }

        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            for (int i = 1; i <= Global.pedNroVias; i++)
            {
                gerararquivo(i);
            }
        }

        private void gerararquivo(int via = 1)
        {
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = Program.ped.obs; 
            int intColuna = 0;
            string strCupom = "";

            string endereco = "";
            string impressora = "";
            string arquivo = "";

            //Program.ped.CarregarPedido(Program.ped.pedido);

            strCupom = "\r\n";
            strCupom += Program.filial.fantasia + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "         *** D E L I V E R Y ***" + "\r\n";
            }
            else
            {
                strCupom += "         ***   B A L C A O   ***" + "\r\n";
            }
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Atendente:" + Program.user.nome.ToString() + "   " + DateTime.Now.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            //strCupom += "P E D I D O: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            //Dados para aumento da fonte


            documentoImpressoraCabecalho = strCupom;

            string fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "1" + (char)29 + (char)33 + (char)1 + (char)2;
            strCupom += fonte;
            strCupom += "PEDIDO: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";

            documentoImpressoraNumero = "PEDIDO: " + Program.ped.pedido.ToString();


            fonte = "" + (char)29 + (char)33 + (char)0 + (char)27 + (char)97 + "0" + (char)10;
            strCupom += fonte;

            strCupom += "Data do Pedido:   " + Convert.ToDateTime(Program.ped.data_Cadastro).ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Agendado para: " + Program.ped.data_Entrega.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            //Imprimir dados do cliente.
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Dados de Entrega:" + "\r\n";
            if (Program.ped.entregador.Trim().Length > 0)
            {
                strCupom += "\r\n";
                strCupom += "Entregador: " + Program.ped.entregador + "\r\n";
                strCupom += "Cliente: " + Program.cli.Nome + "\r\n";
            }
            strCupom += "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "Nome..: " + Program.RemoverAcentos(Program.cli.Nome.Trim()) + "\r\n";
                if (!Program.ped.EnderecoEntrega.Equals(""))
                {
                    DataTable dtEndLocalEntrega = Program.cli.dtLocalEntrega(Program.ped.EnderecoEntrega);
                    if (dtEndLocalEntrega.Rows.Count > 0)
                    {
                        strCupom += "LOCAL.: " + Program.ped.EnderecoEntrega + "\r\n";
                        strCupom += "Ender.: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][0].ToString().Trim()) + ", " + dtEndLocalEntrega.Rows[0][1].ToString().Trim() + "\r\n";
                        strCupom += "Comp.:  " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][2].ToString().Trim()) + "\r\n";
                        strCupom += "Bairro: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][3].ToString().Trim()) + "\r\n";
                        strCupom += "Cidade: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][4].ToString().Trim()) + " CEP: " + dtEndLocalEntrega.Rows[0][6].ToString().Trim() + "\r\n";
                    }
                }
                else
                {
                    strCupom += "Ender.: " + Program.RemoverAcentos(Program.cli.Endereco.Trim()) + ", " + Program.cli.Nro.Trim() + "\r\n";
                    strCupom += "Comp.:  " + Program.RemoverAcentos(Program.cli.Complemento.Trim()) + "\r\n";
                    strCupom += "Bairro: " + Program.RemoverAcentos(Program.cli.Bairro.Trim()) + "\r\n";
                    strCupom += "Cidade: " + Program.RemoverAcentos(Program.cli.Cidade.Trim()) + " CEP: " + Program.cli.CEP.Trim() + "\r\n";
                }
                //Imprimir TODOS OS TELEFONES cadastrados
                strCupom += "Fone..: ";
                foreach(DataRow row in Program.cli.telefones.Rows)
                {
                    strCupom += " " + row[0].ToString();
                }
                strCupom += "\r\n";
            }
            strCupom += "-----------------------------------------" + "\r\n";

            strCupom += "OBSERVACOES:\r\n\r\n";
            strObservacao = Program.ped.obs;
            
            if (strObservacao.Trim().Length > 45)
            {
                try
                {
                    //Só altera a fonte se o pedido for resultado de uma alteração
                    if (Program.ped.obs.IndexOf("edido Original") > 0)
                    {
                        fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "0" + (char)29 + (char)33 + (char)1 + (char)2;
                        strCupom += fonte;
                    }

                    while (strObservacao.Trim().Length > 0)
                    {
                        strCupom += Program.RemoverAcentos(strObservacao.Trim().Substring(0, (strObservacao.Length > 46) ? 45 : strObservacao.Length - 1)) + "\r\n";
                        intColuna = (strObservacao.Length > 45) ? 45 : strObservacao.Length;
                        if (intColuna >= 45)
                        {
                            strObservacao = strObservacao.Trim().Substring(intColuna, strObservacao.Length - intColuna);
                        }
                        else
                        {
                            strObservacao = "";
                        }
                    }
                }
                catch (Exception e)
                {
                    strCupom += Program.RemoverAcentos(strObservacao.Trim()) + "\r\n";
                }
            }
            else
            {
                //Só altera a fonte se o pedido for resultado de uma alteração
                if (Program.ped.obs.IndexOf("edido Original") > 0)
                {
                    fonte = "" + (char)27 + (char)64 + (char)27 + (char)51 + "1" + (char)27 + (char)97 + "0" + (char)29 + (char)33 + (char)1 + (char)2;
                    strCupom += fonte;
                }
                strCupom += Program.RemoverAcentos(strObservacao) + "\r\n";
            }
            //Checa se trata-se de um pedido criado a partir do cancelamento de outro.
            if (Program.ped.obs.IndexOf("edido Original") > 0)
            {
                fonte = "" + (char)29 + (char)33 + (char)0 + (char)27 + (char)97 + "0" + (char)10;
                strCupom += fonte;
            }
            strCupom = strCupom + "==========================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario   Total Item" + "\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";

            dblVTotal = 0;
            //Impressão dos itens

            string IDFracaoAtual = "";
            string IDFracaoAnt = "";
            string strLinhaProduto = "";
            int intQTdeProduto = 1;
            double dblVlrFracao = 0;
            string strImpressaoFracao = "";
            bool bolFracaoImpressa = true;

            for (int i = 0; i < Program.ped.PedidoItens.dtItens.Rows.Count; i++)
            {
                //strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                //Checa se o produto trata de um produto do TIPO VENDA EM FRAÇÃO (PIZZA, PORÇÃO)

                if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual && !IDFracaoAtual.Equals(""))
                {
                    strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                    strCupom += strLinhaProduto + strImpressaoFracao;
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                    strLinhaProduto = "";
                    strImpressaoFracao = "";
                    bolFracaoImpressa = true;
                    IDFracaoAtual = "";
                    dblVlrFracao = 0;
                }

                if (Program.strToInt(Program.ped.PedidoItens.dtItens.Rows[i][9].ToString()) > 99)
                {
                    bolFracaoImpressa = false;
                    if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual)
                    {
                        strLinhaProduto = Program.ped.PedidoItens.dtItens.Rows[i][12].ToString() + "\r\n";
                    }
                    IDFracaoAtual = Program.ped.PedidoItens.dtItens.Rows[i][9].ToString();
                    dblVlrFracao += Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());

                    strImpressaoFracao += "   ";
                    strImpressaoFracao += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sqlFracao = "";
                    sqlFracao = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObsF = Program.ped.PedidoItens.dtItensObs.Select(sqlFracao);
                    foreach (DataRow row in rowObsF)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }

                }
                else
                {
                    dblQtde = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][3].ToString());
                    strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                    dblVUnit = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][5].ToString());
                    strCupom += dblVUnit.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario

                    dblVTot = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());
                    strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

                    strCupom += Program.ped.PedidoItens.dtItens.Rows[i][2].ToString().PadLeft(6, '0') + " ";
                    strCupom += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sql = "";
                    sql = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObs = Program.ped.PedidoItens.dtItensObs.Select(sql);
                    foreach (DataRow row in rowObs)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                }
            }
            if (!bolFracaoImpressa)
            {
                strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                strCupom += strLinhaProduto + strImpressaoFracao;
                strCupom = strCupom + "------------------------------------------" + "\r\n";
                bolFracaoImpressa = true;
            }
            strCupom = strCupom + "Taxa de Entrega R$".PadLeft(30, ' ') + Program.ped.txentrega.ToString("N2").PadLeft(12, ' ') + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + Program.ped.total.ToString("N2").PadLeft(12, ' ') + "\r\n" + "\r\n"; 

            //Impressão dos pagamento
            foreach (DataRow row in Program.ped.PedidoPagamentos.dtPgto.Rows)
            {
                if (row[0].ToString() != null)
                {
                    strCupom += row[1].ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row[0].ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n"; 

                    dblVTotal += dblValor;
                }
            }

            //Calculo do troco
            if (dblVTotal > Program.ped.total)
            {
                strCupom += "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - Program.ped.total).ToString("N2").PadLeft(12, ' ') + "\r\n";
            }
            strCupom = strCupom + "==========================================" + "\r\n";

            //Linhas a mais no final da impressão
            strCupom += "\r\n\r\n\r\n";

            //strCupom += (char)29 + (char)86 + (char)0;

            string GS = Convert.ToString((char)29);

            string comando = "";
            comando += GS + "V" + (char)0;
            strCupom += comando;


            documentoImpressoraResto = strCupom;


            endereco = Global.PastaDeArquivo;
            arquivo = endereco + "\\Pedido" + Program.ped.pedido.ToString().PadLeft(6, '0').Trim() + ".TXT";

            if (via == 2)
            {
                if (Program.ped.entrega && !Global.EntregaImpressora2.Equals(""))
                {
                    impressora = Global.EntregaImpressora2;
                }
                else
                {
                    impressora = Global.Impressora2;
                }
            }
            else
            {
                if (Program.ped.entrega && !Global.EntregaImpressora1.Equals(""))
                {
                    impressora = Global.EntregaImpressora1;
                }
                else
                {
                    impressora = Global.Impressora;
                }
            }
            if (Funcoes.existePasta(endereco))
            {

                StreamWriter ArqImprime = new StreamWriter(arquivo, false, Encoding.ASCII);
                ArqImprime.Write(strCupom);
                ArqImprime.Close();
                //if (MessageBox.Show("Confirma Impressão do pedido?", "Pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{

                //documentoImpressora = strCupom;
                //imprimeComprovante();

                File.Copy(arquivo, impressora);
                //}
            }

        }

        private void dgvForma_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!dgvForma.Rows[e.RowIndex].Cells[0].Value.ToString().Equals(""))
            {
                txtForma.Text = dgvForma.Rows[e.RowIndex].Cells[0].Value.ToString();
                if (!finalizadora.FinalizadoraDAO(int.Parse(txtForma.Text)))
                {
                    MessageBox.Show("Problemas ao consultar finalizadora", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }
            }
        }

        private void dgvForma_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (!dgvForma.Rows[e.RowIndex].Cells[0].Value.ToString().Equals(""))
            {
                txtForma.Text = dgvForma.Rows[e.RowIndex].Cells[0].Value.ToString();
            }

        }

        private void dgvForma_KeyDown(object sender, KeyEventArgs e)
        {
            int linha = dgvForma.CurrentCell.RowIndex;
            if (!dgvForma.Rows[linha].Cells[0].Value.ToString().Equals(""))
            {
                txtForma.Text = dgvForma.Rows[linha].Cells[0].Value.ToString();
                txtForma.Focus();
                e.Handled = true;
            }
        }

        //Criar cupom Fiscal SAT
        private void btnCFeSAT_Click(object sender, EventArgs e)
        {
            XML objXML = PreencherObj();
            string XMLEnviar = objXML.GerarXMLVenda(objXML);

        }
        private XML PreencherObj()
        {
            try
            {
                //Criando Objeto
                XML ObjXML = new XML();
                List<XML> ProdutosAdicionados = new List<XML>();

                // Preenchendo valores
                ObjXML.Diretorio = Uteis.Diretorio_aux + "Modelo_Cupom_enviado_Venda.xml";

                ObjXML.NumCaixa = 1;
                if (Program.cli.CPFCNPJ != null && (Funcoes.IsCpf(Program.cli.CPFCNPJ) || Funcoes.IsCnpj(Program.cli.CPFCNPJ)))
                {
                    ObjXML.CNPJ_CPFDest = Program.cli.CPFCNPJ;
                }
                else
                {
                    ObjXML.CNPJ_CPFDest = "";
                }

                //ObjXML.Pgtos = ((Caixa)Application.OpenForms["Caixa"]).pgtos;
                //ObjXML.InfoAdicional = "";
                //if (Acrescimo > 0)
                //{
                //    ObjXML.VaAcrescimo = Acrescimo;
                //    ObjXML.TaxaInsereNoCupom = ObjXML.TaxaServ = true;
                //}

                // Preenchendo conteudo dinamico (Produtos)
                foreach (DataRow i in Program.ped.PedidoItens.dtItens.Rows)
                {
                    XML ObjXML2 = new XML();
                    ObjXML2.QCom = Funcoes.strToDecimal(i[3].ToString()); //Qtde
                    ObjXML2.CProd = i[2].ToString(); //PLU
                    //Criar com todos os dados necessários para montar o XML
                    Produto xmlProd = new Produto(i[2].ToString());
                    ObjXML2.vUnCom = Funcoes.strToDecimal(i[5].ToString()); //Preço unitário
                    ObjXML2.CodBarras = xmlProd.EAN;
                    ObjXML2.XProd = xmlProd.Descricao;
                    ObjXML2.CFOP = xmlProd.CFOP.ToString();
                    Decimal pct = xmlProd.PercentualImposto / 100;
                    Decimal VL = (Funcoes.strToDecimal(i[5].ToString()) * Funcoes.strToDecimal(i[3].ToString()));
                    ObjXML2.PercentualImposto = pct;
                    ObjXML2.ImpostoItem = pct * VL;
                    ObjXML2.Orig = xmlProd.Origem;
                    ObjXML2.UCom = (xmlProd.Pesado ? "KG" : "UN");
                    ObjXML2.Aliquota_PIS = xmlProd.AliquotaPIS;
                    ObjXML2.NCM = Funcoes.ConvertstrToInt(xmlProd.NCM.ToString());
                    ObjXML2.CSTCofins = Funcoes.ConvertstrToInt(xmlProd.CSTPIS);
                    ObjXML2.CSTIcms = Funcoes.ConvertstrToInt(xmlProd.CSTICMS);
                    ObjXML2.CSTPis = Funcoes.ConvertstrToInt(xmlProd.CSTPIS);
                    ObjXML2.PCOFINS = xmlProd.AliquotaCOFINS;
                    ObjXML2.PICMS = xmlProd.AliquotaICMS;
                    ObjXML2.VDesc = 0;
                    ObjXML2.IndRegra = true;

                    // Adicionando Item a Lista (1 item por vez)
                    ProdutosAdicionados.Add(ObjXML2);
                }
                // Adicionado Lista de Itens (Todos os itens da lista acima)
                ObjXML.ProdCad = ProdutosAdicionados;

                return ObjXML;
            }
            catch (Exception err)
            {
                throw err;
            }
        }

        private void txtObservacao_TextChanged(object sender, EventArgs e)
        {
            Program.ped.obs = txtObservacao.Text;
        }

        private void txtRecebido_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == 13)
            {
                //Checa se foi pressionada a TECLA enter. Se sim, o sistema efetua o recebimento
                if (!finalizadora.FinalizadoraDAO(Program.strToInt(txtForma.Text)))
                {
                    MessageBox.Show("Finalizadora inválida!");
                    e.Handled = true;
                    return;
                }

                dblValorRecebido = Program.strToDouble(txtRecebido.Text);

                if (dblValorRecebido <= 0)
                {
                    MessageBox.Show("Valor não pode ser menor ou igual a zero!", "Pagamento", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    return;
                }

                if (dblValorRecebido > dblValorTotal && finalizadora.Troco == false)
                {
                    MessageBox.Show("Esta finalizadora não permite TROCO!");
                    e.Handled = true;
                    return;
                }

                if (finalizadora.Nome == "CADERNETA" && (dblValorRecebido > (Program.ped.Cliente.Limite - Program.ped.Cliente.Utilizado)))
                {
                    MessageBox.Show("Saldo insuficiente!" + (char)13 + (char)10 + "Saldo disponível: " + (Program.ped.Cliente.Limite - Program.ped.Cliente.Utilizado).ToString("N2"), "Negado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
                Program.ped.PedidoPagamentos.pedido = Program.ped.pedido;
                Program.ped.PedidoPagamentos.cliente_fornecec = Program.cli.Codigo;
                Program.ped.PedidoPagamentos.tipo = 1;
                Program.ped.PedidoPagamentos.tipo_pagamento = finalizadora.Nome;
                Program.ped.PedidoPagamentos.valor = Double.Parse(txtRecebido.Text);
                //Checa a finalizadora vai gerar troco
                if ((dblValorTotal - dblValorTotalRecebido) < 0)
                {
                    Program.ped.PedidoPagamentos.troco = ((dblValorTotal - dblValorTotalRecebido) * -1);
                }
                Program.ped.PedidoPagamentos.finalizadora = finalizadora.Nro;
                ////Se o pagamento for efetuado em cheque
                //if (finalizadora.Nome.IndexOf("HEQUE") > 0)
                //{
                //    Program.ped.PedidoPagamentos.banco = txtBanco.Text;
                //    Program.ped.PedidoPagamentos.agencia = txtAgencia.Text;
                //    Program.ped.PedidoPagamentos.numero = txtNumero.Text;
                //    Program.ped.PedidoPagamentos.documento = instPed.txtNroPedido.Text;
                //    Program.ped.PedidoPagamentos.emissao = DateTime.Now;
                //    Program.ped.PedidoPagamentos.deposito = dtpDeposito.Value;
                //}



                Program.ped.PedidoPagamentos.addItem();
                //Atualiza GRID da tela Recebimento
                dgvPagamentos.Rows.Add(txtForma.Text, finalizadora.Nome, Double.Parse(txtRecebido.Text));

                //Atualiza GRID da tela que é compartilhada com a tela de Pedido
                //dgvPagamentos.DataSource = Program.ped.PedidoPagamentos.dtPgto;

                if ((dblValorTotal - dblValorTotalRecebido) <= 0)
                {
                    dblTroco = ((dblValorTotal - dblValorTotalRecebido) * -1);
                    lblTroco.Text = dblTroco.ToString("N2");
                    txtRecebido.Text = "0,00";
                    txtForma.Enabled = false;
                    txtRecebido.Enabled = false;
                    Global.PedRecebido = true;

                    btnCFeSAT.Enabled = true;

                    if (!Program.ped.entrega)
                    {
                        Program.ped.entregador = "CLIENTE RETIRA";
                        Program.ped.status = 5;

                        ////Transfere os itens para comanda
                        //if (Program.ped.NumeroCoomanda > 0)
                        //{
                        //    if (Program.TransfereComanda(Program.ped.NumeroCoomanda))
                        //    {
                        //        Funcoes.GravarLog("Erro na transferencia da comanda.");
                        //    }
                        //}

                    }

                    //Salvar pedido
                    if (!Program.ped.insert())
                    {
                        MessageBox.Show("Erro na INCLUSÃO DO PEDIDO.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }
                    btnImprimir.Enabled = true;
                    btnImprimir.PerformClick();
                    this.Close();
                    //Alterado para fechar automaticamente o formulário
                    //btnSair.Focus();
                }
                else
                {
                    txtRecebido.Text = (dblValorTotal - dblValorTotalRecebido).ToString("N2");
                    txtForma.Text = "";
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

        private void selecionaPgtoGrid()
        {
            //Seleciona a linha do GRID View
            dgvForma.ClearSelection();
            foreach (DataGridViewRow row in dgvForma.Rows)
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


        //Imprimindo
        private void imprimeComprovante()
        {
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrinterSettings.PrinterName =Global.Impressora;
            printDocument.PrintPage += new PrintPageEventHandler(printPage);
            printDocument.Print();
        }

        private void printPage(object sender, PrintPageEventArgs e)
        {
            int charactersOnPage = 0;
            int linesPerPage = 0;
            Graphics graphics = e.Graphics;

            // Sets the value of charactersOnPage to the number of characters 
            // of stringToPrint that will fit within the bounds of the page.
            //graphics.MeasureString(documentoImpressora, this.Font,
            //    e.MarginBounds.Size, StringFormat.GenericTypographic,
            //    out charactersOnPage, out linesPerPage);

            SizeF size = new SizeF();
            float currentUsedHeight = 0f;


            Font font = new Font("Consolas", 8, FontStyle.Regular);
            graphics.DrawString(documentoImpressoraCabecalho, font, Brushes.Black, 10, currentUsedHeight, new StringFormat());
            size  = graphics.MeasureString(documentoImpressoraCabecalho, font);
            currentUsedHeight += size.Height;

            Font fontPedido = new Font("Arial", 14, FontStyle.Bold);
            graphics.DrawString(documentoImpressoraNumero, fontPedido, Brushes.Black,10,  currentUsedHeight, new StringFormat());
            size = graphics.MeasureString(documentoImpressoraNumero, fontPedido);
            currentUsedHeight += size.Height;

            graphics.DrawString(documentoImpressoraResto, font, Brushes.Black, 10, currentUsedHeight, new StringFormat());
            size = graphics.MeasureString(documentoImpressora, font);
            currentUsedHeight += size.Height;

            // **Draws the string within the bounds of the page
            //graphics.DrawString(documentoImpressora, font, Brushes.Black,
            //    e.MarginBounds, StringFormat.GenericTypographic);

            //// Remove the portion of the string that has been printed.
            //documentoImpressora = documentoImpressora.Substring(charactersOnPage);

            //// Check to see if more pages are to be printed.
            //e.HasMorePages = (documentoImpressora.Length > 0);
        }
    }
}
