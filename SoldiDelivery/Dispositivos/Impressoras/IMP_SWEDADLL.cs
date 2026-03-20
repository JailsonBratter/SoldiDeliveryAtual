using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


class IMP_SWEDADLL
{
    #region Status da Impressora

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_eBuscarPortaVelocidade();

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_rConsultaStatusImpressora(int indice, int retorno, ref byte[] ret);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_rStatusGuilhotina();

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_rStatusDocumento();

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_fecharPorta();

    #endregion

    #region Configurações

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_regEnterFinal(string valor);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_regTabulacao(string tab);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_regPortaComunicacao(StringBuilder porta);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_regCodePageAutomatico(string value);

    #endregion


    #region Gaveta

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_regModoGaveta(string status);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iAcionarGaveta();

    #endregion


    #region Impressão de Texto

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iImprimirTexto(string texto, int tamanho);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iImprimirImagem(string arq);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iCarregarBMPMemoria(string pszpath, int tipo);

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iImprimirBMPMemoria();

    [DllImport(@"DLL\IMP SWEDA\SI300.DLL", CallingConvention = CallingConvention.Cdecl)]
    public static extern int SI300_iImprimirXML(string pszPath, string ptAutorizacao, string dhRecto, int tpCupom, string CIDTOKEN, string CSC, int viaEstabelecimento, bool Endereco);

    #endregion
}

