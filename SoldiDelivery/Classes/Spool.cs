using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.Code;
using SoldiDelivery.dao;
using SoldiDelivery;

public class Spool
{
    int numeroPedido = 0;
    string sql = "";
    public Spool()
    {

    }
    public bool InsereSpool(string PLU, int ID, string Descricao, double Qtde)
    {
        bool Retorno;
        try
        {
            sql = "INSERT INTO Spool (";
            sql += "Filial";
            sql += ", ID";
            sql += ", Comanda";
            sql += ", Data";
            sql += ", PLU";
            sql += ", Descricao";
            sql += ", Qtde";
            sql += ", IMP";
            sql += ", Loc";
            sql += ", Vendedor";
            sql += ", Obs";
            sql += ", ID_M";
            sql += ", Delivery";
            sql += ", Loja";
            sql += ") VALUES (";
            sql += "'MATRIZ'";
            sql += ", " + idSpool().ToString();
            sql += ", " + Program.ped.pedido.ToString();
            sql += ", '" + DateTime.Now.ToString("yyyy-MM-dd") + "'";
            sql += ", '" + PLU + "'";
            sql += ", '" + Descricao + "'";
            sql += ", " + Qtde.ToString().Replace(",", ".");
            sql += ", 1, 1, '" + Program.user.nome + "', NULL";
            sql += ", " + ID.ToString();
            sql += ", 1";
            sql += ", 1";
            sql += ")";
            Conexao.executarSql(sql);
            Retorno = true;
        }
        catch
        {
            Retorno = false;
        }
        return Retorno;
    }
    public bool LiberarImpressao()
    {
        bool Retorno;
        try
        {
            string sql = "";
            sql = "UPDATE SPOOL SET IMP = 0 WHERE COMANDA = " + Program.ped.pedido + " AND Spool.Delivery = 1 AND";
            sql += " Imp = 1 AND CONVERT(VARCHAR, Spool.DATA, 112) = CONVERT(VARCHAR, GETDATE(), 112)";
            Conexao.executarSql(sql);

            Retorno = true;
        }
        catch
        {
            Retorno = false;
        }

        return Retorno;
    }
    private int idSpool()
    {
        int idSpool = Funcoes.ConvertstrToInt(Conexao.retornaUmValor("SELECT ISNULL(MAX(ID), 0) + 1 as idSpool FROM Spool"));
        return idSpool;
    }
}
