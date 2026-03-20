using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoldiDelivery.Classes
{

    public class RappiOrder
    {
        public string id { get; set; }
        public string payment_method { get; set; }
        public string status { get; set; }
        public DateTime created_at { get; set; }
        public object delivered_at { get; set; }
        public string event_uuid { get; set; }
        public decimal total_price { get; set; }
        public string verification_hash { get; set; }
        public Client client { get; set; }
        public Address address { get; set; }
        public Store store { get; set; }
        public Product[] products { get; set; }
        public Combo[] combos { get; set; }
        public Courier courier { get; set; }
        public Cancelation_Info cancelation_info { get; set; }
    }

    public class Client
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public Identification identification { get; set; }
        public string fidelity_id { get; set; }
    }

    public class Identification
    {
        public string type { get; set; }
        public string number { get; set; }
    }

    public class Address
    {
        public string city { get; set; }
        public string number { get; set; }
        public string region { get; set; }
        public string zip_code { get; set; }
        public string street_address { get; set; }
    }

    public class Store
    {
        public string id { get; set; }
        public string name { get; set; }
    }

    public class Courier
    {
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
        public string vehicle_type { get; set; }
    }

    public class Cancelation_Info
    {
        public string canceled_by { get; set; }
        public string description { get; set; }
    }

    public class Product
    {
        public string id { get; set; }
        public string ean { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public string sku { get; set; }
        public decimal price { get; set; }
        public decimal unit_price { get; set; }
        public decimal price_with_discount { get; set; }
        public Quantity quantity { get; set; }
        public Volumetry volumetry { get; set; }
    }

    public class Quantity
    {
        public string type { get; set; }
        public decimal units { get; set; }
        public decimal value { get; set; }
    }

    public class Volumetry
    {
        public string size { get; set; }
        public decimal weight { get; set; }
        public string weight_unit { get; set; }
        public bool fragile { get; set; }
        public bool heavy { get; set; }
    }

    public class Combo
    {
        public string id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public decimal units { get; set; }
        public decimal price { get; set; }
    }
}
