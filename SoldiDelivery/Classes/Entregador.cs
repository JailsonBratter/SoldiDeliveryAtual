using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class Entregador
    {
        public string nome { get; set; }
        public DataTable rs;

        public Entregador()
        {
            EntregadorDAO();
        }

        public bool EntregadorDAO() //Metodo para preencher o DATATABLE
        {
            try
            {
                rs = new DataTable();
                String sql = "SELECT DISTINCT Nome FROM Funcionario WHERE Funcao = 'ENTREGADOR' ORDER BY 1";
                rs = Conexao.GetTable(sql, false);
                if (rs.Rows.Count  > 0)
                {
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
    }
}
