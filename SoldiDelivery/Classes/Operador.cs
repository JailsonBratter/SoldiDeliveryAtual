using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    public class Operador
    {
        public string nome { get; set; }
        public int codigo { get; set; }
        public int nivel { get; set; }
        public DataTable dtOperadores;

        public Operador()
        {
            Operadores();
        }
        public void Operadores()
        {
            dtOperadores = Conexao.GetTable("SELECT ID_Operador, Nome FROM Operadores WHERE ISNULL(OpCaixa, 0) = 1 AND ISNULL(Inativo, 0) = 0 ORDER BY 2", false);
        }
        public Operador(string strSenha, bool soAutentica = false)
        {
            try
            {

                string sql = "select ID_Operador, Nome, Nivel = ISNULL(ID_NivelAcesso, 0)  FROM Operadores WHERE";
                sql += (soAutentica ? "" : " ISNULL(OpCaixa, 0) = 1") + " AND ISNULL(Inativo, 0) = 0 AND senha = '" + strSenha + "'";
                SqlDataReader rs = Conexao.consulta(sql, false);
                if (rs.Read())
                {
                    this.nome = rs["nome"].ToString();
                    this.codigo = int.Parse(rs["ID_Operador"].ToString());
                    this.nivel = int.Parse(rs["Nivel"].ToString());
                }
            }
            catch
            {
                return;
            }

        }

        public Operador(string strNome, string strSenha, bool soAutentica = false)
        {
            try
            {

                string sql = "select ID_Operador, Nome, Nivel = ISNULL(ID_NivelAcesso, 0)  FROM Operadores WHERE ";
                sql += (soAutentica ? "" : "ISNULL(OpCaixa, 0) = 1 AND ") + " ISNULL(Inativo, 0) = 0 ";
                sql += " AND Nome = '" + strNome + "' AND senha = '" + strSenha + "'";
                SqlDataReader rs = Conexao.consulta(sql, false);
                if (rs.Read())
                {
                    this.nome = rs["nome"].ToString();
                    this.codigo = int.Parse(rs["ID_Operador"].ToString());
                    this.nivel = int.Parse(rs["Nivel"].ToString());
                }
            }
            catch
            {
                return;
            }

        }


        public bool  OperadorCons(string strCodigo, string strSenha, bool soAutentica = false)
        {
            try
            {

                string sql = "select ID_Operador, Nome, Nivel = ISNULL(ID_NivelAcesso, 0)  FROM Operadores WHERE ";
                sql += (soAutentica ? "" : " ISNULL(OpCaixa, 0) = 1") + " AND ISNULL(Inativo, 0) = 0 AND Nome = '" + strCodigo + "'";
                sql += " AND senha = '" + strSenha + "'"; 
                SqlDataReader rs = Conexao.consulta(sql, false);
                if (rs.Read())
                {
                    this.nome = rs["nome"].ToString();
                    this.codigo = int.Parse(rs["ID_Operador"].ToString());
                    this.nivel = int.Parse(rs["Nivel"].ToString());
                    return true;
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

        public void CarregarDados(SqlDataReader rs)
        {
            if (rs.Read())
            {
                this.nome = rs["nome"].ToString();
                this.codigo = int.Parse(rs["ID_Operador"].ToString());
                this.nivel = int.Parse(rs["Nivel"].ToString());
            }
        }
    }
}
