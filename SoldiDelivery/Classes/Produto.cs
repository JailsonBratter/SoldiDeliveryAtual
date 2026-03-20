using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using SoldiDelivery.dao;
using SoldiDelivery.Code;
using System.Data;

namespace SoldiDelivery.Classes
{
    class Produto
    {
        //Atributos
        public string PLU { get; set; }
        public string EAN { get; set; }
        public string Descricao { get; set; }
        public Double PrecoUnitario { get; set; }
        public bool Pesado { get; set; }
        public String Departamento { get; set; }

        public string Tipo { get; set; }
        public int ID { get; set; }
        public int ObsObrigatorio { get; set; }

        public ProdutoObservacao Obs = null;

        //Propriedade fiscais
        public int NCM { get; set; }
        public int Origem { get; set; }
        public string CSTICMS { get; set; }
        public string CSTPIS { get; set; }
        public string CEST { get; set; }

        public decimal AliquotaICMS { get; set; }
        public decimal AliquotaPIS { get; set; }
        public decimal AliquotaCOFINS { get; set; }
        public decimal PercentualImposto { get; set; }
        public int CFOP { get; set; }

        public Produto()
        {

        }

        public Produto(string codigo)
        {
            string sql = "";
            sql = "SELECT TOP 1 Mercadoria.PLU, ISNULL(EAN, '') AS EAN, Mercadoria.Descricao, ";
            sql += " CASE ";
            sql += " WHEN ISNULL(pt.Preco, 0) > 0 THEN pt.Preco ";
            sql += " WHEN ISNULL(mercadoria.preco_referencia, 0) > 0 THEN mercadoria.preco_referencia ELSE ";
            sql += " CASE WHEN mercadoria.data_inicio <= getdate() AND mercadoria.data_fim >= getdate() AND mercadoria.preco_promocao > 0 THEN mercadoria.preco_promocao ELSE mercadoria.preco END";
            sql += " END AS Preco,";
            sql += " Mercadoria.Peso_Variavel, Departamento.Descricao_Departamento, ";

            sql += " ISNULL(Mercadoria.CF, '') AS NCM,";
            sql += " ISNULL(Mercadoria.Origem, 0) AS Origem,";
            sql += " Tributacao.Indice_ST AS CST_ICMS, ";
            sql += " Tributacao.Saida_ICMS As AliqICMS,";
            sql += " ISNULL(Mercadoria.CST_Saida, '01') AS CST_PISCOFINS, ";
            sql += " ISNULL(Mercadoria.PIS_Perc_Saida, 0) AS AliqPIS,";
            sql += " ISNULL(Mercadoria.COFINS_Perc_Saida, 0) AS AliqCOFINS,";
            sql += " ISNULL(CEST, '') AS CEST,";
            sql += " PercentualImposto = ISNULL((SELECT Aliquota_Imposto FROM Imposto_Nota WHERE Imposto_Nota.NCM = CONVERT(NUMERIC(10), Mercadoria.CF) ), 0)";

            sql += " FROM Mercadoria ";
            sql += " INNER JOIN Mercadoria_Loja ON Mercadoria.PLU = Mercadoria_Loja.PLU";
            sql += " INNER JOIN Departamento ON Mercadoria.Codigo_Departamento = Departamento.Codigo_Departamento";
            sql += " INNER JOIN Tributacao ON Mercadoria.Codigo_Tributacao = Tributacao.Codigo_Tributacao";
            sql += " LEFT OUTER JOIN EAN ON EAN.PLU = Mercadoria.PLU";
            sql += " LEFT OUTER JOIN Preco_Mercadoria pt ON pt.PLU = Mercadoria.PLU AND pt.Codigo_Tabela = '" + Program.cli.Tabela + "'";
            sql += " WHERE ISNULL(Mercadoria.Inativo, 0) = 0";
            if (Program.strToLong(codigo) > 999999)
            {
                sql += " AND EAN.EAN LIKE '%" + codigo.Trim() + "%'";
            }
            else
            {
                sql += " AND Mercadoria.PLU = '" + codigo.Trim() + "'";
            }
            SqlDataReader rs = Conexao.consulta(sql, false);
            if (rs != null)
            {
                CarregarDados(rs);
            }
        }

        private void CarregarDados(SqlDataReader rs)
        {
            if (rs.Read())
            {
                this.PLU = rs["PLU"].ToString();
                this.EAN = rs["EAN"].ToString();
                this.Descricao = rs["Descricao"].ToString();
                this.PrecoUnitario = Convert.ToDouble(rs["Preco"].ToString());
                if (rs["Peso_Variavel"].Equals("PESO"))
                {
                    this.Pesado = true;
                }
                else
                {
                    this.Pesado = false;
                }
                this.Departamento = rs["Descricao_Departamento"].ToString();

                //Fiscai
                this.NCM = Funcoes.strToInt(rs["NCM"].ToString());
                this.Origem = Funcoes.strToInt(rs["Origem"].ToString());
                this.CSTICMS = rs["CST_ICMS"].ToString();
                this.CSTPIS = rs["CST_PISCOFINS"].ToString();
                this.CEST = rs["CEST"].ToString();
                this.AliquotaICMS = Funcoes.ConvertstrToDecimal(rs["AliqICMS"].ToString());
                this.AliquotaPIS = Funcoes.ConvertstrToDecimal(rs["AliqPIS"].ToString());
                this.AliquotaCOFINS = Funcoes.ConvertstrToDecimal(rs["AliqCOFINS"].ToString());
                this.PercentualImposto = Funcoes.ConvertstrToDecimal(rs["PercentualImposto"].ToString());

                switch (Funcoes.strToInt(this.CSTICMS))
                {
                    case 60: //ICMS ST Retido na fonte
                    case 70: //ICMS ST com redução de base
                    case 30: //ICMS ST isento
                    case 10: //ICMS ST
                        this.CFOP = 5405;
                        break;
                    default:
                        this.CFOP = 5102;
                        break;
                }
                Obs = new ProdutoObservacao(this.PLU);
            }
        }

