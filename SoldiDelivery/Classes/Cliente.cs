using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class Cliente
    {
        //Atributos da classe
        public string Codigo {get;set;}
        public string Nome {get;set;}
        public string CPFCNPJ {get;set;}
        public string Telefone {get;set;}
        public string Endereco {get;set;}
        public string Nro {get;set;}
        public string Complemento {get;set;}
        public string Bairro {get;set;}
        public string Cidade { get; set; }
        public string UF {get;set;}
        public string CEP {get;set;}
        public string Tabela { get; set; }

        public Double Limite { get; set; }
        public Double Utilizado { get; set; }
        public DataTable telefones = new DataTable();
        public DataTable enderecos = new DataTable();

        public Double TaxaEntrega { get; set; }

        public Cliente()
        {
            Telefones();
        }

        private void Telefones()
        {
            telefones.Columns.Add("Numero", typeof(String));
            telefones.Columns.Add("Contato", typeof(String));
        }
        public Cliente(String codCliente)
        {
            if (Global.TelaDePedido != 1)
            {
                if (telefones.Columns.Count == 0)
                {
                    Telefones();
                }
            }

            string sql = "sp_cons_cliente_codigo_Delivery '" + codCliente + "'";

            //String sql = "SELECT *, Fone = ISNULL((select top 1 id_Meio_Comunicacao From cliente_contato ";
            //sql += "WHERE cliente.codigo_cliente = cliente_contato.codigo_cliente AND Meio_Comunicacao like '%RESIDEN%'), '') ";
            //if (codCliente.Trim().Length > 6)
            //{
            //    sql += " FROM Cliente WHERE codigo_cliente like '%" + codCliente.Trim() + "' OR CNPJ = '" + codCliente.Trim() + "'";
            //    sql += " OR Cliente.Codigo_Cliente = (SELECT TOP 1 c.Codigo_Cliente FROM Cliente_Contato c WHERE c.id_meio_comunicacao LIKE '%" + codCliente.Trim() + "%')";
            //}
            //else
            //{
            //    sql += " FROM Cliente WHERE codigo_cliente = '" + codCliente.Trim() + "'";
            //}

            SqlDataReader rs = Conexao.consulta(sql, false);
            if (rs.HasRows)
            {
                CarregarDados(rs);

                DataTable dttel;
                dttel = Conexao.GetTable("SELECT ID_Meio_Comunicacao AS ID, ISNULL(Contato, '') AS Contato FROM Cliente_Contato WHERE Codigo_Cliente = '" + this.Codigo + "'", false);
                telefones.Rows.Clear();
                if (dttel.Rows.Count > 0)
                {
                    if (telefones.Columns.Count <= 0)
                    {
                        Telefones();
                    }
                    foreach (DataRow row in dttel.Rows)
                    {
                        telefones.Rows.Add(row[0].ToString(), row[1].ToString());
                    }
                }
                else if (!this.Telefone.Equals(""))
                {
                    telefones.Rows.Add(this.Telefone, "O MESMO");
                }

                if (Global.TelaDePedido != 1)
                {
                   enderecos = Conexao.GetTable("SELECT Lugar, Endereco, numero, Complemento, bairro, Cidade, UF, CEP FROM Cliente_Local_Entrega WHERE Codigo_Cliente =  '" + this.Codigo + "'", false);
                }


            }

        }
        public void ConsultaCPF(string codigoCPF)
        {
            string sql = "SELECT TOP 1 * FROM cliente WITH (index=ix_cpfcnpj) WHERE REPLACE(REPLACE(REPLACE(ISNULL(cnpj,''), '.', ''),'-',''),'/','') = '" + codigoCPF + "'";
            SqlDataReader rs;
            SqlConnection conn = Conexao.novaConexao();
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    rs = cmd.ExecuteReader();
                    if (rs.HasRows)
                    {
                        rs.Read();
                        this.Codigo = rs["codigo_Cliente"].ToString();
                        this.Nome = rs["Nome_Cliente"].ToString();
                        this.CPFCNPJ = rs["CNPJ"].ToString();
                        this.Endereco = rs["Endereco"].ToString();
                        this.Nro = rs["Endereco_Nro"].ToString();
                        this.Complemento = rs["Complemento_End"].ToString();
                        this.Bairro = rs["Bairro"].ToString();
                        this.Cidade = rs["Cidade"].ToString();
                        this.UF = rs["UF"].ToString();
                        this.CEP = rs["CEP"].ToString();
                        this.Tabela = rs["Codigo_Tabela"].ToString();
                    }
                }
            }
            catch
            {

            }
            finally
            {
                if (conn != null)
                {
                    conn.Close();
                    conn.Dispose();
                    SqlConnection.ClearPool(conn);
                }
            }
        }

        public void ClienteCons(String codCliente) //Metodo para pesquisar o codigo do cliente
        {
            string sql = "sp_cons_cliente_codigo_Delivery '" + codCliente + "'";

            //String sql = "SELECT *, Fone = ISNULL((select top 1 id_Meio_Comunicacao From cliente_contato ";
            //sql += "WHERE cliente.codigo_cliente = cliente_contato.codigo_cliente AND Meio_Comunicacao like '%RESIDEN%'), '') ";
            //if (codCliente.Trim().Length > 6)
            //{
            //    sql += " FROM Cliente WHERE codigo_cliente like '%" + codCliente.Trim() + "' OR CNPJ = '" + codCliente.Trim() + "'";
            //    sql += " OR Cliente.Codigo_Cliente = (SELECT TOP 1 c.Codigo_Cliente FROM Cliente_Contato c WHERE c.id_meio_comunicacao LIKE '%" + codCliente.Trim() + "%')";
            //}
            //else
            //{
            //    sql += " FROM Cliente WHERE codigo_cliente = '" + codCliente.Trim() + "'";
            //}
            SqlDataReader rs = Conexao.consulta(sql, false);
            if (rs.HasRows)
            {
                CarregarDados(rs);
                DataTable dttel;
                dttel = Conexao.GetTable("SELECT ID_Meio_Comunicacao AS ID, ISNULL(Contato, '') AS Contato FROM Cliente_Contato WHERE Codigo_Cliente = '" + this.Codigo + "'", false);
                telefones.Rows.Clear();
                if (dttel.Rows.Count > 0)
                {
                    foreach (DataRow row in dttel.Rows)
                    {
                        telefones.Rows.Add(row[0].ToString(), row[1].ToString());
                    }
                }

            }
        }
        public void CarregarDados(SqlDataReader rs) 
        {
            if (rs.Read())
            {
                this.Codigo = rs["codigo_Cliente"].ToString();
                this.Nome = rs["Nome_Cliente"].ToString();
                this.CPFCNPJ = rs["CNPJ"].ToString();
                this.Telefone = rs["Fone"].ToString();
                this.Endereco = rs["Endereco"].ToString();
                this.Nro = rs["Endereco_Nro"].ToString();
                this.Complemento = rs["Complemento_End"].ToString();
                this.Bairro = rs["Bairro"].ToString();
                this.Cidade = rs["Cidade"].ToString();
                this.UF = rs["UF"].ToString();
                this.CEP = rs["CEP"].ToString();
                this.Tabela = rs["Codigo_Tabela"].ToString();
                //Checa se o campo é nulo
                if (rs["Limite_Credito"].ToString() == null || rs["Limite_Credito"].ToString().Equals(""))
                {
                    this.Limite = 0;
                }
                else
                {
                    this.Limite = Double.Parse(rs["Limite_Credito"].ToString());
                }
                //Cehca se o campos é nulo
                if (rs["Utilizado"].ToString() == null || rs["Utilizado"].ToString().Equals(""))
                {
                    this.Utilizado = 0;
                }
                else
                {
                    this.Utilizado = Double.Parse(rs["Utilizado"].ToString());
                }
                //Tratamento para inserir a taxa de entrega
                try
                {
                    if (rs["Taxa_Entrega"].ToString() == null || rs["Taxa_Entrega"].ToString().Equals(""))
                    {
                        this.TaxaEntrega = Global.TaxaEntrega;
                    }
                    else
                    {
                        this.TaxaEntrega = Program.strToDouble(rs["Taxa_Entrega"].ToString());
                        if (this.TaxaEntrega <= 0)
                        {
                            this.TaxaEntrega = Global.TaxaEntrega;
                        }
                    }
                }
                catch
                {
                    this.TaxaEntrega = Global.TaxaEntrega;
                }
            }
            //Se o objeto não for NULL (Nulo) o sistema fecha o DataReader.
            if (rs != null)
            {
                rs.Close();
            }
        }

        public void limparEnderecos()
        {
            Conexao.executarSql("DELETE FROM Cliente_Local_Entrega WHERE codigo_Cliente = '" + this.Codigo + "'");
        }

        public void insertEnderecos(string Entlugar, string Entendereco, string Entnumero, string Entcomplemento, string Entbairro, string Entcidade, string Entuf, string Entcep)
        {
            string sql = "INSERT INTO Cliente_Local_Entrega (codigo_cliente, lugar, endereco, numero, complemento, bairro, cidade, uf, cep) VALUES (";
            sql += "'" + this.Codigo + "'";
            sql += ", '" + Entlugar.ToUpper() + "'";
            sql += ", '" + Entendereco.ToUpper() + "'";
            sql += ", '" + Entnumero.ToUpper() + "'";
            sql += ", '" + Entcomplemento.ToUpper() + "'";
            sql += ", '" + Entbairro.ToUpper() + "'";
            sql += ", '" + Entcidade.ToUpper() + "'";
            sql += ", '" + Entuf.ToUpper() + "'";
            sql += ", '" + Entcep.ToUpper()  + "')";
            Conexao.executarSql(sql);

        }
        public bool  Insert()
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
                sql += ", '" +(Tabela == null ? "" : Tabela).ToUpper() + "')";

                Conexao.executarSql(sql);
                Conexao.executarSql("DELETE Cliente_Contato WHERE Codigo_Cliente = '" + this.Codigo + "'");

                if (Global.TelaDePedido == 1)
                {
                    if (this.Telefone != null)
                    {
                        if (!this.Telefone.Equals("") && this.Telefone.Length >= 8)
                        {
                            if (telefones.Rows.Count <= 0)
                            {
                                telefones.Rows.Add(this.Telefone, "O MESMO");
                            }
                            else
                            {
                                bool foneEncontrado = false;
                                foreach (DataRow row in telefones.Rows)
                                {
                                    if (row[0].ToString().Substring(8) == this.Telefone.Substring(8))
                                    {
                                        foneEncontrado = true;
                                        break;
                                    }
                                }
                                if (!foneEncontrado)
                                {
                                    telefones.Rows.Add(this.Telefone, "O MESMO");
                                }
                            }
                        }
                    }
                }



                if (telefones.Rows.Count > 0)
                {
                    foreach (DataRow row in telefones.Rows)
                    {
                        sql = "INSERT INTO CLIENTE_CONTATO (Meio_Comunicacao, Codigo_Cliente, id_Meio_Comunicacao, Contato) VALUES (";
                        sql += "'FONE RESIDENCIAL', '" + this.Codigo + "', '" + row[0].ToString() + "', '" + row[1].ToString() + "')";
                        Conexao.executarSql(sql);

                    }
                }

                sql = "UPDATE sequenciais SET sequencia = '" + this.Codigo + "' WHERE RTRIM(LTRIM(tabela_coluna)) = 'CLIENTE.CODIGO_CLIENTE'";
                Conexao.executarSql(sql);
                return true;
            }
            catch (Exception err)
            {
                throw new Exception("nao foi possivel Inserir o novo cliente erro:" + err.Message);
            }
        }

        public bool Update() 
        {
            SqlDataReader rs = null;
            try
            {
                string sql = "UPDATE Cliente SET ";
                sql += "Nome_Cliente = '" + Nome.ToString().Trim() + "', ";
                sql += "CNPJ = '" + CPFCNPJ.ToString().Trim() + "', ";
                sql += "Endereco = '" + Endereco.ToString().Trim() + "', ";
                sql += "Endereco_Nro = '" + Nro.ToString().Trim() + "', ";
                sql += "Complemento_End = '" + Complemento.ToString().Trim() + "', ";
                sql += "Bairro = '" + Bairro.ToString().Trim() + "', ";
                sql += "Cidade = '" + Cidade.ToString().Trim() + "', ";
                sql += "UF = '" + UF.ToString().Trim() + "', ";
                sql += "CEP = '" + CEP.ToString().Trim() + "'";
                sql += ", Codigo_Tabela = '" + Tabela.ToString().Trim().ToUpper()+ "' WHERE ";
                sql += "CONVERT(NUMERIC, Codigo_Cliente) = " + Codigo.ToString();
                Conexao.executarSql(sql);


                if (Global.TelaDePedido == 1)
                {
                    if (!this.Telefone.Equals("") && this.Telefone.Length >= 8)
                    {
                        if (telefones.Rows.Count <= 0)
                        {
                            telefones.Rows.Add(this.Telefone, "O MESMO");
                        }
                        else
                        {
                            bool foneEncontrado = false;
                            foreach (DataRow row in telefones.Rows)
                            {
                                if (row[0].ToString().Substring(8) == this.Telefone.Substring(8))
                                {
                                    foneEncontrado = true;
                                    break;
                                }
                            }
                            if (!foneEncontrado)
                            {
                                telefones.Rows.Add(this.Telefone, "O MESMO");
                            }
                        }
                    }
                }


                if (Program.cli.telefones.Rows.Count > 0)
                {
                    foreach (DataRow row in Program.cli.telefones.Rows)
                    {
                        sql = "SELECT TOP 1 * FROM Cliente_Contato WHERE CONVERT(NUMERIC, Codigo_Cliente) = " + Codigo.ToString();
                        sql += " AND id_Meio_Comunicacao LIKE '%" + row[0].ToString().Substring(row[0].ToString().Length - 8) + "%'";
                        rs = Conexao.consulta(sql, false);
                        if (!rs.Read())
                        {
                            sql = "INSERT INTO CLIENTE_CONTATO (Meio_Comunicacao, Codigo_Cliente, id_Meio_Comunicacao, Contato) VALUES (";
                            sql += "'FONE RESIDENCIAL', '" + Codigo.ToString() + "', '" + row[0].ToString() + "', '')";
                            Conexao.executarSql(sql);
                        }
                    }
                }
                return true;
            }
            catch (Exception err)
            {
                throw new Exception("Não foi possível ALTERAR o cliente. Erro:" + err.Message);
            }
        }

        public DataTable dtLocalEntrega(string local)
        {
            DataTable dtlocal;
            try
            {
                dtlocal = Conexao.GetTable("SELECT endereco, numero, complemento, bairro, cidade, uf, cep FROM Cliente_Local_Entrega WHERE Codigo_Cliente = '" + this.Codigo + "' AND Lugar = '" + local + "'", false);
            }
            catch
            {
                dtlocal = null;
            }

            return dtlocal;
        }

        public bool AtualizaTaxaEntrega(Double taxa, string Endereco = "")
        {
            string sqlCliente = "";
            try
            {
                if (Endereco.Equals(""))
                {
                    Conexao.executarSql("UPDATE Cliente SET Cliente.Taxa_Entrega = " + taxa.ToString().Replace(",", ".") + " WHERE Codigo_Cliente = '" + this.Codigo + "'");
                }
                else
                {
                    sqlCliente = "update cliente_local_entrega SET Taxa_Entrega = " + taxa.ToString().Replace(",", ".") + "WHERE Codigo_Cliente = '" + this.Codigo + "'";
                    sqlCliente += " AND Lugar = '" + Endereco + "'";
                    Conexao.executarSql(sqlCliente);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
