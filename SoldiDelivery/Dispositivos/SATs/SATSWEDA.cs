using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

class SATSWEDA
{

    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.DLL", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ConsultarStatusOperacional(int sessao, string cod);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr EnviarDadosVenda(int sessao, string cod, string dados);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr CancelarUltimaVenda(int sessao, string cod, string chave, string dadoscancel);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr TesteFimAFim(int sessao, string cod, string dados);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ConsultarSAT(int sessao);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ConsultarNumeroSessao(int sessao, string cod, int sessao_a_ser_consultada);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr AtivarSAT(int sessao, int tipoCert, string cod_Ativacao, string cnpj, int uf);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ComunicarCertificadoICPBRASIL(int sessao, string cod, string csr);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ConfigurarInterfaceDeRede(int sessao, string cod, string xmlConfig);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr AssociarAssinatura(int sessao, string cod, string cnpj, string sign_cnpj);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr DesbloquearSAT(int sessao, string cod_ativacao);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr BloquearSAT(int sessao, string cod_ativacao);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr TrocarCodigoDeAtivacao(int sessao, string cod_ativacao, int opcao, string nova_senha, string conf_senha);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr ExtrairLogs(int sessao, string cod_ativacao);


    [DllImport(@"DLL\SAT SWEDA\SATSWEDA.dll", CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr AtualizarSoftwareSAT(int sessao, string cod_ativacao);
}



