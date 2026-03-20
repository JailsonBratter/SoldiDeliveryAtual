
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SoldiDelivery.Classes;

/// <summary>
/// Classe de acesso a impressora NF
/// </summary>
class IMP_NF
{
    // Propriedades
    public static int Retorno { get; set; }
    public static bool TaxaInsereNoCupom { get; set; }
    public static bool TaxaServ { get; set; }
    public static decimal PercentualImposto { get; set; }
    public static string Texto_SegundaVia = "\n================ Segunda Via ================\n\n\n";

    public static string ValidarPgto(int CodPgto)
    {
        Finalizadora ObjFin = new Finalizadora();
        //ObjFin = ObjFin.ConsultarFinalizadora(CodPgto);


        return ""; // ObjFin.Descricao;
    }

    /// <summary>
    /// Metodo para imprimir um cupom fiscal de venda
    /// </summary>
    /// <param name="XMLSat">XML retornado pelo SAT</param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void ImprimirVenda(string XMLSat, int COO, int Lcto, int FabricanteImp, List<CupomFinDAO> pgtos, bool Reimprimir, List<Listas> ImpressaoTEF, int Senha)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElginVenda(XMLSat, COO, Lcto, pgtos, Reimprimir, ImpressaoTEF, Senha);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagVenda(XMLSat, COO, Lcto, pgtos, Reimprimir, ImpressaoTEF, Senha);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagVenda(XMLSat, COO, Lcto, pgtos, Reimprimir, ImpressaoTEF, Senha);
                }
            }
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para realizar a impressão de uma venda nao fiscal
    /// </summary>
    /// <param name="XMLSat"></param>
    /// <param name="Senha"></param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void ImprimirVendaNF(string XMLSat, int COO, int Lcto, int Senha, int FabricanteImp, List<CupomFinDAO> pgtos, List<Listas> ImpressaoTEF, bool Reimprimir)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElgimVenda(XMLSat, COO, Lcto, Senha, pgtos, ImpressaoTEF, Reimprimir);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagVenda(XMLSat, COO, Lcto, Senha, pgtos, ImpressaoTEF, Reimprimir);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagVenda(XMLSat, COO, Lcto, Senha, pgtos, ImpressaoTEF, Reimprimir);
                }
            }
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para imprimir um cupom fiscal de cancelamento
    /// </summary>
    /// <param name="XMLSat">XML retornado pelo SAT</param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void ImprimirCancelamento(string XMLSat, string Motivo, int FabricanteImp, bool Reimprimir, int COO, int Lcto)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElginCancelamento(XMLSat, Motivo, Reimprimir, COO, Lcto);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagCancelamento(XMLSat, Motivo, Reimprimir, COO, Lcto);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagCancelamento(XMLSat, Motivo, Reimprimir, COO, Lcto);
                }
            }
        }

        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para imprimir um cupom  não fiscal de cancelamento
    /// </summary>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    /// <param name="Itens">Itens do cupom</param>
    /// <param name="COO"></param>
    /// <param name="Lcto"></param>
    /// <param name="Motivo">Motivo de cancelamento</param>
    public static void ImprimirCancelamento(int FabricanteImp, List<CupomItemDAO> Itens, int COO, int Lcto, string Motivo, bool Reimprimir, string Destinatario)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElginCancelamento(Itens, COO, Lcto, Motivo, Reimprimir, Destinatario);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagCancelamento(Itens, COO, Lcto, Motivo, Reimprimir, Destinatario);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagCancelamento(Itens, COO, Lcto, Motivo, Reimprimir, Destinatario);
                }
            }
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    public static void ImprimirPedido(int FabricanteImp, List<CupomItemDAO> Itens, int COO, int Lcto, int Senha)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElgimPedido(Itens, COO, Lcto, Senha);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagPedido(Itens, COO, Lcto, Senha);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagPedido(Itens, COO, Lcto, Senha);
                }
            }
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para realizar a impressão de uma unica sangria
    /// </summary>
    /// <param name="Sangria">Valor da sangria a ser realizado</param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void ImprimirSangria(Decimal Sangria, int FabricanteImp, int Cupom, int Lcto)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElgimSangria(Sangria, Cupom, Lcto);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagSangria(Sangria, Cupom, Lcto);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagSangria(Sangria, Cupom, Lcto);
                }
            }
        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para realizar a impressão de um unico reforço
    /// </summary>
    /// <param name="Reforco">Valor do reforço a ser realizado</param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void ImprimirReforco(Decimal Reforco, int FabricanteImp, int Cupom, int Lcto)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElgimReforco(Reforco, Cupom, Lcto);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagReforco(Reforco, Cupom, Lcto);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagReforco(Reforco, Cupom, Lcto);
                }
            }
        }
        catch (Exception err)
        {

            throw err;
        }

    }

    /// <summary>
    /// Metodo para imprimir um contra vale
    /// </summary>
    /// <param name="Contravale">Valor do contra vale</param>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    /// <param name="Cupom"></param>
    /// <param name="Lcto"></param>
    public static void ImprimirContraVale(Decimal Contravale, int FabricanteImp, int Cupom, int Lcto)
    {
        try
        {
            if (Uteis.Utiliza_Imp)
            {
                if (FabricanteImp == 8)
                {
                    // Impressora Elgin
                    IMP_ELGIN.ImprimirElgimContraVale(Contravale, Cupom, Lcto);
                }
                else if (FabricanteImp == 7)
                {
                    // Impressora Epson
                    IMP_EPSON.ImprimirTagContraVale(Contravale, Cupom, Lcto);
                }
                else if (FabricanteImp == 4)
                {
                    // Impressora Sweda
                    IMP_SWEDA.ImprimirTagContraVale(Contravale, Cupom, Lcto);
                }
            }
        }
        catch (Exception err)
        {

            throw err;
        }

    }


    public static void ImprimirTEF(string Texto, int FabricanteImp, string Via)
    {
        try
        {

            if (FabricanteImp == 8)
            {
                // Impressora Elgin
                IMP_ELGIN.ImprimirElgimTEF(Texto, Via);
            }
            else if (FabricanteImp == 7)
            {
                // Impressora Epson
                IMP_EPSON.ImprimirTagTEF(Texto, Via);
            }
            else if (FabricanteImp == 4)
            {
                // Impressora Sweda
                //IMP_SWEDA.ImprimirTagTeste(FabSAT, Obj, Logo, porta);
            }

        }
        catch (Exception err)
        {
            throw err;
        }

    }

    public static void ImprimirTexto(string Texto, int FabricanteImp)
    {
        try
        {

            if (FabricanteImp == 8)
            {
                // Impressora Elgin
                IMP_ELGIN.ImprimirElgimTexto(Texto);
            }
            else if (FabricanteImp == 7)
            {
                // Impressora Epson
                IMP_EPSON.ImprimirTexto(Texto);
            }
            else if (FabricanteImp == 4)
            {
                // Impressora Sweda
                //IMP_SWEDA.ImprimirTagTeste(FabSAT, Obj, Logo, porta);
            }

        }
        catch (Exception err)
        {
            throw err;
        }

    }

    /// <summary>
    /// Metodo para acionar a gaveta
    /// </summary>
    /// <param name="FabricanteImp">ID do fabricante da impressora</param>
    public static void AcionaGaveta(int FabricanteImp)
    {
        try
        {
            //if (Uteis.Checa_gaveta)
            //{
            int Retorno_Gav = 0;
            int Retorno = 0;

            // Impressora Elgin
            if (FabricanteImp == 8 || FabricanteImp == 7)
            {

                Retorno = IMP_EPSONDLL.IniciaPorta(Uteis.Porta_Imp);
                Retorno_Gav = IMP_EPSONDLL.Le_Status_Gaveta();
                if (Retorno_Gav == 2)
                {
                    Retorno = IMP_EPSONDLL.AcionaGaveta();
                }

                Retorno = IMP_EPSONDLL.FechaPorta();
            }
            else if (FabricanteImp == 4)
            {
                // Impressora Sweda
                Retorno = IMP_SWEDADLL.SI300_eBuscarPortaVelocidade();
                //Retorno = IMP_SWEDADLL.SI300_regModoGaveta(Retorno_Gav);
                Retorno = IMP_SWEDADLL.SI300_iAcionarGaveta();
                Retorno = IMP_SWEDADLL.SI300_fecharPorta();
            }
            //}

        }
        catch (Exception err)
        {

            throw err;
        }
    }
}

