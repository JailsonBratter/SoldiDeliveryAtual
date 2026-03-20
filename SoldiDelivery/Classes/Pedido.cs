using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using SoldiDelivery.Code;
using SoldiDelivery.dao;

namespace SoldiDelivery.Classes
{
    class Pedido
    {
        //Atributos
        public string filial { get; set; }
        public string pedido { get; set; }
        public int status { get; set; }
        public int tipo { get; set; }
        public string cliente_Fornec { get; set; }
        public DateTime data_Cadastro { get; set; }
        public DateTime data_Entrega { get; set; }
        public string hora { get; set; }
        public Double desconto { get; set; }
        public Double total { get; set; }
        public string usuario { get; set; }
        public string obs { get; set; }
        public int cfop { get; set; }
        public string orcamento { get; set; }
        public string funcionario { get; set; }
        public int id { get; set; }
        public int cotacao { get; set; }
        public string hora_Fim { get; set; }
        public int impresso { get; set; }
        public string tabela_Desconto { get; set; }
        public int pedido_Simples { get; set; }
        public string centro_Custo { get; set; }
        public int codvendedor { get; set; }
        public string entregador { get; set; }
        public int operador { get; set; }
        public int ID_Movimento  = 0;
        public bool fechado { get; set; }
        public bool entrega { get; set; }
        public Double txentrega { get; set; }
        public string numero_pedido_origem { get; set; }
        public string status_api { get; set; }

        // Array´s para inclusão de itens
        public ArrayList pagamento = new ArrayList();
        public string EnderecoEntrega { get; set; }

        //Objetos para pesquisa
        public DataTable Itens;
        public DataTable Pgto;
        public PedidoItens PedidoItens;
        public PedidoPagamento PedidoPagamentos;
        public Cliente Cliente;
        public PedidoItens peditens;

        //Controlar o ID da fracao
        public int IDFracao = 100;

        //Controla se foi inserido um número de comanda
        public int NumeroCoomanda = 0;

        public Pedido()
        {
            filial = "MATRIZ";
            desconto = 0;
            total = 0;
            usuario = Program.user.nome;
            obs = "";
            cfop = 5102;
            orcamento = "";
            funcionario = "";
            id = 0;
            cotacao = 0;
            hora_Fim = "";
            impresso = 0;
            tabela_Desconto = "";
            pedido_Simples = 1;
            centro_Custo = "";
            codvendedor = 0;
            entregador = "";
            operador = Program.user.codigo;
            ID_Movimento = Program.IDMovimento;
            EnderecoEntrega = "";
            txentrega = 0;
            NumeroCoomanda = 0;
        }

        //Pega um novo número de pedido
        public void NovoPedido(string cliente, string user, int idoperador, int IDMovimento)
        {
            Program.pedidoUltimoID = 0;
            Global.PedRecebido = false;
            filial = "MATRIZ";
            pedido = Funcoes.sequencia("PEDIDO.PEDIDO");
            Funcoes.salvaProximaSequencia("PEDIDO.PEDIDO");
            status = 4;
            tipo = 1;
            cliente_Fornec = cliente;
            data_Cadastro = DateTime.Now;
            data_Entrega = DateTime.Now;
            hora = DateTime.Now.ToString("HH:mm:ss"); //     DateTime.Now.Hour.ToString().PadLeft(2, '0') + ":" + DateTime.Now.Minute.ToString().PadLeft(2, '0');
            desconto = 0;
            total = 0;
            usuario = user;
            obs = "";
            cfop = 8001;
            orcamento = "";
            funcionario = "";
            id = 0;
            cotacao = 0;
            hora_Fim = "";
            impresso = 0;
            tabela_Desconto = "";
            pedido_Simples = 1;
            centro_Custo = "";
            codvendedor = 0;
            entregador = "";
            operador = idoperador;
            ID_Movimento = IDMovimento;
            PedidoItens = new PedidoItens();
            PedidoPagamentos = new PedidoPagamento();
            //EnderecoEntrega = "";
            if (Program.cli != null)
                txentrega = Program.cli.TaxaEntrega;
            

            IDFracao = 100;
            NumeroCoomanda = 0;
        }

