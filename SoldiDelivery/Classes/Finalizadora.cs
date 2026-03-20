using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class Finalizadora
    {
        public string Nro { get; set; }
        public string Nome { get; set; }
        public bool  Troco { get; set; }
        public bool Valida_Cliente { get; set; }
        public bool Checa_Limite { get; set; }

        //Data table
        public DataTable dtPgto = new DataTable();
        public DataTable dtFinalizadoras;

        public Finalizadora()
        {
            dtFinalizadoras = Conexao.GetTable("SELECT Nro_Finalizadora AS Nro, Finalizadora AS Nome, Troco, ISNULL(Valida_Cliente, 0) AS Valida_Cliente,  ISNULL(Checa_Limite, 0) AS Checa_Limite FROM Finalizadora ", false);
        }

        public bool FinalizadoraDAO(int intNro) //Metodo para pesquisar o codigo do cliente
        {
            try
            {
                String sql = "SELECT Nro_Finalizadora AS Nro, Finalizadora AS Nome, Troco, ISNULL(Valida_Cliente, 0) AS Valida_Cliente, ";
                sql += " ISNULL(Checa_Limite, 0) AS Checa_Limite";
                sql += " FROM Finalizadora WHERE Nro_Finalizadora = " + intNro.ToString();

                DataTable rs = Conexao.GetTable(sql, false);
                if (int.Parse(rs.Rows[0][0].ToString()) > 0)
                {
                    CarregaDados(rs);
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

        private void CarregaDados(DataTable  rsFin)
        {
            Nro = rsFin.Rows[0][0].ToString();
            Nome = rsFin.Rows[0][1].ToString().Trim();
            Troco = (rsFin.Rows[0][2].ToString().Trim().Equals("SIM")) ? true : false;
            Valida_Cliente = (rsFin.Rows[0][3].ToString().Trim().Equals("1")) ? true : false;
            Checa_Limite = (rsFin.Rows[0][4].ToString().Trim().Equals("1")) ? true : false;
        }
    }
}
