using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using SoldiDelivery;
using SoldiDelivery.Code;

/// <summary>
/// Classe para utilização dos metodos da impressora NF EPSON
/// </summary>
class IMP_EPSON : IMP_NF
{
    // Nesta classe em cada impressão é criado um arquivo XML e depois é mandado para a impressora.
    // O xml acaba depois que é impresso o cod. de barras, pois o QRCode não reconhecia
    // a formatação no XML, a partir dai é impresso linha a linha.

    static readonly string PulaLinha = "----------------------------------------------- \n";

    /// <summary>
    /// Metodo pra imprimir o cabeçalho do cupom
    /// </summary>
    /// <param name="DocXML">Obj do tipo XmlTextWriter (o mesmo que será impresso)</param>
    /// <param name="logo">Define se ira imprimir o logo</param>
    /// <param name="CNPJ_IE">Define se ira imprimir o CNPJ e a IE</param>
    private static XmlTextWriter ImprimirCabecalho(XmlTextWriter DocXML, bool logo, bool CNPJ_IE)
    {
        try
        {
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "" + Program.filial.fantasia + "\n");
            DocXML.WriteElementString("n", "" + Program.filial.razaoSocial + "\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteElementString("c", Program.filial.logradouro + ", ");
            DocXML.WriteElementString("c", Program.filial.numero + "\n");
            DocXML.WriteElementString("c", Program.filial.bairro + " - ");
            DocXML.WriteElementString("c", Program.filial.cidade + "-");
            DocXML.WriteElementString("c", Program.filial.UF);
            DocXML.WriteElementString("c", "  CEP: " + Program.filial.CEP + " \n");
            if (+Program.filial.complemento.Length > 0)
            {
                DocXML.WriteElementString("c", Program.filial.complemento + "\n");
            }
            if (CNPJ_IE == true)
            {
                DocXML.WriteElementString("c", "CNPJ: " + Program.filial.CNPJ + "  ");
                DocXML.WriteElementString("c", "IE:" + Program.filial.IE + "\n");
            }
            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteEndElement();//End ce (centralizar)
            return DocXML;
        }
        catch (Exception err)
        {
            throw err;
        }
    }

    /// <summary>
    /// Metodo para imprimir o rodape da impressão
    /// </summary>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    private static void ImprimeRodape(int COO, int Lcto)
    {
        try
        {
            // Imprimindo ultimos dados do Cupom (linha a linha)
            Retorno = IMP_EPSONDLL.ImprimeTexto(PulaLinha);
            Retorno = IMP_EPSONDLL.FormataTX("Caixa: " + String.Format("{0:000}", +Program.Caixa.caixa) + "  ", 2, 0, 0, 0, 0);
            Retorno = IMP_EPSONDLL.FormataTX("Operador: " + Program.user.nome + "\n", 2, 0, 0, 0, 0);
            Retorno = IMP_EPSONDLL.FormataTX(DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString() + " ", 2, 0, 0, 0, 0);
            Retorno = IMP_EPSONDLL.FormataTX("  Lcto: " + String.Format("{0:000000}", Lcto) + " ", 2, 0, 0, 0, 0);
            Retorno = IMP_EPSONDLL.FormataTX("  COO: " + String.Format("{0:000000}", COO) + "\n", 2, 0, 0, 0, 0);
            Retorno = IMP_EPSONDLL.FormataTX("Fabricante IMP.:  EPSON  ", 2, 0, 0, 0, 0);
            //variavel estatica do sistema, como valo atribuido na primeira venda feita toda vez que o sistema é rodado
            if (Uteis.SAT_FabricanteID == 8)
            {
                Retorno = IMP_EPSONDLL.FormataTX("Fabricante SAT:  ELGIN\n", 2, 0, 0, 0, 0);
            }
            else if (Uteis.SAT_FabricanteID == 7)
            {
                Retorno = IMP_EPSONDLL.FormataTX("Fabricante SAT:  EPSON\n", 2, 0, 0, 0, 0);
            }
            else if (Uteis.SAT_FabricanteID == 4)
            {
                Retorno = IMP_EPSONDLL.FormataTX("Fabricante SAT:  SWEDA\n", 2, 0, 0, 0, 0);
            }
            else
                Retorno = IMP_EPSONDLL.FormataTX(" \n", 2, 0, 0, 0, 0);
        }
        catch (Exception)
        {

            throw;
        }
    }

