using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SoldiDelivery.Classes;
using System.Net;
using Newtonsoft.Json;

namespace SoldiDelivery
{
    public partial class frmRappi : Form
    {
        public RappiOrder order = new RappiOrder();
        public string id = "";
        public string statusPedidoSoldi = "";
        public string uuid = "";
        public string storeId = "";
        public string telefone = "";

        public frmRappi()
        {
            InitializeComponent();
        }

        private void frmRappi_Load(object sender, EventArgs e)
        {
            try
            {
                //RappiOrder order;
                ////Atualizar integração 
                //WebClient clientUpd = new WebClient();
                //clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
                //var retornoAtual = clientUpd.DownloadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=matriz&id_pedido=" + id);
                //order = JsonConvert.DeserializeObject<RappiOrder>(retornoAtual);
                buscarOrder();
                if (order != null)
                {
                    uuid = order.event_uuid;
                    storeId = order.store.id;

                    //Pegar o telefone
                    if (order.client.phone.Trim().Length == 9)
                    {
                        telefone = "11" + order.client.phone.Trim();
                    }
                    else if ((order.client.phone.Trim().Length == 11))
                    {
                        telefone = order.client.phone.Trim();
                    }

                    if (telefone.Equals(""))
                    {
                        btnWhats.Visible = false;
                    }
                    else
                    {
                        btnWhats.Text = telefone;
                        btnWhats.Visible = true;
                    }

                    lblIDPedido.Text = order.id;
                    lblValor.Text = order.total_price.ToString("N2");
                    lblStatus.Text = statusPedidoSoldi; //   order.status;

                    btnCourier.Enabled = true;
                    btnInvoice.Enabled = true;
                    btnStart.Enabled = true;

                    //if (lblStatus.Text.ToUpper().Equals("CREATED"))
                    //{
                    //    btnStart.Enabled = true;
                    //}
                    //else if (lblStatus.Text.ToUpper().Equals("PICKING"))
                    //{
                    //    btnInvoice.Enabled = true;
                    //}
                    //else if (lblStatus.Text.ToUpper().Equals("INVOICE"))
                    //{
                    //    btnCourier.Enabled = true;
                    //}
                    //else if (lblStatus.Text.ToUpper().Equals("CANCELADO"))
                    //{
                    //    btnCancelar.Enabled = false;
                    //}
                }
            }
            catch (Exception err)
            {
                MessageBox.Show("Erro:" + err.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            WSRappi rappi = new WSRappi();
            if (!rappi.startPicking(id, uuid, order.total_price.ToString("N2")))
            {
                MessageBox.Show("Erro. Não foi possível atualizar o status to pedido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                Pedido.setarStatusAPI(order.id, "PICKING");
                lblStatus.Text = "CONFIRMADO";
                //btnStart.Enabled = false;
                //btnInvoice.Enabled = true;
                btnInvoice.Focus();
            }
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            WSRappi rappi = new WSRappi();
            if (!rappi.reportInvoice(id, uuid, lblValor.Text.ToString().Replace(",", ".")))
            {
                MessageBox.Show("Erro. Não foi possível atualizar o status to pedido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                Pedido.setarStatusAPI(order.id, "INVOICE");
                lblStatus.Text = "CUPOM EMITIDO";
                //btnInvoice.Enabled = false;
                //btnCourier.Enabled = true;
                btnCourier.Focus();
            }

        }

        private void btnCourier_Click(object sender, EventArgs e)
        {
            WSRappi rappi = new WSRappi();
            if (!rappi.requestCourier(id, uuid, storeId, "Carro"))
            {
                MessageBox.Show("Erro. Não foi possível atualizar o status to pedido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                Pedido.setarStatusAPI(order.id, "REQUEST");
                lblStatus.Text = "AGUARDANDO RETIRADA";
                //btnCourier.Enabled = false;
            }

        }

        private void btnWhats_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.whatsapp.com/send?phone=55" + btnWhats.Text);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja cancelar o pedido RAPPI?", "Rappi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (MessageBox.Show("Tem certeza? Após este processo cliente será avisado do cancelamento.", "Rappi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        if (order != null)
                        {
                            RappiCancel cancel = new RappiCancel();
                            cancel.type = "products_stock_out";
                            cancel.details = new Details();
                            cancel.details.products = new List<CancelProduct>();
                            foreach (Product item in order.products)
                            {
                                CancelProduct prodCancel = new CancelProduct();
                                prodCancel.product_id = int.Parse(item.id);
                                prodCancel.available = 0;
                                cancel.details.products.Add(prodCancel);
                            }
                            WSRappi rappi = new WSRappi();
                            if (!rappi.cancel(id, uuid, cancel))
                            {
                                MessageBox.Show("Erro. Não foi possível atualizar o status to pedido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            }
                            else
                            {
                                btnStart.Enabled = false;
                                btnInvoice.Enabled = false;
                                btnCourier.Enabled = false;
                                btnCancelar.Enabled = false;
                                Pedido.cancelarPedidoRappi(id);
                                Pedido.setarStatusAPI(id, "CANCELADO");
                                lblStatus.Text = "AGUARDANDO RETIRADA";
                                btnCourier.Enabled = false;
                            }
                        }
                        else
                        {
                            new Exception("Não foi possível buscar pedido na API.");
                        }
                    }
                    catch (Exception er)
                    {
                        MessageBox.Show("Erro ao tentar cancelar o pedido Erro:" + er.Message, "Rappi Erro", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }

            }
        }

        private void buscarOrder()
        {
            //Buscar Ordem
            WebClient clientUpd = new WebClient();
            clientUpd.Headers.Add("Authorization", "Basic YnJlZWRzOlA4N2VEcE55VllTVUx3");
            var retornoAtual = clientUpd.DownloadString("http://breeds.bratter.com.br:19745/rappiwh/api/Rappiwh?filial=" + Global.Filial + "&id_pedido=" + id);
            order = JsonConvert.DeserializeObject<RappiOrder>(retornoAtual);

        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
