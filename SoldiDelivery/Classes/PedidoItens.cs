using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class PedidoItens
    {
        public string filial { get; set; }
        public string pedido { get; set; }
        public string plu { get; set; }
        public Double qtde { get; set; }
        public Double embalagem { get; set; }
        public Double unitario { get; set; }
        public Double total { get; set; }
        public int id { get; set; }
        public string ean { get; set; }
        public int tipo { get; set; }
        public Double desconto { get; set; }
        public string descricao { get; set; }

        //DataTable para guardar Itens do Pedido
        public DataTable dtItens = new DataTable();
        public DataTable dtItensObs = new DataTable();

        //DataTable para guardar frações
        public DataTable dtItensFracoes = new DataTable();

        public PedidoItens()
        {
            NovoPedido();
            NovoItemObs();
        }

        public void NovoPedido()
        {
            dtItens.Columns.Add("Filial", typeof(String));
            dtItens.Columns.Add("Pedido", typeof(String));
            dtItens.Columns.Add("Plu", typeof(String));
            dtItens.Columns.Add("Qtde", typeof(Double));
            dtItens.Columns.Add("Embalagem", typeof(Int32));
            dtItens.Columns.Add("Unitario", typeof(Double));
            dtItens.Columns.Add("Total", typeof(Double));
            dtItens.Columns.Add("Id", typeof(Int32));
            dtItens.Columns.Add("Ean", typeof(String));
            dtItens.Columns.Add("Tipo", typeof(int));
            dtItens.Columns.Add("Desconto", typeof(Double));
            dtItens.Columns.Add("Descricao", typeof(String));
            dtItens.Columns.Add("DepartamentoFracao", typeof(String));

            dtItensFracoes.Columns.Add("Plu", typeof(String));
            dtItensFracoes.Columns.Add("Qtde", typeof(Double));
        }
        public void NovoItemObs()
        {
            dtItensObs.Columns.Add("Filial", typeof(String));
            dtItensObs.Columns.Add("Pedido", typeof(String));
            dtItensObs.Columns.Add("Plu", typeof(String));
            dtItensObs.Columns.Add("Id", typeof(int));
            dtItensObs.Columns.Add("Obs", typeof(String));
            dtItensObs.Columns.Add("Modificador", typeof(String));
            dtItensObs.Columns.Add("Producao", typeof(int));
            dtItensObs.Columns.Add("DataProducao", typeof(String));
            dtItensObs.Columns.Add("PLUAd", typeof(String));
            dtItensObs.Columns.Add("PLUAdQtde", typeof(Double));
            dtItensObs.Columns.Add("PLUAdPreco", typeof(Double));
        }

        public bool addItemTela2(string plu, double qtde, int embalagem, double unitario, double total, int id, string ean, int tipo, double desconto, string descricao, string DepartamentoFracao = "")
        {
            bool retornoFuncao;
            try
            {
                //Adiciona item ao DataTable
                DataRow row = dtItens.NewRow();
                row[0] = Program.ped.filial;
                row[1] = Program.ped.pedido.ToString();
                row[2] = plu.ToString();
                row[3] = Double.Parse(qtde.ToString());
                row[4] = embalagem;
                row[5] = unitario.ToString();
                row[6] = total.ToString();
                row[7] = id.ToString();
                row[8] = ean.ToString();
                row[9] = tipo.ToString();
                row[10] = desconto.ToString();
                row[11] = descricao.ToString();
                row[12] = DepartamentoFracao.ToString();
                dtItens.Rows.Add(row);
                retornoFuncao = true;
            }
            catch
            {
                retornoFuncao = false;
            }
            return retornoFuncao;
        }

        public bool addItemTela2Fracoes(string plu, double qtde)
        {
            bool retornoFuncao;
            try
            {
                //Adiciona item ao DataTable
                DataRow row = dtItensFracoes.NewRow();
                row[0] = plu.ToString();
                row[1] = Double.Parse(qtde.ToString());
                dtItensFracoes.Rows.Add(row);
                retornoFuncao = true;
            }
            catch
            {
                retornoFuncao = false;
            }
            return retornoFuncao;
        }


        public void addItem()
        {
            try
            {
                //Adiciona item ao DataTable
                DataRow row = dtItens.NewRow();
                row[0] = Program.filial.filial.ToString();
                row[1] = pedido.ToString();
                row[2] = plu.ToString();
                row[3] = Double.Parse(qtde.ToString());
                row[4] = embalagem.ToString();
                row[5] = unitario.ToString();
                row[6] = total.ToString();
                row[7] = id.ToString();
                row[8] = ean.ToString();
                row[9] = tipo.ToString();
                row[10] = desconto.ToString();
                row[11] = descricao.ToString();
                dtItens.Rows.Add(row);
            }
            catch
            {
            }
        }
        //Responsável em guardar as observações incluidas
        public void addItemObs(bool Altera, int ID, String Observacao, String Modificador, int Producao, String DataProducao, string PLUAD = "", double PLUADQtde = 0, double PLUADPreco = 0)
        {
            if (Altera)
            {
            }
            else
            {
                DataRow row = dtItensObs.NewRow();
                row[0] = Program.filial.filial.ToString();
                row[1] = Program.ped.pedido.ToString();
                row[2] = Program.pro.PLU.ToString();
                row[3] = ID;
                row[4] = Observacao;
                row[5] = Modificador;
                row[6] = Producao;
                row[7] = DataProducao;
                row[8] = PLUAD;
                row[9] = PLUADQtde;
                row[10] = PLUADPreco;
                dtItensObs.Rows.Add(row);
            }
        }

        public bool insert()
        {
            string sql = "";
            int nfor = 0;
            Spool spool = new Spool();
            try
            {
                //Inserindo os itens
                foreach (DataRow row in dtItens.Rows)
                {
                    sql = "sp_ins_Pedido_Itens ";
                    sql += "'" + row[0].ToString() + "', "; //Filial
                    sql += "'" + Program.ped.pedido.ToString() + "', "; //Pedido
                    sql += "'" + row[2].ToString() + "', "; //PLU
                    sql += row[3].ToString().Replace(",", ".") + ", "; //Qtde
                    sql += row[4].ToString().Replace(",", ".") + ", ";//Embalagem
                    sql += row[5].ToString().Replace(",", ".") + ", ";//Unitario
                    sql += row[6].ToString().Replace(",", ".") + ", ";//Total
                    sql += row[7].ToString().Replace(",", ".") + ", ";//ID
                    sql += "'" + row[8].ToString() + "', ";//EAN
                    sql += "1, "; // row[9].ToString().Replace(",", ".") + ", "; //Tipo
                    sql += row[10].ToString().Replace(",", ".") + ", "; //Desconto
                    sql += "'" + row[9].ToString().Replace(",", ".") + "'";
                    Conexao.executarSql(sql);

                    try
                    {
                        if (Global.ImpressoraRemota)
                        {
                            Produto prod = new Produto(row[2].ToString());
                            if (!spool.InsereSpool(row[2].ToString(), int.Parse(row[7].ToString()), prod.Descricao, Double.Parse(row[3].ToString())))
                            {
                                //voltar aqui para gravar log
                            }
                        }

                    }
                    catch (Exception err)
                    {
                        //voltar aqui para gravar log
                    }
                }
                //Inserindo as observações dos itens
                foreach (DataRow row in dtItensObs.Rows)
                {
                    sql = "INSERT INTO Pedido_Itens_obs (Filial, Pedido, Plu, ID, Obs, Mod, plu_item_adc) VALUES ('MATRIZ'";
                    sql += ", '" + Program.ped.pedido.ToString() + "'";
                    sql += ", '" + row[2].ToString() + "'";
                    sql += ", " + row[3].ToString();
                    sql += ", '" + row[4].ToString() + "'";
                    switch (row[5].ToString())
                    {
                        case "S":
                            sql += ", '3'";
                            break;
                        case "C":
                            sql += ", '2'";
                            break;
                        default:
                            sql += ", '1'";
                            break;
                    }
                    sql += ", '" + row[8].ToString() + "')";
                    Conexao.executarSql(sql);

                    //Insere na tabela pedido_itens as observações cobradas
                    if (!row[8].ToString().Equals(""))
                    {
                        sql = "sp_ins_Pedido_Itens ";
                        sql += "'" + row[0].ToString() + "', "; //Filial
                        sql += "'" + Program.ped.pedido.ToString() + "', "; //Pedido
                        sql += "'" + row[8].ToString() + "', "; //PLU
                        sql += row[9].ToString().Replace(",", ".") + ", "; //Qtde
                        sql += "1, ";//Embalagem
                        sql += row[10].ToString().Replace(",", ".") + ", ";//Unitario
                        sql += (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString().Replace(",", ".") + ", ";//Total
                        sql += row[3].ToString().Replace(",", ".") + ", ";//ID
                        sql += "'', ";//EAN
                        sql += "1, "; //Tipo
                        sql += "0,"; //Desconto
                        sql += row[9].ToString().Replace(",", ".");
                        Conexao.executarSql(sql);

                    }
                }
                //Libera impressão SPOOL
                if (Global.ImpressoraRemota)
                {
                    if (!spool.LiberarImpressao())
                    {
                        //voltar aqui para gravar log
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                Program.erro += "Pedido: " + Program.ped.pedido.ToString() + " - PedidoItens.cs => " + e.Message + "\n\r";
                return false;
            }

        }
        public bool CarregarItens(string strPedido)
        {
            bool Retorno;
            try
            {
                string sql = "";
                DataTable dtCarregarItens;
                sql = "SELECT Pedido_Itens.Filial, Pedido_Itens.Pedido";
                sql += ", Pedido_Itens.PLU";
                sql += ", Pedido_Itens.Qtde";
                sql += ", Pedido_Itens.Embalagem";
                sql += ", Pedido_Itens.Unitario";
                sql += ", Pedido_Itens.Total";
                sql += ", Pedido_Itens.ID";
                sql += ", Pedido_Itens.EAN";
                sql += ", Pedido_Itens.ID_Fracao AS Tipo";
                sql += ", Pedido_Itens.Desconto";
                sql += ", CASE WHEN CONVERT(INT, ISNULL(Pedido_Itens.ID_Fracao, 0)) > 99 THEN CASE";
                sql += " WHEN Pedido_Itens.Qtde BETWEEN 0.3300 AND 0.3339 THEN '1/3 '";
                sql += " WHEN Pedido_Itens.Qtde BETWEEN 0.2500 AND 0.2509 THEN '1/4 '";
                sql += " WHEN Pedido_Itens.Qtde BETWEEN 0.5000 AND 0.5009 THEN '1/2 '";
                sql += " ELSE '' END ELSE '' END +Mercadoria.Descricao AS Descricao";
                sql += ", CASE WHEN CONVERT(INT, ISNULL(Pedido_Itens.ID_Fracao, 0)) > 99 THEN d.Descricao_Departamento ELSE '' END AS DepartamentoFracao";
                sql += " FROM Pedido_Itens  INNER JOIN Mercadoria ON Pedido_Itens.PLU = Mercadoria.PLU";
                sql += " INNER JOIN Departamento d ON Mercadoria.Codigo_Departamento = d.Codigo_Departamento";
                sql += " WHERE Convert(bigint, Pedido_Itens.Pedido) = " + Program.ped.pedido;
                sql += " ORDER BY 8, 12";
                dtCarregarItens = Conexao.GetTable(sql, false);
                if (dtCarregarItens.Rows.Count > 0)
                {
                    for (int iRow = 0; iRow <dtCarregarItens.Rows.Count; iRow++)
                    {
                        dtItens.ImportRow(dtCarregarItens.Rows[iRow]);
                    }
                }

                //Carregar Observações
                sql = "SELECT ";
                sql += " o.Filial";
                sql += ", o.Pedido";
                sql += ", o.PLU";
                sql += ", o.ID";
                sql += ", o.Obs";
                sql += ", CASE WHEN Mod = 1 THEN 'C' ELSE 'S' END AS Modificador";
                sql += ", 0 AS Producao";
                sql += ", '' AS DataProducao";
                sql += ", '' AS PLUAD, 0 AS PLUADQtde, 0 AS PLUADPreco";
                sql += " FROM Pedido_Itens_Obs o";
                sql += " WHERE o.Pedido = " + Program.ped.pedido + " AND  ISNULL(plu_item_adc, '') = ''";
                dtCarregarItens = Conexao.GetTable(sql, false);
                if (dtCarregarItens.Rows.Count > 0)
                {
                    for (int iRow = 0; iRow < dtCarregarItens.Rows.Count; iRow++)
                    {
                        dtItensObs.ImportRow(dtCarregarItens.Rows[iRow]);
                    }
                }
                Retorno = true;
            }
            catch (Exception e)
            {
                Retorno = false;

            }
            return Retorno;
        }

        public bool salvar(SqlConnection conn, SqlTransaction tran)
        {
            try
            {
                string sql = "INSERT INTO Pedido_Itens (";
                sql += "filial, pedido, plu, qtde, embalagem, unitario, total, ean, id, tipo, desconto, codvendedor, nao_imprime, num_item) VALUES (";
                sql += "'" + filial + "'";
                sql += ", '" + pedido + "'";
                sql += ", '" + plu + "'";
                sql += ", " + qtde.ToString().Replace(",", ".");
                sql += ", 1";
                sql += ", " + unitario.ToString().Replace(",", ".");
                sql += ", " + total.ToString().Replace(",", ".");
                sql += ", ''";
                sql += ", " + id.ToString();
                sql += ", 1";
                sql += ", 0.00";
                sql += ", 998";
                sql += ", 0";
                sql += ", 0)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Transaction = tran;
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