    /// <summary>
    /// Metodo para realizar uma impressao de um unico cupom fiscal, a partir do Xml reotnadodo SAT (Elgin)
    /// </summary>
    /// <param name="XmlSAT">XML retornado pelo SAT</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    /// <param name="pgtos">Pagamentos realizados</param>
    /// <param name="Reimprimir">Define se é uma reimpresão</param>
    public static void ImprimirTagVenda(string XMLSat, int COO, int Lcto, List<CupomFinDAO> pgtos, bool Reimprimir, List<Listas> ImpressaoTEF, int senha)
    {

        // Neste metodo é criado um arquivo XML e depois é mandado para a impressora.
        // O xml acaba depois que é impresso o cod. de barras, pois o QRCode não reconhecia
        // a formatação no XML, a partir dai é impresso linha a linha.

        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Cupom_Impresso_Venda.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {

            #region CRIANDO XML

            // Criando Objetos
            XmlDocument objxml = new XmlDocument();
            objxml.LoadXml(XMLSat);

            string Layout = objxml.SelectSingleNode("CFe/infCFe").Attributes.Item(1).Value;

            // Criando um modelo de xml para impressão
            // CONTEUDO FIXO ( DADOS CUPOM)
            DocXML.WriteStartElement("n");

            #region Dados Cupom

            DocXML = ImprimirCabecalho(DocXML, true, true);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "Extrato No. " + objxml.SelectSingleNode("CFe/infCFe/ide/nCFe").InnerText + "\n");
            DocXML.WriteElementString("n", "CUPOM FISCAL ELETRONICO - SAT\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)
            #endregion

            #region Dest
            string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFe/infCFe/dest").InnerText;
            if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
            {
                string ValidarCPFCNPJ = objxml.SelectSingleNode("CFe/infCFe/dest").FirstChild.Name;
                DocXML.WriteElementString("n", PulaLinha);
                DocXML.WriteElementString("c", "CPF/CNPJ do Consumidor: ");
                if (ValidarCPFCNPJ == "CPF")
                {
                    Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CPF").InnerText);
                    DocXML.WriteElementString("c", CPF.ToString(@"000\.000\.000\-00") + "\n");
                }
                else
                {
                    Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CNPJ").InnerText);
                    DocXML.WriteElementString("c", CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                }

            }
            #endregion

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("c", "#| COD| DESC | QTD | UN |VL UN R$|(VL TR R$)*| ");
            DocXML.WriteStartElement("ad");
            DocXML.WriteElementString("c", "   VL ITEM R$\n");
            DocXML.WriteEndElement();//End c 
            DocXML.WriteElementString("n", PulaLinha);

            #region Produtos
            //CONTEUDO DINAMICO ( PRODUTOS)
            PercentualImposto = 0;
            foreach (XmlNode nItem in objxml.SelectNodes("CFe/infCFe/det"))
            {
                // Criando string
                StringBuilder StringProd = new StringBuilder();

                decimal ValorUn = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vUnCom").InnerText.Replace(".", ","));
                decimal ValorT = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vProd").InnerText.Replace(".", ","));

                //Atribuindo os valores a string
                StringProd.Append(nItem["prod"].SelectSingleNode("cProd").InnerText.PadLeft(6, '0') + "  ");
                //Validando o tamanho da descrição
                string DescProd = nItem["prod"].SelectSingleNode("xProd").InnerText;
                if (DescProd.Length > 23)
                {
                    StringProd.Append(DescProd.Substring(0, 23));
                }
                else
                {
                    StringProd.Append(DescProd.PadRight(23, ' '));
                }

                //validando o tipo de unidade
                if (nItem["prod"].SelectSingleNode("uCom").InnerText == "KG")
                {
                    StringProd.Append(String.Format("{0:0.000}", nItem["prod"].SelectSingleNode("qCom").InnerText).PadLeft(8, ' '));
                }
                else
                {
                    StringProd.Append(String.Format("{0:0}", nItem["prod"].SelectSingleNode("qCom").InnerText).PadLeft(8, ' '));
                }

                StringProd.Append(" " + nItem["prod"].SelectSingleNode("uCom").InnerText + " x ");
                StringProd.Append(ValorUn.ToString("N").PadLeft(7, ' ') + " ");

                // Mandando a string p/ impressora
                DocXML.WriteElementString("c", StringProd.ToString());
                DocXML.WriteElementString("c", ValorT.ToString("N").PadLeft(9, ' ') + "\n");
                //Fazendo a soma do percentual de imposto dos produtos
                PercentualImposto = PercentualImposto + Funcoes.ConvertstrToDecimal(nItem["imposto"].SelectSingleNode("vItem12741").InnerText.Replace(".", ","));

            }// End Foreach
            DocXML.WriteElementString("c", "\n\n");
            #endregion

            #region Valor
            // Validando o valor total
            decimal VDesc = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vDesc").InnerText.Replace(".", ","));
            decimal VAcresItem = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vOutro").InnerText.Replace(".", ","));
            decimal ValorTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/vCFe").InnerText.Replace(".", ","));
            decimal ValorTotalBruto = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vProd").InnerText.Replace(".", ","));

            #region Acrescimo
            decimal VAcresSubTotal = 0;
            decimal VDescSubTotal = 0;
            if (objxml.SelectSingleNode("CFe/infCFe/total").LastChild.Name == "DescAcrEntr")
            {
                if (objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr").LastChild.Name == "vAcresSubtot")
                {
                    VAcresSubTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr/vAcresSubtot").InnerText.Replace(".", ","));
                }

                if (objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr").LastChild.Name == "vDescSubtot")
                {
                    VDescSubTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr/vDescSubtot").InnerText.Replace(".", ","));
                }
            }
            #endregion

            //Verificando se há desconto ou acrescimo
            if (VDesc > 0 || VAcresItem > 0 || VAcresSubTotal > 0 || VDescSubTotal > 0)
            {
                // Layout com Desconto

                DocXML.WriteElementString("c", "\nTotal bruto de itens");
                DocXML.WriteElementString("c", ValorTotalBruto.ToString("N").PadLeft(43, ' ') + "\n");

                if (VDesc > 0 || VDescSubTotal > 0)
                {
                    DocXML.WriteElementString("c", "Total de descontos sobre o cupom ");
                    DocXML.WriteElementString("c", ("-" + String.Format("{0:N}", VDescSubTotal + VDesc)).PadLeft(30, ' ') + "\n");
                }

                if (VAcresItem > 0 || VAcresSubTotal > 0)
                {
                    DocXML.WriteElementString("c", "Total de acréscimos sobre o cupom ");
                    DocXML.WriteElementString("c", ("+" + String.Format("{0:N}", VAcresItem + VAcresSubTotal)).PadLeft(29, ' ') + "\n");
                }

                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("c", "TOTAL R$ ");
                DocXML.WriteElementString("c", ValorTotal.ToString("N").PadLeft(54, ' ') + "\n");
                DocXML.WriteEndElement();//End b (negrito)

            }
            //Layout sem acrescimo ou desconto
            else
            {
                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("l", " ");
                DocXML.WriteElementString("c", "\nTOTAL R$ ");
                DocXML.WriteElementString("c", ValorTotal.ToString("N").PadLeft(54, ' ') + "\n");
                DocXML.WriteEndElement();//End b (negrito)

            }
            #endregion

            #region Pagamento
            foreach (CupomFinDAO nItem in pgtos)
            {
                DocXML.WriteElementString("c", ValidarPgto(nItem.ID_Finalizadora).PadRight(30, ' '));
                DocXML.WriteElementString("c", String.Format("{0:N}", nItem.Valor).PadLeft(33, ' ') + "\n");
            }
            DocXML.WriteElementString("c", "TROCO R$ ");
            DocXML.WriteElementString("c", objxml.SelectSingleNode("CFe/infCFe/pgto/vTroco").InnerText.PadLeft(54, ' ') + "\n");

            #endregion

            #region Informações Adicionais
            if (Layout == "0.08")
            {
                if (objxml.SelectSingleNode("CFe/infCFe/obsFisco").FirstChild.InnerText != "xTexto1")
                {
                    DocXML.WriteStartElement("b");
                    DocXML.WriteElementString("c", "\nINFORMAÇOES ADICIONAIS: \n");
                    DocXML.WriteEndElement();//End b (negrito)
                    DocXML.WriteElementString("c", objxml.SelectSingleNode("CFe/infCFe/obsFisco").FirstChild.InnerText + "\n");
                }
            }
            else
            {
                if (objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText != "xTexto1")
                {
                    DocXML.WriteStartElement("b");
                    DocXML.WriteElementString("c", "\nINFORMAÇOES ADICIONAIS: \n");
                    DocXML.WriteEndElement();//End b (negrito)
                    DocXML.WriteElementString("c", objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText + "\n");
                }
            }

            #endregion

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteElementString("n", "INFORMAÇOES AO CONTRIBUINTE \n");
            DocXML.WriteElementString("n", "Valor aproximado dos tributos deste cupom: \n");
            Decimal pct = PercentualImposto;
            DocXML.WriteElementString("n", "R$ " + String.Format("{0:N}", PercentualImposto) + " \n");
            if (senha > 0)
                DocXML.WriteElementString("b", "\nSENHA: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
            if (Reimprimir == true)
            {
                DocXML.WriteElementString("n", PulaLinha);
                DocXML.WriteElementString("n", "REIMPRESSÃO DO EXTRATO \n");
            }
            DocXML.WriteEndElement();//End ce (centralizar)

            #region Rodape
            DocXML.WriteElementString("n", "----------------------------------------------- \n");
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "Sat No. " + objxml.SelectSingleNode("CFe/infCFe/ide/nserieSAT").InnerText + "\n");
            DocXML.WriteEndElement();//End b (negrito)
                                     // pegando os valores de data e hora
            string horaEmi = objxml.SelectSingleNode("CFe/infCFe/ide/hEmi").InnerText;
            //formatando data
            string dt = objxml.SelectSingleNode("CFe/infCFe/ide/dEmi").InnerText;
            DateTime dtEmi = Funcoes.ConvertstrToDateTime(dt.Substring(6) + "-" + dt.Substring(4, 2) + "-" + dt.Substring(0, 4));
            DocXML.WriteElementString("n", dtEmi.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi)) + "\n\n");

            //Inserindo o cod de barras
            string CodBarras = objxml.SelectSingleNode("CFe/infCFe").Attributes.Item(0).Value.Replace("CFe", "");

            Int64 barr1 = Convert.ToInt64(CodBarras.Substring(0, 11));
            Int64 barr2 = Convert.ToInt64(CodBarras.Substring(11, 11));
            Int64 barr3 = Convert.ToInt64(CodBarras.Substring(22, 11));
            Int64 barr4 = Convert.ToInt64(CodBarras.Substring(33, 11));

            DocXML.WriteElementString("c", String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr1, barr2, barr3, barr4) + "\n");

            DocXML.WriteElementString("code128", CodBarras.Substring(0, 22));
            DocXML.WriteElementString("code128", CodBarras.Substring(22));

            #endregion

            DocXML.WriteEndElement();//End c (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {

                #region IMPRESSÃO
                // Lendo o xml
                XmlDocument DocXml2 = new XmlDocument();
                DocXml2.Load(Diretorio);

                // Configurando o Cod de Barras
                Retorno = IMP_EPSONDLL.ConfiguraCodigoBarras(60, 1, 0, 1, 0);

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);

                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                //Imprimindo QRCode
                string QRCode = CodBarras + "|" + objxml.SelectSingleNode("CFe/infCFe/ide/dEmi").InnerText + "|" +
                    objxml.SelectSingleNode("CFe/infCFe/ide/hEmi").InnerText + "|" + ValorTotal + "| |" +
                    objxml.SelectSingleNode("CFe/infCFe/ide/assinaturaQRCODE").InnerText;
                Retorno = IMP_EPSONDLL.ImprimeCodigoQRCODE(3, 3, 1, 1, 1, QRCode);

                if (ImpressaoTEF != null)
                {
                    foreach (var item in ImpressaoTEF)
                    {
                        Retorno = IMP_EPSONDLL.FormataTX(PulaLinha, 2, 0, 0, 0, 0);
                        Retorno = IMP_EPSONDLL.ImprimeTextoTag("<ce>" + item.ImpViaCliente.Replace("\0", "") + "</ce>");

                    }
                }

                ImprimeRodape(COO, Lcto);

                Retorno = IMP_EPSONDLL.FormataTX("Versão SAT:" + Layout + "\n", 2, 0, 0, 0, 0);


                if (Program.filial.mensagem_rodape != null && +Program.filial.mensagem_rodape.Length > 0 && Uteis.Imprime_Msg)
                {
                    Retorno = IMP_EPSONDLL.ImprimeTextoTag("<ce>\n" + Program.filial.mensagem_rodape + "</ce>\n");
                }
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion
            }
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de uma venda não fiscal
    /// </summary>
    /// <param name="XMLSat">XML que seria enviado para o SAT</param>
    /// <param name="senha">Senha da venda (Caso não tenha insira 0)</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    /// <param name="pgtos">Pagamentos realizados</param>
    public static void ImprimirTagVenda(string XMLSat, int COO, int Lcto, int senha, List<CupomFinDAO> pgtos, List<Listas> ImpressaoTEF, bool Reimprimir)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Comanda_Impresso_Venda.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {

            #region CRIANDO XML
            // Criando Objetos

            XmlDocument objxml = new XmlDocument();
            objxml.LoadXml(XMLSat);

            // Criando um modelo de xml para impressão
            // CONTEUDO FIXO ( DADOS CUPOM)
            DocXML.WriteStartElement("n");

            #region Dados Cupom

            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "PEDIDO \n");
            if (senha > 0)
                DocXML.WriteElementString("n", "Senha: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)
            #endregion

            #region Dest
            string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFe/infCFe/dest").InnerText;
            if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
            {
                string ValidarCPFCNPJ = objxml.SelectSingleNode("CFe/infCFe/dest").FirstChild.Name;
                DocXML.WriteElementString("n", PulaLinha);
                DocXML.WriteElementString("c", "CPF/CNPJ do Consumidor: ");
                if (ValidarCPFCNPJ == "CPF")
                {
                    Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CPF").InnerText);
                    DocXML.WriteElementString("c", CPF.ToString(@"000\.000\.000\-00") + "\n");
                }
                else
                {
                    Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CNPJ").InnerText);
                    DocXML.WriteElementString("c", CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                }

            }
            #endregion

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("c", "# | COD | DESC | QTD | VL UN R$ | (VL TR R$)* |      VL ITEM R$\n");
            DocXML.WriteElementString("n", PulaLinha);

            decimal VDesc = 0;
            decimal VAcresItem = 0;
            decimal ValorTotal = 0;

            #region Produtos
            //CONTEUDO DINAMICO ( PRODUTOS)
            foreach (XmlNode nItem in objxml.SelectNodes("CFe/infCFe/det"))
            {
                #region Criando Variaveis
                // Criando string
                StringBuilder StringProd = new StringBuilder();
                //Atribuindo os valores a string
                StringProd.Append(nItem["prod"].SelectSingleNode("cProd").InnerText.PadRight(6, ' ') + "  ");
                //Validando o tamanho da descrição
                string DescProd = nItem["prod"].SelectSingleNode("xProd").InnerText.Trim();

                Decimal Quant = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("qCom").InnerText.Replace(".", ","));
                Decimal ValorUnitario = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vUnCom").InnerText.Replace(".", ","));
                Decimal ValorDesc = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vDesc").InnerText.Replace(".", ","));
                Decimal ValorProd = ValorUnitario * Quant - ValorDesc;
                #endregion

                if (DescProd.Length > 23)
                {
                    StringProd.Append(DescProd.Substring(0, 23));
                }
                else
                {
                    StringProd.Append(DescProd.PadRight(23, ' '));
                }

                //validando o tipo de unidade
                if (nItem["prod"].SelectSingleNode("uCom").InnerText == "KG")
                {
                    StringProd.Append(String.Format("{0:0.000}", Quant).PadLeft(10, ' '));
                }
                else
                {
                    StringProd.Append(String.Format("{0:0}", Quant).PadLeft(10, ' '));
                }

                StringProd.Append(" " + nItem["prod"].SelectSingleNode("uCom").InnerText + " x ");
                StringProd.Append(String.Format("{0:N}", ValorUnitario).PadLeft(7, ' ') + " ");

                // Mandando a string p/ impressora
                DocXML.WriteElementString("c", StringProd.ToString());
                DocXML.WriteElementString("c", String.Format("  {0:N}", ValorProd).PadLeft(8, ' ') + "\n");
                #region Atualizando valores
                //Fazendo a soma do percentual de imposto dos produtos
                PercentualImposto = PercentualImposto + Funcoes.ConvertstrToDecimal(nItem["imposto"].SelectSingleNode("vItem12741").InnerText.Replace(".", ","));
                ValorTotal += ValorProd;
                VDesc += ValorDesc;
                #endregion
            }// End Foreach
            DocXML.WriteElementString("c", "\n\n");
            #endregion

            #region Valor
            //Validando o valor total

            #region Acrescimo
            decimal VAcresSubTotal = 0;
            decimal VDescSubTotal = 0;
            string Totais = objxml.SelectSingleNode("CFe/infCFe/total").InnerText;
            if (Totais != null && Totais.Length > 0)
            {
                if (objxml.SelectSingleNode("CFe/infCFe/total").LastChild.Name == "DescAcrEntr")
                {
                    if (objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr").LastChild.Name == "vAcresSubtot")
                    {
                        VAcresSubTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr/vAcresSubtot").InnerText.Replace(".", ","));
                    }

                    if (objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr").LastChild.Name == "vDescSubtot")
                    {
                        VDescSubTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/DescAcrEntr/vDescSubtot").InnerText.Replace(".", ","));
                    }
                }

            }
            #endregion

            //Verificando se há desconto ou acrescimo
            if (VDesc > 0 || VAcresItem > 0 || VAcresSubTotal > 0 || VDescSubTotal > 0)
            {
                // Layout com Desconto

                DocXML.WriteElementString("c", "\nTotal bruto de itens");
                DocXML.WriteElementString("c", ValorTotal.ToString("N").PadLeft(43, ' ') + "\n");

                if (VDesc > 0 || VDescSubTotal > 0)
                {
                    DocXML.WriteElementString("c", "Total de descontos sobre o cupom ");
                    DocXML.WriteElementString("c", ("-" + String.Format("{0:N}", VDescSubTotal + VDesc)).PadLeft(30, ' ') + "\n");
                }

                if (VAcresItem > 0 || VAcresSubTotal > 0)
                {
                    DocXML.WriteElementString("c", "Total de acréscimos sobre o cupom ");
                    DocXML.WriteElementString("c", ("+" + String.Format("{0:N}", VAcresItem + VAcresSubTotal)).PadLeft(29, ' ') + "\n");
                }

                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("c", "TOTAL R$ ");
                DocXML.WriteElementString("c", (ValorTotal + VAcresItem + VAcresSubTotal - VDescSubTotal + VDesc).ToString("N").PadLeft(54, ' ') + "\n");
                DocXML.WriteEndElement();//End b (negrito)

            }
            //Layout sem acrescimo ou desconto
            else
            {
                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("l", " ");
                DocXML.WriteElementString("c", "\nTOTAL R$ ");
                DocXML.WriteElementString("c", ValorTotal.ToString("N").PadLeft(54, ' ') + "\n");
                DocXML.WriteEndElement();//End b (negrito)

            }
            #endregion

            #region Pagamento
            Decimal Troco = 0;
            foreach (CupomFinDAO nItem in pgtos)
            {
                DocXML.WriteElementString("c", ValidarPgto(nItem.ID_Finalizadora).PadRight(30, ' '));
                DocXML.WriteElementString("c", String.Format("{0:N}", nItem.Valor).PadLeft(33, ' ') + "\n");
                Troco += nItem.Troco;
            }
            if (Troco > 0)
            {
                DocXML.WriteElementString("c", "TROCO R$ ");
                DocXML.WriteElementString("c", String.Format("{0:N}", Troco).PadLeft(54, ' '));
            }

            #endregion

            if (Reimprimir == true)
            {
                DocXML.WriteElementString("n", PulaLinha);
                DocXML.WriteElementString("ce", "REIMPRESSÃO DO EXTRATO ");
            }

            #region Informações Adicionais
            //if (objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText != "xTexto1")
            //{
            //    DocXML.WriteStartElement("b");
            //    DocXML.WriteElementString("c", "\nINFORMAÇOES ADICIONAIS: \n");
            //    DocXML.WriteEndElement();//End b (negrito)
            //    DocXML.WriteElementString("c", objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText + "\n");
            //}
            #endregion


            DocXML.WriteEndElement();//End c (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                if (ImpressaoTEF != null)
                {
                    foreach (var item in ImpressaoTEF)
                    {
                        Retorno = IMP_EPSONDLL.FormataTX(PulaLinha, 2, 0, 0, 0, 0);
                        Retorno = IMP_EPSONDLL.ImprimeTextoTag("<ce>" + item.ImpViaCliente.Replace("\0", "") + "</ce>");

                    }
                }
                ImprimeRodape(COO, Lcto);

                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion
            }
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico cupom de cancelamento SAT (Elgin) 
    /// </summary>
    /// <param name="XMLSat">XML retornado pelo SAT</param>
    /// /// <param name="Motivo">Motivo do cancelamento</param>
    /// <param name="Reimprimir">Define se é uma reimpresão</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagCancelamento(string XMLSat, string Motivo, bool Reimprimir, int COO, int Lcto)
    {

        // Neste metodo é criado um Xml com os dados do cupom cancelado e depois é mandado para a impressora.
        // O xml acaba depois que é impresso o cod. de barras, pois o QRCode não reconhecia
        // a formatação no XML, a partir dai é criado um segundo Xml com os dados do cupom de cancelamento,
        //seguindo a mesma lógica do primeiro arquivo XML.


        // Criando Objeto
        string Diretorio1 = Uteis.Diretorio_aux + "Modelo_Cupom_Impresso_Cancel-Top.xml";
        string Diretorio2 = Uteis.Diretorio_aux + "Modelo_Cupom_Impresso_Cancel -botton.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio1, Encoding.UTF8);
        XmlTextWriter DocXML3 = new XmlTextWriter(Diretorio2, Encoding.UTF8);

        try
        {


            #region CRIANDO XML
            // Criando Objetos
            XmlDocument objxml = new XmlDocument();
            objxml.LoadXml(XMLSat);

            string Layout = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(2).Value;

            // Criando um modelo de xml para impressão
            // CONTEUDO FIXO ( DADOS CUPOM)
            DocXML.WriteStartElement("n");

            #region Dados Cupom
            DocXML = ImprimirCabecalho(DocXML, true, true);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "Extrato No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nCFe").InnerText + "\n");
            DocXML.WriteElementString("n", "CUPOM FISCAL ELETRONICO - SAT CANCELAMENTO\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteEndElement();//End ce (centralizar)
            #endregion

            DocXML.WriteElementString("b", "DADOS DO CUPOM FISCAL ELETRONICO CANCELADO\n\n");
            #region Dest
            string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFeCanc/infCFe/dest").InnerText;
            DocXML.WriteElementString("c", "CPF/CNPJ do Consumidor: ");
            if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
            {
                string ValidarCPFCNPJ = objxml.SelectSingleNode("CFeCanc/infCFe/dest").FirstChild.Name;
                if (ValidarCPFCNPJ == "CPF")
                {
                    Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFeCanc/infCFe/dest/CPF").InnerText);
                    DocXML.WriteElementString("c", CPF.ToString(@"000\.000\.000\-00") + "\n");
                }
                else
                {
                    Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFeCanc/infCFe/dest/CNPJ").InnerText);
                    DocXML.WriteElementString("c", CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                }
            }
            else
            {
                DocXML.WriteElementString("c", " NAO INFORMADO\n");
            }
            #endregion
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("c", "TOTAL R$ ");
            decimal Total = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFeCanc/infCFe/total/vCFe").InnerText.Replace(".", ","));
            DocXML.WriteElementString("c", Total.ToString("N") + "\n");
            DocXML.WriteEndElement();//End b (negrito)

            DocXML.WriteStartElement("ce");

            if (Reimprimir == true)
            {
                DocXML.WriteElementString("n", PulaLinha);
                DocXML.WriteElementString("n", "REIMPRESSÃO DO EXTRATO \n");
                DocXML.WriteElementString("n", PulaLinha);
            }

            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "Sat No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nserieSAT").InnerText + "\n");
            DocXML.WriteEndElement();//End b (negrito)
                                     // pegando os valores de data e hora
            string horaEmi = objxml.SelectSingleNode("CFeCanc/infCFe/hEmi").InnerText;
            //formatando data
            string dt = objxml.SelectSingleNode("CFeCanc/infCFe/dEmi").InnerText;
            DateTime dtEmi = Funcoes.ConvertstrToDateTime(dt.Substring(6) + "-" + dt.Substring(4, 2) + "-" + dt.Substring(0, 4));
            DocXML.WriteElementString("n", dtEmi.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi)) + "\n\n");
            //Inserindo o cod de barras
            string CodBarras = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(1).Value.Replace("CFe", "");
            Int64 barr1 = Convert.ToInt64(CodBarras.Substring(0, 11));
            Int64 barr2 = Convert.ToInt64(CodBarras.Substring(11, 11));
            Int64 barr3 = Convert.ToInt64(CodBarras.Substring(22, 11));
            Int64 barr4 = Convert.ToInt64(CodBarras.Substring(33, 11));

