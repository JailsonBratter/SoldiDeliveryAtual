using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace SoldiDelivery.Classes
{
    class ProdutoAtivo
    {
        //Atributos
        public string PLU { get; set; }
        public int ID { get; set; }
        public string Pedido { get; set; }
        public DataTable dtObs = new DataTable();

        public ProdutoAtivo(string strPLU, int ID)
        {
            this.PLU = strPLU;
            this.ID = ID;
            NovoObs();
        }

        private void NovoObs()
        {
            dtObs.Columns.Add("Filial", typeof(String));
            dtObs.Columns.Add("Pedido", typeof(String));
            dtObs.Columns.Add("Plu", typeof(String));
            dtObs.Columns.Add("ID", typeof(Int32));
            dtObs.Columns.Add("Obs", typeof(String));
            dtObs.Columns.Add("Modificador", typeof(String));
            dtObs.Columns.Add("Preco", typeof(Double));
            dtObs.Columns.Add("Qtde", typeof(Int32));
        }

        public void InsereItem(string strObservacao, string strModificador, double preco, int qtde)
        {
            //Adiciona item ao DataTable
            DataRow row = dtObs.NewRow();
            row[0] = "MATRIZ";
            row[1] = Program.ped.pedido;
            row[2] = Program.ProdutoAtivo.PLU;
            row[3] = Program.ProdutoAtivo.ID;
            row[4] = strObservacao;
            row[5] = strModificador;
            row[6] = preco;
            row[7] = qtde;
            dtObs.Rows.Add(row);
        }
    }
}
