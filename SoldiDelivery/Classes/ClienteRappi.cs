using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    public class ClienteRappi
    {
        public string Codigo { get; set; }
        public string Nome { get; set; }
        public string CPFCNPJ { get; set; }
        public string Telefone { get; set; }
        public string Endereco { get; set; }
        public string Nro { get; set; }
        public string Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string UF { get; set; }
        public string CEP { get; set; }
        public string Tabela { get; set; }

        public ClienteRappi(String codCliente)
        {

            string sql = "sp_cons_cliente_codigo_Delivery '" + codCliente + "'";


            SqlDataReader rs = Conexao.consulta(sql, false);
            if (rs.HasRows)
            {
                rs.Read();
                Codigo = rs["codigo_cliente"].ToString();
                Nome = rs["nome_cliente"].ToString();
                CPFCNPJ = rs["cnpj"].ToString();
                Telefone = rs["fone"].ToString();
                Endereco = rs["endereco"].ToString();
            }

        }

        public bool insert()
        {

            DateTime data_cadastro = DateTime.Now;
            try
            {
                if (CPFCNPJ != null)
                {
                    if (!CPFCNPJ.Trim().Equals("") && CPFCNPJ != null)
                    {
                        if (Conexao.countSql("select cnpj from cliente where replace(replace(replace(cnpj,'.',''),'-',''),'/','')='" + CPFCNPJ.Replace(".", "").Replace("-", "").Replace("/", "") + "'") > 0)
                        {
                            throw new Exception("CNPJ JÁ ESTA CADASTRADO");
                        }
                        //return false;
                    }
                }

                if (Global.TelaDePedido == 1)
                {
                    Codigo = Conexao.retornaUmValor("select sequencia from sequenciais where RTRIM(LTRIM(tabela_coluna)) = 'CLIENTE.CODIGO_CLIENTE'");
                    Codigo = (long.Parse(Codigo) + 1).ToString();
                }

                string sql = "INSERT INTO CLIENTE (";
                sql += "Codigo_Cliente, Nome_Cliente, CNPJ, Data_Cadastro, Endereco, Endereco_Nro, Complemento_End, Bairro, Cidade, UF, CEP, Limite_Credito, Utilizado, Taxa_Entrega, Codigo_Tabela";
                sql += ") VALUES (";
                sql += "'" + Codigo.ToString() + "'" + ", ";
                sql += "'" + Nome.ToString() + "'" + ", ";
                sql += "'" + CPFCNPJ.ToString() + "'" + ", ";
                sql += "'" + data_cadastro.ToString("yyyy-MM-dd") + "'" + ", ";
                sql += "'" + Endereco.ToString() + "'" + ", ";
                sql += "'" + Nro.ToString() + "'" + ", ";
                sql += "'" + Complemento.ToString() + "'" + ", ";
                sql += "'" + Bairro.ToString() + "'" + ", ";
                sql += "'" + Cidade.ToString() + "'" + ", ";
                sql += "'" + UF.ToString() + "'" + ", ";
                sql += "'" + CEP.ToString() + "',";
                sql += "0, 0";
                sql += ", " + Global.TaxaEntrega.ToString().Replace(",", ".");
                sql += ", '" + (Tabela == null ? "" : Tabela).ToUpper() + "')";

                Conexao.executarSql(sql);
                return true;
            }
            catch (Exception err)
            {
                throw new Exception("nao foi possivel Inserir o novo cliente erro:" + err.Message);
            }
        }
    }
}
