using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using SoldiDelivery.dao;
using SoldiDelivery.Code;

namespace SoldiDelivery.Classes
{
    class Comanda
    {
        public int numeroComanda { get; set; }
        private string sql = "";
        private DataTable dt;
        
        //Checa se comanda está bloqueada
        public int F_Status(string Comanda)
        {
            int retorno = 99;
            try
            {
                sql = "SELECT Status FROM Comanda_Controle WHERE Comanda = " + Comanda;
                dt = Conexao.GetTable(sql, false);
                if (dt.Rows.Count > 0)
                {
                    retorno = int.Parse(dt.Rows[0][0].ToString());
                }
            }
            catch
            {
                retorno = 99;
            }
            return retorno;
        }

        //Checa se comanda está habilitada para lançamento.
        public bool F_Comanda(string strNumeroComanda)
        {
            bool bolRetorno = false;
            try
            {
                if (strNumeroComanda.Trim().Length > 0)
                {
                    sql = "EXECUTE sp_m_comanda " + strNumeroComanda + ", 'MATRIZ'";
                    Conexao.executarSql(sql);
                    bolRetorno = true;
                }
            }
            catch
            {
                bolRetorno = false;
            }
            return bolRetorno;
        }

        //Insere itens na comanda
        public bool F_InsereItensComanda(string lngComanda, string strFilial, string strPLU, double dblQuantidade, double dblPrecoUnit, int intTerminal)
        {
            string sql = "";
            try
            {
                sql = "EXEC sp_m_insere_item_comanda_ce ";
                sql += lngComanda.ToString() + ", ";
                sql += "'" + strFilial + "', ";
                sql += "'" + strPLU + "', ";
                sql += "'" + Program.user.nome + "', ";
                sql += "'" + DateTime.Now.ToString("yyyy-MM-dd HH:MM:ss") + "', ";
                sql += "0, ";
                sql += Funcoes.FormatSQL(dblQuantidade) + ", ";
                sql += Funcoes.FormatSQL(dblPrecoUnit) + ", ";
                sql += Funcoes.FormatSQL(dblQuantidade * dblPrecoUnit) + ", ";
                sql += "0, ";
                sql += "'" + DateTime.Now.ToString("yyyyMMdd") + "',";
                sql += " 1"; //lOJA
                sql += ", 1"; //Transferência
                sql += ", ''"; //IDSeq
                Conexao.executarSql(sql);
                return true;
            }
            catch
            {
                return false;
            }
        }
        //Confirma lançamento
        public bool F_Confirma(int numeroComanda)
        {
            string sql1, sql2 = "";
            sql1 = "sp_m_comanda_finaliza " + numeroComanda.ToString() + ", 'MATRIZ'";
            sql2 = "sp_m_comanda_finaliza_ok " + numeroComanda.ToString() + ", 'MATRIZ'";
            try
            {
                Conexao.executarSql(sql1);
                Conexao.executarSql(sql2);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool F_TransferenciaParaComanda(string comandaNumero)
        {
            bool comandaValidada = false;

            switch (F_Status(comandaNumero.ToString()))
            {
                case 0:
                case 2:
                    if (F_Comanda(comandaNumero.ToString()))
                    {
                        comandaValidada = true;
                    }
                    else
                    {
                        comandaValidada = false;
                    }
                    break;
                case 99:
                    comandaValidada = false;
                    break;

            }
            if (comandaValidada)
            {
                try
                {
                    foreach (DataRow row in Program.ped.PedidoItens.dtItens.Rows)
                    {
                        if (!F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", row[2].ToString(), double.Parse(row[3].ToString()), double.Parse(row[5].ToString()), 97))
                        {
                            //MessageBox.Show("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                            Funcoes.GravarLog("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                        }
                    }
                    //Rotina para inclusão da tx de entrega
                    if (Program.ped.txentrega > 0)
                    {

                        if (!F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", Global.PLUTaxaEntrega, 1, Funcoes.strToDouble(Program.ped.txentrega.ToString() ), 97))
                        {
                            Funcoes.GravarLog("Erro ao tentar transferir o produto: " + Global.PLUTaxaEntrega + " - TAXA DE ENTREGA");
                        }
                    }

                    F_Confirma(int.Parse(comandaNumero));
                    return true;
                }
                catch (Exception er)
                {
                    return false;
                }
            }
            else
            {
               return true;
            }

        }

    }
}

