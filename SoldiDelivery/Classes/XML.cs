using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using SoldiDelivery;

public class XML
{
    #region Propriedades

    public string Diretorio { get; set; }
    public string CNPJ_CPFDest { get; set; }
    public int NumCaixa { get; set; }
    public string CProd { get; set; }
    public string XProd { get; set; }
    public int NCM { get; set; }
    public string CFOP { get; set; }
    public string UCom { get; set; }
    public decimal QCom { get; set; }
    public decimal vUnCom { get; set; }
    public bool IndRegra { get; set; }
    public decimal VDesc { get; set; }
    public decimal VOutro { get; set; }
    public int Orig { get; set; }
    public int CSTIcms { get; set; }
    public decimal PICMS { get; set; }
    public int CSTPis { get; set; }
    public int CSTCofins { get; set; }
    public decimal VBC { get; set; }
    public decimal VaAcrescimo { get; set; }
    public decimal PCOFINS { get; set; }
    public int CMP { get; set; }
    public decimal VMP { get; set; }
    public string CodBarras { get; set; }
    public bool TaxaInsereNoCupom { get; set; }
    public decimal ImpostoItem { get; set; }
    public int ItemCancelado { get; set; }
    public decimal PercentualImposto { get; set; }
    public bool TaxaServ { get; set; }
    public decimal Aliquota_PIS { get; set; }
    public string InfoAdicional { get; set; }

    // PARA TESTE DE VENDA
    public string CNPJBratter { get; set; }
    public string Assinatura { get; set; }
    public string CNPJCli { get; set; }
    public string IE { get; set; }

    // LISTAS
    public List<XML> ProdCad { get; set; }
    public List<CupomFinDAO> Pgtos { get; set; }

    #endregion

    /// <summary>
    /// Classe para acesso ao CRUD do XML
    /// </summary>
    public XML()
    {

    }

