using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

/// <summary>
/// Classe de acesso a DLL da impressora NF EPSON
/// </summary>
class IMP_EPSONDLL
{
    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.DLL", CallingConvention = CallingConvention.StdCall)]
    public static extern int ConfiguraTaxaSerial(int dwTaxa);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int IniciaPorta(string pszPorta);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int FechaPorta();


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeTexto(string pszTexto);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeTextoTag(string pszTexto);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int FormataTX(string pszTexto, int dwTipoLetra, int dwItalico, int dwSublinhado, int dwExpandido, int dwEnfatizado);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int AcionaGuilhotina(int dwTipoCorte);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ComandoTX(int pszComando, int dwTamanho);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int Le_Status();


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int Le_Status_Gaveta();


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ConfiguraCodigoBarras(int dwAltura, int dwLargura, int dwHRI, int dwFonte, int dwMargem);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasCODABAR(string pszCodigo);

    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasCODE128(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasCODE39(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasCODE93(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasEAN13(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasEAN8(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasITF(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasUPCA(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasUPCE(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoBarrasPDF417(string dwCorrecao, int dwAltura, int dwLargura, int dwColunas, string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCodigoQRCODE(int dwRestauracao, int dwModulo, int dwTipo, int dwVersao, int dwModo, string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int GerarQRCodeArquivo(string pszFileName, string pszDados);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeBmpEspecial(string pszFileName, int dwX, int dwY, int dwAngulo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int Habilita_Log(int dwEstado, string pszCaminho);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeCheque(int szIndice, string szValor, string szData, string szPara, string szCidade, string szAdicional);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int ImprimeAutenticacao(string pszPosX, string pszPosY, string pszLinhaTexto);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int LeMICR(string pszCodigo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int LeModelo(string pszModelo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int Le_Status_Slip(string pszFlags);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int AcionaGaveta();


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_SAT_Imprimir(string szXML, string szTipo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_SAT_Imprimir_Cancelamento(string szXML, string szQRCodeVenda, string szTeste);

    //-----------------------------------------------------------------------------------------------
    //** NFC-e
    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Imprimir(string szXML, string szTipo);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Abrir(string szCPF, string szNome, string szEndereco, string szNumero, string szBairro, string szCodMunicipio, string szMunicipio, string szUF, string szCep);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_AbrirEX(string szCPF, string szNome, string szEndereco, string szNumero, string szBairro, string szCodMunicipio, string szMunicipio, string szUF, string szCep, string szNum, string szSerie);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Vender_Item(string szCodigo, string szDescricao, string szQuantidade, string szCasasDecimaisQuantidade, string szUnidadeDeMedida, string szPrecoUnidade, string szCasasDecimaisPreco, string szAliquotas);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Vender_ItemEX(string szCodigo, string szDescricao, string szQuantidade, string szCasasDecimaisQuantidade, string szUnidadeDeMedida, string szPrecoUnidade, string szCasasDecimaisPreco, string szAliquotas, string szNCM, string szCST, string szPIS, string szCOFINS, string szCFOP);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Desconto_Acrescimo_Item(string szNumeroItem, string szOperacao, string szTipo, string szValor, string szCasasDecimaisValor);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Cancelar_Item(string szNumeroItem);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Cancelar_Item_Parcial(string szNumeroItem, string szQuantidade, string szCasasDecimaisQuantidade);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Cancelar_Desconto_Acrescimo_Item(string szNumeroItem, string szOperacao);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Pagamento(string szFormaPagamento, string szValor, string szCasasDecimaisValor);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Estorno_Pagamento(string szNumeroItem, string szOperacao, string szTipo, string szValor);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Dados_Consumidor(string szCPF, string szNome, string szEndereco, string szNumero, string szBairro, string szCodMunicipio, string szMunicipio, string szUF, string szCep, string szEmail);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Dados_Lei_Imposto(string szValorMunicipal, string szPercMun, string szValorEstadual, string szPercEst, string szValorFederal, string szPercFed, string szUF, string szTabela);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Dados_Lei_ImpostoEX(string szMensagem);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Fechar(string szImprime);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Reimprimir();


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Cancelar(string szNumero, string szSerie, string szChave, string szProtocolo, string szJustificativa);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Inutilizar_Numeros(string szInicial, string szFinal, string szSerie, string szJustificativa);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Obter_Erro(string szCodigo, string szDescricao);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Obter_Estado(string szEstado);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Verifica_Servidor(string szEstado);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Imprimir_Mensagem(string szMensagem);


    [DllImport(@"DLL\IMP EPSON\InterfaceEpsonNF.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern int EPSON_NFCe_Obter_Informacao(string szIndice, string szInformacao);

}



