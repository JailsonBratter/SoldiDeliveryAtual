using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoldiDelivery.Classes
{
    public class RappiCancel
    {
        public string type { get; set; }
        public Details details { get; set; }
    }

    public class Details
    {
        public List<CancelProduct> products { get; set; }
    }

    public class CancelProduct
    {
        public int product_id { get; set; }
        public int available { get; set; }
    }
}