    /// <summary>
    /// Meetodo para criar um XML de venda
    /// </summary>
    /// <param name="obj">Objeto do tipo XML preenchido</param>
    public string GerarXMLVenda(XML obj)
    {
        int contador = 1;
        // DEFININDO O OBJ E O ENDEREÇO PARA SALVAR O ARQUIVO XML
        XmlTextWriter DocXML = new XmlTextWriter(obj.Diretorio, Encoding.UTF8);

        try
        {


            // PREENCHENDO O XML
            DocXML.WriteStartElement("CFe");
            DocXML.WriteStartElement("infCFe");
            DocXML.WriteAttributeString("versaoDadosEnt", "0.07");
            //IDE
            DocXML.WriteStartElement("ide");
            DocXML.WriteElementString("CNPJ", Uteis.CNPJ_Bratter);
            DocXML.WriteElementString("signAC", Uteis.Assinatura);
            DocXML.WriteElementString("numeroCaixa", String.Format("{0:000}", obj.NumCaixa));
            DocXML.WriteEndElement();//End ide
                                     //EMIT
            DocXML.WriteStartElement("emit");
            DocXML.WriteElementString("CNPJ", Program.filial.CNPJ);
            DocXML.WriteElementString("IE", Program.filial.IE);
            DocXML.WriteElementString("indRatISSQN", "N");
            DocXML.WriteEndElement();//End emit

            #region Destinatário
            //DEST
            // Validando se é um CPF ou CNPJ
            if (obj.CNPJ_CPFDest.Trim().Length == 11)
            {
                DocXML.WriteStartElement("dest");
                DocXML.WriteElementString("CPF", obj.CNPJ_CPFDest);
                DocXML.WriteElementString("xNome", "CLIENTE GENERICO");
                DocXML.WriteEndElement();//End dest
            }
            else if (CNPJ_CPFDest.Trim().Length == 14)
            {
                DocXML.WriteStartElement("dest");
                DocXML.WriteElementString("CNPJ", obj.CNPJ_CPFDest);
                DocXML.WriteElementString("xNome", "CLIENTE GENERICO");
                DocXML.WriteEndElement();//End dest
            }
            else
            {
                DocXML.WriteStartElement("dest");
                DocXML.WriteEndElement();//End dest
            }
            #endregion

            // Preenchendo o conteudo dinamico
            foreach (XML item in obj.ProdCad)
            {
                //Validando se o item é cancelado
                if (item.ItemCancelado == 0)
                {
                    #region VERIFICANDO O PERCENTUAL DE IMPOSTO
                    ////Validando se há um percentual de imposto
                    //if (item.PercentualImposto > 0)
                    //{
                    //    //item.ImpostoItem = (item.QCom * item.vUnCom - item.VDesc) * (item.PercentualImposto / 100);
                    //}
                    //else
                    //{
                    //    item.ImpostoItem = 0;
                    //}
                    #endregion

                    decimal valorBruto = item.QCom * item.vUnCom;
                    decimal ValorLiq = valorBruto - item.VDesc;
                    item.VBC = ValorLiq;

                    DocXML.WriteStartElement("det");
                    DocXML.WriteAttributeString("nItem", contador++.ToString());

                    #region PRODUTO
                    DocXML.WriteStartElement("prod");
                    DocXML.WriteElementString("cProd", item.CProd);

                    DocXML.WriteElementString("xProd", item.XProd);
                    DocXML.WriteElementString("NCM", String.Format("{0:00000000}", item.NCM));
                    DocXML.WriteElementString("CFOP", item.CFOP);
                    DocXML.WriteElementString("uCom", item.UCom);
                    DocXML.WriteElementString("qCom", String.Format("{0:0.0000}", item.QCom).Replace(",", "."));
                    DocXML.WriteElementString("vUnCom", String.Format("{0:0.00}", item.vUnCom).Replace(",", "."));
                    // CHECANDO SE O VALOR TRUCA OU ARREDONDA
                    if (item.IndRegra == true)
                    {
                        DocXML.WriteElementString("indRegra", "T");
                    }
                    else
                    {
                        DocXML.WriteElementString("indRegra", "A");
                    }
                    // Validando o valor do desconto
                    if (item.VDesc > 0)
                    {
                        DocXML.WriteElementString("vDesc", String.Format("{0:0.00}", item.VDesc).Replace(",", "."));
                    }
                    else
                    {
                        DocXML.WriteElementString("vDesc", "0.00");
                    }

                    DocXML.WriteElementString("vOutro", "0.00");


                    DocXML.WriteEndElement();//End prod
                    #endregion

                    #region IMPOSTO
                    DocXML.WriteStartElement("imposto");
                    DocXML.WriteElementString("vItem12741", String.Format("{0:N}", item.ImpostoItem).Replace(",", "."));

                    #region ICMS
                    DocXML.WriteStartElement("ICMS");
                    // Validando os modelos de ICMS
                    // MODELO 01
                    if (item.CSTIcms == 00 || item.CSTIcms == 20 || item.CSTIcms == 90)
                    {
                        DocXML.WriteStartElement("ICMS00");
                        DocXML.WriteElementString("Orig", item.Orig.ToString());
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTIcms));
                        DocXML.WriteElementString("pICMS", String.Format("{0:00.00}", item.PICMS).Replace(",", "."));
                        DocXML.WriteEndElement();//End ICMS00
                    }

                    // MODELO 02
                    else if (item.CSTIcms == 40 || item.CSTIcms == 41 || item.CSTIcms == 50 || item.CSTIcms == 60)
                    {
                        DocXML.WriteStartElement("ICMS40");
                        DocXML.WriteElementString("Orig", item.Orig.ToString());
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTIcms));
                        DocXML.WriteEndElement();//End ICMS40
                    }

                    // MODELO 03
                    else if (item.CSTIcms == 102 || item.CSTIcms == 300 || item.CSTIcms == 500)
                    {
                        DocXML.WriteStartElement("ICMSSN102");
                        DocXML.WriteElementString("Orig", item.Orig.ToString());
                        DocXML.WriteElementString("CSOSN", String.Format("{0:000}", item.CSTIcms));
                        DocXML.WriteEndElement();//End ICMS102
                    }

                    // MODELO 04
                    else if (item.CSTIcms == 900)
                    {
                        DocXML.WriteStartElement("ICMSSN900");
                        DocXML.WriteElementString("Orig", item.Orig.ToString());
                        DocXML.WriteElementString("CSOSN", String.Format("{0:000}", item.CSTIcms));
                        DocXML.WriteElementString("pICMS", String.Format("{0:00.00}", item.PICMS).Replace(",", "."));
                        DocXML.WriteEndElement();//End ICMS900
                    }

                    DocXML.WriteEndElement();//End ICMS
                    #endregion

