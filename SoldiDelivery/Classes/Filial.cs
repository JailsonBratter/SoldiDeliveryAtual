using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SoldiDelivery.dao;
using System.Data;
using System.Data.SqlClient;

namespace SoldiDelivery.Classes
{
    class Filial
    {
        public string filial { get; set; }
        public string fantasia { get; set; }
        public string razaoSocial { get; set; }
        public string logradouro { get; set; }
        public string numero { get; set; }
        public string cidade { get; set; }
        public string CEP { get; set; }
        public string telefone { get; set; }
        public string bairro { get; set; }
        public string UF { get; set; }
        public string CNPJ { get; set; }
        public string IE { get; set; }
        public string complemento { get; set; }
        public string mensagem_rodape { get; set; }

        public Filial()
        {
            SqlDataReader dr ;
            string sql = "";
            sql = "SELECT filial, ISNULL(fantasia,'') AS Fantasia, razao_social, endereco, ISNULL(endereco_nro, '0') AS Numero, cidade, cep, telefone FROM Filial WHERE Filial = 'MATRIZ'";
            dr = Conexao.consulta(sql, false);

            if (dr.HasRows)
            {
                dr.Read();
                filial = dr["filial"].ToString();
                fantasia = dr["Fantasia"].ToString();
                razaoSocial = dr["razao_social"].ToString();
                logradouro = dr["endereco"].ToString();
                numero = dr["numero"].ToString();
                cidade = dr["cidade"].ToString();
                CEP = dr["cep"].ToString();
                telefone = dr["telefone"].ToString();
            }
        }
    }
}
