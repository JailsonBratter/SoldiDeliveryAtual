using System;
using System.Windows.Forms;
using SoldiDelivery.Classes;
using System.Text;
using System.Globalization;
using System.Data;
using SoldiDelivery.Code;
using SoldiDelivery.dao;
using System.IO;

namespace SoldiDelivery
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        public static Operador user;
        public static Produto pro;
        public static ProdutoAtivo ProdutoAtivo;
        public static Cliente cli;
        public static Caixa Caixa;
        public static Pedido ped;
        public static int IDMovimento;
        public static PedidoItens pedItem;
        public static int pedidoUltimoID = 0;
        public static Filial filial = new Filial();
        public static string erro = "";
        public static DataTable TabelasCliente;

        public static int QtdeFracionada = 0;
        public static bool FracionamentoAtivo = false;
        public static bool usaRappi = false;


        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Preenche tabela de precos
            TabelasClientes();

            frmLogin Login = new frmLogin();
            Login.ShowDialog();
            if (Login.DialogResult == DialogResult.OK)
            {
                Login.Dispose();
                Application.Run(new mdiPrincipal());
            }

        }
        public static int strToInt(string valor)
        {
            int intNumero = 0;
            if (int.TryParse(valor, out intNumero))
            {
                return intNumero;
            }
            else
            {
                return 0;
            }
        }
        public static long strToLong(string Valor)
        {
            long lngNumero = 0;
            if (long.TryParse(Valor, out lngNumero))
            {
                return lngNumero;
            }
            else
            {
                return 0;
            }
        }
        public static Double strToDouble(string Valor)
        {
            Double dblNumero = 0;
            if (Double.TryParse(Valor, out dblNumero))
            {
                return dblNumero;
            }
            else
            {
                return 0;
            }
        }
        public static string RemoverAcentos(string texto)
        {

            string s = texto.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            for (int k = 0; k < s.Length; k++)
            {
                UnicodeCategory uc = CharUnicodeInfo.GetUnicodeCategory(s[k]);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(s[k]);
                }
            }
            String ret = sb.ToString().Replace("&", "E")
                                      .Replace("'", "")
                                      .Replace("^", "")
                                      .Replace("~", "")
                                      .Replace("`", "")
                                      .Replace("@", "")
                                      .Replace("°", "")
                                      .Replace("\"", "")
                                      .Replace("$", "")
                                      .Replace("´", "")
                                      .Replace("#", "")
                                      .Replace("*", "")
                                      .Replace("¢", "")
                                      .Replace("£", "")
                                      .Replace("º", "")
                                      .Replace("ª", "")
                                      .Replace("¨", "")
                                      .Replace("â", "a")
                                      .Replace("Â", "A")
                                      .Replace("ã", "a")
                                      .Replace("Ã", "A")
                                      .Replace("à", "a")
                                      .Replace("À", "A")
                                      .Replace("á", "a")
                                      .Replace("Á", "A")
                                      .Replace("ê", "e")
                                      .Replace("Ê", "E")
                                      .Replace("é", "e")
                                      .Replace("É", "E")
                                      .Replace("è", "e")
                                      .Replace("È", "E")
                                      .Replace("î", "i")
                                      .Replace("Î", "I")
                                      .Replace("í", "i")
                                      .Replace("Í", "I")
                                      .Replace("ó", "o")
                                      .Replace("Ó", "O")
                                      .Replace("ò", "o")
                                      .Replace("Ò", "O")
                                      .Replace("ô", "o")
                                      .Replace("Ô", "O")
                                      .Replace("õ", "o")
                                      .Replace("Ô", "O")
                                      .Replace("ú", "u")
                                      .Replace("Ú", "U")
                                      .Replace("ù", "u")
                                      .Replace("Ù", "U")
                                      .Replace("ü", "u")
                                      .Replace("Ü", "U")
                                      .Replace("ç", "c")
                                      .Replace("Ç", "C");

            return ret;
        }
        private static void TabelasClientes()
        {
            TabelasCliente = Conexao.GetTable("SELECT Codigo_Tabela AS Tabela FROM Tabela_Preco ORDER BY 1", false);
        }

        public static bool TransfereComanda(int comandaNumero)
        {
            bool bRetorno = false;
            bool comandaValidada = true;
            try
            {
                Comanda comanda = new Comanda();

                switch (comanda.F_Status(comandaNumero.ToString()))
                {
                    case 0:
                    case 2:
                        if (comanda.F_Comanda(comandaNumero.ToString()))
                        {
                            comandaValidada = true;
                        }
                        else
                        {
                            comandaValidada = false;
                        }
                        break;
                    case 99:
                        MessageBox.Show("Comanda não encontrada!.", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comandaValidada = false;
                        break;

                }
                if (comandaValidada)
                {
                    try
                    {
                        foreach (DataRow row in Program.ped.PedidoItens.dtItens.Rows)
                        {
                            if (!comanda.F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", row[2].ToString(), double.Parse(row[3].ToString()), double.Parse(row[5].ToString()), 97))
                            {
                                MessageBox.Show("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                                Funcoes.GravarLog("Erro ao tentar transferir o produto: " + row[2] + "-" + row[11]);
                            }
                        }
                        //Rotina para inclusão da tx de entrega
                        if (Program.ped.txentrega > 0)
                        {

                            if (!comanda.F_InsereItensComanda(comandaNumero.ToString(), "MATRIZ", Global.PLUTaxaEntrega, 1, Program.ped.txentrega, 97))
                            {
                                MessageBox.Show("Erro ao tentar transferir o produto: " + Global.PLUTaxaEntrega + " - TAXA DE ENTREGA");
                                Funcoes.GravarLog("Erro ao tentar transferir o produto: " + Global.PLUTaxaEntrega + " - TAXA DE ENTREGA");
                            }
                        }

                        comanda.F_Confirma(comandaNumero);
                    }
                    catch (Exception er)
                    {
                        MessageBox.Show("Erro ao tentar TRANSFERIR A COMANDA!.\n\r" + er.Message.ToString(), "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
                else
                {
                    MessageBox.Show("Comanda Não Validada", "Comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                bRetorno = true;
            }
            catch
            {
                bRetorno = false;
            }
            return bRetorno;
        }
    }
}
