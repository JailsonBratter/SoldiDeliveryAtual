using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using SoldiDelivery.Code;
using SoldiDelivery.dao;
using SoldiDelivery.Classes;

public class CupomItemDAO
{
    #region Prop
    public int ID_Lcto { get; set; }
    public int Cupom { get; set; }
    public Decimal Iss { get; set; }
    public Decimal Icms { get; set; }
    public Decimal Sequencia { get; set; }
    public string PLU { get; set; }
    public string CodigoBarras { get; set; }
    public int ID_Departamento { get; set; }
    public Decimal Qtde { get; set; }
    public Decimal Preco { get; set; }
    public Decimal DescontoItem { get; set; }
    public Decimal DescontoItemIndividual { get; set; }
    public Decimal TotalItem { get; set; }
    public int ID_Vendedor { get; set; }
    public int ItemCancelado { get; set; }
    public Decimal PercentualImposto { get; set; }
    public Decimal AcrescimoItem { get; set; }
    public string ComandaPedido { get; set; }
    public string UN { get; set; }
    public int Origem { get; set; }
    public string CST_ICMS { get; set; }
    public Decimal CFOP { get; set; }
    public Decimal NCM { get; set; }
    public Decimal Qtde_Tributaria { get; set; }
    public Decimal Carga_Tributaria_Municipal { get; set; }
    public Decimal Carga_Tributaria_Estadual { get; set; }
    public Decimal Carga_Tributaria_Federal { get; set; }
    public Decimal CEST { get; set; }
    public string CST_PIS { get; set; }
    public string CST_Cofins { get; set; }
    public Decimal Aliquota_PIS { get; set; }
    public Decimal Aliquota_Cofins { get; set; }
    public string descricao { get; set; }
    public bool FlagRetaguarda { get; set; }
    public string MotivoCancelamento { get; set; }
    public bool ItemCanceladoReal { get; set; }


    public int CodPromo { get; set; }
    #endregion