            DocXML.WriteElementString("c", String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr1, barr2, barr3, barr4) + "\n");

            DocXML.WriteElementString("code128", CodBarras.Substring(0, 22));
            DocXML.WriteElementString("code128", CodBarras.Substring(22));

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio1);
            #endregion

            #region  CRIANDO XML
            // Imprimindo a segunda parte da nota
            DocXML3.WriteStartElement("n");
            DocXML3.WriteStartElement("ce");
            DocXML3.WriteElementString("n", PulaLinha);
            DocXML3.WriteStartElement("b");
            DocXML3.WriteElementString("n", "DADOS DO CUPOM FISCAL ELETRONICO DE CANCELAMENTO\n\n");
            DocXML3.WriteEndElement();//End b (negrito)

            if (Motivo != null && Motivo.Length > 0)
            {
                DocXML3.WriteElementString("n", PulaLinha);
                DocXML3.WriteStartElement("b");
                DocXML3.WriteElementString("n", "Motivo cancelamento:  ");
                DocXML3.WriteEndElement();//End b (negrito)
                DocXML3.WriteElementString("n", Motivo + "\n");
                DocXML3.WriteElementString("n", PulaLinha);
            }

            DocXML3.WriteStartElement("b");
            DocXML3.WriteElementString("n", "Sat No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nserieSAT").InnerText + "\n");
            DocXML3.WriteEndElement();//End b (negrito)

            // pegando os valores de data e hora
            string horaEmi2 = objxml.SelectSingleNode("CFeCanc/infCFe/ide/hEmi").InnerText;
            //formatando data
            string dt2 = objxml.SelectSingleNode("CFeCanc/infCFe/ide/dEmi").InnerText;
            DateTime dtEmi2 = Funcoes.ConvertstrToDateTime(dt2.Substring(6) + "-" + dt2.Substring(4, 2) + "-" + dt2.Substring(0, 4));
            DocXML3.WriteElementString("n", dtEmi2.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi2)) + "\n\n");

            //Inserindo o cod de barras
            string CodBarras2 = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(0).Value.Replace("CFe", "");
            barr1 = Convert.ToInt64(CodBarras2.Substring(0, 11));
            barr2 = Convert.ToInt64(CodBarras2.Substring(11, 11));
            barr3 = Convert.ToInt64(CodBarras2.Substring(22, 11));
            barr4 = Convert.ToInt64(CodBarras2.Substring(33, 11));

            DocXML3.WriteElementString("c", String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr1, barr2, barr3, barr4) + "\n");

            DocXML3.WriteElementString("code128", CodBarras2.Substring(0, 22));
            DocXML3.WriteElementString("code128", CodBarras2.Substring(22));

            DocXML3.WriteEndElement();//End ce (centralizar)
            DocXML3.WriteEndElement();//End n (inicial)


            // Concluindo o xml
            DocXML3.Flush();
            DocXML3.Close();


            // Lendo o xml
            XmlDocument DocXml4 = new XmlDocument();
            DocXml4.Load(Diretorio2);
            #endregion
            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO

                // Configurando o Cod de Barras
                Retorno = IMP_EPSONDLL.ConfiguraCodigoBarras(60, 1, 0, 1, 0);

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                //Imprimindo QRCode
                Retorno = IMP_EPSONDLL.ImprimeCodigoQRCODE(3, 3, 1, 1, 1, objxml.SelectSingleNode("CFeCanc/infCFe/ide/assinaturaQRCODE").InnerText);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml4.InnerXml);
                //Imprimindo QRCode
                Retorno = IMP_EPSONDLL.ImprimeCodigoQRCODE(3, 3, 1, 1, 1, objxml.SelectSingleNode("CFeCanc/infCFe/ide/assinaturaQRCODE").InnerText);

                ImprimeRodape(COO, Lcto);
                Retorno = IMP_EPSONDLL.FormataTX("Versão SAT:" + Layout + "\n", 2, 0, 0, 0, 0);

                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion
            }
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a coneção com a impressora serão encerradas
            DocXML.Close();
            DocXML3.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico cupom de cancelamento não fiscal (Elgin)
    /// </summary>
    /// <param name="Itens">Itens cancelados</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    /// <param name="Motivo">Motivo do cancelamento</param>
    public static void ImprimirTagCancelamento(List<CupomItemDAO> Itens, int COO, int Lcto, string Motivo, bool Reimprimir, string Destinatario)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Cancelamento_NF_Impresso_Venda.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {

            #region CRIANDO XML

            // Criando um modelo de xml para impressão
            // CONTEUDO FIXO ( DADOS CUPOM)
            DocXML.WriteStartElement("n");

            #region Dados Cupom

            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "CANCELAMENTO \n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)
            #endregion

            if (Uteis.Insere_dest_cup_Canc)
            {
                #region Dest
                if (Destinatario != null && Destinatario != "")
                {
                    DocXML.WriteElementString("n", PulaLinha);

                    DocXML.WriteElementString("c", "CPF/CNPJ do Consumidor: ");
                    if (Funcoes.IsCpf(Destinatario))
                    {
                        Int64 CPF = Funcoes.ConvertstrToLong(Destinatario);
                        DocXML.WriteElementString("c", CPF.ToString(@"000\.000\.000\-00") + "\n");
                    }
                    else if (Funcoes.IsCnpj(Destinatario))
                    {
                        Int64 CNPJ = Funcoes.ConvertstrToLong(Destinatario);
                        DocXML.WriteElementString("c", CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                    }
                    else
                    {
                        DocXML.WriteElementString("c", "NAO INFORMADO\n");
                    }


                }
                #endregion
            }

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("c", "# | COD | DESC | QTD | VL UN R$ | (VL TR R$)* |      VL ITEM R$\n");
            DocXML.WriteElementString("n", PulaLinha);

            #region Produtos
            int QuantLista = 0;
            decimal Total = 0;
            decimal Descontos = 0;
            decimal Acrescimos = 0;
            //CONTEUDO DINAMICO ( PRODUTOS)
            foreach (CupomItemDAO nItem in Itens)
            {
                if (nItem.ItemCanceladoReal == false)
                {
                    // Criando string
                    StringBuilder StringProd = new StringBuilder();
                    QuantLista++;
                    //Atribuindo os valores a string
                    StringProd.Append(nItem.PLU.PadLeft(6, '0') + "  ");
                    //Validando o tamanho da descrição
                    string DescProd = nItem.descricao;
                    if (DescProd.Length > 23)
                    {
                        StringProd.Append(DescProd.Substring(0, 23));
                    }
                    else
                    {
                        StringProd.Append(DescProd.PadRight(23, ' '));
                    }

                    //validando o tipo de unidade
                    if (nItem.UN == "KG")
                    {
                        StringProd.Append(String.Format("{0:0.000}", nItem.Qtde).PadLeft(8, ' '));
                    }
                    else
                    {
                        StringProd.Append(String.Format("{0:0}", nItem.Qtde).PadLeft(8, ' '));
                    }

                    StringProd.Append(" " + nItem.UN + " x ");
                    StringProd.Append(String.Format("{0:N}", nItem.Preco).PadLeft(7, ' ') + " ");

                    // Mandando a string p/ impressora
                    DocXML.WriteElementString("c", StringProd.ToString());
                    DocXML.WriteElementString("c", String.Format("  {0:N}", nItem.Preco * nItem.Qtde).PadLeft(8, ' ') + "\n");

                    Descontos += nItem.DescontoItemIndividual + nItem.DescontoItem;
                    Acrescimos += nItem.AcrescimoItem;
                    Total += (nItem.Preco * nItem.Qtde) - nItem.DescontoItemIndividual - nItem.DescontoItem + nItem.AcrescimoItem;
                }
            }// End Foreach

            if (QuantLista == 0)
            {
                DocXML.WriteStartElement("ce");
                DocXML.WriteElementString("n", "S/ PRODUTO INSERIDO \n");
                DocXML.WriteEndElement();//End ce (centralizar)
            }
            else
            {
                if (Descontos > 0)
                {
                    DocXML.WriteElementString("c", "\nTOTAL DESCONTO R$ ");
                    DocXML.WriteElementString("c", ("-" + Descontos.ToString("N")).PadLeft(43, ' '));
                }
                if (Acrescimos > 0)
                {
                    DocXML.WriteElementString("c", "\nTOTAL ACRESCIMO R$ ");
                    DocXML.WriteElementString("c", ("+" + Acrescimos.ToString("N")).PadLeft(42, ' '));
                }
                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("c", "\nTOTAL R$ ");
                DocXML.WriteElementString("c", Total.ToString("N").PadLeft(52, ' ') + "\n");
                DocXML.WriteEndElement();//End b (negrito)
            }

            DocXML.WriteElementString("c", "\n\n");
            #endregion

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "CANCELADO \n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)
            DocXML.WriteElementString("n", PulaLinha);

            if (Reimprimir == true)
            {
                DocXML.WriteElementString("ce", "REIMPRESSÃO DO EXTRATO \n");
                DocXML.WriteElementString("n", PulaLinha);
            }

            if (Motivo != null && Motivo.Length > 0)
            {
                DocXML.WriteStartElement("b");
                DocXML.WriteElementString("n", "Motivo cancelamento:  ");
                DocXML.WriteEndElement();//End b (negrito)
                DocXML.WriteElementString("n", Motivo + "\n");
            }

            DocXML.WriteElementString("n", "\n\n" + PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteElementString("b", "ASSINATURA\n");
            DocXML.WriteEndElement();//End ce

            DocXML.WriteElementString("n", "Observações:\n\n");
            DocXML.WriteElementString("n", PulaLinha + "\n");
            DocXML.WriteElementString("n", PulaLinha + "\n");
            DocXML.WriteElementString("n", PulaLinha + "\n");
            DocXML.WriteElementString("n", PulaLinha + "\n");
            DocXML.WriteElementString("n", PulaLinha + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteEndElement();//End c (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion
            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");
            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                ImprimeRodape(COO, Lcto);

                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion
            }
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    public static void ImprimirTagPedido(List<CupomItemDAO> Produtos, int COO, int Lcto, int senha)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Pedido_Impresso_Venda.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {

            #region CRIANDO XML


            // Criando um modelo de xml para impressão
            // CONTEUDO FIXO ( DADOS CUPOM)
            DocXML.WriteStartElement("n");

            #region Dados Cupom

            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "PEDIDO \n");
            if (senha > 0)
                DocXML.WriteElementString("n", "Senha: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)
            #endregion

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("c", "# | COD | DESCRICAO |                             QUANTIDADE\n");
            DocXML.WriteElementString("n", PulaLinha);

            decimal VDesc = 0;
            decimal VAcresItem = 0;
            decimal ValorTotal = 0;

            #region Produtos
            //CONTEUDO DINAMICO ( PRODUTOS)
            foreach (CupomItemDAO nItem in Produtos)
            {
                #region Criando Variaveis
                // Criando string
                StringBuilder StringProd = new StringBuilder();
                //Atribuindo os valores a string
                StringProd.Append(nItem.PLU.PadRight(6, ' ') + "  ");
                //Validando o tamanho da descrição
                string DescProd = nItem.descricao.Trim();

                Decimal Quant = Funcoes.ConvertstrToDecimal(nItem.Qtde.ToString().Replace(".", ","));

                #endregion

                if (DescProd.Length > 25)
                {
                    StringProd.Append(DescProd.Substring(0, 25));
                }
                else
                {
                    StringProd.Append(DescProd.PadRight(25, ' '));
                }

                StringProd.Append(Quant.ToString().PadLeft(9, ' ') + " " + nItem.UN.ToUpper() + "\n");

                // Mandando a string p/ impressora
                DocXML.WriteElementString("n", StringProd.ToString());

            }// End Foreach
            DocXML.WriteElementString("c", "\n\n");
            #endregion


            DocXML.WriteEndElement();//End c (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");


            #region IMPRESSÃO

            // Imprimindo o xml
            Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
            ImprimeRodape(COO, Lcto);

            Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
            #endregion

        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de uma unica sangria
    /// </summary>
    /// <param name="Sangria">Valor da sangria a ser realizado</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagSangria(Decimal Sangria, int Cupom, int Lcto)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_sangria_Impresso.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {
            #region CRIANDO XML
            DocXML.WriteStartElement("n");
            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteElementString("n", DateTime.Now.ToShortDateString() + "  ");
            DocXML.WriteElementString("n", DateTime.Now.ToLongTimeString() + "  ");
            DocXML.WriteElementString("n", "Doc: " + String.Format("{0:000000}", Cupom) + "\n");
            DocXML.WriteElementString("n", "Terminal: " + String.Format("{0:000}", +Program.Caixa.caixa) + " ");
            DocXML.WriteElementString("n", "Lcto: " + String.Format("{0:000000}", Lcto) + "\n");

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "\nSANGRIA\n\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("n", "Valor da Sangria: R$ " + String.Format("{0:N}", Sangria) + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("n", "Operador ID: " + Program.user.codigo + "\n");
            DocXML.WriteElementString("n", "Operador Nome: " + Program.user.nome + "\n\n\n\n\n");

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "ASSINATURA\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteEndElement();//End n (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");
            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO


                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion

            }
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico reforço
    /// </summary>
    /// <param name="Reforco">Valor do reforço a ser realizado</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagReforco(Decimal Reforco, int Cupom, int Lcto)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Reforco_Impresso.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {

            #region CRIANDO XML
            DocXML.WriteStartElement("n");
            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteElementString("n", DateTime.Now.ToShortDateString() + "  ");
            DocXML.WriteElementString("n", DateTime.Now.ToLongTimeString() + "  ");
            DocXML.WriteElementString("n", "Doc: " + String.Format("{0:000000}", Cupom) + "\n");
            DocXML.WriteElementString("n", "Terminal: " + String.Format("{0:000}", +Program.Caixa.caixa) + " ");
            DocXML.WriteElementString("n", "Lcto: " + String.Format("{0:000000}", Lcto) + "\n");

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "\nREFORCO\n\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("n", "Valor do Reforco: R$ " + String.Format("{0:N}", Reforco) + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("n", "Operador ID: " + Program.user.codigo + "\n");
            DocXML.WriteElementString("n", "Operador Nome: " + Program.user.nome + "\n\n\n\n\n");

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "ASSINATURA\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteEndElement();//End n (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
            {
                throw new Exception("Não foi possivel conectar a impressora.");
            }


            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion
            }
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico pagamento
    /// </summary>
    /// <param name="Pgto">Valor do pagamento a ser realizado</param>
    /// <param name="Desc">Descrição do pagamento</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagPgto(Decimal Sangria, string Desc, int Cupom, int Lcto)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_pgto_Impresso.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {
            #region CRIANDO XML
            DocXML.WriteStartElement("n");
            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteElementString("n", DateTime.Now.ToShortDateString() + "  ");
            DocXML.WriteElementString("n", DateTime.Now.ToLongTimeString() + "  ");
            DocXML.WriteElementString("n", "Doc: " + String.Format("{0:000000}", Cupom) + "\n");
            DocXML.WriteElementString("n", "Terminal: " + String.Format("{0:000}", +Program.Caixa.caixa) + " ");
            DocXML.WriteElementString("n", "Lcto: " + String.Format("{0:000000}", Lcto) + "\n");

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "\nPAGAMENTO\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteElementString("n", Desc + "\n\n");
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("n", "Valor do Pagamento: R$ " + String.Format("{0:N}", Sangria) + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("n", "Operador ID: " + Program.user.codigo + "\n");
            DocXML.WriteElementString("n", "Operador Nome: " + Program.user.nome + "\n\n\n\n\n");

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "ASSINATURA\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteEndElement();//End n (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");
            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO


                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion

            }
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico recebimento
    /// </summary>
    /// <param name="Recebimento">Valor do recebimento a ser realizado</param>
    /// <param name="Desc">Descrição do recebimento</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagRecebimento(Decimal Sangria, string Desc, int Cupom, int Lcto)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_receb_Impresso.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {
            #region CRIANDO XML
            DocXML.WriteStartElement("n");
            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteElementString("n", DateTime.Now.ToShortDateString() + "  ");
            DocXML.WriteElementString("n", DateTime.Now.ToLongTimeString() + "  ");
            DocXML.WriteElementString("n", "Doc: " + String.Format("{0:000000}", Cupom) + "\n");
            DocXML.WriteElementString("n", "Terminal: " + String.Format("{0:000}", +Program.Caixa.caixa) + " ");
            DocXML.WriteElementString("n", "Lcto: " + String.Format("{0:000000}", Lcto) + "\n");

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "\nRECEBIMENTO\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteElementString("n", Desc + "\n\n");
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("n", "Valor do Recebimento: R$ " + String.Format("{0:N}", Sangria) + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("n", "Operador ID: " + Program.user.codigo + "\n");
            DocXML.WriteElementString("n", "Operador Nome: " + Program.user.nome + "\n\n\n\n\n");

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "ASSINATURA\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteEndElement();//End n (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");
            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO


                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion

            }
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    /// <summary>
    /// Metodo para a impressão do contra vale
    /// </summary>
    /// <param name="ContraVale">Valor do contra vale</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirTagContraVale(Decimal ContraVale, int Cupom, int Lcto)
    {
        // Criando Objetos
        string Diretorio = Uteis.Diretorio_aux + "Modelo_Contra_vale_Impresso.xml";
        XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);

        try
        {
            #region CRIANDO XML
            DocXML.WriteStartElement("n");
            DocXML = ImprimirCabecalho(DocXML, false, true);

            DocXML.WriteElementString("n", DateTime.Now.ToShortDateString() + "  ");
            DocXML.WriteElementString("n", DateTime.Now.ToLongTimeString() + "  ");
            DocXML.WriteElementString("n", "Doc: " + String.Format("{0:000000}", Cupom) + "\n");
            DocXML.WriteElementString("n", "Terminal: " + String.Format("{0:000}", +Program.Caixa.caixa) + " ");
            DocXML.WriteElementString("n", "Lcto: " + String.Format("{0:000000}", Lcto) + "\n");

            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteStartElement("ce");
            DocXML.WriteStartElement("b");
            DocXML.WriteElementString("n", "\nCONTRA VALE\n\n");
            DocXML.WriteEndElement();//End b (negrito)
            DocXML.WriteEndElement();//End ce (centralizar)

            DocXML.WriteElementString("n", PulaLinha);
            DocXML.WriteElementString("n", "Valor de Contra Vale: R$ " + String.Format("{0:N}", ContraVale) + "\n");
            DocXML.WriteElementString("n", PulaLinha);

            DocXML.WriteElementString("n", "Operador ID: " + Program.user.codigo + "\n");
            DocXML.WriteElementString("n", "Operador Nome: " + Program.user.nome + "\n\n");
            DocXML.WriteEndElement();//End n (inicial)

            // Concluindo o xml
            DocXML.Flush();
            DocXML.Close();

            // Lendo o xml
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(Diretorio);
            #endregion

            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                #region IMPRESSÃO

                if (i > 0)
                    Retorno = IMP_EPSONDLL.FormataTX(Texto_SegundaVia, 2, 0, 0, 0, 0);
                // Imprimindo o xml
                Retorno = IMP_EPSONDLL.ImprimeTextoTag(DocXml2.InnerXml);
                Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);
                #endregion

            }
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas
            DocXML.Close();
            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    public static void ImprimirTagTEF(string Texto, string Via)
    {
        // Criando Objetos

        try
        {


            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");


            Retorno = IMP_EPSONDLL.ImprimeTextoTag("<ce>" + Via + Texto.Replace("\0", "") + "</ce>");

            Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);

        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas

            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }

    public static void ImprimirTexto(string Texto)
    {
        // Criando Objetos

        try
        {


            // INICIANDO UMA CONEXÃO COM A IMPRESSORA
            Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
            if (Retorno == 0)
                throw new Exception("Não foi possivel conectar a impressora.");


            Retorno = IMP_EPSONDLL.ImprimeTextoTag(Texto);

            Retorno = IMP_EPSONDLL.AcionaGuilhotina(1);

        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            //Gerantindo que o xml e a conexão com a impressora serão encerradas

            Retorno = IMP_EPSONDLL.FechaPorta();
        }
    }
}