using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

using SoldiDelivery;
using SoldiDelivery.Code;
using SoldiDelivery.Classes;


/// <summary>
/// Classe para utilização dos metodos da impressora NF ELGIN
/// </summary>
class IMP_ELGIN : IMP_NF
{
    //Nesta classe em cada impressão é utilizado uma unica string para mandar para a impressora.
    //Os dados da string são redefinidos e mandados para impressão de acordo com a formatação.
    // (alinhamento, tamanho da fonte, etc)
    // Ex. quase que um linha a linha, porem o tipo da formatação que ira separar no comando de impressão.

    //As propriedades + Program.filial. e Uteis. são variaveis estaticas

    static string PulaLinha = "------------------------------------------------\n";

    /// <summary>
    /// Cria uma impressora virtual a abre a conexão com a porta da impressora conectada
    /// </summary>
    /// <returns></returns>
    private static IntPtr CriarImpressora()
    {
        try
        {
            IntPtr p = new IntPtr();
            // Criando uma conexão com a impressora
            Retorno = IMP_ELGINDLL.PrtPrinterCreatorW(ref p, "i7");
            if (Retorno == 0)
            {
                //abre a porta de comunicação de acordo com os dados passados como parametros.
                Retorno = IMP_ELGINDLL.PrtPortOpenW(p, Uteis.Porta_Imp);

                if (Retorno != 0)
                {
                    //caso não seja possivel criar a impressora
                    throw new Exception("Não foi possivel conectar a impressora.");
                }
            }
            else
            {
                //caso não seja possivel abrir a porta da impressora
                throw new Exception("Não foi possivel conectar a impressora.");
            }

            return p;
        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Metodo pra imprimir o cabeçalho do cupom
    /// </summary>
    /// <param name="p">Propriedade da impressora</param>
    /// <param name="logo">Define se ira imprimir o logo</param>
    /// <param name="CNPJ_IE">Define se ira imprimir o CNPJ e a IE</param>
    private static void ImprimirCabecalho(IntPtr p, bool logo)
    {
        try
        {
            StringBuilder Imprimir = new StringBuilder();
            Imprimir.Clear();

            Imprimir.Append(Program.filial.fantasia + "\n");

            #region Dados Cumpom

            Imprimir.Append(Program.filial.razaoSocial + "\n");
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
            Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
            Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
            Imprimir.Clear();
            Imprimir.Append(Program.filial.logradouro + ", ");
            Imprimir.Append(Program.filial.numero + "\n");
            Imprimir.Append(Program.filial.bairro + " - ");
            Imprimir.Append(Program.filial.cidade.Replace("ã", "a") + "-");
            Imprimir.Append(Program.filial.UF);
            Imprimir.Append(" CEP: " + Program.filial.CEP + " \n");

            if (+ Program.filial.complemento.Length > 0)
            {
                Imprimir.Append(Program.filial.complemento + "\n");
            }

            Int64 CNPJ = Funcoes.ConvertstrToLong(Program.filial.CNPJ);
            Imprimir.Append("CNPJ: " + CNPJ.ToString(@"00\.000\.000\/0000\-00") + "  ");
            Imprimir.Append("IE:" + Program.filial.IE + "\n");


            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
            #endregion
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para imprimir o rodape da impressão
    /// </summary>
    /// <param name="p">Propriedade da impressora</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    private static void ImprimirRodape(IntPtr p, int COO, int Lcto)
    {
        try
        {
            StringBuilder Imprimir = new StringBuilder();
            Imprimir.Clear();
            Imprimir.Append("Caixa: " + Program.Caixa.caixa);
            Imprimir.Append("  Operador: " + Program.user.nome + "\n");
            Imprimir.Append(DateTime.Now.ToShortDateString() + " " + DateTime.Now.ToLongTimeString());

            Imprimir.Append("  Lcto: " + String.Format("{0:000000}", Lcto));
            Imprimir.Append("  COO: " + String.Format("{0:000000}", COO) + "\n");
            Imprimir.Append("Fabricante Imp.:  ELGIN  ");
            if (Uteis.SAT_FabricanteID == 8)
            {
                Imprimir.Append("Fabricante SAT:  ELGIN\n\n\n");
            }
            else if (Uteis.SAT_FabricanteID == 7)
            {
                Imprimir.Append("Fabricante SAT:  EPSON\n\n\n");
            }
            else if (Uteis.SAT_FabricanteID == 4)
            {
                Imprimir.Append("Fabricante SAT:  SWEDA\n\n\n");
            }
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
            Imprimir.Clear();

        }
        catch (Exception err)
        {

            throw err;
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
    public static void ImprimirElginVenda(string XmlSAT, int COO, int Lcto, List<CupomFinDAO> pgtos, bool Reimprimir, List<Listas> ImpressaoTEF, int senha)
    {

        // Criando Objetos
        IntPtr p = new IntPtr();
        XmlDocument objxml = new XmlDocument();
        StringBuilder Imprimir = new StringBuilder();
        objxml.LoadXml(XmlSAT);

        try
        {
            p = CriarImpressora();
            string Layout = objxml.SelectSingleNode("CFe/infCFe").Attributes.Item(1).Value;

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);


            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }

                #region IMPRESSAO
                ImprimirCabecalho(p, true);


                //imprime o texto passando os seguinte parametros:
                //ponteiro, dados, alinhamento, Atributos, tamanho.
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Extrato No. " + objxml.SelectSingleNode("CFe/infCFe/ide/nCFe").InnerText + "\n");
                Imprimir.Append("CUPOM FISCAL ELETRONICO - SAT\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);

                #region Dest
                string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFe/infCFe/dest").InnerText;
                if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
                {
                    Imprimir.Clear();
                    string ValidarCPFCNPJ = objxml.SelectSingleNode("CFe/infCFe/dest").FirstChild.Name;
                    Imprimir.Append("CPF/CNPJ do Consumidor: ");
                    if (ValidarCPFCNPJ == "CPF")
                    {
                        Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CPF").InnerText);
                        Imprimir.Append(CPF.ToString(@"000\.000\.000\-00") + "\n");
                    }
                    else
                    {
                        Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CNPJ").InnerText);
                        Imprimir.Append(CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                    }
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                }
                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "# | COD | DESC | QTD | UN | VL UN R$ | (VL TR R$)* | VL ITEM R$", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                #region Produtos
                Imprimir.Clear();
                PercentualImposto = 0;
                //CONTEUDO DINAMICO ( PRODUTOS)
                foreach (XmlNode nItem in objxml.SelectNodes("CFe/infCFe/det"))
                {
                    // Criando string
                    StringBuilder StringProd = new StringBuilder();

                    //Atribuindo os valores a string
                    StringProd.Append(nItem["prod"].SelectSingleNode("cProd").InnerText.PadRight(6, ' ') + "  ");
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

                    //validando o tipo de unidade//validando o tipo de unidade
                    if (nItem["prod"].SelectSingleNode("uCom").InnerText == "KG")
                    {
                        StringProd.Append(String.Format("{0:0.000}", nItem["prod"].SelectSingleNode("qCom").InnerText).PadLeft(8, ' '));
                    }
                    else
                    {
                        StringProd.Append(String.Format("{0:0}", nItem["prod"].SelectSingleNode("qCom").InnerText).PadLeft(8, ' '));
                    }

                    StringProd.Append(" " + nItem["prod"].SelectSingleNode("uCom").InnerText + " x ");
                    StringProd.Append(String.Format("{0:N}", nItem["prod"].SelectSingleNode("vUnCom").InnerText.PadLeft(7, ' ')) + " ");

                    // Mandando a string p/ impressora
                    Imprimir.Append(StringProd.ToString());
                    Imprimir.Append(String.Format("  {0:0.00}", nItem["prod"].SelectSingleNode("vProd").InnerText.PadLeft(8, ' ')) + "\n");
                    //Fazendo a soma do percentual de imposto dos produtos
                    PercentualImposto = PercentualImposto + Funcoes.ConvertstrToDecimal(nItem["imposto"].SelectSingleNode("vItem12741").InnerText.Replace(".", ","));

                }// End Foreach
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                #endregion

                #region Valor
                // Validando o valor total
                decimal VDesc = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vDesc").InnerText.Replace(".", ","));
                decimal VAcresItem = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vOutro").InnerText.Replace(".", ","));
                decimal ValorTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFe/infCFe/total/vCFe").InnerText.Replace(".", ","));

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
                if (VDesc > 0 || VDescSubTotal > 0 || VAcresItem > 0 || VAcresSubTotal > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append("\nTotal bruto de itens");
                    Imprimir.Append(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vProd").InnerText.PadLeft(43, ' ') + "\n");
                    // Layout com Desconto
                    if (VDesc > 0 || VDescSubTotal > 0)
                    {

                        Imprimir.Append("Total de descontos sobre o cupom ");
                        Imprimir.Append(("-" + String.Format("{0:N}", VDesc + VDescSubTotal)).PadLeft(30, ' ') + "\n");
                    }

                    if (VAcresItem > 0 || VAcresSubTotal > 0)
                    {
                        Imprimir.Append("Total de acréscimos sobre o cupom ");
                        Imprimir.Append(("+" + String.Format("{0:N}", VAcresItem + VAcresSubTotal)).PadLeft(29, ' ') + "\n");
                    }

                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                    Imprimir.Clear();
                    Imprimir.Append("TOTAL R$ ");
                    Imprimir.Append(ValorTotal.ToString().PadLeft(54, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                }
                //Layout sem acrescimo ou desconto
                else
                {
                    Imprimir.Clear();
                    Imprimir.Append("\nTOTAL R$ ");
                    Imprimir.Append(ValorTotal.ToString().PadLeft(54, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                }
                #endregion

                #region Pagamento
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                //Validando a forma de pagamento
                foreach (CupomFinDAO nItem in pgtos)
                {
                    Imprimir.Clear();
                    Imprimir.Append(ValidarPgto(nItem.ID_Finalizadora).PadRight(30, ' '));
                    Imprimir.Append(String.Format("{0:N}", nItem.Valor).PadLeft(33, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                }

                Imprimir.Clear();
                Imprimir.Append("TROCO R$ ");
                Imprimir.Append(objxml.SelectSingleNode("CFe/infCFe/pgto/vTroco").InnerText.PadLeft(54, ' ') + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                #endregion

                #region Informações Adicionais
                if (Layout == "0.08")
                {
                    if (objxml.SelectSingleNode("CFe/infCFe/obsFisco").FirstChild.InnerText != "xTexto1")
                    {
                        Imprimir.Clear();
                        Imprimir.Append("\nINFORMACOES ADICIONAIS: \n");
                        Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                        Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                        Imprimir.Clear();
                        Imprimir.Append(objxml.SelectSingleNode("CFe/infCFe/obsFisco").FirstChild.InnerText + "\n");
                        Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                    }
                }
                else
                {
                    if (objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText != "xTexto1")
                    {
                        Imprimir.Clear();
                        Imprimir.Append("\nINFORMACOES ADICIONAIS: \n");
                        Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                        Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                        Imprimir.Clear();
                        Imprimir.Append(objxml.SelectSingleNode("CFe/infCFe/infAdic").FirstChild.InnerText + "\n");
                        Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                    }
                }
                #endregion


                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                #region Rodape
                Imprimir.Clear();
                Imprimir.Append("INFORMACOES AO CONTRIBUINTE \n");
                Imprimir.Append("Valor aproximado dos tributos deste cumpom: \n");
                Imprimir.Append("R$ " + String.Format("{0:N}", PercentualImposto) + " \n");
                if (senha > 0)
                {
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                    Imprimir.Clear();
                    Imprimir.Append("\nSENHA: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                    Imprimir.Clear();
                }
                if (Reimprimir == true)
                {
                    Imprimir.Append(PulaLinha);
                    Imprimir.Append("REIMPRESSÃO DO EXTRATO \n");
                }
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Imprimir.Clear();
                Imprimir.Append("Sat No. " + objxml.SelectSingleNode("CFe/infCFe/ide/nserieSAT").InnerText + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Imprimir.Clear();
                // pegando os valores de data e hora
                string horaEmi = objxml.SelectSingleNode("CFe/infCFe/ide/hEmi").InnerText;
                //formatando data
                string dt = objxml.SelectSingleNode("CFe/infCFe/ide/dEmi").InnerText;
                DateTime dtEmi = Funcoes.ConvertstrToDateTime(dt.Substring(6) + "-" + dt.Substring(4, 2) + "-" + dt.Substring(0, 4));
                Imprimir.Append(dtEmi.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi)) + "\n\n");
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);

                string CodBarras = objxml.SelectSingleNode("CFe/infCFe").Attributes.Item(0).Value.Replace("CFe", "");

                Int64 barr1 = Convert.ToInt64(CodBarras.Substring(0, 11));
                Int64 barr2 = Convert.ToInt64(CodBarras.Substring(11, 11));
                Int64 barr3 = Convert.ToInt64(CodBarras.Substring(22, 11));
                Int64 barr4 = Convert.ToInt64(CodBarras.Substring(33, 11));

                Imprimir.Clear();
                Imprimir.Append(String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr1, barr2, barr3, barr4) + "\n");
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                //imprime codigo de barras passando os seguintes parametros:
                //ponteiro, tipo de codigo de barras, dados, largura, altura, alinhamento, posição de impressão dos dados
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras.Substring(0, 22), 2, 65, 1, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras.Substring(22), 2, 65, 1, 0);


                Retorno = IMP_ELGINDLL.PrtFeedLine(p, 2);
                //imprime o qrcode, passando como parametro: ponteiro, tipo de codigo de barras, dados, nivel de correção, 
                //largura, altura(não interfere no qrcode), alinhamento. 
                string QRCode = objxml.SelectSingleNode("CFe/infCFe/ide/assinaturaQRCODE").InnerText;
                //limpa buffer de impressão e configurações.
                try
                {
                    Retorno = IMP_ELGINDLL.PrtPrintSymbolW(p, 103, QRCode, 49, 4, 0, 1);

                    if (Retorno != 0)
                        throw new Exception("erro");
                }
                catch (Exception)
                {

                    throw;
                }


                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n" + PulaLinha, 1, 0, 0);

                if (ImpressaoTEF != null)
                {
                    foreach (var item in ImpressaoTEF)
                    {

                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, item.ImpViaCliente.Replace("\0", ""), 1, 16, 0);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                    }
                }

                ImprimirRodape(p, COO, Lcto);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "Versão SAT:" + Layout + "\n", 0, 16, 0);

                Imprimir.Clear();
                if (Program.filial.mensagem_rodape != null && + Program.filial.mensagem_rodape.Length > 0 && Uteis.Imprime_Msg)
                {
                    Imprimir.Append(Program.filial.mensagem_rodape + "\n\n\n");
                }
                Imprimir.Append("\n\n\n\n");
                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                #endregion
            }


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = IMP_ELGINDLL.PrtPortClose(p);
            //Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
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
    public static void ImprimirElgimVenda(string XMLSat, int COO, int Lcto, int senha, List<CupomFinDAO> pgtos, List<Listas> ImpressaoTEF, bool Reimprimir)
    {
        // Criando Objetos
        IntPtr p = new IntPtr();
        XmlDocument objxml = new XmlDocument();
        StringBuilder Imprimir = new StringBuilder();
        objxml.LoadXml(XMLSat);
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }
                #region IMPRESSAO
                ImprimirCabecalho(p, true);


                //imprime o texto passando os seguinte parametros:
                //ponteiro, dados, alinhamento, Atributos, tamanho.
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);


                Imprimir.Clear();
                Imprimir.Append("PEDIDO \n");
                if (senha > 0)
                    Imprimir.Append("Senha: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                #region Dest
                string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFe/infCFe/dest").InnerText;
                if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
                {
                    Imprimir.Clear();
                    string ValidarCPFCNPJ = objxml.SelectSingleNode("CFe/infCFe/dest").FirstChild.Name;
                    Imprimir.Append("CPF/CNPJ do Consumidor: ");
                    if (ValidarCPFCNPJ == "CPF")
                    {
                        Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CPF").InnerText);
                        Imprimir.Append(CPF.ToString(@"000\.000\.000\-00") + "\n");
                    }
                    else
                    {
                        Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFe/infCFe/dest/CNPJ").InnerText);
                        Imprimir.Append(CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                    }
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                }
                #endregion

                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "# | COD | DESC | QTD | VL UN R$ | (VL TR R$)* |      VL ITEM R$\n", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                decimal VDesc = 0;
                decimal VAcresItem = 0;
                decimal ValorTotal = 0;

                #region Produtos
                Imprimir.Clear();
                //CONTEUDO DINAMICO ( PRODUTOS)
                foreach (XmlNode nItem in objxml.SelectNodes("CFe/infCFe/det"))
                {
                    // Criando string
                    StringBuilder StringProd = new StringBuilder();

                    //Atribuindo os valores a string
                    StringProd.Append(nItem["prod"].SelectSingleNode("cProd").InnerText.PadRight(6, ' ') + "  ");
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

                    Decimal Quant = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("qCom").InnerText.Replace(".", ","));
                    Decimal ValorUnitario = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vUnCom").InnerText.Replace(".", ","));
                    Decimal ValorDesc = Funcoes.ConvertstrToDecimal(nItem["prod"].SelectSingleNode("vDesc").InnerText.Replace(".", ","));
                    Decimal ValorProd = ValorUnitario * Quant - ValorDesc;
                    StringProd.Append(String.Format("{0:0}", Quant.ToString()).PadLeft(9, ' ') + " x ");
                    StringProd.Append(String.Format("{0:N}", ValorUnitario.ToString().PadLeft(8, ' ')) + " ");


                    // Mandando a string p/ impressora
                    Imprimir.Append(StringProd.ToString());
                    Imprimir.Append(ValorProd.ToString("N").PadLeft(11, ' ') + "\n");
                    //Fazendo a soma do percentual de imposto dos produtos
                    PercentualImposto = PercentualImposto + Funcoes.ConvertstrToDecimal(nItem["imposto"].SelectSingleNode("vItem12741").InnerText.Replace(".", ","));

                    ValorTotal += ValorProd;
                    VDesc += ValorDesc;

                }// End Foreach
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                #endregion

                #region Valor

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
                if (VDesc > 0 || VDescSubTotal > 0 || VAcresItem > 0 || VAcresSubTotal > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append("\nTotal bruto de itens");
                    Imprimir.Append(objxml.SelectSingleNode("CFe/infCFe/total/ICMSTot/vProd").InnerText.PadLeft(43, ' ') + "\n");
                    // Layout com Desconto
                    if (VDesc > 0 || VDescSubTotal > 0)
                    {
                        Imprimir.Append("Total de descontos sobre o cupom ");
                        Imprimir.Append(("-" + String.Format("{0:N}", VDesc + VDescSubTotal)).PadLeft(30, ' ') + "\n");
                    }

                    if (VAcresItem > 0 || VAcresSubTotal > 0)
                    {
                        Imprimir.Append("Total de acréscimos sobre o cupom ");
                        Imprimir.Append(("+" + String.Format("{0:N}", VAcresItem + VAcresSubTotal)).PadLeft(29, ' ') + "\n");
                    }

                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                    Imprimir.Clear();
                    Imprimir.Append("TOTAL R$ ");
                    Imprimir.Append(ValorTotal.ToString().PadLeft(54, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                }
                //Layout sem acrescimo ou desconto
                else
                {
                    Imprimir.Clear();
                    Imprimir.Append("\nTOTAL R$ ");
                    Imprimir.Append(ValorTotal.ToString().PadLeft(54, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                }
                #endregion

                #region Pagamento
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                //Validando a forma de pagamento
                Decimal Troco = 0;
                foreach (CupomFinDAO nItem in pgtos)
                {
                    Imprimir.Clear();
                    Imprimir.Append(ValidarPgto(nItem.ID_Finalizadora).PadRight(30, ' '));
                    Imprimir.Append(String.Format("{0:N}", nItem.Valor).PadLeft(33, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                    Troco += nItem.Troco;
                }
                if (Troco > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append("TROCO R$ ");
                    Imprimir.Append(Troco.ToString("N").PadLeft(54, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                }

                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Imprimir.Clear();

                if (ImpressaoTEF != null)
                {
                    foreach (var item in ImpressaoTEF)
                    {

                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, item.ImpViaCliente.Replace("\0", ""), 1, 16, 0);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                    }
                }

                ImprimirRodape(p, COO, Lcto);
                if (+ Program.filial.mensagem_rodape.Length > 0 && Uteis.Imprime_Msg)
                {
                    Imprimir.Append("\n" + Program.filial.mensagem_rodape + "\n");
                }
                Imprimir.Append("\n\n\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                #endregion
            }



        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            //Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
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
    public static void ImprimirElginCancelamento(string XMLSat, string Motivo, bool Reimprimir, int COO, int Lcto)
    {

        // Criando Objetos
        XmlDocument objxml = new XmlDocument();
        objxml.LoadXml(XMLSat);
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();

        try
        {
            p = CriarImpressora();

            string Layout = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(2).Value;

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }

                #region IMPRESSAO
                ImprimirCabecalho(p, true);

                //imprime o texto passando os seguinte parametros:
                //ponteiro, dados, alinhamento, Atributos, tamanho.
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Extrato No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nCFe").InnerText + "\n");
                Imprimir.Append("CUPOM FISCAL ELETRONICO - SAT\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("DADOS DO CUPOM FISCAL ELETRONICO CANCELADO\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);

                #region Dest
                Imprimir.Clear();
                string CPFCNPJ_consumidor = objxml.SelectSingleNode("CFeCanc/infCFe/dest").InnerText;
                Imprimir.Append("CPF/CNPJ do Consumidor: ");
                if (CPFCNPJ_consumidor != null && CPFCNPJ_consumidor != "")
                {
                    string ValidarCPFCNPJ = objxml.SelectSingleNode("CFeCanc/infCFe/dest").FirstChild.Name;

                    if (ValidarCPFCNPJ == "CPF")
                    {
                        Int64 CPF = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFeCanc/infCFe/dest/CPF").InnerText);
                        Imprimir.Append(CPF.ToString(@"000\.000\.000\-00"));
                    }
                    else
                    {
                        Int64 CNPJ = Funcoes.ConvertstrToLong(objxml.SelectSingleNode("CFeCanc/infCFe/dest/CNPJ").InnerText);
                        Imprimir.Append(CNPJ.ToString(@"00\.000\.000\/0000\-00"));
                    }
                }
                else
                {
                    Imprimir.Append("NAO INFORMADO");
                }
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                #endregion

                decimal ValorTotal = Funcoes.ConvertstrToDecimal(objxml.SelectSingleNode("CFeCanc/infCFe/total/vCFe").InnerText.Replace(".", ","));
                Imprimir.Clear();
                Imprimir.Append("\nTOTAL R$ ");
                Imprimir.Append(ValorTotal.ToString() + "\n");

                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);

                if (Reimprimir == true)
                {
                    Imprimir.Clear();
                    Imprimir.Append(PulaLinha);
                    Imprimir.Append("REIMPRESSÃO DO EXTRATO \n");
                    Imprimir.Append(PulaLinha);
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                }

                #region COD. DE BARRAS / QRCODE
                Imprimir.Clear();
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 0);
                Imprimir.Append("Sat No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nserieSAT").InnerText + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Imprimir.Clear();
                //pegando os valores de data e hora
                string horaEmi = objxml.SelectSingleNode("CFeCanc/infCFe/hEmi").InnerText;
                // formatando data
                string dt = objxml.SelectSingleNode("CFeCanc/infCFe/dEmi").InnerText;
                DateTime dtEmi = Funcoes.ConvertstrToDateTime(dt.Substring(6) + "-" + dt.Substring(4, 2) + "-" + dt.Substring(0, 4));
                Imprimir.Append(dtEmi.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi)) + "\n\n");
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);

                string CodBarras = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(1).Value.Replace("CFe", "");

                Int64 barr1 = Convert.ToInt64(CodBarras.Substring(0, 11));
                Int64 barr2 = Convert.ToInt64(CodBarras.Substring(11, 11));
                Int64 barr3 = Convert.ToInt64(CodBarras.Substring(22, 11));
                Int64 barr4 = Convert.ToInt64(CodBarras.Substring(33, 11));

                Imprimir.Clear();
                Imprimir.Append(String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr1, barr2, barr3, barr4) + "\n");
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                //imprime codigo de barras passando os seguintes parametros:
                //ponteiro, tipo de codigo de barras, dados, largura, altura, alinhamento, posição de impressão dos dados
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras.Substring(0, 22), 2, 65, 1, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras.Substring(22), 2, 65, 1, 0);


                Retorno = IMP_ELGINDLL.PrtFeedLine(p, 2);
                //imprime o qrcode, passando como parametro: ponteiro, tipo de codigo de barras, dados, nivel de correção, 
                //largura, altura(não interfere no qrcode), alinhamento. 
                string QRCode = CodBarras + "|" + objxml.SelectSingleNode("CFeCanc/infCFe/ide/dEmi").InnerText + "|" +
                    objxml.SelectSingleNode("CFeCanc/infCFe/ide/hEmi").InnerText + "|" + ValorTotal + "| |" +
                    objxml.SelectSingleNode("CFeCanc/infCFe/ide/assinaturaQRCODE").InnerText;
                //limpa buffer de impressão e configurações.
                Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
                Retorno = IMP_ELGINDLL.PrtPrintSymbolW(p, 103, QRCode, 49, 4, 0, 1);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n" + PulaLinha, 1, 0, 0);
                #endregion

                Imprimir.Clear();
                Imprimir.Append("DADOS DO CUPOM FISCAL ELETRONICO DE CANCELAMENTO\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);


                if (Motivo != null && Motivo.Length > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append("Motivo cancelamento:  ");
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Motivo + "\n\n", 0, 16, 0);
                }

                #region COD. DE BARRAS / QRCODE
                Imprimir.Clear();
                Imprimir.Append("Sat No. " + objxml.SelectSingleNode("CFeCanc/infCFe/ide/nserieSAT").InnerText + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Imprimir.Clear();
                //pegando os valores de data e hora
                string horaEmi2 = objxml.SelectSingleNode("CFeCanc/infCFe/ide/hEmi").InnerText;
                // formatando data
                string dt2 = objxml.SelectSingleNode("CFeCanc/infCFe/ide/dEmi").InnerText;
                DateTime dtEmi2 = Funcoes.ConvertstrToDateTime(dt.Substring(6) + "-" + dt.Substring(4, 2) + "-" + dt.Substring(0, 4));
                Imprimir.Append(dtEmi2.ToShortDateString() + "  " + String.Format("{0:00:00:00}", Funcoes.ConvertstrToLong(horaEmi2)) + "\n\n");
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);

                string CodBarras2 = objxml.SelectSingleNode("CFeCanc/infCFe").Attributes.Item(0).Value.Replace("CFe", "");

                Int64 barr12 = Convert.ToInt64(CodBarras2.Substring(0, 11));
                Int64 barr22 = Convert.ToInt64(CodBarras2.Substring(11, 11));
                Int64 barr32 = Convert.ToInt64(CodBarras2.Substring(22, 11));
                Int64 barr42 = Convert.ToInt64(CodBarras2.Substring(33, 11));

                Imprimir.Clear();
                Imprimir.Append(String.Format("{0: 0000 0000 000}{1:0 0000 0000 00}{2:00 0000 0000 0}{3:000 0000 0000}", barr12, barr22, barr32, barr42) + "\n");
                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                //imprime codigo de barras passando os seguintes parametros:
                //ponteiro, tipo de codigo de barras, dados, largura, altura, alinhamento, posição de impressão dos dados
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras2.Substring(0, 22), 2, 65, 1, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintBarCodeW(p, 73, "{B" + CodBarras2.Substring(22), 2, 65, 1, 0);


                Retorno = IMP_ELGINDLL.PrtFeedLine(p, 2);
                //imprime o qrcode, passando como parametro: ponteiro, tipo de codigo de barras, dados, nivel de correção, 
                //largura, altura(não interfere no qrcode), alinhamento. 
                //limpa buffer de impressão e configurações.
                Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
                Retorno = IMP_ELGINDLL.PrtPrintSymbolW(p, 103, QRCode, 49, 4, 0, 1);


                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n" + PulaLinha, 1, 0, 0);
                ImprimirRodape(p, COO, Lcto);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "Versão SAT:" + Layout + "\n", 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n\n\n", 0, 16, 0);

                #endregion
            }


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);

        }

    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico cupom de cancelamento não fiscal (Elgin)
    /// </summary>
    /// <param name="Itens">Itens cancelados</param>
    /// <param name="COO">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    /// <param name="Motivo">Motivo do cancelamento</param>
    public static void ImprimirElginCancelamento(List<CupomItemDAO> Itens, int COO, int Lcto, string Motivo, bool Reimprimir, string Destinatario)
    {
        // Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }
                #region IMPRESSAO
                ImprimirCabecalho(p, true);


                //imprime o texto passando os seguinte parametros:
                //ponteiro, dados, alinhamento, Atributos, tamanho.
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);


                Imprimir.Clear();
                Imprimir.Append("CANCELAMENTO \n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                if (Uteis.Insere_dest_cup_Canc)
                {
                    #region Dest
                    if (Destinatario != null && Destinatario != "")
                    {
                        Imprimir.Clear();
                        Imprimir.Append("CPF/CNPJ do Consumidor: ");
                        if (Funcoes.IsCpf(Destinatario))
                        {
                            Int64 CPF = Funcoes.ConvertstrToLong(Destinatario);
                            Imprimir.Append(CPF.ToString(@"000\.000\.000\-00") + "\n");
                        }
                        else if (Funcoes.IsCnpj(Destinatario))
                        {
                            Int64 CNPJ = Funcoes.ConvertstrToLong(Destinatario);
                            Imprimir.Append(CNPJ.ToString(@"00\.000\.000\/0000\-00") + "\n");
                        }
                        else
                        {
                            Imprimir.Append("NAO INFORMADO");
                        }

                        Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                        Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                    }
                    #endregion
                }

                Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "# | COD | DESC | QTD | VL UN R$ | (VL TR R$)* |      VL ITEM R$\n", 1, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                #region Produtos
                Imprimir.Clear();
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

                        //Atribuindo os valores a string
                        StringProd.Append(nItem.PLU.ToString().PadRight(6, ' ') + "  ");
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

                        StringProd.Append(String.Format("{0:0.0000}", nItem.Qtde).PadLeft(9, ' ') + " x ");
                        StringProd.Append(String.Format("{0:N}", nItem.Preco).PadLeft(9, ' ') + " ");

                        // Mandando a string p/ impressora
                        Imprimir.Append(StringProd.ToString());
                        Imprimir.Append(String.Format("  {0:0.00}", nItem.Preco * nItem.Qtde).PadLeft(9, ' ') + "\n");

                        Descontos += nItem.DescontoItemIndividual + nItem.DescontoItem;
                        Acrescimos += nItem.AcrescimoItem;
                        Total += (nItem.Preco * nItem.Qtde) - nItem.DescontoItemIndividual - nItem.DescontoItem + nItem.AcrescimoItem;
                    }
                }// End Foreach

                if (Imprimir.Length == 0)
                {
                    Imprimir.Append("S/ PRODUTO INSERIDO ");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString() + "\n\n", 1, 16, 0);
                }
                else
                {
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString() + "\n\n", 0, 16, 0);

                    Imprimir.Clear();
                    if (Descontos > 0)
                    {
                        Imprimir.Append("\nTOTAL DESCONTO R$ ");
                        Imprimir.Append(("-" + Descontos.ToString("N")).PadLeft(43, ' '));
                    }
                    if (Acrescimos > 0)
                    {
                        Imprimir.Append("\nTOTAL ACRESCIMO R$ ");
                        Imprimir.Append(("+" + Acrescimos.ToString("N")).PadLeft(42, ' '));
                    }
                    //Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                    Imprimir.Clear();
                    Imprimir.Append("\nTOTAL R$ ");
                    Imprimir.Append(Total.ToString("N").PadLeft(52, ' ') + "\n");
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                }

                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Imprimir.Clear();
                Imprimir.Append("CANCELADO \n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                if (Reimprimir == true)
                {
                    Imprimir.Clear();
                    Imprimir.Append("REIMPRESSÃO DO EXTRATO \n");
                    Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                }
                if (Motivo != null && Motivo.Length > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append("Motivo cancelamento:  ");
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 2, 0);
                    Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Motivo + "\n", 0, 16, 0);
                }

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n" + PulaLinha, 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "ASSINATURA\n", 1, 2, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "Observações:\n\n", 0, 16, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha + "\n", 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha + "\n", 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha + "\n", 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha + "\n", 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha + "\n", 1, 0, 0);
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                #region Rodape

                ImprimirRodape(p, COO, Lcto);

                #endregion

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "\n\n\n\n", 1, 16, 0);
                #endregion
            }



        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            //Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }
    }

    public static void ImprimirElgimPedido(List<CupomItemDAO> Produtos, int COO, int Lcto, int senha)
    {
        // Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();

        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            #region IMPRESSAO
            ImprimirCabecalho(p, true);


            //imprime o texto passando os seguinte parametros:
            //ponteiro, dados, alinhamento, Atributos, tamanho.
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);


            Imprimir.Clear();
            Imprimir.Append("PEDIDO \n");
            if (senha > 0)
                Imprimir.Append("Senha: " + Program.Caixa.caixa + String.Format("-{0:0000}", senha) + "\n");
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);


            Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, "# | COD | DESCRICAO |                             QUANTIDADE\n", 1, 16, 0);
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

            decimal VDesc = 0;
            decimal VAcresItem = 0;
            decimal ValorTotal = 0;

            #region Produtos
            Imprimir.Clear();
            //CONTEUDO DINAMICO ( PRODUTOS)
            foreach (CupomItemDAO nItem in Produtos)
            {
                // Criando string
                StringBuilder StringProd = new StringBuilder();

                //Atribuindo os valores a string
                StringProd.Append(nItem.PLU.PadRight(6, ' ') + "  ");
                //Validando o tamanho da descrição
                string DescProd = nItem.descricao.Trim();
                if (DescProd.Length > 25)
                {
                    StringProd.Append(DescProd.Substring(0, 25));
                }
                else
                {
                    StringProd.Append(DescProd.PadRight(25, ' '));
                }

                Decimal Quant = Funcoes.ConvertstrToDecimal(nItem.Qtde.ToString().Replace(".", ","));

                StringProd.Append(Quant.ToString().PadLeft(9, ' ') + " " + nItem.UN.ToUpper() + "\n");



                // Mandando a string p/ impressora
                Imprimir.Append(StringProd.ToString());


            }// End Foreach
             //Retorno = IMP_ELGINDLL.PrtSetTextFont(p, 1);
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
            #endregion

            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

            Imprimir.Clear();

            ImprimirRodape(p, COO, Lcto);

            Imprimir.Append("\n\n\n\n\n\n");
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
            #endregion


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            //Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }
    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico reforço
    /// </summary>
    /// <param name="Reforco">Valor do reforço a ser realizado</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirElgimReforco(Decimal Reforco, int Cupom, int Lcto)
    {
        //Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }

                #region IMPRESSAO
                ImprimirCabecalho(p, true);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append(DateTime.Now.ToShortDateString() + "  ");
                Imprimir.Append(DateTime.Now.ToLongTimeString() + "  ");
                Imprimir.Append("Doc: " + String.Format("{0:000000}", Cupom) + "\n");
                Imprimir.Append("Terminal: " + String.Format("{0:000}", + Program.Caixa.caixa) + "  ");
                Imprimir.Append("Lcto: " + String.Format("{0:000}", Lcto) + "\n");

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("\nREFORCO\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Valor do Reforco: R$ " + String.Format("{0:N}", Reforco) + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Operador ID: " + Program.user.codigo + "\n");
                Imprimir.Append("Operador Nome: " + Program.user.nome + "\n");
                Imprimir.Append("\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Imprimir.Clear();
                Imprimir.Append("ASSINATURA\n\n\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                #endregion
            }


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }

    }


    /// <summary>
    /// Metodo para a impressão do contra vale
    /// </summary>
    /// <param name="ContraVale">Valor do contra vale</param>
    /// <param name="Cupom">Numero de COO da impressão</param>
    /// <param name="Lcto">Numero de Lcto do cupom</param>
    public static void ImprimirElgimContraVale(Decimal ContraVale, int Cupom, int Lcto)
    {
        //Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }

                #region IMPRESSAO
                ImprimirCabecalho(p, false);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append(DateTime.Now.ToShortDateString() + "  ");
                Imprimir.Append(DateTime.Now.ToLongTimeString() + "  ");
                Imprimir.Append("Doc: " + String.Format("{0:000000}", Cupom) + "\n");
                Imprimir.Append("Terminal: " + String.Format("{0:000}", + Program.Caixa.caixa) + "  ");
                Imprimir.Append("Lcto: " + String.Format("{0:000}", Lcto) + "\n");

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("\nCONTRA VALE\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Valor de Contra Vale: R$ " + String.Format("{0:N}", ContraVale) + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Operador ID: " + Program.user.codigo + "\n");
                Imprimir.Append("Operador Nome: " + Program.user.nome + "\n");
                Imprimir.Append("\n\n\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);
                #endregion
            }//end for


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }

    }

    public static void ImprimirElgimTEF(string Texto, string Via)
    {
        //Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);


            #region IMPRESSAO
            Imprimir.Clear();
            Imprimir.Append(Via);
            Imprimir.Append(Texto.Replace("\0", ""));

            Imprimir.Append("\n\n\n\n\n");
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
            #endregion



        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }

    }

    public static void ImprimirElgimTexto(string Texto)
    {
        //Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();
        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);


            #region IMPRESSAO
            Imprimir.Clear();

            Imprimir.Append(Texto);

            Imprimir.Append("\n\n\n\n\n");
            Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 16, 0);
            #endregion



        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }

    }
    public static void ImprimirElgimSangria(Decimal Sangria, int Cupom, int Lcto)
    {
        //Criando Objetos
        IntPtr p = new IntPtr();
        StringBuilder Imprimir = new StringBuilder();

        try
        {
            p = CriarImpressora();

            //limpa buffer de impressão e configurações.
            Retorno = IMP_ELGINDLL.PrtPrinterInitialize(p);
            //seleciona o tipo de fonte, neste caso minifont
            Retorno = IMP_ELGINDLL.PrtSetCharacterSet(p, 1252);

            for (int i = 0; i < Uteis.Vias_impressaoCupom; i++)
            {
                if (i > 0)
                {
                    Imprimir.Clear();
                    Imprimir.Append(Texto_SegundaVia);
                    Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                }

                #region IMPRESSAO

                ImprimirCabecalho(p, true);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append(DateTime.Now.ToShortDateString() + "  ");
                Imprimir.Append(DateTime.Now.ToLongTimeString() + "  ");
                Imprimir.Append("Doc: " + String.Format("{0:000000}", Cupom) + "\n");
                Imprimir.Append("Terminal: " + String.Format("{0:000}", Program.Caixa.caixa) + " ");
                Imprimir.Append("Lcto: " + String.Format("{0:000}", Lcto) + "\n");

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("\nSANGRIA\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);
                Retorno = IMP_ELGINDLL.PrtSetTextBold(p, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Valor da Sangria: R$ " + String.Format("{0:N}", Sangria) + "\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);

                Imprimir.Clear();
                Imprimir.Append("Operador ID: " + Program.user.codigo + "\n");
                Imprimir.Append("Operador Nome: " + Program.user.nome + "\n");
                Imprimir.Append("\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 0, 16, 0);

                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, PulaLinha, 1, 0, 0);
                Imprimir.Clear();
                Imprimir.Append("ASSINATURA\n\n\n\n\n\n");
                Retorno = IMP_ELGINDLL.PrtPrintTextW(p, Imprimir.ToString(), 1, 2, 0);

                #endregion
            }


        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            Retorno = Retorno = IMP_ELGINDLL.PrtPortClose(p);
            Retorno = Retorno = IMP_ELGINDLL.PrtPrinterDestroy(p);
        }

    }
}


