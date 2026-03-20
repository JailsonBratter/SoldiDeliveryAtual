using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/// <summary>
/// Classe de acesso ao SAT
/// </summary>
class SAT_ACESSO
{
    public static IntPtr Retorno { get; set; }

    /// <summary>
    /// Metodo para consultar o status operacional do sat
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">codigo de ativação</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ConsultarStatusOperacional(int sessao, string cod, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ConsultarStatusOperacional(sessao, cod);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ConsultarStatusOperacional(sessao, cod);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ConsultarStatusOperacional(sessao, cod);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para enviar os dados de venda para o sat
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="dados">Dados da venda</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr EnviarDadosVenda(int sessao, string cod, string dados, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.EnviarDadosVenda(sessao, cod, dados);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.EnviarDadosVenda(sessao, cod, dados);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.EnviarDadosVenda(sessao, cod, dados);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para cancelar a ultima venda cancelada
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="chave"></param>
    /// <param name="dadoscancel"></param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr CancelarUltimaVenda(int sessao, string cod, string chave, string dadoscancel, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.CancelarUltimaVenda(sessao, cod, chave, dadoscancel);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.CancelarUltimaVenda(sessao, cod, chave, dadoscancel);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.CancelarUltimaVenda(sessao, cod, chave, dadoscancel);

        }

        return Retorno;
    }

    /// <summary>
    /// Metodo para testar o envio dos dados de venda
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="dados"></param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr TesteFimAFim(int sessao, string cod, string dados, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.TesteFimAFim(sessao, cod, dados);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.TesteFimAFim(sessao, cod, dados);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.TesteFimAFim(sessao, cod, dados);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para testar a comunicação com o SAT
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ConsultarSAT(int sessao, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ConsultarSAT(sessao);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ConsultarSAT(sessao);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ConsultarSAT(sessao);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para verificar se a última sessão fiscal (Venda e cancelamento) requisitada foi processada
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="sessao_a_ser_consultada">Sessão a ser consultada</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ConsultarNumeroSessao(int sessao, string cod, int sessao_a_ser_consultada, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ConsultarNumeroSessao(sessao, cod, sessao_a_ser_consultada);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ConsultarNumeroSessao(sessao, cod, sessao_a_ser_consultada);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ConsultarNumeroSessao(sessao, cod, sessao_a_ser_consultada);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para ativar o sat
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="tipoCert"></param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="cnpj"></param>
    /// <param name="uf"></param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr AtivarSAT(int sessao, int tipoCert, string cod_Ativacao, string cnpj, int uf, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.AtivarSAT(sessao, tipoCert, cod_Ativacao, cnpj, uf);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.AtivarSAT(sessao, tipoCert, cod_Ativacao, cnpj, uf);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.AtivarSAT(sessao, tipoCert, cod_Ativacao, cnpj, uf);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="csr"></param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ComunicarCertificadoICPBRASIL(int sessao, string cod, string csr, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ComunicarCertificadoICPBRASIL(sessao, cod, csr);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ComunicarCertificadoICPBRASIL(sessao, cod, csr);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ComunicarCertificadoICPBRASIL(sessao, cod, csr);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para configurar interface de rede
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="xmlConfig"></param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ConfigurarInterfaceDeRede(int sessao, string cod, string xmlConfig, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ConfigurarInterfaceDeRede(sessao, cod, xmlConfig);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ConfigurarInterfaceDeRede(sessao, cod, xmlConfig);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ConfigurarInterfaceDeRede(sessao, cod, xmlConfig);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para associar assinatura Sat
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod">Codigo de ativação</param>
    /// <param name="cnpj">Cnpj Soft house</param>
    /// <param name="sign_cnpj">Cnpj emitente</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr AssociarAssinatura(int sessao, string cod, string cnpj, string sign_cnpj, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.AssociarAssinatura(sessao, cod, cnpj, sign_cnpj);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.AssociarAssinatura(sessao, cod, cnpj, sign_cnpj);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.AssociarAssinatura(sessao, cod, cnpj, sign_cnpj);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para realizar o desbloqueio operacional do Equipamento SAT
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr DesbloquearSAT(int sessao, string cod_ativacao, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.DesbloquearSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.DesbloquearSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.DesbloquearSAT(sessao, cod_ativacao);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para realizar o bloqueio operacional do Equipamento SAT
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr BloquearSAT(int sessao, string cod_ativacao, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.BloquearSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.BloquearSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.BloquearSAT(sessao, cod_ativacao);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para trocar o codigo de ativação do SAT
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="opcao">
    /// Refere-se a opção do conteúdo do parâmetro “codigoDeAtivacao”,
    /// sendo: 1 – Código de Ativação 2 –Código de Ativação de Emergência
    /// </param>
    /// <param name="nova_senha">Novo código de ativação</param>
    /// <param name="conf_senha">Confirmação do novo código</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr TrocarCodigoDeAtivacao(int sessao, string cod_ativacao, int opcao, string nova_senha, string conf_senha, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.TrocarCodigoDeAtivacao(sessao, cod_ativacao, opcao, nova_senha, conf_senha);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.TrocarCodigoDeAtivacao(sessao, cod_ativacao, opcao, nova_senha, conf_senha);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.TrocarCodigoDeAtivacao(sessao, cod_ativacao, opcao, nova_senha, conf_senha);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para extrair arquivo contendo os registros realizados no Equipamento SAT
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr ExtrairLogs(int sessao, string cod_ativacao, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.ExtrairLogs(sessao, cod_ativacao);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.ExtrairLogs(sessao, cod_ativacao);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.ExtrairLogs(sessao, cod_ativacao);
        }
        return Retorno;
    }

    /// <summary>
    /// Metodo para atualizar o software do Equipamento SAT.
    /// </summary>
    /// <param name="sessao">Numero de sessão gerado aleatóriamente</param>
    /// <param name="cod_Ativacao">Codigo de ativação</param>
    /// <param name="Fabricante">Id do fabricante</param>
    /// <returns></returns>
    public static IntPtr AtualizarSoftwareSAT(int sessao, string cod_ativacao, int Fabricante)
    {
        if (Fabricante == 8)
        {
            // SAT Elgin
            return SATELGIN.AtualizarSoftwareSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 7)
        {
            // SAT Epson
            return SATEPSON.AtualizarSoftwareSAT(sessao, cod_ativacao);
        }
        else if (Fabricante == 4)
        {
            // SAT Sweda
            return SATSWEDA.AtualizarSoftwareSAT(sessao, cod_ativacao);
        }
        return Retorno;
    }
}