                    #region PIS / COFINS
                    // Validando os modelos de  PIS / COFINS
                    // MODELO 01
                    if (item.CSTPis == 01 || item.CSTPis == 02 || item.CSTPis == 05)
                    {
                        //PIS
                        DocXML.WriteStartElement("PIS");
                        DocXML.WriteStartElement("PISAliq");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTPis));
                        DocXML.WriteElementString("vBC", String.Format("{0:0.00}", item.VBC).Replace(",", "."));
                        DocXML.WriteElementString("pPIS", String.Format("{0:0.0000}", item.Aliquota_PIS / 100).Replace(",", "."));
                        DocXML.WriteEndElement();//End PISAliq
                        DocXML.WriteEndElement();//End PIS

                        //COFINS
                        DocXML.WriteStartElement("COFINS");
                        DocXML.WriteStartElement("COFINSAliq");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTCofins));
                        DocXML.WriteElementString("vBC", String.Format("{0:0.00}", item.VBC).Replace(",", "."));
                        DocXML.WriteElementString("pCOFINS", String.Format("{0:0.0000}", item.PCOFINS / 100).Replace(",", "."));
                        DocXML.WriteEndElement();//End COFINSAliq
                        DocXML.WriteEndElement();//End COFINS
                    }

                    // MODELO 02
                    else if (item.CSTPis == 03)
                    {
                        //PIS
                        DocXML.WriteStartElement("PIS");
                        DocXML.WriteStartElement("PISQtde");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTPis));
                        DocXML.WriteElementString("qBCProd", item.QCom.ToString());
                        DocXML.WriteElementString("vAliqProd", String.Format("{0:0.00}", (item.VBC / item.QCom) * (item.Aliquota_PIS / 100)).Replace(",", "."));
                        DocXML.WriteEndElement();//End PISAliq
                        DocXML.WriteEndElement();//End PIS

                        //COFINS
                        DocXML.WriteStartElement("COFINS");
                        DocXML.WriteStartElement("COFINSQtde");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTCofins));
                        DocXML.WriteElementString("qBCProd", item.QCom.ToString());
                        DocXML.WriteElementString("vAliqProd", String.Format("{0:0.00}", (item.VBC / item.QCom) * (item.PCOFINS / 100)).Replace(",", "."));
                        DocXML.WriteEndElement();//End COFINSQtde
                        DocXML.WriteEndElement();//End COFINS
                    }

                    // MODELO 03
                    else if (item.CSTPis == 06 || item.CSTPis == 04 || item.CSTPis == 07 || item.CSTPis == 08 || item.CSTPis == 09)
                    {
                        //PIS
                        DocXML.WriteStartElement("PIS");
                        DocXML.WriteStartElement("PISNT");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTPis).Replace(",", "."));
                        DocXML.WriteEndElement();//End PISNT
                        DocXML.WriteEndElement();//End PIS

                        //COFINS
                        DocXML.WriteStartElement("COFINS");
                        DocXML.WriteStartElement("COFINSNT");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTCofins).Replace(",", "."));
                        DocXML.WriteEndElement();//End COFINSNT
                        DocXML.WriteEndElement();//End COFINS
                    }

                    // MODELO 04
                    else if (item.CSTPis == 49)
                    {
                        //PIS
                        DocXML.WriteStartElement("PIS");
                        DocXML.WriteStartElement("PISSN");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTPis));
                        DocXML.WriteEndElement();//End PISSN
                        DocXML.WriteEndElement();//End PIS

                        //COFINS
                        DocXML.WriteStartElement("COFINS");
                        DocXML.WriteStartElement("COFINSSN");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTCofins));
                        DocXML.WriteEndElement();//End COFINSSN
                        DocXML.WriteEndElement();//End COFINS
                    }

                    // MODELO 05
                    else if (item.CSTPis == 99)
                    {
                        //PIS
                        DocXML.WriteStartElement("PIS");
                        DocXML.WriteStartElement("PISOutr");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTPis));
                        DocXML.WriteElementString("vBC", String.Format("{0:0.00}", item.VBC).Replace(",", "."));
                        DocXML.WriteElementString("pPIS", String.Format("{0:0.0000}", item.Aliquota_PIS / 100).Replace(",", "."));
                        DocXML.WriteEndElement();//End PISOutr
                        DocXML.WriteEndElement();//End PIS

                        //COFINS
                        DocXML.WriteStartElement("COFINS");
                        DocXML.WriteStartElement("COFINSOutr");
                        DocXML.WriteElementString("CST", String.Format("{0:00}", item.CSTCofins));
                        DocXML.WriteElementString("vBC", String.Format("{0:0.00}", item.VBC).Replace(",", "."));
                        DocXML.WriteElementString("pCOFINS", String.Format("{0:0.0000}", item.PCOFINS / 100).Replace(",", "."));
                        DocXML.WriteEndElement();//End COFINSOut
                        DocXML.WriteEndElement();//End COFINS
                    }
                    #endregion

                    DocXML.WriteEndElement();//End imposto
                    #endregion

                    DocXML.WriteEndElement();//End det
                }
            }

            // TOTAL
            DocXML.WriteStartElement("total");

            // VERIFICANDO SE HÁ UM VALOR DE ACRESCIMO
            if (obj.TaxaServ == true)
            {
                if (TaxaInsereNoCupom == true)
                {
                    DocXML.WriteStartElement("DescAcrEntr");
                    DocXML.WriteElementString("vAcresSubtot", String.Format("{0:0.00}", obj.VaAcrescimo).Replace(",", "."));
                    DocXML.WriteEndElement();//End DescAcrEntr
                }
            }
            DocXML.WriteEndElement();//End total

            #region PAGAMENTO
            DocXML.WriteStartElement("pgto");

            // Preenchendo o conteudo dinamico
            foreach (CupomFinDAO item in obj.Pgtos)
            {
                DocXML.WriteStartElement("MP");
                DocXML.WriteElementString("cMP", String.Format("{0:00}", item.CodOperacao));
                DocXML.WriteElementString("vMP", String.Format("{0:0.00}", item.Valor).Replace(",", "."));
                DocXML.WriteEndElement();//End MP
            }

            DocXML.WriteEndElement();//End pgto
            #endregion

            if (obj.InfoAdicional != "" && obj.InfoAdicional != null)
            {
                DocXML.WriteStartElement("infAdic");
                DocXML.WriteElementString("infCpl", obj.InfoAdicional);
                DocXML.WriteEndElement();//End infAdic
            }

            DocXML.WriteEndElement();//End infCFe
            DocXML.WriteEndElement();//End CFe

            //SALVANDO O XML
            DocXML.Flush();
            //FECHANDO O XML
            DocXML.Close();

            // Carregando um XML já criado
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(obj.Diretorio);


            return DocXml2.InnerXml;
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            if (DocXML.WriteState != WriteState.Closed)
            {
                DocXML.Flush();
                DocXML.Close();
            }

        }

    }

    /// <summary>
    /// Metodo para criar um XML de cancelamento
    /// </summary>
    /// <param name="obj"> Objeto do tipo XML preenchido</param>
    /// <param name="ChaveCanc">Chafe Cfe da nota a ser cancelada</param>
    public string GerarXMLCancelamento(XML obj, string ChaveCanc)
    {
        // DEFININDO O OBJ E O ENDEREÇO PARA SALVAR O ARQUIVO XML
        XmlTextWriter DocXML = new XmlTextWriter(obj.Diretorio, Encoding.UTF8);
        try
        {


            // PREENCHENDO O XML
            DocXML.WriteStartElement("CFeCanc");
            DocXML.WriteStartElement("infCFe");
            DocXML.WriteAttributeString("chCanc", ChaveCanc);
            //IDE
            DocXML.WriteStartElement("ide");
            DocXML.WriteElementString("CNPJ", Uteis.CNPJ_Bratter);
            DocXML.WriteElementString("signAC", Uteis.Assinatura);
            DocXML.WriteElementString("numeroCaixa", String.Format("{0:000}", obj.NumCaixa));
            DocXML.WriteEndElement();//End ide
                                     //EMIT
            DocXML.WriteStartElement("emit");
            DocXML.WriteEndElement();//End emit

            //DEST
            DocXML.WriteStartElement("dest");
            DocXML.WriteEndElement();//End dest

            // TOTAL
            DocXML.WriteStartElement("total");
            DocXML.WriteEndElement();//End total

            //// infAdic
            //DocXML.WriteStartElement("infAdic");
            //DocXML.WriteEndElement();//End infAdic

            DocXML.WriteEndElement();//End infCFe
            DocXML.WriteEndElement();//End CFe

            //SALVANDO O XML
            DocXML.Flush();
            //FECHANDO O XML
            DocXML.Close();

            // Carregando um XML já criado
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(obj.Diretorio);


            return DocXml2.InnerXml;
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            if (DocXML.WriteState != WriteState.Closed)
            {
                DocXML.Flush();
                DocXML.Close();
            }

        }

    }

    /// <summary>
    /// Metodo para criar um XML de teste de Venda (fim a Fim)
    /// </summary>
    /// <param name="obj">Objeto do tipo XML preenchido</param>
    /// <returns></returns>
    public string GerarXMLTesteVenda(XML obj)
    {
        int contador = 1;
        // DEFININDO O OBJ E O ENDEREÇO PARA SALVAR O ARQUIVO XML
        XmlTextWriter DocXML = new XmlTextWriter(obj.Diretorio, Encoding.UTF8);
        try
        {


            // PREENCHENDO O XML
            DocXML.WriteStartElement("CFe");
            DocXML.WriteStartElement("infCFe");
            DocXML.WriteAttributeString("versaoDadosEnt", "0.07");
            //IDE
            DocXML.WriteStartElement("ide");
            DocXML.WriteElementString("CNPJ", obj.CNPJBratter);
            DocXML.WriteElementString("signAC", obj.Assinatura);
            DocXML.WriteElementString("numeroCaixa", "002");
            DocXML.WriteEndElement();//End ide
                                     //EMIT
            DocXML.WriteStartElement("emit");
            DocXML.WriteElementString("CNPJ", obj.CNPJCli);
            DocXML.WriteElementString("IE", obj.IE);
            DocXML.WriteElementString("indRatISSQN", "N");
            DocXML.WriteEndElement();//End emit

            //DEST

            DocXML.WriteStartElement("dest");
            DocXML.WriteEndElement();//End dest

            DocXML.WriteStartElement("det");
            DocXML.WriteAttributeString("nItem", "1");

            #region PRODUTO
            DocXML.WriteStartElement("prod");
            DocXML.WriteElementString("cProd", "1406");
            DocXML.WriteElementString("xProd", "PRODUTO DE TESTE");
            DocXML.WriteElementString("NCM", "00000000");
            DocXML.WriteElementString("CFOP", "5102");
            DocXML.WriteElementString("uCom", "UN");
            DocXML.WriteElementString("qCom", "1.0000");
            DocXML.WriteElementString("vUnCom", "3.00");
            DocXML.WriteElementString("indRegra", "T");
            DocXML.WriteElementString("vDesc", "0.00");
            DocXML.WriteElementString("vOutro", "0.00");

            DocXML.WriteEndElement();//End prod
            #endregion

            #region IMPOSTO
            DocXML.WriteStartElement("imposto");
            DocXML.WriteElementString("vItem12741", "0.00");

            #region ICMS
            DocXML.WriteStartElement("ICMS");

            DocXML.WriteStartElement("ICMS00");
            DocXML.WriteElementString("Orig", "0");
            DocXML.WriteElementString("CST", "00");
            DocXML.WriteElementString("pICMS", "18.00");
            DocXML.WriteEndElement();//End ICMS00

            DocXML.WriteEndElement();//End ICMS
            #endregion

            #region PIS / COFINS
            // Validando os modelos de  PIS / COFINS

            //PIS
            DocXML.WriteStartElement("PIS");
            DocXML.WriteStartElement("PISAliq");
            DocXML.WriteElementString("CST", "01");
            DocXML.WriteElementString("vBC", "3.00");
            DocXML.WriteElementString("pPIS", "0.0000");
            DocXML.WriteEndElement();//End PISAliq
            DocXML.WriteEndElement();//End PIS

            //COFINS
            DocXML.WriteStartElement("COFINS");
            DocXML.WriteStartElement("COFINSAliq");
            DocXML.WriteElementString("CST", "01");
            DocXML.WriteElementString("vBC", "3.00");
            DocXML.WriteElementString("pCOFINS", "0.0000");
            DocXML.WriteEndElement();//End COFINSAliq
            DocXML.WriteEndElement();//End COFINS

            #endregion

            DocXML.WriteEndElement();//End imposto
            #endregion

            DocXML.WriteEndElement();//End det

            // TOTAL
            DocXML.WriteStartElement("total");
            DocXML.WriteEndElement();//End total

            #region PAGAMENTO
            DocXML.WriteStartElement("pgto");

            DocXML.WriteStartElement("MP");
            DocXML.WriteElementString("cMP", "01");
            DocXML.WriteElementString("vMP", "3.00");
            DocXML.WriteEndElement();//End MP


            DocXML.WriteEndElement();//End pgto
            #endregion

            //DocXML.WriteStartElement("infAdic");
            //DocXML.WriteElementString("infCpl", "TESTE DE VENDA");
            //DocXML.WriteEndElement();//End infAdic


            DocXML.WriteEndElement();//End infCFe
            DocXML.WriteEndElement();//End CFe

            //SALVANDO O XML
            DocXML.Flush();
            //FECHANDO O XML
            DocXML.Close();

            // Carregando um XML já criado
            XmlDocument DocXml2 = new XmlDocument();
            DocXml2.Load(obj.Diretorio);


            return DocXml2.InnerXml;
        }
        catch (Exception err)
        {
            throw err;
        }
        finally
        {
            if (DocXML.WriteState != WriteState.Closed)
            {
                DocXML.Flush();
                DocXML.Close();
            }

        }
    }
}

