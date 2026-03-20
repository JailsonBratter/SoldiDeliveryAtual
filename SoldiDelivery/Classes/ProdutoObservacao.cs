using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class ProdutoObservacao
    {
        public DataTable drObs = null;
        public ProdutoObservacao(string codigo)
        {
            string sql = "";
            sql = "SELECT mo.Obs, ISNULL(mo.PLU_Item_Adc, '') AS PLUAd, ISNULL((SELECT TOP 1 m.Preco FROM Mercadoria_Loja m WHERE m.PLU = mo.PLU_Item_Adc), 0) AS PrecoAd, ";
            sql += " CONVERT(DateTime, ISNULL(mo.IndisponivelAte, '1900-01-01 00:00:00.000')) AS IndisponivelAte";
            sql += " FROM Mercadoria_Obs mo WHERE mo.PLU = '" + codigo.Trim() + "' AND ISNULL(mo.Obrigatorio, 0) = 0";
            drObs = Conexao.GetTable(sql, false);
        }
    }
}
