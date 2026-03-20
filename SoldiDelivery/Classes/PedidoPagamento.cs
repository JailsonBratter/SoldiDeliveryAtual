using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class PedidoPagamento
    {
        public string filial { get; set; }
        public DateTime vencimento { get; set; }
        public string pedido { get; set; }
        public string cliente_fornecec { get; set; }
        public int tipo { get; set; }
        public string tipo_pagamento { get; set; }
        public Double valor { get; set; }
        public Double troco { get; set; }
        //Exclusivo para cheques
        public DateTime emissao { get; set; }
        public DateTime deposito { get; set; }
        public string banco { get; set; }
        public string agencia { get; set; }
        public string numero { get; set; }
        public string documento { get; set; }
        public string finalizadora { get; set; }

        //Array para guardar Itens do Pedido
        public DataTable dtPgto = new DataTable();
        public DataTable dtCheque = new DataTable();

        public PedidoPagamento()
        {
            NovoPagamento();
        }

        public void NovoPagamento()
        {
            dtPgto.Columns.Add("Valor", typeof(Double));
            dtPgto.Columns.Add("Tipo_Pagamento", typeof(String));
            dtPgto.Columns.Add("Tipo", typeof(Int32));
            dtPgto.Columns.Add("Cliente_Fornecedor", typeof(String));
            dtPgto.Columns.Add("Pedido", typeof(String));
            dtPgto.Columns.Add("Filial", typeof(String));
            dtPgto.Columns.Add("Vencimento", typeof(DateTime));
            dtPgto.Columns.Add("Troco", typeof(Double));
            dtPgto.Columns.Add("Ordem", typeof(Int32));
            dtPgto.Columns.Add("Finalizadora", typeof(Int32));

            //Codigo_Cliente, Emissao, Deposito, Banco, Agencia, Numero, Documento, Total

            dtCheque.Columns.Add("Codigo_Cliente", typeof(String));
            dtCheque.Columns.Add("Emissao", typeof(DateTime));
            dtCheque.Columns.Add("Deposito", typeof(DateTime));
            dtCheque.Columns.Add("Banco", typeof(String));
            dtCheque.Columns.Add("Agencia", typeof(String));
            dtCheque.Columns.Add("Numero", typeof(String));
            dtCheque.Columns.Add("Documento", typeof(String));
            dtCheque.Columns.Add("Total", typeof(Double));
        }
        public void addItem()
        {
            //Adiciona item ao DataTable
            DataRow row = dtPgto.NewRow();
            row[0] = valor.ToString();
            row[1] = tipo_pagamento.ToString();
            row[2] = tipo.ToString();
            row[3] = cliente_fornecec.ToString();
            row[4] = pedido.ToString();
            row[5] = Program.filial.filial.ToString();
            row[6] = vencimento.ToString("yyyy-MM-dd");
            row[7] = troco.ToString();
            row[8] = dtPgto.Rows.Count + 1;
            row[9] = finalizadora.ToString();
            dtPgto.Rows.Add(row);
            if (tipo_pagamento.ToString().IndexOf("HEQUE") > 0)
            {
                //Adiciona Cheque ao DataTable
                //DataRow rowCH = dtCheque.NewRow();
                //rowCH[0] = cliente_fornecec.ToString();
                //rowCH[1] = emissao.ToString("yyyy-MM-dd");
                //rowCH[2] = deposito.ToString("yyyy-MM-dd");
                //rowCH[3] = banco.ToString();
                //rowCH[4] = agencia.ToString();
                //rowCH[5] = numero.ToString();
                //rowCH[6] = "";
                //rowCH[7] = valor.ToString();
                //dtCheque.Rows.Add(rowCH);
            }
        }

        public bool insert()
        {
            string sql = "";
            try
            {
                for (int i = 0; i < dtPgto.Rows.Count; i++)
                {
                    sql = "sp_ins_Pedido_Pagamento ";
                    //sql += "'" + dtPgto.Rows[i][6].ToString("yyyy-MM-dd") + "', "; //Vencimento
                    sql += "'" + DateTime.Now.ToString("yyyy-MM-dd") + "', "; //Vencimento
                    sql += "'" + dtPgto.Rows[i][5].ToString() + "', "; //Filial
                    sql += dtPgto.Rows[i][4].ToString() + ", "; //Pedido
                    sql += "'" + dtPgto.Rows[i][3].ToString() + "', "; //Cliente_Fornecedor
                    sql += " 1, ";//Tipo
                    sql += "'" + dtPgto.Rows[i][1].ToString() + "', ";//Tipo_Pagamento
                    sql += dtPgto.Rows[i][0].ToString().Replace(",", ".") + ", ";//Valor
                    sql += dtPgto.Rows[i][7].ToString().Replace(",", ".") + ", ";//Troco
                    sql += dtPgto.Rows[i][8].ToString() + ", ";
                    sql += dtPgto.Rows[i][9].ToString();
                    Conexao.executarSql(sql);
                }
                return true;
            }
            catch
            {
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
                sql = "SELECT";
                sql += " Pedido_Pagamento.Valor";
                sql += ", Pedido_Pagamento.Tipo_Pagamento";
                sql += ", Pedido_Pagamento.Tipo";
                sql += ", Pedido_Pagamento.Cliente_Fornec";
                sql += ", Pedido_Pagamento.Pedido";
                sql += ", Pedido_Pagamento.Filial";
                sql += ", Pedido_Pagamento.Vencimento";
                sql += ", Pedido_Pagamento.Troco";
                sql += ", Pedido_Pagamento.Ordem";
                sql += ", Pedido_Pagamento.Finalizadora";
                sql += " FROM Pedido_Pagamento";
                sql += " WHERE Convert(bigint, Pedido_Pagamento.Pedido) = " + Program.ped.pedido;
                sql += " ORDER BY 9";
                dtCarregarItens = Conexao.GetTable(sql, false);
                if (dtCarregarItens.Rows.Count > 0)
                {
                    for (int iRow = 0; iRow < dtCarregarItens.Rows.Count; iRow++)
                    {
                        dtPgto.ImportRow(dtCarregarItens.Rows[iRow]);
                    }
                }

                Retorno = true;
            }
            catch
            {
                Retorno = false;

            }
            return Retorno;
        }
        public bool InsereFinanceiro(string strPedido, int Operador)
        {
            string sqlFin = "";
            DataTable dtFin = new DataTable();
            dtFin = Conexao.GetTable("SELECT Pedido_Pagamento.* FROM Pedido_Pagamento WHERE Convert(BIGINT, Pedido_Pagamento.Pedido) = " + strPedido, false);
            if (dtFin.Rows.Count > 0)
            {
                foreach (DataRow row in dtFin.Rows)
                {
                    //Inserindo no Contas a Receber
                    sqlFin = "sp_PRC_ins_Conta_a_Receber_Delivery ";
                    sqlFin += "'" + row[2].ToString() + "-PD', "; //Documento
                    sqlFin += "'" + row[3].ToString() + "', "; //Codigo Cliente
                    sqlFin += "'MATRIZ', "; //Filial
                    sqlFin += (Double.Parse(row[6].ToString()) - Double.Parse(row[8].ToString())).ToString().Replace(',', '.') + ", "; //Valor
                    sqlFin += "0, "; //Desconto
                    sqlFin += "'" + DateTime.Today.ToString("yyyy-MM-dd") + "', "; //Emissão
                    sqlFin += "NULL, NULL, NULL, NULL, "; //Cheque + Agencia + Banco + Conta
                    sqlFin += Operador.ToString() + ", 99, "; //Operador + PDV
                    sqlFin += row[9].ToString() + ", "; //Codigo da Finalizadora
                    sqlFin += "NULL"; //Rede do Cartão
                    Conexao.executarSql(sqlFin);

                    if (row[5].ToString() == "CADERNETA")
                    {
                        //Insere na Caderneta
                        sqlFin = "INSERT INTO CADERNETA ";
                        sqlFin += "(CODIGO_CLIENTE, EMISSAO_CADERNETA, TIPO, DOCUMENTO_CADERNETA, HISTORICO_CADERNETA, TOTAL_CADERNETA, CAIXA_CADERNETA, LANCAMENTO, FILIAL) VALUES (";
                        sqlFin += "'" + row[3].ToString() + "', "; //Codigo Cliente
                        sqlFin += "'" + DateTime.Today.ToString("yyyy-MM-dd") + "', "; //Emissão
                        sqlFin += "'DEBITO', ";
                        sqlFin += "'" + row[2].ToString() +"', "; //Cupom
                        sqlFin += "'Pedido Delivery Nro:" + row[2].ToString() + "', "; //Historico Caderneta
                        sqlFin += (Double.Parse(row[6].ToString()) - Double.Parse(row[8].ToString())).ToString().Replace(',', '.') + ", "; //Valor
                        sqlFin += "99, "; //pdv
                        sqlFin += "'" + row[2].ToString() + "-99', "; //Documento + Caixa
                        sqlFin += "'MATRIZ')"; //Filial
                        Conexao.executarSql(sqlFin); 
                    }
                    //Inserindo na LISTA FINALIZADORA
                    /*
                    sqlFin = "sp_Prc_Ins_Lista_Finalizadora ";
                    sqlFin += "'" + row[2].ToString() + "-PD', "; //Documento
                    sqlFin += "'" + row[3].ToString() + "', "; //Codigo Cliente
                    sqlFin += "'MATRIZ', "; //Filial
                    sqlFin += (Double.Parse(row[6].ToString()) - Double.Parse(row[8].ToString())).ToString().Replace(',', '.') + ", "; //Valor
                    sqlFin += "'" + DateTime.Today.ToString("yyyy-MM-dd") + "', "; //Emissão
                    sqlFin += "99, "; //PDV
                    sqlFin += row[9].ToString() + ", "; //Codigo da Finalizadora
                    sqlFin += "'0', '9999999999999999', "; //Documento Emitido + Documento Emitido Cartão 
                    sqlFin += "'" + row[2].ToString() + "', "; //Cupom (neste caso, numero do pedido)
                    sqlFin += "'99', "; //Operador
                    sqlFin += "'0', 0, 1, "; //Autorização + Numero de Parcelas + Parcela
                    sqlFin += "'" + DateTime.Parse(row[0].ToString()).ToString("yyyy-MM-dd") + "', "; //Valor
                    sqlFin += "'" + row[5].ToString() + "', "; //ID da Finalizadora
                    sqlFin += (Double.Parse(row[6].ToString()) - Double.Parse(row[8].ToString())).ToString().Replace(',', '.') + ", "; //Valor Total
                    sqlFin += "NULL, NULL, NULL, NULL, NULL, NULL, 1" + ", "; //Taxa + Cheque + Agencia + Banco + Conta + Detalhe + Status
                    sqlFin += row[8].ToString().Replace(',', '.'); //Troco
                    Conexao.executarSql(sqlFin);
                     */
                }
                return true;
            }
            else
            {
                return false;
            }

        }
    }
}