        public bool insert()
        {
            string sql = "";
            try
            {
                // Store Procedure de INCLUSÃO
                sql = "sp_Ins_Pedido ";
                sql += "'" + "MATRIZ" + "', ";
                sql += "'" +  pedido + "', ";
                sql += status.ToString() + ", ";
                sql += tipo.ToString() + ", ";
                sql += "'" + cliente_Fornec + "', ";
                sql += "'" + data_Cadastro.ToString("yyyy-MM-dd HH:mm:ss") + "', ";
                sql += "'" + data_Entrega.ToString("yyyy-MM-dd HH:mm:ss") + "', ";
                sql += "'" + hora.ToString() + "', ";
                sql += desconto.ToString().Replace(',','.') + ", ";
                sql += total.ToString().Replace(',','.') + ", ";
                sql += "'" + usuario + "', ";
                sql += "'" + obs + "', ";
                sql += cfop.ToString() + ", ";
                sql += "'" + orcamento + "', ";
                sql += "'" + funcionario + "', ";
                sql += id.ToString() + ", ";
                sql += cotacao.ToString() + ", ";
                sql += "'" + hora_Fim + "', ";
                sql += impresso.ToString() + ", ";
                sql += "'" + tabela_Desconto + "', ";
                sql += pedido_Simples.ToString() + ", ";
                sql += "'" + centro_Custo + "', ";
                sql += codvendedor.ToString() + ", ";
                sql += "'" + entregador + "',";
                sql += operador.ToString() + ", ";
                sql += "'DEL',";
                sql += ID_Movimento.ToString() + ", ";
                sql += (entrega ? 1 : 0).ToString() + ", ";
                sql += "'" + EnderecoEntrega + "', ";
                sql += txentrega.ToString().Replace(',', '.');
                Conexao.executarSql(sql);

                //Inserção dos itens
                if (!PedidoItens.insert())
                {
                    Program.erro += "Pedido: " + this.pedido.ToString() + " - Pedido.cs - PedidoItens => ERRO NA INCLUSÃO.\n\r";
                }

                if (!PedidoPagamentos.insert())
                {
                    Program.erro += "Pedido: " + this.pedido.ToString() + " - Pedido.cs - PedidoPagamentos => ERRO NA INCLUSÃO.\n\r";
                }
                //Inserção dos itens da Observação que são cobrados
                //Inserção das observações

                return true;
            }
            catch (Exception e)
            {
                Program.erro += "Pedido: " + this.pedido.ToString() + " - Pedido.cs => " + e.Message + "\n\r";
                return false;
            }
        }

        public bool delete()
        {
            return false;
        }

        public bool update()
        {
            return false;
        }

        public bool CarregarPedido(string intPedido)
        {
            string sql = "";
            sql = "SELECT * FROM Pedido WHERE Pedido.Tipo = 1 AND CONVERT(BIGINT, Pedido.Pedido) = " + intPedido.ToString() + " AND ISNULL(Pedido.Origem, '') = 'DEL'";
            try
            {
                SqlDataReader rsPed = Conexao.consulta(sql, false);

                if (rsPed.Read())
                {
                    filial = rsPed["Filial"].ToString();
                    pedido = rsPed["Pedido"].ToString();
                    status = int.Parse(rsPed["Status"].ToString());
                    tipo = 1;
                    cliente_Fornec = rsPed["cliente_fornec"].ToString().Trim();
                    data_Cadastro = DateTime.Parse(rsPed["Data_Cadastro"].ToString());
                    data_Entrega = DateTime.Parse(rsPed["Data_Entrega"].ToString());
                    hora = rsPed["Hora"].ToString();
                    desconto = Double.Parse((rsPed["Desconto"].ToString().Equals("")) ? "0" : rsPed["Desconto"].ToString());
                    total = Double.Parse((rsPed["Total"].ToString().Equals("")) ? "0" : rsPed["Total"].ToString());
                    usuario = rsPed["Usuario"].ToString();
                    obs = rsPed["obs"].ToString();
                    cfop = 5102;
                    orcamento = rsPed["Pedido"].ToString();
                    funcionario = rsPed["Usuario"].ToString();
                    id = int.Parse((rsPed["ID"].ToString().Equals("")) ? "1" : rsPed["ID"].ToString());
                    cotacao = (int)(rsPed["Cotacao"].ToString().Equals("") ? new int() : rsPed["Cotacao"]);
                    hora_Fim = rsPed["hora_fim"].ToString();
                    impresso = int.Parse((rsPed["impresso"].ToString().Equals("") )? "0" : rsPed["impresso"].ToString());
                    tabela_Desconto = rsPed["Tabela_Desconto"].ToString();
                    pedido_Simples = int.Parse((rsPed["pedido_simples"].ToString().Equals("")) ? "0" : rsPed["pedido_simples"].ToString());
                    centro_Custo = rsPed["centro_custo"].ToString();
                    codvendedor = 0;
                    entregador = rsPed["Entregador"].ToString();
                    operador = int.Parse(rsPed["Operador"].ToString());
                    
                    int.TryParse(rsPed["ID_Movimento"].ToString(), out ID_Movimento);
                    //ID_Movimento = int.Parse(rsPed["ID_Movimento"].ToString());
                    entrega = (Program.strToInt(rsPed["entrega"].ToString()) > 0 ? true : false);
                    try
                    {
                        txentrega = Program.strToDouble(rsPed["taxa"].ToString());
                    }
                    catch
                    {
                        txentrega = 0;
                    }


                    //Testa de vai haver erro no endereco de entrega.
                    try
                    {
                        EnderecoEntrega = rsPed["Lugar_Entrega"].ToString();
                    }
                    catch
                    {
                        EnderecoEntrega = "";
                    }


                    try
                    {
                        numero_pedido_origem = rsPed["Numero_Pedido_Origem"].ToString();
                    }
                    catch
                    {
                        numero_pedido_origem = "";
                    }
                    //Carrega Cliente
                    Program.cli = new Cliente(cliente_Fornec);
                    

                    PedidoItens = new PedidoItens();
                    PedidoItens.CarregarItens(this.pedido);
                    PedidoPagamentos = new PedidoPagamento();
                    PedidoPagamentos.CarregarItens(this.pedido);
                }   return true;
            }
            catch
            {
                return false;
            }
        }

