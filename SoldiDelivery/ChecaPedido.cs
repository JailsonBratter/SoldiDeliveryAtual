using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using SoldiDelivery.Classes;
using Newtonsoft.Json;
using System.Data.SqlClient;
using SoldiDelivery.dao;
using System.Media;

namespace SoldiDelivery
{
    public partial class ChecaPedido : UserControl
    {
        public System.Timers.Timer timer;
        public ChecaPedido()
        {
            InitializeComponent();
            timer = new System.Timers.Timer();
            timer.Interval = 60000;
            timer.Enabled = false;
            timer.Elapsed += checaPedidos;
            timer.AutoReset = true;
            pct01.Visible = false;
            InitializeComponent();
        }

        private void checaPedidos(object sender, EventArgs e)
        {
            if (!Program.usaRappi)
            {
                return;
            }
            timer.Stop();
            try
            {
                WebClient client = new WebClient();
                client.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                var retorno = client.DownloadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?Filial="+ Global.Filial);
                RappiOrderCollections collections = JsonConvert.DeserializeObject<RappiOrderCollections>(retorno);
                try
                {
                    //pct01.Visible = true;
                    foreach (RappiOrder item in collections.orders)
                    { 
                        //Testa se há um cancelamento ou uma inclusão.
                        if (item.status.ToUpper().Equals("CANCELED"))
                        {
                            if (Pedido.cancelarPedidoRappi(item.id))
                            {
                                try
                                {
                                    //Atualizar integração 
                                    WebClient clientUpd = new WebClient();
                                    clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                                    var retornoAtual = clientUpd.UploadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=" + Global.Filial + "&id=" + item.id + "&uuid=" + item.event_uuid, "");
                                }
                                catch (Exception eUpd)
                                {

                                }

                            }
                        }
                        else if (item.status.ToUpper().Equals("INVOICE_REPORTED"))
                        {
                            Pedido.setarStatusAPI(item.id, "INVOICE");
                            //Marca como integrado
                            try
                            {
                                //Atualizar integração 
                                WebClient clientUpd = new WebClient();
                                clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                                string retornoAtual = clientUpd.UploadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=" + Global.Filial + "&id=" + item.id + "&uuid=" + item.event_uuid, "POST", "");
                            }
                            catch (Exception err)
                            {

                            }
                        }
                        else if (item.status.ToUpper().Equals("FINISHED"))
                        {
                            //Marca como integrado
                            try
                            {
                                //Atualizar integração 
                                WebClient clientUpd = new WebClient();
                                clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                                string retornoAtual = clientUpd.UploadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=" + Global.Filial + "&id=" + item.id + "&uuid=" + item.event_uuid, "POST", "");
                            }
                            catch (Exception err)
                            {

                            }

                        }
                        else 
                        {
                            SqlConnection conn = Conexao.novaConexao();
                            SqlTransaction tran = conn.BeginTransaction(IsolationLevel.ReadUncommitted);

                            try
                            {
                                int existePedido = 0;
                                int.TryParse(Conexao.retornaUmValor("SELECT COUNT(*) AS REG FROM Pedido WHERE Tipo = 1 AND Numero_Pedido_Origem = '" + item.id + "' AND Status_API = 'created'"),
                                    out existePedido);

                                if (existePedido > 0)
                                {
                                    Pedido.cancelarPedidoRappi(conn, tran, item.id);
                                }
                                Cliente cliente = new Cliente();
                                //Checa se há valor para CPF
                                if (!item.client.identification.number.Equals(""))
                                {
                                    cliente.ConsultaCPF(item.client.identification.number);
                                }

                                if (cliente.Nome == null || cliente.Nome.ToString().Equals(""))
                                {
                                    cliente.Nome =Program.RemoverAcentos((item.client.first_name + " " + item.client.last_name)).Trim().ToUpper();
                                    if (cliente.Nome.Equals(""))
                                    {
                                        cliente.Nome = "CLIENTE RAPPI";
                                    }
                                    cliente.CPFCNPJ = item.client.identification.number;


                                    if (item.address.street_address.Trim().Length > 100)
                                    {
                                        cliente.Endereco = Program.RemoverAcentos(item.address.street_address.Trim().ToUpper().Substring(0, 99));
                                    }
                                    else
                                    {
                                        cliente.Endereco = Program.RemoverAcentos(item.address.street_address.Trim().ToUpper());
                                    }
                                    cliente.Nro = "";
                                    cliente.Complemento = "";
                                    cliente.Bairro = "";
                                    cliente.UF = "";
                                    cliente.CEP = item.address.zip_code.Replace("-","");
                                    cliente.Cidade = "";
                                    cliente.Insert();
                                    if (cliente.Codigo.Equals(""))
                                    {
                                        string sql = "INSERT INTO Cliente_Contato (Meio_Comunicacao, codigo_cliente, id_Meio_Comunicacao) VALUES (";

                                        if (!item.client.email.Equals(""))
                                        {
                                            using (SqlCommand cmdE = new SqlCommand())
                                            {
                                                cmdE.CommandText = sql + "'EMAIL', '" + cliente.Codigo + "',  '" + item.client.email.ToString() + "')";
                                                cmdE.CommandType = CommandType.Text;
                                                cmdE.Connection = conn;
                                                cmdE.Transaction = tran;
                                                cmdE.ExecuteNonQuery();
                                            }
                                        }
                                        if (!item.client.phone.Equals(""))
                                        {
                                            using (SqlCommand cmdE = new SqlCommand())
                                            {
                                                cmdE.CommandText = sql + "'FONE CELULAR', '" + cliente.Codigo + "',  '" + item.client.email.ToString() + "')";
                                                cmdE.CommandType = CommandType.Text;
                                                cmdE.Connection = conn;
                                                cmdE.Transaction = tran;
                                                cmdE.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                }
                                Pedido pedido = new Pedido();
                                pedido.NovoPedido(cliente.Codigo, Program.user.nome, Program.user.codigo, 0);
                                pedido.cfop = 8001;
                                pedido.orcamento = item.id;
                                pedido.numero_pedido_origem = item.id;
                                pedido.status_api = item.status;
                                pedido.obs += "Pedido RAPPI Número: " + item.id;

                                foreach (var produto in item.products)
                                {
                                    PedidoItens pedi = new PedidoItens();
                                    pedi.filial = pedido.filial;
                                    pedi.pedido = pedido.pedido;
                                    pedi.tipo = pedido.tipo;
                                    pedi.plu = produto.sku;
                                    pedi.unitario = Double.Parse(produto.unit_price.ToString());
                                    pedi.total = Double.Parse(produto.price.ToString());
                                    pedi.qtde = Double.Parse(produto.quantity.units.ToString());
                                    pedi.embalagem = 1;
                                    pedido.total += pedi.total;
                                    pedi.salvar(conn, tran);
                                }
                                pedido.cliente_Fornec = cliente.Codigo;
                                pedido.salvar(conn, tran);
                                tran.Commit();

                                //Avisa sistema RAPPI
                                try
                                {
                                    SoundPlayer som = new SoundPlayer("PedidoRappi.WAV");
                                    som.Play();
                                }
                                catch
                                {

                                }

                                //Marca como integrado
                                try
                                {
                                    //Atualizar integração 
                                    WebClient clientUpd = new WebClient();
                                    clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                                    string retornoAtual = clientUpd.UploadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=" + Global.Filial + "&id=" + item.id + "&uuid=" + item.event_uuid, "POST", "");
                                }
                                catch (Exception err)
                                {

                                }

                            }
                            catch
                            {
                                tran.Rollback();
                                //timer.Start();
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
                    }
                    timer.Start();
                }
                catch (Exception er)
                {

                    timer.Start();
                }
            }
            catch
            {

            }
            timer.Start();
        }
    }
}
