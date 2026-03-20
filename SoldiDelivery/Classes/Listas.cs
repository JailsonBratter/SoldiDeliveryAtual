using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Listas
{
    public string ImpViaCliente { get; set; }
    public string ImpViaEstabelecimento { get; set; }

    /// <summary>
    /// Controi um dictionary com as possiveis finalizadoras aceitas pelo SAT
    /// </summary>
    /// <returns></returns>
    public static Dictionary<string, int> ListaFinalizadoras()
    {
        try
        {
            var Finali = new Dictionary<string, int>();
            Finali.Add("01-Dinheiro", 1);
            Finali.Add("02-Cheque", 2);
            Finali.Add("03-Cartão de Crédito", 3);
            Finali.Add("04-Cartão de Débito", 4);
            Finali.Add("05-Crédito Loja", 5);
            Finali.Add("10-Vale Alimentação", 10);
            Finali.Add("11-Vale Refeição", 11);
            Finali.Add("12-Vale Presente", 12);
            Finali.Add("13-Vale Combustível", 13);
            Finali.Add("99-Outros", 99);


            return Finali;

        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Controi um dictionary com as possiveis origens aceitas pelo sat
    /// </summary>
    /// <returns></returns>
    public static Dictionary<string, int> ListaOrigem()
    {
        try
        {
            var Origem = new Dictionary<string, int>();
            Origem.Add("0-Nacional", 0);
            Origem.Add("1-Estrang.-Imp Direta", 1);
            Origem.Add("2-Estrang.-Adquirida no mercado interno", 2);
            Origem.Add("3-Nacional, conteudo > 40%", 3);
            Origem.Add("4-Nacional, Dec.Lei:288/67", 4);
            Origem.Add("5-Nacional, conteudo <= 40%", 5);
            Origem.Add("6-Estrang. Imp Direta sem similar", 6);
            Origem.Add("7-Estrang. Adquirida sem similar", 7);

            return Origem;

        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Controi um dictionary com os possiveis CST do ICMS
    /// </summary>
    /// <returns></returns>
    public static Dictionary<string, int> ListaCstIcms()
    {
        try
        {
            var CSTICMS = new Dictionary<string, int>();


            if (Uteis.CRT >= 2)
            {
                CSTICMS.Add("00-Tributada Integralmente", 0);
                CSTICMS.Add("10-Tributada cobrança do ICMS por ST", 10);
                CSTICMS.Add("20-Redução de base de cálculo", 20);
                CSTICMS.Add("30-Isenta cobrança do ICMS por ST", 30);
                CSTICMS.Add("40-Isenta", 40);
                CSTICMS.Add("41-Não tributada", 41);
                CSTICMS.Add("50-Suspensão", 50);
                CSTICMS.Add("51-Diferimento", 51);
                CSTICMS.Add("60-ICMS cobrado anteriormente por ST", 60);
                CSTICMS.Add("70-Redução de base de cálculo cobrança por ST", 70);
                CSTICMS.Add("90-Outras", 90);
            }
            else
            {
                CSTICMS.Add("101-Tributada pelo SN com permissão de crédito", 101);
                CSTICMS.Add("102-Tributada pelo SN sem permissão de crédito", 102);
                CSTICMS.Add("103-Isenção do ICMS no SN", 103);
                CSTICMS.Add("201-Trib. pelo SN com perm. crédito e cobrança por ST", 201);
                CSTICMS.Add("202-Trib. pelo SN sem perm. crédito e cobrança por ST", 202);
                CSTICMS.Add("203-Isenção do ICMS no SN e cobrança por ST", 203);
                CSTICMS.Add("300-Imune", 300);
                CSTICMS.Add("400-Não tributada pelo SN", 400);
                CSTICMS.Add("500-ICMS cobrado anteriormente por ST", 500);
                CSTICMS.Add("900-Outros", 900);
            }



            return CSTICMS;

        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Controi um dictionary com os possiveis CST do PIS
    /// </summary>
    /// <returns></returns>
    public static Dictionary<string, int> ListaCstPis()
    {
        try
        {
            var Origem = new Dictionary<string, int>();
            Origem.Add("01-Tributável com Aliquota Básica", 1);
            Origem.Add("02-Tributável com Alíquota Diferenciada", 2);
            Origem.Add("03-Tributável com Aliquota por Unidade de Medida", 3);
            Origem.Add("04-Monofásica - Revenda a Alíquota Zero", 4);
            Origem.Add("05-Substituição Tributária", 5);
            Origem.Add("06-Tributável com Alíquota Zero", 6);
            Origem.Add("07-Isenta", 7);
            Origem.Add("08-Sem Incidência da Contribuição", 8);
            Origem.Add("09-Suspensão da Contribuição", 9);
            Origem.Add("49-Outras Operações de Saída", 49);
            Origem.Add("99-Outras Operações", 9);

            return Origem;

        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Controi um dictionary com os possiveis nieveis de acesso
    /// </summary>
    /// <returns></returns>
    public static Dictionary<string, int> ListaNivelAcesso()
    {
        try
        {
            var Nivel = new Dictionary<string, int>();
            Nivel.Add("1-Operador", 1);
            Nivel.Add("3-Administrativo", 3);

            return Nivel;

        }
        catch (Exception err)
        {

            throw err;
        }
    }
}