        public void CancelaPedido()
        {
            try
            {
                Conexao.executarSql("UPDATE Pedido SET Pedido.Status = 3, Pedido.Obs = 'Manutencao de Pedido. Usuario: " + Program.user.nome + "'  WHERE Tipo = 1 AND Pedido.Pedido = " + Program.ped.pedido);
            }
            catch
            {

            }
        }
        public bool salvar(SqlConnection conn, SqlTransaction tran)
        {
            string sql = "";
            try
            {
                // Store Procedure de INCLUSÃO
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;
                cmd.Transaction = tran;

                sql = "sp_Ins_Pedido ";
                sql += "'" + "MATRIZ" + "', ";
                sql += "'" + pedido + "', ";
                sql += status.ToString() + ", ";
                sql += tipo.ToString() + ", ";
                sql += "'" + cliente_Fornec + "', ";
                sql += "'" + data_Cadastro.ToString("yyyy-MM-dd HH:MM:ss") + "', ";
                sql += "'" + data_Entrega.ToString("yyyy-MM-dd HH:MM:ss") + "', ";
                sql += "'" + hora.ToString() + "', ";
                sql += desconto.ToString().Replace(',', '.') + ", ";
                sql += total.ToString().Replace(',', '.') + ", ";
                sql += "'" + usuario + "', ";
                sql += "'" + obs + "', ";
                sql += cfop.ToString() + ", ";
                sql += "'" + orcamento + "', ";
                sql += "'" + funcionario + "', ";
                sql += id.ToString() + ", ";
                sql += cotacao.ToString() + ", ";
                sql += "'" + hora_Fim + "', ";
                sql += impresso.ToString() + ", ";
                sql += "'" + tabela_Desconto + "', ";
                sql += pedido_Simples.ToString() + ", ";
                sql += "'" + centro_Custo + "', ";
                sql += codvendedor.ToString() + ", ";
                sql += "'" + entregador + "',";
                sql += operador.ToString() + ", ";
                sql += "'DEL',";
                sql += ID_Movimento.ToString() + ", ";
                sql += (entrega ? 1 : 0).ToString() + ", ";
                sql += "'" + EnderecoEntrega + "', ";
                sql += txentrega.ToString().Replace(',', '.');
                sql += ", '" + numero_pedido_origem + "'";
                sql += ", '" + status_api + "'";
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();

                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static bool cancelarPedidoRappi(string pedidoOrigem)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = Conexao.novaConexao();
                    cmd.CommandText = "UPDATE Pedido SET Pedido.Status = 3 WHERE Status <> 2 and status <> 3 AND Numero_Pedido_Origem = '" + pedidoOrigem + "' AND Status_API IN('created', 'invoice_reported')";
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch 
            {
                return false;
            }
        }

        public static bool cancelarPedidoRappi(SqlConnection conn, SqlTransaction tran, string pedidoOrigem)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;
                    cmd.Transaction = tran;
                    cmd.CommandText = "UPDATE Pedido SET Pedido.Status = 3 WHERE Status <> 2 AND Numero_Pedido_Origem = '" + pedidoOrigem + "' AND Status_API = 'created'";
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool setarStatusAPI(string pedidoOrigem, string statusAPI)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = Conexao.novaConexao();
                    cmd.CommandText = "UPDATE Pedido SET Pedido.Status_API = '" + statusAPI + "' WHERE Status <> 2 AND Numero_Pedido_Origem = '" + pedidoOrigem + "' AND ISNULL(Status_API, '') <> ''";
                    cmd.CommandType = CommandType.Text;
                    cmd.ExecuteNonQuery();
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
