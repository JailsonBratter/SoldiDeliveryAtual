using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoldiDelivery.Classes
{
    public class ClienteWS
    {
        public string codigo_cliente { get; set; }
        public string nome_cliente { get; set; }
        public string codigo_portaria { get; set; }
        public string situacao { get; set; }
        public string endereco { get; set; }
        public string estado_civil { get; set; }
        public string cep { get; set; }
        public string bairro { get; set; }
        public string cidade { get; set; }
        public string uf { get; set; }
        public string cnpj { get; set; }
        public string ie { get; set; }
        public DateTime data_nascimento { get; set; }
        public string naturalidade { get; set; }
        public string nome_conjuge { get; set; }
        public string contato { get; set; }
        public float renda_mensal { get; set; }
        public int pessoa_juridica { get; set; }
        public float limite_credito { get; set; }
        public float utilizado { get; set; }
        public int icm_isento { get; set; }
        public string historico { get; set; }
        public DateTime data_cadastro { get; set; }
        public int estado_cliente { get; set; }
        public string codigo_tabela { get; set; }
        public string vendedor { get; set; }
        public string nome_fantasia { get; set; }
        public string endereco_ent { get; set; }
        public string cep_ent { get; set; }
        public string bairro_ent { get; set; }
        public string cidade_ent { get; set; }
        public string uf_ent { get; set; }
        public string endereco_nro { get; set; }
        public string iva_descricao { get; set; }
        public string complemento_end { get; set; }
        public string endereco_ent_nro { get; set; }
        public int inativo { get; set; }
        public int indiedest { get; set; }
        public int habilita_f9 { get; set; }
        public int opt_simples_nac { get; set; }
        public string observacao { get; set; }
        public DateTime aniversario { get; set; }
        public string complemento { get; set; }
        public string numero { get; set; }
        public string complemento_ent { get; set; }
        public int conta_assinada { get; set; }
        public int grupo_empresa { get; set; }
        public string usuario { get; set; }
        public string usuarioalteracao { get; set; }
        public string conta_contabil_credito { get; set; }
        public string conta_contabil_debito { get; set; }
        public float taxa_entrega { get; set; }
        public int loja { get; set; }
        public string CNPJLoja { get; set; }
        public Contato[] Contatos { get; set; }
    }

    public class Contato
    {
        public string sTipo { get; set; }
        public string sID { get; set; }
        public string sContato { get; set; }
    }
}
