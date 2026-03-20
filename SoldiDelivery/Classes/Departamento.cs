using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class Departamento
    {
        public string[,] arrDepartamentos;
        DataTable dtDepatamento = new DataTable();

        public Departamento()
        {
            int intLinha = 0;
            string sql = "";
            if (Global.DepartamentosTabelaGrafica)
            {
                sql = "SELECT DISTINCT Codigo_Departamento, Descricao, ISNULL(fracionamento, 0) as Fracionamento ";
                sql += " FROM Soldi_Gusto_CE_Departamento WHERE isnull(Dep_Ativa_CE, 0) = 1";
                sql += " ORDER BY 2";
            }
            else
            {
                sql = "sp_m_Grupo 'MATRIZ'";
            }
            dtDepatamento = Conexao.GetTable(sql, false);
            //string[,] 
            arrDepartamentos = new string[dtDepatamento.Rows.Count, 3];

            foreach (DataRow row in dtDepatamento.Rows)
            {
                arrDepartamentos[intLinha, 0]  = row[0].ToString();
                arrDepartamentos[intLinha, 1] = row[1].ToString();
                arrDepartamentos[intLinha, 2] = row[2].ToString();
                intLinha++;
            }
        }
    }
}