        public DataTable Produtos(String Parametros, Boolean PesquisaDepto)
        {
            DataTable dt = new DataTable();
            try
            {
                string sql = "";
                sql = "SELECT TOP  100 Mercadoria.PLU, EAN.EAN, Mercadoria.Descricao, ";
                sql += " Preco = CASE ";
                sql += " WHEN ISNULL(pt.Preco, 0) > 0 THEN pt.Preco ";
                sql += " WHEN ISNULL(Mercadoria.Preco_Referencia, 0) > 0 THEN Mercadoria.Preco_Referencia ELSE CASE WHEN Mercadoria_Loja.Data_Inicio <= GETDATE() AND Mercadoria_Loja.Data_Fim >= GETDATE() AND Mercadoria_Loja.Preco_Promocao > 0 THEN Mercadoria_Loja.Preco_Promocao ELSE Mercadoria_Loja.Preco END END, ";
                sql += " Mercadoria.Peso_Variavel, (SELECT TOP 1 Departamento.Descricao_Departamento FROM Departamento WHERE Departamento.Codigo_Departamento = Mercadoria.Codigo_Departamento) AS Departamento FROM Mercadoria ";
                sql += " INNER JOIN Mercadoria_Loja ON Mercadoria.Filial = Mercadoria_Loja.Filial AND Mercadoria.PLU = Mercadoria_Loja.PLU";
                sql += " LEFT OUTER JOIN EAN ON EAN.PLU = Mercadoria.PLU ";
                sql += " LEFT OUTER JOIN Preco_Mercadoria pt ON pt.PLU = Mercadoria.PLU AND pt.Codigo_Tabela = '" + Program.cli.Tabela + "'";
                sql += " WHERE Mercadoria.Filial = 'MATRIZ' AND ISNULL(Mercadoria.Inativo, 0) = 0 ";
                sql += " AND ISNULL(Mercadoria_Loja.Preco, 0) > 0 ";

                if (Funcoes.IsNumeric(Parametros) && PesquisaDepto)
                {
                    if (Parametros.Equals("987654321"))
                    {
                        sql += " AND ISNULL(Mercadoria.PRATO_DIA, 0) = 1 ";
                        switch (DateTime.Now.DayOfWeek)
                        {
                            case DayOfWeek.Sunday:
                                sql += " AND Mercadoria.PRATO_DIA_1 = 1";
                                break;
                            case DayOfWeek.Monday:
                                sql += " AND Mercadoria.PRATO_DIA_2 = 1";
                                break;
                            case DayOfWeek.Tuesday:
                                sql += " AND Mercadoria.PRATO_DIA_3 = 1";
                                break;
                            case DayOfWeek.Wednesday:
                                sql += " AND Mercadoria.PRATO_DIA_4 = 1";
                                break;
                            case DayOfWeek.Thursday:
                                sql += " AND Mercadoria.PRATO_DIA_5 = 1";
                                break;
                            case DayOfWeek.Friday:
                                sql += " AND Mercadoria.PRATO_DIA_6 = 1";
                                break;
                            default:
                                sql += " AND Mercadoria.PRATO_DIA_7 = 1";
                                break;
                        }
                    }
                    else
                    {
                        switch (Global.Pesquisar)
                        {
                            case 1:
                                sql += " AND CONVERt(NUMERIC, SUBSTRING(Mercadoria.Codigo_Departamento, 1 , 3))  = " + Parametros;
                                break;
                            case 2:
                                sql += " AND CONVERt(NUMERIC, SUBSTRING(Mercadoria.Codigo_Departamento, 1 , 6))  = " + Parametros;
                                break;
                            case 3:
                                sql += " AND Mercadoria.Codigo_Departamento = '" + Parametros + "'";
                                break;
                            case 4:
                                sql += " AND Mercadoria.Departamento_CE = '" + Parametros + "'";
                                break;
                        }

                    }
                }
                else if (Funcoes.IsNumeric(Parametros) && Parametros.Length > 6)
                {
                    sql += " AND EAN.EAN LIKE '" + Parametros + "%'";

                }
                else if (Funcoes.IsNumeric(Parametros) && !(Parametros.Length > 6))
                {
                    sql += " AND Mercadoria.PLU = '" + Parametros + "'";

                }
                else
                {
                    if (Parametros.Length > 3)
                    {
                        sql += " AND Mercadoria.Descricao LIKE '%" + Parametros.Replace(" ", "%") + "%'";
                    }
                    else
                    {
                        return null;
                    }
                }

                sql += " ORDER BY Mercadoria.Descricao";
                dt = Conexao.GetTable(sql, false);
            }
            catch
            {

            }

            return dt;
        }
    }
}
