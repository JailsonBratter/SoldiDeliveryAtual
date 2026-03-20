using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Uteis
{
    public static bool Insere_dest_cup_Canc { get; set; }


    #region Diretorios
    public static string Diretorio_aux = @System.Windows.Forms.Application.StartupPath.ToString() + "\\XML\\";
    public static string Diretorio_slide = @System.Windows.Forms.Application.StartupPath.ToString() + @"\Imagens_Slide\";
    public static string Diretorio { get; set; }
    #endregion

    #region Impressora  
    /// <summary>
    /// Propriedade para indicar a quantidade de vias impressas do cupom
    /// </summary>
    public static int Vias_impressaoCupom = 1;
    /// <summary>
    ///  Propriedade para indicar a quantidade de vias impressas das operações do caixa
    /// </summary>
    public static int Vias_impressaoOperacao = 1;
    /// <summary>
    ///  Propriedade para indicar a quantidade de vias impressas da comanda
    /// </summary>
    public static int Vias_impressaoComanda = 1;
    /// <summary>
    /// Propriedade para indicar o diretorio onde será carregado o logo
    /// </summary>
    public static string Logo { get; set; }
    public static bool Imprime_Msg { get; set; }
    public static bool Imprime_Comanda { get; set; }
    public static bool Imprime_Cupom { get; set; }
    public static bool Utiliza_Imp { get; set; }

    /// <summary>
    /// Propriedade de ID do fabricante da impressora
    /// </summary>
    public static int Imp_FabricanteID { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public static string Porta_Imp = "USB";
    #endregion

    #region SAT
    /// <summary>
    /// Propriedade de CNPJ da Software House
    /// </summary>
    public static string CNPJ_Bratter { get; set; }
    /// <summary>
    /// Propriedade de Assinatura SAT
    /// </summary>
    public static string Assinatura { get; set; }
    /// <summary>
    /// Propriedade do numero se serio do ECF
    /// </summary>
    public static string NumECF { get; set; }
    /// <summary>
    /// Propriedade de ID do fabricante do SAT
    /// </summary>
    public static int SAT_FabricanteID { get; set; }
    /// <summary>
    /// Propriedade de Codigo de Ativação do SAT
    /// </summary>
    public static string CodAtivacao { get; set; }
    public static bool Utiliza_SAT { get; set; }
    #endregion

    #region Imposto
    public static int CRT { get; set; }
    public static string CST_Pis { get; set; }
    public static string CST_Cofins { get; set; }
    public static Decimal Pis { get; set; }
    public static Decimal Cofins { get; set; }
    #endregion

}
