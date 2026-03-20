using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    public class Caixa
    {
        public int ID_Movimento { get; set; }
        private int Status = 0;
        public int caixa = 0;

        public string CNPJ_Bratter = "02475292000144";
        public string SATAssinatura = "";
        public string SATSerie = "";
        public int SATFabricante = 0;
        public string SATCodigoAtivacao = "";

        public Caixa()
        {

        }
        
        public void CarregaCaixa(int Numero)
        {
            try
            {
                SqlDataReader dr;
                string sql = "SELECT * FROM Controle_Filial_PDV WHERE Caixa = " + Numero.ToString();
                dr = Conexao.consulta(sql, false);
                if (dr.Read())
                {
                    this.CNPJ_Bratter = "02475292000144";
                    this.SATAssinatura = dr["Assinatura"].ToString();
                    this.SATCodigoAtivacao = dr["CodigoAtivacao"].ToString();
                    //this.
                }
            }
            catch (Exception err)
            {

            }
        }

        public int status 
        { 
            get
            {
                return Status;
            }
            set
            {
                Status = value;
            }
       }
        //Efetua inclusão de movimento no dia do caixa.
        public bool AbreDia(int Operador, DateTime dtmMovimento, double fundo)
        {
            try
            {
                string sql ="";
                sql = "INSERT INTO Pedido_Caixa (Filial, Operador, Data_Operacao, Status, Hora_Abertura, Fundo_Troco) VALUES ('MATRIZ', ";
                sql += Operador.ToString() + ", ";
                sql += "'" + DateTime.Today.ToString("yyyy-MM-dd") + "', ";
                sql += "1, ";
                sql += "'" + DateTime.Now.Hour.ToString().PadLeft(2,'0') + ":" + DateTime.Now.Minute.ToString().PadLeft(2, '0') + "', ";
                sql += fundo.ToString().Replace(',', '.') + ")";
                Conexao.executarSql(sql);
                status = 1;
                return true;
            }
            catch
            {
                return false;
            }
        }
        //Adiciona fundo de troco
        public bool Fundo_Troco(int Operador, double dblFundo_Troco)
        {
            try
            {
                string sql = "";
                sql = "UPDATE Pedido_Caixa SET Fundo_Troco = Fundo_Troco + " + dblFundo_Troco.ToString().Replace(',', '.') + " WHERE ";
                sql += "Operador = " + Operador.ToString() + " ";
                sql += " AND Data_Operacao = '" + DateTime.Today.ToString("yyyy-MM-dd") + "' ";
                sql += " AND Status = 1";
                Conexao.executarSql(sql);
                return true;
            }
            catch
            {
                return false;
            }
        }
        //Adiciona Reforco
        public bool Reforco(int Operador, double dblReforco)
        {
            try
            {
                string sql = "";
                sql = "UPDATE Pedido_Caixa SET Reforco = Reforco + " + dblReforco.ToString().Replace(',', '.') + " WHERE ";
                sql += "Operador = " + Operador.ToString() + " ";
                sql += " AND Data_Operacao = '" + DateTime.Today.ToString("yyyy-MM-dd") + "' ";
                sql += " AND Status = 1";
                Conexao.executarSql(sql);
                return true;
            }
            catch
            {
                return false;
            }
        }
        //Checa se o caixa do pedido está aberto
        public bool Aberto(int Operador)
        {
            try
            {
                string sql = "";
                sql = "SELECT Pedido_Caixa.Status, Pedido_Caixa.ID_Movimento FROM Pedido_Caixa WHERE ";
                sql += "Operador = " + Operador.ToString() ;
                sql += " AND Data_Operacao = '" + DateTime.Today.ToString("yyyy-MM-dd") + "' ";
                sql += " AND Status = 1";
                SqlDataReader rs = Conexao.consulta(sql, false);
                if (rs.Read())
                {
                    if (rs["Status"].ToString() == "1")
                    {
                        ID_Movimento = int.Parse(rs["ID_Movimento"].ToString());
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
