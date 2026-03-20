using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SoldiDelivery.dao;
using SoldiDelivery.Code;
using SoldiDelivery;

public class CupomFinDAO
{
    #region Propriedades
    public int ID_Lcto { get; set; }
    public int CodOperacao { get; set; }
    public int Cupom { get; set; }
    public int ID_Finalizadora { get; set; }
    public Decimal Valor { get; set; }
    public int Parcela { get; set; }
    public DateTime DataCredito { get; set; }
    public string NumeroDocumento { get; set; }
    public string Banco { get; set; }
    public Decimal DescontoSubTotal { get; set; }
    public string NumeroTef { get; set; }
    public string Rede { get; set; }
    public string Bandeira { get; set; }
    public bool FlagRetaguarda { get; set; }
    public Decimal Troco { get; set; }
    public int Id_Sequencial { get; set; }
    public bool ImpressoTEF { get; set; }
    public bool FlagErro { get; set; }
    public bool FlagRetaguardaConta { get; set; }
    public bool FlagErroConta { get; set; }
    public bool Cancelado { get; set; }
    public bool FlagCancelado { get; set; }
    public int Sequencia { get; set; }
    public int IDMovimento { get; set; }

    #endregion

    /// <summary>
    /// Metodo para inserir um novo cadastro financeiro no banco de dados
    /// </summary>
    /// <param name="obj">Objeto do tipo CupomFinDAO</param>
    /// <returns>Retorna um obj do tipo bool</returns>
    public bool InserirFinCupom(CupomFinDAO obj)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Insert into CupomFinanceiro  ");
            Sql.Append("(ID_Lcto,CodOperacao,Cupom,ID_Finalizadora,Valor,Parcela,DataCredito,NumeroDocumento,Banco," +
                "DescontoSubTotal,NumeroTef,Rede,Bandeira,FlagRetaguarda,Troco,Id_Sequencial,ImpressoTEF,FlagErro," +
                "FlagRetaguardaConta,FlagErroConta,Cancelado,FlagCancelado,Sequencia,IDMovimento)");
            Sql.Append("values (");
            Sql.Append(obj.ID_Lcto);
            Sql.Append("," + obj.CodOperacao);
            Sql.Append("," + obj.Cupom);
            Sql.Append("," + obj.ID_Finalizadora);
            Sql.Append("," + obj.Valor.ToString().Replace(",", "."));
            Sql.Append("," + obj.Parcela);
            Sql.Append(",'" + obj.DataCredito.ToString("yyyy-MM-dd") + "'");
            Sql.Append(",'" + obj.NumeroDocumento + "'");
            Sql.Append(",'" + obj.Banco + "'");
            Sql.Append("," + obj.DescontoSubTotal.ToString().Replace(",", "."));
            Sql.Append(",'" + obj.NumeroTef + "'");
            Sql.Append(",'" + obj.Rede + "'");
            Sql.Append(",'" + obj.Bandeira + "'");
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagRetaguarda));
            Sql.Append("," + obj.Troco.ToString().Replace(",", "."));
            Sql.Append("," + obj.Id_Sequencial);
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.ImpressoTEF));
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagErro));
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagRetaguardaConta));
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagErroConta));
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.Cancelado));
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagCancelado));
            Sql.Append("," + obj.Sequencia);
            Sql.Append("," + obj.IDMovimento);
            Sql.Append(")");


            //Executando o comando
            bool retorno = Conexao.executarSql(Sql.ToString());

            return retorno;
        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Metodo para editar um cadastro financeiro no banco de dados
    /// </summary>
    /// <param name="obj">Objeto do tipo CupomFinDAO</param>
    /// <returns>Retorna um obj do tipo bool</returns>
    public bool EditarFinCupom(CupomFinDAO obj)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Update CupomFinanceiro  set ");
            Sql.Append("CodOperacao=" + obj.CodOperacao);
            Sql.Append(",Cupom=" + obj.Cupom);

            Sql.Append(",Parcela=" + obj.Parcela);
            Sql.Append(",DataCredito='" + obj.DataCredito.ToString("yyyy-MM-dd") + "'");
            Sql.Append(",NumeroDocumento='" + obj.NumeroDocumento + "'");
            Sql.Append(",Banco='" + obj.Banco + "'");
            Sql.Append(",DescontoSubTotal=" + obj.DescontoSubTotal.ToString().Replace(",", "."));
            Sql.Append(",NumeroTef='" + obj.NumeroTef + "'");
            Sql.Append(",Rede='" + obj.Rede + "'");
            Sql.Append(",Bandeira='" + obj.Bandeira + "'");
            Sql.Append(",FlagRetaguarda=" + Funcoes.ConvertBoolToBit(obj.FlagRetaguarda));
            Sql.Append(",Troco=" + obj.Troco.ToString().Replace(",", "."));
            Sql.Append(",Id_Sequencial=" + obj.Id_Sequencial);
            Sql.Append(",ImpressoTEF=" + Funcoes.ConvertBoolToBit(obj.ImpressoTEF));
            Sql.Append(",FlagErro=" + Funcoes.ConvertBoolToBit(obj.FlagErro));
            Sql.Append(",FlagRetaguardaConta=" + Funcoes.ConvertBoolToBit(obj.FlagRetaguardaConta));
            Sql.Append(",FlagErroConta=" + Funcoes.ConvertBoolToBit(obj.FlagErroConta));
            Sql.Append(",Cancelado=" + Funcoes.ConvertBoolToBit(obj.Cancelado));
            Sql.Append(",FlagCancelado=" + Funcoes.ConvertBoolToBit(obj.FlagCancelado));

            Sql.Append(",IDMovimento=" + obj.IDMovimento);
            Sql.Append(" where ID_Lcto=" + obj.ID_Lcto);
            Sql.Append(" AND ID_Finalizadora=" + obj.ID_Finalizadora);
            Sql.Append(" AND Sequencia=" + obj.Sequencia);
            // Sql.Append(" AND Valor=" + obj.Valor.ToString().Replace(",", "."));



            //Executando o comando
            bool retorno = Conexao.executarSql(Sql.ToString());

            return retorno;
        }
        catch (Exception err)
        {

            throw err;
        }
    }

    /// <summary>
    /// Metodo para buscar todos os pgtos de um unico cupom
    /// </summary>
    /// <param name="Lcto">ID do cupoma ser bucado</param>
    /// <returns>Retorna uma lista do tipo CupomFinDAO</returns>
    public List<CupomFinDAO> BuscarFinCupom(int Lcto)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Deptos = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("Select * from CupomFinanceiro where ID_Lcto=" + Lcto);
            Sql.Append(" AND Cancelado = 0 ");

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.CodOperacao = Funcoes.ConvertstrToInt(rs["CodOperacao"].ToString());
                obj.Cupom = Funcoes.ConvertstrToInt(rs["Cupom"].ToString());
                obj.ID_Finalizadora = Funcoes.ConvertstrToInt(rs["ID_Finalizadora"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["Valor"].ToString());
                obj.Parcela = Funcoes.ConvertstrToInt(rs["Parcela"].ToString());
                obj.DataCredito = Funcoes.ConvertstrToDateTime(rs["DataCredito"].ToString());
                obj.NumeroDocumento = rs["NumeroDocumento"].ToString();
                obj.Banco = rs["Banco"].ToString();
                obj.DescontoSubTotal = Funcoes.ConvertstrToDecimal(rs["DescontoSubTotal"].ToString());
                obj.NumeroTef = rs["NumeroTef"].ToString();
                obj.Rede = rs["Rede"].ToString();
                obj.Bandeira = rs["Bandeira"].ToString();
                obj.FlagRetaguarda = Funcoes.ConvertstrToBoolean(rs["FlagRetaguarda"].ToString());
                obj.Troco = Funcoes.ConvertstrToDecimal(rs["Troco"].ToString());
                obj.Id_Sequencial = Funcoes.ConvertstrToInt(rs["Id_Sequencial"].ToString());
                obj.ImpressoTEF = Funcoes.ConvertstrToBoolean(rs["ImpressoTEF"].ToString());
                obj.FlagErro = Funcoes.ConvertstrToBoolean(rs["FlagErro"].ToString());
                obj.FlagRetaguardaConta = Funcoes.ConvertstrToBoolean(rs["FlagRetaguardaConta"].ToString());
                obj.FlagErroConta = Funcoes.ConvertstrToBoolean(rs["FlagErroConta"].ToString());
                obj.Cancelado = Funcoes.ConvertstrToBoolean(rs["Cancelado"].ToString());
                obj.FlagCancelado = Funcoes.ConvertstrToBoolean(rs["FlagCancelado"].ToString());
                obj.Sequencia = Funcoes.ConvertstrToInt(rs["Sequencia"].ToString());
                obj.IDMovimento = Funcoes.ConvertstrToInt(rs["IDMovimento"].ToString());
                obj.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());

                Deptos.Add(obj);
            }

            return Deptos;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }

    /// <summary>
    /// Metodo para buscar todos os cupons de uma finalizadora
    /// </summary>
    /// <param name="Finalizadora">ID da finalizadora</param>
    /// <returns></returns>
    public List<CupomFinDAO> BuscarFinCup(int Finalizadora)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Deptos = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("Select * from CupomFinanceiro where ID_Finalizadora=" + Finalizadora);

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.CodOperacao = Funcoes.ConvertstrToInt(rs["CodOperacao"].ToString());
                obj.Cupom = Funcoes.ConvertstrToInt(rs["Cupom"].ToString());
                obj.ID_Finalizadora = Funcoes.ConvertstrToInt(rs["ID_Finalizadora"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["Valor"].ToString());
                obj.Parcela = Funcoes.ConvertstrToInt(rs["Parcela"].ToString());
                obj.DataCredito = Funcoes.ConvertstrToDateTime(rs["DataCredito"].ToString());
                obj.NumeroDocumento = rs["NumeroDocumento"].ToString();
                obj.Banco = rs["Banco"].ToString();
                obj.DescontoSubTotal = Funcoes.ConvertstrToDecimal(rs["DescontoSubTotal"].ToString());
                obj.NumeroTef = rs["NumeroTef"].ToString();
                obj.Rede = rs["Rede"].ToString();
                obj.Bandeira = rs["Bandeira"].ToString();
                obj.FlagRetaguarda = Funcoes.ConvertstrToBoolean(rs["FlagRetaguarda"].ToString());
                obj.Troco = Funcoes.ConvertstrToDecimal(rs["Troco"].ToString());
                obj.Id_Sequencial = Funcoes.ConvertstrToInt(rs["Id_Sequencial"].ToString());
                obj.ImpressoTEF = Funcoes.ConvertstrToBoolean(rs["ImpressoTEF"].ToString());
                obj.FlagErro = Funcoes.ConvertstrToBoolean(rs["FlagErro"].ToString());
                obj.FlagRetaguardaConta = Funcoes.ConvertstrToBoolean(rs["FlagRetaguardaConta"].ToString());
                obj.FlagErroConta = Funcoes.ConvertstrToBoolean(rs["FlagErroConta"].ToString());
                obj.Cancelado = Funcoes.ConvertstrToBoolean(rs["Cancelado"].ToString());
                obj.FlagCancelado = Funcoes.ConvertstrToBoolean(rs["FlagCancelado"].ToString());
                obj.Sequencia = Funcoes.ConvertstrToInt(rs["Sequencia"].ToString());
                obj.IDMovimento = Funcoes.ConvertstrToInt(rs["IDMovimento"].ToString());
                obj.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());

                Deptos.Add(obj);
            }

            return Deptos;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }

    /// <summary>
    /// Busca todas as finalizadoras em um intervadlo de LCTO
    /// </summary>
    /// <param name="LctoInicial"></param>
    /// <param name="LctoFinal"></param>
    /// <returns></returns>
    public List<CupomFinDAO> BuscarFinCupDetalhes(int LctoInicial, int LctoFinal, int Op)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Deptos = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("SELECT cupomfinanceiro.ID_Finalizadora, ");
            Sql.Append("SUM(cupomfinanceiro.Valor - cupomfinanceiro.Troco)AS VALOR,COUNT(*) AS QDE ");
            Sql.Append("FROM CupomFinanceiro CupomFinanceiro INNER JOIN Cupom ON Cupom.ID_Lcto = cupomfinanceiro.ID_Lcto ");
            Sql.Append(" where cupomfinanceiro.ID_Lcto BETWEEN '" + (LctoInicial + 1));
            Sql.Append("' AND '" + LctoFinal + "'");
            Sql.Append(" AND Cupom.ID_Operador =" + Op);
            Sql.Append(" AND cupomfinanceiro.Cancelado = 0  GROUP BY ID_Finalizadora");

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.ID_Finalizadora = Funcoes.ConvertstrToInt(rs["ID_Finalizadora"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["VALOR"].ToString());
                obj.IDMovimento = Funcoes.ConvertstrToInt(rs["QDE"].ToString());
                Deptos.Add(obj);
            }

            return Deptos;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }

    /// <summary>
    /// Busca todos os contra vales em um intervalo de LCTO
    /// </summary>
    /// <param name="LctoInicial"></param>
    /// <param name="LctoFinal"></param>
    /// <returns></returns>
    public List<CupomFinDAO> BuscarFinCupContraVales(int LctoInicial, int LctoFinal, int Op)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Finali = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("SELECT CupomFinanceiro.ID_Lcto,CupomFinanceiro.CodOperacao,CupomFinanceiro.Valor,CupomFinanceiro.Troco ");
            Sql.Append("FROM CupomFinanceiro CupomFinanceiro INNER JOIN Cupom ON Cupom.ID_Lcto = cupomfinanceiro.ID_Lcto ");
            Sql.Append(" where CupomFinanceiro.ID_Lcto BETWEEN '" + (LctoInicial + 1));
            Sql.Append("' AND '" + LctoFinal + "'");
            Sql.Append(" AND CupomFinanceiro.Cancelado = 0 AND Troco > 0 AND CupomFinanceiro.CodOperacao != 1 ");
            Sql.Append(" AND Cupom.ID_Operador =" + Op);

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());
                obj.CodOperacao = Funcoes.ConvertstrToInt(rs["CodOperacao"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["VALOR"].ToString());
                obj.Troco = Funcoes.ConvertstrToDecimal(rs["Troco"].ToString());
                Finali.Add(obj);
            }

            return Finali;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }

    /// <summary>
    /// Busca todas as finalizadoras em um intervadlo de Datas
    /// </summary>
    /// <param name="LctoInicial"></param>
    /// <param name="LctoFinal"></param>
    /// <returns></returns>
    public List<CupomFinDAO> BuscarFinCupDetalhes(DateTime DtInicial, DateTime DtFinal, int Op)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Deptos = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("SELECT cupomfinanceiro.ID_Finalizadora, ");
            Sql.Append("SUM(cupomfinanceiro.Valor - cupomfinanceiro.Troco)AS VALOR,COUNT(*) AS QDE ");
            Sql.Append("FROM CupomFinanceiro CupomFinanceiro INNER JOIN Cupom ON Cupom.ID_Lcto = cupomfinanceiro.ID_Lcto ");
            Sql.Append(" where cupom.DataVenda  BETWEEN '" + DtInicial.ToString("yyyy-MM-dd "));
            Sql.Append("' AND '" + DtFinal.ToString("yyyy-MM-dd ") + "'");
            if (Op > 0)
                Sql.Append(" AND Cupom.ID_Operador =" + Op);
            Sql.Append(" AND cupomfinanceiro.Cancelado = 0  GROUP BY ID_Finalizadora");

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.ID_Finalizadora = Funcoes.ConvertstrToInt(rs["ID_Finalizadora"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["VALOR"].ToString());
                obj.IDMovimento = Funcoes.ConvertstrToInt(rs["QDE"].ToString());
                Deptos.Add(obj);
            }

            return Deptos;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }

    /// <summary>
    /// Busca todos os contra vales em um intervalo de datas
    /// </summary>
    /// <param name="LctoInicial"></param>
    /// <param name="LctoFinal"></param>
    /// <returns></returns>
    public List<CupomFinDAO> BuscarFinCupContraVales(DateTime DtInicial, DateTime DtFinal, int Op)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomFinDAO> Finali = new List<CupomFinDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append("SELECT CupomFinanceiro.ID_Lcto,CupomFinanceiro.CodOperacao,CupomFinanceiro.Valor,CupomFinanceiro.Troco ");
            Sql.Append("FROM CupomFinanceiro CupomFinanceiro INNER JOIN Cupom ON Cupom.ID_Lcto = cupomfinanceiro.ID_Lcto ");
            Sql.Append(" where cupom.DataVenda BETWEEN '" + DtInicial.ToString("yyyy-MM-dd "));
            Sql.Append("' AND '" + DtFinal.ToString("yyyy-MM-dd ") + "'");
            Sql.Append(" AND CupomFinanceiro.Cancelado = 0 AND Troco > 0 AND CupomFinanceiro.CodOperacao != 1 ");
            if (Op > 0)
                Sql.Append(" AND Cupom.ID_Operador =" + Program.user.codigo);

            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);
            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomFinDAO obj = new CupomFinDAO();
                obj.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());
                obj.CodOperacao = Funcoes.ConvertstrToInt(rs["CodOperacao"].ToString());
                obj.Valor = Funcoes.ConvertstrToDecimal(rs["VALOR"].ToString());
                obj.Troco = Funcoes.ConvertstrToDecimal(rs["Troco"].ToString());
                Finali.Add(obj);
            }

            return Finali;
        }
        catch (Exception err)
        {

            throw err;
        }
        finally
        {
            if (rs != null)
            {
                rs.Close();
            }
        }
    }
}

