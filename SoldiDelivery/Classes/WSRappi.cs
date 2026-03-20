using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net;

namespace SoldiDelivery.Classes
{
    public class WSRappi
    {
        public Token token { get; set; }

        public WSRappi()
        {
            BuscarToken();
        }

        public void BuscarToken()
        {
            try
            {
                RappiSenhas rappiSenhas = new RappiSenhas();
                rappiSenhas.client_id = "xd1SvUTOKtFXwdqGDh7SdU0EP60O1nEN";
                rappiSenhas.client_secret = "7_LNvpMB4e_ey-EzvkG-OpXmtlew8PmZV4lImza1E85SB4Y8FKGR512nZDN4mV77";

                var json = JsonConvert.SerializeObject(rappiSenhas);
                //string json = "{\"client_id\": \"" + Program.RappiClientID + "\", \"client_secret\": \"" + Program.RappiClientSecret + "\"}";

                using (WebClient cliente = new WebClient())
                {
                    cliente.Headers.Add("Content-Type", "application/json");
                    cliente.Headers.Add("Accept", "*/*");
                    var retorno = cliente.UploadString("https://services.rappi.com.br/api/open-api/login", "POST", json);
                    token = JsonConvert.DeserializeObject<Token>(retorno);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public bool startPicking(string id, string uuid, string valor)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("Authorization", "Bearer " + token.access_token);
                    client.Headers.Add("Content-Type", "application/json");
                    client.Headers.Add("event_uuid", uuid);
                    string body = "{\"picking_time\": 15}";
                    var retorno = client.UploadString(@"https://services.rappi.com.br/api/open-api/v1/orders/" + id + "/start_picking", "POST", body);
                }
                return true;
            }
            catch (Exception er)
            {
                return false;
            }
        }
        public bool reportInvoice(string id, string uuid, string valor)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("Authorization", "Bearer " + token.access_token);
                    client.Headers.Add("Content-Type", "application/json");
                    client.Headers.Add("event_uuid", uuid);
                    string body = "{\"total_price\":" + valor + ",";
                    body += "\"image_url\":\"https://www.breeds.com.br\"}";
                    var retorno = client.UploadString(@"https://services.rappi.com.br/api/open-api/v1/orders/" + id + "/report_invoice", "POST", body);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool requestCourier(string id, string uuid, string loja, string veiculo)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("Authorization", "Bearer " + token.access_token);
                    client.Headers.Add("Content-Type", "application/json");
                    client.Headers.Add("event_uuid", uuid);
                    string body = "{\"store_id\":" + loja + ",";
                    body += "\"vehicle_type\":\"" + veiculo + "\"}";
                    var retorno = client.UploadString(@"https://services.rappi.com.br/api/open-api/v1/orders/" + id + "/request_courier", "POST", body);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool cancel(string id, string uuid, RappiCancel order)
        {
            try
            {
                using (WebClient client = new WebClient())
                {
                    client.Headers.Add("Authorization", "Bearer " + token.access_token);
                    client.Headers.Add("Content-Type", "application/json");
                    client.Headers.Add("event_uuid", uuid);
                    string body = JsonConvert.SerializeObject(order);
                    var retorno = client.UploadString(@"https://services.rappi.com.br/api/open-api/v1/orders/" + id + "/cancel", "POST", body);
                }
                return true;
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

    public class Token
    {
        public string access_token { get; set; }
        public string expires_in { get; set; }
        public string token_type { get; set; }
    }

    class RappiSenhas
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }
    }
}