    /// <summary>
    /// Metodo para inserir um novo produto ao banco de dados
    /// </summary>
    public void InserirProdCupom(CupomItemDAO obj)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Insert into CupomItens ");
            Sql.Append("(PLU,CodigoBarras,descricao,Preco,UN,Icms,PercentualImposto,Origem,CST_ICMS," +
                "CFOP,NCM,Qtde_Tributaria,Carga_Tributaria_Municipal,Carga_Tributaria_Estadual," +
                "Carga_Tributaria_Federal,CEST,CST_PIS,CST_Cofins,Aliquota_PIS,Aliquota_Cofins,ID_Lcto,Cupom," +
                "Iss,Sequencia,ID_Departamento,Qtde,DescontoItem,DescontoItemIndividual,TotalItem,ID_Vendedor," +
                "AcrescimoItem,ComandaPedido,FlagRetaguarda,ItemCancelado,ItemCanceladoReal)");
            Sql.Append("values (");
            Sql.Append(obj.PLU);
            Sql.Append(",'" + obj.CodigoBarras + "'");
            Sql.Append(",'" + obj.descricao + "'");
            Sql.Append("," + obj.Preco.ToString().Replace(",", "."));
            Sql.Append(",'" + obj.UN + "'");
            Sql.Append("," + obj.Icms.ToString().Replace(",", "."));
            Sql.Append("," + obj.PercentualImposto.ToString().Replace(",", "."));
            Sql.Append("," + obj.Origem);
            Sql.Append(",'" + obj.CST_ICMS + "'");
            Sql.Append("," + obj.CFOP);
            Sql.Append(",'" + obj.NCM + "'");
            Sql.Append("," + obj.Qtde_Tributaria.ToString().Replace(",", "."));
            Sql.Append("," + obj.Carga_Tributaria_Municipal.ToString().Replace(",", "."));
            Sql.Append("," + obj.Carga_Tributaria_Estadual.ToString().Replace(",", "."));
            Sql.Append("," + obj.Carga_Tributaria_Federal.ToString().Replace(",", "."));
            Sql.Append("," + obj.CEST);
            Sql.Append(",'" + obj.CST_PIS + "'");
            Sql.Append(",'" + obj.CST_Cofins + "'");
            Sql.Append("," + obj.Aliquota_PIS.ToString().Replace(",", "."));
            Sql.Append("," + obj.Aliquota_Cofins.ToString().Replace(",", "."));
            Sql.Append("," + obj.ID_Lcto);
            Sql.Append("," + obj.Cupom);
            Sql.Append("," + obj.Iss.ToString().Replace(",", "."));
            Sql.Append("," + obj.Sequencia);
            Sql.Append("," + obj.ID_Departamento);
            Sql.Append("," + obj.Qtde.ToString().Replace(",", "."));
            Sql.Append("," + obj.DescontoItem.ToString().Replace(",", "."));
            Sql.Append("," + obj.DescontoItemIndividual.ToString().Replace(",", "."));
            Sql.Append("," + obj.TotalItem.ToString().Replace(",", "."));
            Sql.Append("," + obj.ID_Vendedor);
            Sql.Append("," + obj.AcrescimoItem.ToString().Replace(",", "."));
            Sql.Append(",'" + obj.ComandaPedido + "'");
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.FlagRetaguarda));
            Sql.Append("," + obj.ItemCancelado);
            Sql.Append("," + Funcoes.ConvertBoolToBit(obj.ItemCanceladoReal));
            Sql.Append(")");

            //Executando o comando
            Conexao.executarSql(Sql.ToString());
        }
        catch (Exception err)
        {

            throw err;
        }

    }

    /// <summary>
    /// Metodo para atualizar todos os dados de um unico produto já existente
    /// </summary>
    public void AtualizarProdCup(CupomItemDAO obj)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Update CupomItens set ");

            Sql.Append("CodigoBarras='" + obj.CodigoBarras + "'");
            Sql.Append(",Descricao='" + obj.descricao + "'");
            Sql.Append(",ID_Departamento=" + obj.ID_Departamento);
            Sql.Append(",Preco=" + obj.Preco.ToString().Replace(",", "."));
            Sql.Append(",ICMS=" + obj.Icms.ToString().Replace(",", "."));
            Sql.Append(",PercentualImposto=" + obj.PercentualImposto.ToString().Replace(",", "."));
            Sql.Append(",UN='" + obj.UN + "'");
            Sql.Append(",Origem=" + obj.Origem);
            Sql.Append(",CST_ICMS='" + obj.CST_ICMS + "'");
            Sql.Append(",CFOP=" + obj.CFOP);
            Sql.Append(",NCM='" + obj.NCM + "'");
            Sql.Append(",Qtde_Tributaria=" + obj.Qtde_Tributaria.ToString().Replace(",", "."));
            Sql.Append(",Carga_Tributaria_Municipal=" + obj.Carga_Tributaria_Municipal.ToString().Replace(",", "."));
            Sql.Append(",Carga_Tributaria_Estadual=" + obj.Carga_Tributaria_Estadual.ToString().Replace(",", "."));
            Sql.Append(",Carga_Tributaria_Federal=" + obj.Carga_Tributaria_Federal.ToString().Replace(",", "."));
            Sql.Append(",CEST=" + obj.CEST);
            Sql.Append(",CST_PIS='" + obj.CST_PIS + "'");
            Sql.Append(",CST_Cofins='" + obj.CST_Cofins + "'");
            Sql.Append(",Aliquota_PIS=" + obj.Aliquota_PIS.ToString().Replace(",", "."));
            Sql.Append(",Aliquota_Cofins=" + obj.Aliquota_Cofins.ToString().Replace(",", "."));
            Sql.Append(",Cupom=" + obj.Cupom);
            Sql.Append(",Iss=" + obj.Iss.ToString().Replace(",", "."));

            Sql.Append(",Qtde=" + obj.Qtde.ToString().Replace(",", "."));
            Sql.Append(",DescontoItem=" + obj.DescontoItem.ToString().Replace(",", "."));
            Sql.Append(",DescontoItemIndividual=" + obj.DescontoItemIndividual.ToString().Replace(",", "."));

            Sql.Append(",TotalItem=" + obj.TotalItem.ToString().Replace(",", "."));
            Sql.Append(",ID_Vendedor=" + obj.ID_Vendedor);
            Sql.Append(",AcrescimoItem=" + obj.AcrescimoItem.ToString().Replace(",", "."));
            Sql.Append(",ComandaPedido='" + obj.ComandaPedido + "'");
            Sql.Append(",MotivoCancelamento='" + obj.MotivoCancelamento + "'");
            Sql.Append(",FlagRetaguarda=" + Funcoes.ConvertBoolToBit(obj.FlagRetaguarda));
            Sql.Append(",ItemCancelado=" + obj.ItemCancelado);
            Sql.Append(",ItemCanceladoReal=" + Funcoes.ConvertBoolToBit(obj.ItemCanceladoReal));
            Sql.Append(" where ID_Lcto=" + obj.ID_Lcto);
            Sql.Append(" and PLU='" + obj.PLU + "'");
            Sql.Append(" and Sequencia=" + obj.Sequencia);

            //Executando o comando
            Conexao.executarSql(Sql.ToString());
        }
        catch (Exception err)
        {

            throw err;
        }

    }

    public void CancelarItem(int Seq, int Lcto)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Update CupomItens set ");
            Sql.Append("ItemCanceladoReal= 1");
            Sql.Append(",ItemCancelado= 1");
            Sql.Append(" where ID_Lcto=" + Lcto);
            //Sql.Append(" and PLU='" + obj.PLU + "'");
            Sql.Append(" and Sequencia=" + Seq);

            //Executando o comando
            Conexao.executarSql(Sql.ToString());
        }
        catch (Exception err)
        {

            throw err;
        }

    }

    public void CancelarItens(int Lcto)
    {
        try
        {
            //Armazenando o comando em uma string
            StringBuilder Sql = new StringBuilder();
            Sql.Append("Update CupomItens set ");
            Sql.Append("ItemCancelado= 1");
            Sql.Append(" where ID_Lcto=" + Lcto);

            //Executando o comando
            Conexao.executarSql(Sql.ToString());
        }
        catch (Exception err)
        {

            throw err;
        }

    }

    public CupomItemDAO ConsultarProdItens(int IDLcto, int Seq)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append(" Select * from CupomItens where ID_Lcto= " + IDLcto);
            Sql.Append(" and Sequencia =" + Seq);


            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);

            CupomItemDAO objProd = new CupomItemDAO();
            //Verificando os resultado da busca
            if (rs.Read())
            {
                //Preenchendo Obj
                #region Produtos
                objProd.PLU = rs["PLU"].ToString();
                objProd.CodigoBarras = rs["CodigoBarras"].ToString();
                objProd.descricao = rs["descricao"].ToString();
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Preco = Funcoes.ConvertstrToDecimal(rs["Preco"].ToString());
                objProd.UN = rs["UN"].ToString();
                objProd.Origem = Funcoes.ConvertstrToInt(rs["Origem"].ToString());
                objProd.CST_ICMS = rs["CST_ICMS"].ToString();
                objProd.CFOP = Funcoes.ConvertstrToInt(rs["CFOP"].ToString());
                objProd.NCM = Funcoes.ConvertstrToDecimal(rs["NCM"].ToString());
                objProd.Qtde_Tributaria = Funcoes.ConvertstrToDecimal(rs["Qtde_Tributaria"].ToString());
                objProd.Carga_Tributaria_Municipal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Municipal"].ToString());
                objProd.Carga_Tributaria_Estadual = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Estadual"].ToString());
                objProd.Carga_Tributaria_Federal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Federal"].ToString());
                objProd.CEST = Funcoes.ConvertstrToInt(rs["CEST"].ToString());
                objProd.CST_PIS = rs["CST_PIS"].ToString();
                objProd.CST_Cofins = rs["CST_Cofins"].ToString();
                objProd.Aliquota_PIS = Funcoes.ConvertstrToDecimal(rs["Aliquota_PIS"].ToString());
                objProd.Aliquota_Cofins = Funcoes.ConvertstrToDecimal(rs["Aliquota_Cofins"].ToString());
                objProd.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());
                objProd.Cupom = Funcoes.ConvertstrToInt(rs["Cupom"].ToString());
                objProd.Iss = Funcoes.ConvertstrToInt(rs["Iss"].ToString());
                objProd.Sequencia = Funcoes.ConvertstrToInt(rs["Sequencia"].ToString());
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Qtde = Funcoes.ConvertstrToDecimal(rs["Qtde"].ToString());
                objProd.DescontoItem = Funcoes.ConvertstrToDecimal(rs["DescontoItem"].ToString());
                objProd.DescontoItemIndividual = Funcoes.ConvertstrToDecimal(rs["DescontoItemIndividual"].ToString());
                objProd.TotalItem = Funcoes.ConvertstrToDecimal(rs["TotalItem"].ToString());
                objProd.ID_Vendedor = Funcoes.ConvertstrToInt(rs["ID_Vendedor"].ToString());
                objProd.AcrescimoItem = Funcoes.ConvertstrToDecimal(rs["AcrescimoItem"].ToString());
                objProd.ComandaPedido = rs["ComandaPedido"].ToString();
                objProd.FlagRetaguarda = Funcoes.ConvertstrToBoolean(rs["FlagRetaguarda"].ToString());
                objProd.ItemCancelado = Funcoes.ConvertstrToInt(rs["ItemCancelado"].ToString());

                #endregion
            }

            return objProd;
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
    /// Metodo para buscar produtos no banco de dados que não estejam cancelados
    /// </summary>
    public List<CupomItemDAO> ConsultarProdItens(int IDLcto)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomItemDAO> ListaProd = new List<CupomItemDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append(" Select * from CupomItens where ID_Lcto= " + IDLcto);
            //Sql.Append(" and ItemCanceladoReal != 1");


            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);


            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomItemDAO objProd = new CupomItemDAO();
                //Preenchendo Obj
                #region Produtos
                objProd.PLU = rs["PLU"].ToString();
                objProd.CodigoBarras = rs["CodigoBarras"].ToString();
                objProd.descricao = rs["descricao"].ToString();
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Preco = Funcoes.ConvertstrToDecimal(rs["Preco"].ToString());
                objProd.UN = rs["UN"].ToString();
                objProd.Origem = Funcoes.ConvertstrToInt(rs["Origem"].ToString());
                objProd.CST_ICMS = rs["CST_ICMS"].ToString();
                objProd.CFOP = Funcoes.ConvertstrToInt(rs["CFOP"].ToString());
                objProd.NCM = Funcoes.ConvertstrToDecimal(rs["NCM"].ToString());
                objProd.Qtde_Tributaria = Funcoes.ConvertstrToDecimal(rs["Qtde_Tributaria"].ToString());
                objProd.Carga_Tributaria_Municipal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Municipal"].ToString());
                objProd.Carga_Tributaria_Estadual = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Estadual"].ToString());
                objProd.Carga_Tributaria_Federal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Federal"].ToString());
                objProd.CEST = Funcoes.ConvertstrToInt(rs["CEST"].ToString());
                objProd.CST_PIS = rs["CST_PIS"].ToString();
                objProd.CST_Cofins = rs["CST_Cofins"].ToString();
                objProd.Aliquota_PIS = Funcoes.ConvertstrToDecimal(rs["Aliquota_PIS"].ToString());
                objProd.Aliquota_Cofins = Funcoes.ConvertstrToDecimal(rs["Aliquota_Cofins"].ToString());
                objProd.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());
                objProd.Cupom = Funcoes.ConvertstrToInt(rs["Cupom"].ToString());
                objProd.Iss = Funcoes.ConvertstrToInt(rs["Iss"].ToString());
                objProd.Sequencia = Funcoes.ConvertstrToInt(rs["Sequencia"].ToString());
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Qtde = Funcoes.ConvertstrToDecimal(rs["Qtde"].ToString());
                objProd.DescontoItem = Funcoes.ConvertstrToDecimal(rs["DescontoItem"].ToString());
                objProd.DescontoItemIndividual = Funcoes.ConvertstrToDecimal(rs["DescontoItemIndividual"].ToString());
                objProd.TotalItem = Funcoes.ConvertstrToDecimal(rs["TotalItem"].ToString());
                objProd.ID_Vendedor = Funcoes.ConvertstrToInt(rs["ID_Vendedor"].ToString());
                objProd.AcrescimoItem = Funcoes.ConvertstrToDecimal(rs["AcrescimoItem"].ToString());
                objProd.ComandaPedido = rs["ComandaPedido"].ToString();
                objProd.FlagRetaguarda = Funcoes.ConvertstrToBoolean(rs["FlagRetaguarda"].ToString());
                objProd.ItemCancelado = Funcoes.ConvertstrToInt(rs["ItemCancelado"].ToString());
                objProd.ItemCanceladoReal = Funcoes.ConvertstrToBoolean(rs["ItemCanceladoReal"].ToString());
                #endregion
                ListaProd.Add(objProd);
            }

            return ListaProd;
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
    /// Metodo para buscar produtos no banco de dados
    /// </summary>
    public List<CupomItemDAO> ConsultarTodosProdItens(int IDLcto)
    {
        //Criando objetos
        SqlDataReader rs = null;
        try
        {
            List<CupomItemDAO> ListaProd = new List<CupomItemDAO>();
            StringBuilder Sql = new StringBuilder();

            //Armazenando o comando em uma string
            Sql.Append(" Select * from CupomItens where ID_Lcto= " + IDLcto);


            //Executando o comando
            rs = Conexao.consulta(Sql.ToString(), false);


            //Verificando os resultado da busca
            while (rs.Read())
            {
                CupomItemDAO objProd = new CupomItemDAO();
                //Preenchendo Obj
                #region Produtos
                objProd.PLU = rs["PLU"].ToString();
                objProd.CodigoBarras = rs["CodigoBarras"].ToString();
                objProd.descricao = rs["descricao"].ToString();
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Preco = Funcoes.ConvertstrToDecimal(rs["Preco"].ToString());
                objProd.UN = rs["UN"].ToString();
                objProd.Origem = Funcoes.ConvertstrToInt(rs["Origem"].ToString());
                objProd.CST_ICMS = rs["CST_ICMS"].ToString();
                objProd.CFOP = Funcoes.ConvertstrToInt(rs["CFOP"].ToString());
                objProd.NCM = Funcoes.ConvertstrToDecimal(rs["NCM"].ToString());
                objProd.Qtde_Tributaria = Funcoes.ConvertstrToDecimal(rs["Qtde_Tributaria"].ToString());
                objProd.Carga_Tributaria_Municipal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Municipal"].ToString());
                objProd.Carga_Tributaria_Estadual = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Estadual"].ToString());
                objProd.Carga_Tributaria_Federal = Funcoes.ConvertstrToDecimal(rs["Carga_Tributaria_Federal"].ToString());
                objProd.CEST = Funcoes.ConvertstrToDecimal(rs["CEST"].ToString());
                objProd.CST_PIS = rs["CST_PIS"].ToString();
                objProd.CST_Cofins = rs["CST_Cofins"].ToString();
                objProd.Aliquota_PIS = Funcoes.ConvertstrToDecimal(rs["Aliquota_PIS"].ToString());
                objProd.Aliquota_Cofins = Funcoes.ConvertstrToDecimal(rs["Aliquota_Cofins"].ToString());
                objProd.ID_Lcto = Funcoes.ConvertstrToInt(rs["ID_Lcto"].ToString());
                objProd.Cupom = Funcoes.ConvertstrToInt(rs["Cupom"].ToString());
                objProd.Iss = Funcoes.ConvertstrToInt(rs["Iss"].ToString());
                objProd.Sequencia = Funcoes.ConvertstrToInt(rs["Sequencia"].ToString());
                objProd.ID_Departamento = Funcoes.ConvertstrToInt(rs["ID_Departamento"].ToString());
                objProd.Qtde = Funcoes.ConvertstrToDecimal(rs["Qtde"].ToString());
                objProd.DescontoItem = Funcoes.ConvertstrToDecimal(rs["DescontoItem"].ToString());
                objProd.DescontoItemIndividual = Funcoes.ConvertstrToDecimal(rs["DescontoItemIndividual"].ToString());
                objProd.TotalItem = Funcoes.ConvertstrToDecimal(rs["TotalItem"].ToString());
                objProd.ID_Vendedor = Funcoes.ConvertstrToInt(rs["ID_Vendedor"].ToString());
                objProd.AcrescimoItem = Funcoes.ConvertstrToDecimal(rs["AcrescimoItem"].ToString());
                objProd.ComandaPedido = rs["ComandaPedido"].ToString();
                objProd.FlagRetaguarda = Funcoes.ConvertstrToBoolean(rs["FlagRetaguarda"].ToString());
                objProd.ItemCancelado = Funcoes.ConvertstrToInt(rs["ItemCancelado"].ToString());
                objProd.ItemCanceladoReal = Funcoes.ConvertstrToBoolean(rs["ItemCanceladoReal"].ToString());

                #endregion
                ListaProd.Add(objProd);
            }

            return ListaProd;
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

