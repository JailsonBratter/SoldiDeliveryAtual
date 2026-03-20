using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Diagnostics;
using System.IO.Ports;
using System.Xml;
using System.Text.RegularExpressions;
using System.Globalization;

using SoldiDelivery.dao;


namespace SoldiDelivery.Code
{
    class Funcoes
    {
        //Remove acentos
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
            return sb.ToString();
        }

        //Retorna o próximo número da sequência
        public static String sequencia(String tabelaCampo)
        {
            SqlDataReader rs = Conexao.consulta("select * from sequenciais where tabela_coluna ='" + tabelaCampo + "'", true);
            String strSequencia = "";
            if (rs.Read())
            {
                bool empresa = (bool)rs["PERMITE_POR_EMPRESA"];
                if (!empresa)
                {
                    strSequencia = (long.Parse(rs["SEQUENCIA"].ToString()) + 1).ToString();

                }
                else
                {
                    SqlDataReader rsEmpresa = Conexao.consulta("select SEQUENCIA from empresa_sequenciais where tabela_coluna ='" + tabelaCampo + "' and empresa= 'MATRIZ'", true);
                    if (rsEmpresa.Read())
                    {
                        strSequencia = (long.Parse(rsEmpresa["SEQUENCIA"].ToString()) + 1).ToString();

                    }
                    if (rsEmpresa != null)
                        rsEmpresa.Close();

                }
            }
            if (rs != null)
                rs.Close();

            return strSequencia;

        }
        //Salva a sequência retornada
        public static bool salvaProximaSequencia(String tabelaCampo)
        {
            SqlDataReader rs = Conexao.consulta("select * from sequenciais where tabela_coluna ='" + tabelaCampo + "'", true);
            bool res = false;
            if (rs.Read())
            {
                String sql = "";
                bool empresa = (bool)rs["PERMITE_POR_EMPRESA"];
                if (!empresa)
                {
                    sql = "update sequenciais set sequencia='" + (long.Parse(rs["SEQUENCIA"].ToString()) + 1).ToString() + "' where tabela_coluna='" + tabelaCampo + "'";

                }
                else
                {
                    SqlDataReader rsEmpresa = Conexao.consulta("select * from empresa_sequenciais where tabela_coluna ='" + tabelaCampo + "' and empresa= 'MATRIZ'", true);
                    if (rsEmpresa.Read())
                    {
                        sql = "update empresa_sequenciais set sequencia='" + (long.Parse(rsEmpresa["SEQUENCIA"].ToString()) + 1).ToString() + "' where tabela_coluna='" + tabelaCampo + "' and empresa= 'MATRIZ'";
                    }
                    if (rsEmpresa != null)
                        rsEmpresa.Close();

                }

                res = Conexao.executarSql(sql);
            }
            if (rs != null)
                rs.Close();

            return res;
        }

        //Volta a sequência
        public static bool voltaUltimaSequencia(String tabelaCampo)
        {
            SqlDataReader rs = Conexao.consulta("select * from sequenciais where tabela_coluna ='" + tabelaCampo + "'", true);
            bool res = false;
            if (rs.Read())
            {
                String sql = "";
                bool empresa = (bool)rs["PERMITE_POR_EMPRESA"];
                if (!empresa)
                {
                    sql = "update sequenciais set sequencia='" + (long.Parse(rs["SEQUENCIA"].ToString()) - 1).ToString() + "' where tabela_coluna='" + tabelaCampo + "'";

                }
                else
                {
                    SqlDataReader rsEmpresa = Conexao.consulta("select * from empresa_sequenciais where tabela_coluna ='" + tabelaCampo + "' and empresa='MATRIZ'", true);
                    if (rsEmpresa.Read())
                    {
                        sql = "update empresa_sequenciais set sequencia='" + (long.Parse(rsEmpresa["SEQUENCIA"].ToString()) - 1).ToString() + "' where tabela_coluna='" + tabelaCampo + "' and empresa= 'MATRIZ'";
                    }
                    if (rsEmpresa != null)
                        rsEmpresa.Close();

                }

                res = Conexao.executarSql(sql);
            }
            if (rs != null)
                rs.Close();

            return res;
        }

        public static bool existePasta(String pasta)
        {
            try
            {
                StreamWriter ArqImprime = new StreamWriter(pasta + "\\teste.teste", false, Encoding.ASCII);
                ArqImprime.Write("testePasta");
                ArqImprime.Close();
                File.Delete(pasta + "\\teste.teste");
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool IsNumeric(string input)
        {
            long test;
            return long.TryParse(input, out test);
        }

        public static Double strToDouble(string valor)
        {
            double dblValor = 0;
            Double.TryParse(valor, out dblValor);
            return dblValor;
        }

        public static decimal strToDecimal(string valor)
        {
            decimal dblValor = 0;
            Decimal.TryParse(valor, out dblValor);
            return dblValor;
        }
        public static int strToInt(string valor)
        {
            int intValor = 0;
            int.TryParse(valor, out intValor);
            return intValor;
        }
        /// <summary>
        /// Inicia a chamada do form de mensagem de carregamento
        /// </summary>
        /// <returns>Retorna um obj do tipo form, para ser fechado</returns>
        public static MsgCarregando Carregar()
        {
            try
            {
                //Form a ser exibido durante o processamento
                var Carregar = new MsgCarregando();
                //Executando o form auxiliar em uma nova System.Threading.Thread
                var t = new Thread(Carregar.ShowDiag);
                //Iniciando a Thread
                t.Start();

                //Aguardando até q a Thread seja iniciada
                while (!Carregar.Started) { }

                return Carregar;
            }
            catch (Exception err)
            {
                throw err;
            }

        }

        /// <summary>
        /// Finaliza a chamada do form de mensagem de carregamento
        /// </summary>
        /// <param name="t">obj do tipo form retornado pelo metodo Carregar</param>
        public static void FimCarregando(MsgCarregando t)
        {
            try
            {

                t.DialogResult = DialogResult.Abort;

            }
            catch (Exception err)
            {
                throw err;
            }

        }

        public static void GravarLog(string ErroLOG)
        {
            try
            {
                string CaminhoLOG = @Application.StartupPath.ToString() + "\\LOG\\";

                if (!Directory.Exists(CaminhoLOG))
                    Directory.CreateDirectory(CaminhoLOG);

                string strArquivo = CaminhoLOG + "\\LOG" + DateTime.Now.ToString("yyyyMMdd") + ".TXT";
                StreamWriter log = new StreamWriter(strArquivo, true);
                log.WriteLine(DateTime.Today.ToString("dd-MM-yyyy") + " " + DateTime.Now.Hour.ToString("00") + ":" + DateTime.Now.Minute.ToString("00") + ":" + DateTime.Now.Second.ToString("00"));
                log.WriteLine(ErroLOG);
                log.Close();
            }
            catch (Exception)
            {

            }
        }

        public static int GerarSessaoSAT()
        {
            try
            {
                string Diretorio = Uteis.Diretorio_aux + "Sessao_SAT.xml";
                int UltimoNumero = 0;

                if (File.Exists(Diretorio))
                {
                    XmlDocument objxml = new XmlDocument();
                    objxml.Load(Diretorio);

                    UltimoNumero = ConvertstrToInt(objxml.SelectSingleNode("Sessao/Numero").InnerText);
                }

                UltimoNumero++;

                if (UltimoNumero == 999999)
                    UltimoNumero = 1;

                XmlTextWriter DocXML = new XmlTextWriter(Diretorio, Encoding.UTF8);
                DocXML.WriteStartElement("Sessao");
                DocXML.WriteElementString("Numero", UltimoNumero.ToString());
                DocXML.WriteEndElement();//End 

                //SALVANDO O XML
                DocXML.Flush();
                //FECHANDO O XML
                DocXML.Close();

                return UltimoNumero;
            }
            catch (Exception err)
            {
                GravarLog(err.Message);
                return 0;
            }
        }

        public static void LiberarSessaoSAT(string Ativacao, int fabricante)
        {
            try
            {
                for (int i = 0; i < 100; i++)
                {
                    IntPtr retornoStatus = SAT_ACESSO.ConsultarStatusOperacional(Funcoes.GerarSessaoSAT(), Ativacao, fabricante);

                    string RetornoStatusOp = Marshal.PtrToStringAnsi(retornoStatus);
                    string[] retornarStatusOp = null;
                    if (RetornoStatusOp != null)
                    {
                        retornarStatusOp = RetornoStatusOp.Split('|');
                    }

                }

            }
            catch (Exception err)
            {
                GravarLog(err.Message);
            }
        }

        /// <summary>
        /// Metoda para validar se a data final é maior que a inicial
        /// </summary>
        /// <param name="DataInicio">Data Inicial</param>
        /// <param name="DataFim">Data final</param>
        /// <returns>Retorna um obj do tipo bool</returns>
        public static bool ValidarData(DateTime DataInicio, DateTime DataFim)
        {
            try
            {
                // dividindo os valores das datas
                int diaInicio = DataInicio.Day;
                int diaFim = DataFim.Day;

                int MesInicio = DataInicio.Month;
                int MesFim = DataFim.Month;

                int AnoInicio = DataInicio.Year;
                int AnoFim = DataFim.Year;

                //verificando o ano
                if (AnoFim == AnoInicio)
                {
                    //verificando o mes
                    if (MesFim == MesInicio)
                    {
                        //verificando o dia
                        if (diaFim < diaInicio)
                            return false;
                    }
                    else if (MesFim > MesInicio)
                        return true;
                    else
                        return false;
                }
                else if (AnoFim > AnoInicio)
                    return true;
                else
                    return false;

                return true;
            }
            catch (Exception err)
            {

                throw err;
            }
        }

        /// <summary>
        /// Verifica se a data inserida é valida
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public static bool ValidarData(string valor)
        {
            DateTime nnumero = DateTime.Now;

            if (DateTime.TryParse(valor, out nnumero))
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// Metodo para definir o direrotio que os arquivos serão salvos
        /// </summary>
        /// <param name="dia">Se utilizará o diretorio para o dia</param>
        /// <returns></returns>
        public static string DefinirDiretorio(bool dia)
        {
            try
            {
                string Diretorio = Uteis.Diretorio;

                // Ano
                Diretorio += DateTime.Now.Year;
                if (!Directory.Exists(Diretorio))
                    Directory.CreateDirectory(Diretorio);

                // Mês
                Diretorio += "\\" + String.Format("{0:00}", DateTime.Now.Month);
                if (!Directory.Exists(Diretorio))
                    Directory.CreateDirectory(Diretorio);

                if (dia == true)
                {
                    // Dia
                    Diretorio += "\\" + String.Format("{0:00}", DateTime.Now.Day);
                    if (!Directory.Exists(Diretorio))
                        Directory.CreateDirectory(Diretorio);
                }


                return Diretorio + "\\";
            }
            catch (Exception err)
            {

                throw err;
            }
        }

        /// <summary>
        /// Define o diretório onde será salvo a pasta compactada
        /// </summary>
        /// <param name="Ano"></param>
        /// <param name="mes"></param>
        /// <returns></returns>
        public static string DefinirDiretorioZip(int Ano, int mes)
        {
            try
            {
                string Diretorio = Uteis.Diretorio;

                // Ano
                Diretorio += Ano;
                if (!Directory.Exists(Diretorio))
                    throw new Exception("O ano selecionado não possui notas");

                string DirMes = Diretorio + "\\" + String.Format("{0:00}", mes);
                if (!Directory.Exists(DirMes))
                    throw new Exception("O mes selecionado não possui notas");

                // 
                Diretorio += "\\Arq_Contabil";
                if (!Directory.Exists(Diretorio))
                    Directory.CreateDirectory(Diretorio);


                return Diretorio + "\\";

            }
            catch (Exception err)
            {

                throw err;
            }
        }

        /// <summary>
        /// Valida os caracteres permitidos de acordo com o tipo do campo
        /// </summary>
        /// <param name="tipo">Tipo do campo</param>
        /// <returns>Retorna uma string com os caracteres permitidos</returns>
        public static string ValidarCaracteres(int tipo)
        {
            string caracteresPermitido = "";

            if (tipo == 1)//texto
            {
                caracteresPermitido = "qwertyuiopasdfghjklzxcvbnm QWERTYUIOPASDFGHJKLZXCVBNM-.,1234567890";
            }
            else if (tipo == 2)//numero
            {
                caracteresPermitido = "0123456789";
            }
            else if (tipo == 3)//DINHEIRO
            {
                caracteresPermitido = "0123456789,";
            }
            else if (tipo == 4)//TEXTO SIMPLES
            {
                caracteresPermitido = "qwertyuiopasdfghjklzxcvbnm QWERTYUIOPASDFGHJKLZXCVBNM";
            }

            return caracteresPermitido;

        }

        /// <summary>
        /// Metodo para arredondar as bordas de um objeto
        /// </summary>
        /// <param name="Width">Largura do objeto a ser arredondado</param>
        /// <param name="Height">Altura do objeto a ser arredondado</param>
        /// /// <param name="Topo">Se será arredondado o topo do obj</param>
        /// /// <param name="Inferior">Se será arredondado o inferior do obj</param>
        /// <returns>Retorna um obj do tipo GraphicsPath</returns>
        public static GraphicsPath BorderRadius(int Width, int Height, bool Topo, bool Inferior)
        {

            GraphicsPath PastaGrafica = new GraphicsPath();
            PastaGrafica.AddRectangle(new Rectangle(1, 1, Width, Height));

            if (Topo == true)
            {
                //Arredondar canto superior esquerdo        
                PastaGrafica.AddRectangle(new Rectangle(1, 1, 10, 10));
                PastaGrafica.AddPie(1, 1, 20, 20, 180, 90);

                //Arredondar canto superior direito
                PastaGrafica.AddRectangle(new Rectangle(Width - 12, 1, 12, 13));
                PastaGrafica.AddPie(Width - 24, 1, 24, 26, 270, 90);
            }

            if (Inferior == true)
            {
                //Arredondar canto inferior esquerdo
                PastaGrafica.AddRectangle(new Rectangle(1, Height - 10, 10, 10));
                PastaGrafica.AddPie(1, Height - 20, 20, 20, 90, 90);

                //Arredondar canto inferior direito
                PastaGrafica.AddRectangle(new Rectangle(Width - 12, Height - 13, 13, 13));
                PastaGrafica.AddPie(Width - 24, Height - 26, 24, 26, 0, 90);
            }

            PastaGrafica.SetMarkers();


            return PastaGrafica;
        }

        /// <summary>
        /// Metodo para gera uma cor da paleta do sistema (15 cores disponiveis)
        /// </summary>
        /// <param name="Index">Index da cor a ser gerada</param>
        /// <returns>Retorna um obj do tipo Color</returns>
        public static Color Cor(int Index)
        {
            if (Index == 0)
            {
                return Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(112)))));//MidnightBlue
            }
            else if (Index == 1)
            {
                return Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(90)))), ((int)(((byte)(205)))));//SlateBlue
            }
            else if (Index == 2)
            {
                return Color.FromArgb(((int)(((byte)(123)))), ((int)(((byte)(104)))), ((int)(((byte)(238)))));//MediumSlateBlue
            }
            else if (Index == 3)
            {
                return Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));//Padrão do sistema
            }
            else if (Index == 4)
            {
                return Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));//SteelBlue
            }
            else if (Index == 5)
            {
                return Color.FromArgb(((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));//RoyalBule
            }
            else if (Index == 6)
            {
                return Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(144)))), ((int)(((byte)(255)))));//DodgerBlue
            }
            else if (Index == 7)
            {
                return Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(149)))), ((int)(((byte)(237)))));//CornflowerBlue
            }
            else if (Index == 8)
            {
                return Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(0)))), ((int)(((byte)(130)))));//Indigo
            }
            else if (Index == 9)
            {
                return Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(0)))), ((int)(((byte)(211)))));//DarkViolet
            }
            else if (Index == 10)
            {
                return Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(85)))), ((int)(((byte)(211)))));//MediumOrchid
            }
            else if (Index == 11)
            {
                return Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(112)))), ((int)(((byte)(214)))));//Orchid
            }
            else if (Index == 12)
            {
                return Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));//Teal
            }
            else if (Index == 13)
            {
                return Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(178)))), ((int)(((byte)(170)))));//LightSeaGreen
            }
            else if (Index == 14)
            {
                return Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(206)))), ((int)(((byte)(209)))));//DarkTurquoise
            }
            else if (Index == 15)
            {
                return Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(205)))), ((int)(((byte)(170)))));//MediumAquamarine
            }


            return Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(139)))), ((int)(((byte)(87)))));//SeaGreen
        }

        /// <summary>
        /// Metodo para converter string em int
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>Retorna um obj do tipo int</returns>
        public static int ConvertstrToInt(string valor)
        {
            int nnumero = 0;

            if (int.TryParse(valor, out nnumero))
            {
                return nnumero;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Metodo para converter string em int64
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>Retorna um obj do tipo Int64</returns>
        public static Int64 ConvertstrToLong(string valor)
        {
            Int64 nnumero = 0;

            if (Int64.TryParse(valor, out nnumero))
            {
                return nnumero;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Metodo para converter string em decimal
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>Retorna um obj do tipo Decimal, sendo 0 no caso de falha da conversão</returns>
        public static Decimal ConvertstrToDecimal(string valor)
        {
            Decimal nnumero = 0;

            if (Decimal.TryParse(valor, out nnumero))
            {
                return nnumero;
            }
            else
            {
                return 0;
            }
        }

        /// <summary>
        /// Metodo para converter uma string em DateTime
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>Retona um obj do tipo DateTime, sendo a data atual para caso de falha na conversão</returns>
        public static DateTime ConvertstrToDateTime(string valor)
        {
            DateTime nnumero = DateTime.Now;

            if (DateTime.TryParse(valor, out nnumero))
            {
                return nnumero;
            }
            else
            {
                return DateTime.Now;
            }
        }

        /// <summary>
        /// Metodo para converter uma string em DateTime
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>Retona um obj do tipo DateTime, sendo a data atual para caso de falha na conversão</returns>
        public static DateTime ConvertstrToDateTimeMin(string valor)
        {
            DateTime nnumero = DateTime.MinValue;

            if (DateTime.TryParse(valor, out nnumero))
            {
                return nnumero;
            }
            else
            {
                return DateTime.MinValue;
            }
        }

        /// <summary>
        /// Metodo para converter uma string em bool
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>retorna um obj do tipo bool</returns>
        public static bool ConvertstrToBoolean(string valor)
        {
            bool resultado = false;

            if (valor != "")
            {
                if (valor == "False" || valor == "false" || valor == "0")
                {
                    return resultado;
                }
                else if (valor == "true" || valor == "True" || valor == "1")
                {
                    resultado = true;
                    return resultado;
                }
                else
                {
                    return resultado;
                }
            }
            else
            {
                return resultado;
            }
        }

        /// <summary>
        /// Metodo para converter Bool em int (0 ou 1)
        /// </summary>
        /// <param name="valor"></param>
        /// <returns>
        /// 0 ou 1
        /// </returns>
        public static int ConvertBoolToBit(bool valor)
        {
            int numero = 0;

            if (valor == true)
            {
                numero = 1;
            }

            return numero;
        }

        /// <summary>
        /// Metodo para validar o CPF
        /// </summary>
        /// <param name="cpf"></param>
        /// <returns></returns>
        public static bool IsCpf(string cpf)
        {

            int[] multiplicador1 = new int[9] { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[10] { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            string tempCpf;
            string digito;

            int soma;
            int resto;

            cpf = cpf.Trim();
            cpf = cpf.Replace(".", "").Replace("-", "");

            if (cpf.Length != 11)

                return false;

            tempCpf = cpf.Substring(0, 9);
            soma = 0;

            for (int i = 0; i < 9; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

            resto = soma % 11;

            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;
            digito = resto.ToString();
            tempCpf = tempCpf + digito;
            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];
            resto = soma % 11;
            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;
            digito = digito + resto.ToString();

            return cpf.EndsWith(digito);

        }

        /// <summary>
        /// Metodo para validar o CNPJ
        /// </summary>
        /// <param name="cnpj"></param>
        /// <returns></returns>
        public static bool IsCnpj(string cnpj)
        {

            int[] multiplicador1 = new int[12] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] multiplicador2 = new int[13] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma;
            int resto;

            string digito;
            string tempCnpj;

            cnpj = cnpj.Trim();
            cnpj = cnpj.Replace(".", "").Replace("-", "").Replace("/", "");

            if (cnpj.Length != 14)
                return false;

            tempCnpj = cnpj.Substring(0, 12);
            soma = 0;

            for (int i = 0; i < 12; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * multiplicador1[i];
            resto = (soma % 11);

            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;
            digito = resto.ToString();
            tempCnpj = tempCnpj + digito;
            soma = 0;

            for (int i = 0; i < 13; i++)
                soma += int.Parse(tempCnpj[i].ToString()) * multiplicador2[i];
            resto = (soma % 11);

            if (resto < 2)
                resto = 0;
            else
                resto = 11 - resto;
            digito = digito + resto.ToString();

            return cnpj.EndsWith(digito);

        }

        public static bool IsTel(string Tel)
        {
            string Expressao = @"^(?:(?:\+|00)?(55)\s?)?(?:\(?([1-9][0-9])\)?\s?)?(?:((?:9\d|[2-9])\d{3})\-?(\d{4}))$";

            Regex regex = new Regex(Expressao);
            Match match = regex.Match(Tel);

            return match.Success;
        }

        /// <summary>
        /// Remove caracteres especiais de uma string.
        /// </summary>
        /// <param name="valor">String com caracteres especiais</param>
        /// <returns>Parâmetro 'valor' sem caracteres especiais</returns>
        public static string RemoverCaracteresEspeciais(string valor)
        {
            Regex r = new Regex("(?:[^a-z0-9 ]|(?<=['\"])s)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
            return r.Replace(valor, String.Empty);
        }

        /// <summary>
        /// Extrai a data da ultima comunicação do Sat com a Sefaz
        /// </summary>
        /// <returns></returns>
        public static string[] ExtrairDataComSAT()
        {
            try
            {
                // Criando Objeto
                Random Sessao = new Random();
                //Consultando Status SAT
                IntPtr retornoStatus = SAT_ACESSO.ConsultarStatusOperacional(Funcoes.GerarSessaoSAT(),
                    Uteis.CodAtivacao, Uteis.SAT_FabricanteID);

                //Pegando o retorno do SAT
                string RetornoStatusOp = Marshal.PtrToStringAnsi(retornoStatus);
                string[] retornarStatusOp = RetornoStatusOp.Split('|');

                string[] retorno = { "0", "0", "0" };
                // Validando se o SAT esta operando
                if (retornarStatusOp.Length > 5)
                {
                    long dataHora = ConvertstrToLong(retornarStatusOp[23]);
                    DateTime Data = ConvertstrToDateTime(String.Format("{0:0000-00-00 00:00:00}", dataHora));
                    retorno[0] = Data.ToString("dd-MM-yyyy HH:mm:ss");
                    retorno[1] = retornarStatusOp[5];
                    retorno[2] = retornarStatusOp[13];
                    return retorno;
                }

                return retorno;
            }
            catch (Exception err)
            {

                throw err;
            }
        }


        /// <summary>
        /// Atualiza o controle de COO no banco de dados
        /// </summary>
        /*
        public static void AtualizarControleSenha()
        {
            try
            {
                ParametrosDAO ObjParam = new ParametrosDAO();
                ObjParam = ObjParam.BuscarParametros(Loja.ID_loja);
                Loja.UltimaSenha = ObjParam.ID_Controle_Senha + 1;
                if (Loja.UltimaSenha > Uteis.MaxSenha)
                    Loja.UltimaSenha = Uteis.MinSenha;

                ObjParam.AtualizarSenha(Loja.ID_loja, Loja.UltimaSenha);
            }
            catch (Exception)
            {

                throw;
            }
        }
        */

        public static void TestarXML()
        {
            try
            {
                string XMLEnviar = "";
                // Criando Objeto
                Random Sessao = new Random();

                OpenFileDialog DialogLogo = new OpenFileDialog
                {
                    //Proibe multiseleção
                    Multiselect = false,
                    Title = "Abrir XML",
                    CheckFileExists = true,
                };
                //Abra uma janela p/ buscar e selecionar um arquivo direto do pc
                if (DialogLogo.ShowDialog() == DialogResult.OK)
                {
                    System.Xml.XmlDocument DocXml2 = new System.Xml.XmlDocument();
                    DocXml2.Load(DialogLogo.FileName.ToString());
                    XMLEnviar = DocXml2.InnerXml;
                }

                PerformanceCounter performanceCounter = new PerformanceCounter();
                Process currentProc = Process.GetCurrentProcess();

                long memoryUsed = currentProc.PrivateMemorySize64;

                #region Consultando SAT
                //Consultando Status SAT
                IntPtr retornoStatus = SAT_ACESSO.ConsultarStatusOperacional(Funcoes.GerarSessaoSAT(), Uteis.CodAtivacao, Uteis.SAT_FabricanteID);

                //Pegando o retorno do SAT
                string RetornoStatusOp = Marshal.PtrToStringAnsi(retornoStatus);
                string[] retornarStatusOp = RetornoStatusOp.Split('|');
                #endregion

                // Validando se o SAT esta operando
                if (retornarStatusOp.Length > 6)
                {
                    #region Gerando Cupom
                    // Mandando dados para o SAT
                    IntPtr retornoVenda = SAT_ACESSO.EnviarDadosVenda(Funcoes.GerarSessaoSAT(), Uteis.CodAtivacao, XMLEnviar, Uteis.SAT_FabricanteID);
                    //Pegando o retorno do SAT
                    string EnviarDados = Marshal.PtrToStringAnsi(retornoVenda);
                    string[] retornar = EnviarDados.Split('|');
                    #endregion

                    if (retornar.Length > 6)
                    {
                        //Fazendo as conversões de base64
                        byte[] decodXML = Convert.FromBase64String(retornar[6]);
                        string RetornoXML = Encoding.UTF8.GetString(decodXML);

                        System.Xml.XmlDocument objxml = new System.Xml.XmlDocument();
                        objxml.LoadXml(RetornoXML);
                        SaveFileDialog saveFile = new SaveFileDialog();
                        saveFile.Filter = "XML|*.xml";
                        saveFile.FileName = retornar[8] + ".xml";

                        if (saveFile.ShowDialog() == DialogResult.OK)
                        {
                            string diretorio = "";
                            if (saveFile.FileName.IndexOf(".xml") == -1 && saveFile.FileName.IndexOf(".XML") == -1)
                                diretorio = saveFile.FileName + ".xml";
                            else
                                diretorio = saveFile.FileName;
                            objxml.Save(diretorio);
                        }
                        else
                            MessageBox.Show(RetornoXML);
                    }
                    else
                        MessageBox.Show(EnviarDados);
                }
                else
                {
                    MessageBox.Show(RetornoStatusOp);
                }

                // MessageBox.Show(memoryUsed.ToString());
            }
            catch (Exception)
            {

                throw;
            }
        }
        public static string FormatSQL(Double dblValor)
        {
            string strSQL = "";
            strSQL = dblValor.ToString().Replace(",", ".");
            return strSQL;
        }

        public static void gerararquivo()
        {
            Double dblValor = 0;

            Double dblQtde = 0;
            Double dblVUnit = 0;
            Double dblVTot = 0;
            Double dblVTotal = 0;

            //Para uso na impressão da observação
            String strObservacao = Program.ped.obs;
            int intColuna = 0;
            string strCupom = "";

            string endereco = "";
            string impressora = "";
            string arquivo = "";

            //Program.ped.CarregarPedido(Program.ped.pedido);

            strCupom = "\r\n";
            strCupom += Program.filial.fantasia + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "         *** D E L I V E R Y ***" + "\r\n";
            }
            else
            {
                strCupom += "         ***   B A L C A O   ***" + "\r\n";
            }
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Atendente:" + Program.user.nome.ToString() + "   " + DateTime.Now.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "P E D I D O: " + Program.ped.pedido.ToString().PadLeft(8, ' ') + "\r\n";
            strCupom += "Data do Pedido:   " + Convert.ToDateTime(Program.ped.data_Cadastro).ToString("dd-MM-yyyy") + "\r\n";
            strCupom += "Agendado para: " + Program.ped.data_Entrega.ToString("dd-MM-yyyy HH:mm") + "\r\n";
            //Imprimir dados do cliente.
            strCupom += "------------------------------------------" + "\r\n";
            strCupom += "Dados de Entrega:" + "\r\n";
            if (Program.ped.entregador.Trim().Length > 0)
            {
                strCupom += "\r\n";
                strCupom += "Entregador: " + Program.ped.entregador + "\r\n";
            }
            strCupom += "\r\n";
            if (Program.ped.entrega)
            {
                strCupom += "Nome..: " + Program.RemoverAcentos(Program.cli.Nome.Trim()) + "\r\n";
                if (!Program.ped.EnderecoEntrega.Equals(""))
                {
                    DataTable dtEndLocalEntrega = Program.cli.dtLocalEntrega(Program.ped.EnderecoEntrega);
                    if (dtEndLocalEntrega.Rows.Count > 0)
                    {
                        strCupom += "LOCAL.: " + Program.ped.EnderecoEntrega + "\r\n";
                        strCupom += "Ender.: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][0].ToString().Trim()) + ", " + dtEndLocalEntrega.Rows[0][1].ToString().Trim() + "\r\n";
                        strCupom += "Comp.:  " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][2].ToString().Trim()) + "\r\n";
                        strCupom += "Bairro: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][3].ToString().Trim()) + "\r\n";
                        strCupom += "Cidade: " + Program.RemoverAcentos(dtEndLocalEntrega.Rows[0][4].ToString().Trim()) + " CEP: " + dtEndLocalEntrega.Rows[0][6].ToString().Trim() + "\r\n";
                    }
                }
                else
                {
                    strCupom += "Ender.: " + Program.RemoverAcentos(Program.cli.Endereco.Trim()) + ", " + Program.cli.Nro.Trim() + "\r\n";
                    strCupom += "Comp.:  " + Program.RemoverAcentos(Program.cli.Complemento.Trim()) + "\r\n";
                    strCupom += "Bairro: " + Program.RemoverAcentos(Program.cli.Bairro.Trim()) + "\r\n";
                    strCupom += "Cidade: " + Program.RemoverAcentos(Program.cli.Cidade.Trim()) + " CEP: " + Program.cli.CEP.Trim() + "\r\n";
                }
                //Imprimir TODOS OS TELEFONES cadastrados
                strCupom += "Fone..: ";
                foreach (DataRow row in Program.cli.telefones.Rows)
                {
                    strCupom += " " + row[0].ToString();
                }
                strCupom += "\r\n";
            }
            strCupom += "-----------------------------------------" + "\r\n";
            strCupom += "OBSERVACOES:\r\n\r\n";
            strObservacao = Program.ped.obs;

            if (strObservacao.Trim().Length > 45)
            {
                try
                {
                    while (strObservacao.Trim().Length > 0)
                    {
                        strCupom += Program.RemoverAcentos(strObservacao.Trim().Substring(0, (strObservacao.Length > 46) ? 45 : strObservacao.Length - 1)) + "\r\n";
                        intColuna = (strObservacao.Length > 45) ? 45 : strObservacao.Length;
                        if (intColuna >= 45)
                        {
                            strObservacao = strObservacao.Trim().Substring(intColuna, strObservacao.Length - intColuna);
                        }
                        else
                        {
                            strObservacao = "";
                        }
                    }
                }
                catch (Exception e)
                {
                    strCupom += Program.RemoverAcentos(strObservacao.Trim()) + "\r\n";
                }
            }
            else
            {
                strCupom += Program.RemoverAcentos(strObservacao) + "\r\n";
            }

            strCupom = strCupom + "==========================================" + "\r\n";
            strCupom = strCupom + "Item Codigo     Descricao" + "\r\n";
            strCupom = strCupom + "   qtde         Prc Unitario   Total Item" + "\r\n";
            strCupom = strCupom + "------------------------------------------" + "\r\n";

            dblVTotal = 0;
            //Impressão dos itens

            string IDFracaoAtual = "";
            string IDFracaoAnt = "";
            string strLinhaProduto = "";
            int intQTdeProduto = 1;
            double dblVlrFracao = 0;
            string strImpressaoFracao = "";
            bool bolFracaoImpressa = true;

            for (int i = 0; i < Program.ped.PedidoItens.dtItens.Rows.Count; i++)
            {
                //strCupom += (i + 1).ToString().Trim().PadLeft(3, '0') + " ";
                //Checa se o produto trata de um produto do TIPO VENDA EM FRAÇÃO (PIZZA, PORÇÃO)

                if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual && !IDFracaoAtual.Equals(""))
                {
                    strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                    strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                    strCupom += strLinhaProduto + strImpressaoFracao;
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                    strLinhaProduto = "";
                    strImpressaoFracao = "";
                    bolFracaoImpressa = true;
                    IDFracaoAtual = "";
                    dblVlrFracao = 0;
                }

                if (Program.strToInt(Program.ped.PedidoItens.dtItens.Rows[i][9].ToString()) > 99)
                {
                    bolFracaoImpressa = false;
                    if (Program.ped.PedidoItens.dtItens.Rows[i][9].ToString() != IDFracaoAtual)
                    {
                        strLinhaProduto = Program.ped.PedidoItens.dtItens.Rows[i][12].ToString() + "\r\n";
                    }
                    IDFracaoAtual = Program.ped.PedidoItens.dtItens.Rows[i][9].ToString();
                    dblVlrFracao += Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());

                    strImpressaoFracao += "   ";
                    strImpressaoFracao += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sqlFracao = "";
                    sqlFracao = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObsF = Program.ped.PedidoItens.dtItensObs.Select(sqlFracao);
                    foreach (DataRow row in rowObsF)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strImpressaoFracao += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }

                }
                else
                {
                    dblQtde = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][3].ToString());
                    strCupom += dblQtde.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde

                    dblVUnit = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][5].ToString());
                    strCupom += dblVUnit.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario

                    dblVTot = Double.Parse(Program.ped.PedidoItens.dtItens.Rows[i][6].ToString());
                    strCupom += dblVTot.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total

                    strCupom += Program.ped.PedidoItens.dtItens.Rows[i][2].ToString().PadLeft(6, '0') + " ";
                    strCupom += ((Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Length > 34) ? Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim().Substring(0, 34) : Program.ped.PedidoItens.dtItens.Rows[i][11].ToString().Trim()) + "\r\n";

                    string sql = "";
                    sql = "Plu = '" + Program.ped.PedidoItens.dtItens.Rows[i][2].ToString() + "' AND Id = " + Program.ped.PedidoItens.dtItens.Rows[i][7].ToString();
                    DataRow[] rowObs = Program.ped.PedidoItens.dtItensObs.Select(sql);
                    foreach (DataRow row in rowObs)
                    {
                        if (!row[8].ToString().Equals(""))
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + (Double.Parse(row[10].ToString()) * Double.Parse(row[9].ToString())).ToString("N2").PadLeft(12, ' ') + "\r\n";
                        }
                        else
                        {
                            strCupom += (row[5].ToString().Equals("C") ? " COM >> " : " SEM >> ") + row[4].ToString() + "\r\n";
                        }
                    }
                    strCupom = strCupom + "------------------------------------------" + "\r\n";
                }
            }
            if (!bolFracaoImpressa)
            {
                strCupom += 1.ToString("N3").Trim().PadLeft(9, ' ') + "   X   "; //Qtde
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "  =   ";//Unitario
                strCupom += dblVlrFracao.ToString("N2").Trim().PadLeft(10, ' ') + "\r\n";//Total
                strCupom += strLinhaProduto + strImpressaoFracao;
                strCupom = strCupom + "------------------------------------------" + "\r\n";
                bolFracaoImpressa = true;
            }
            strCupom = strCupom + "Taxa de Entrega R$".PadLeft(30, ' ') + Program.ped.txentrega.ToString("N2").PadLeft(12, ' ') + "\r\n";
            strCupom = strCupom + "Total R$".PadLeft(30, ' ') + Program.ped.total.ToString("N2").PadLeft(12, ' ') + "\r\n" + "\r\n";

            //Impressão dos pagamento
            foreach (DataRow row in Program.ped.PedidoPagamentos.dtPgto.Rows)
            {
                if (row[0].ToString() != null)
                {
                    strCupom += row[1].ToString().PadLeft(30, ' ');
                    dblValor = Double.Parse(row[0].ToString());
                    strCupom += dblValor.ToString("N2").PadLeft(12, ' ') + "\r\n";

                    dblVTotal += dblValor;
                }
            }

            //Calculo do troco
            if (dblVTotal > Program.ped.total)
            {
                strCupom += "\r\n";
                strCupom += "Troco".PadLeft(30, ' ') + (dblVTotal - Program.ped.total).ToString("N2").PadLeft(12, ' ') + "\r\n";
            }
            strCupom = strCupom + "==========================================" + "\r\n";

            //Linhas a mais no final da impressão
            strCupom += "\r\n\r\n\r\n";

            //strCupom += (char)29 + (char)86 + (char)0;

            string GS = Convert.ToString((char)29);

            string comando = "";
            comando += GS + "V" + (char)0;
            strCupom += comando;

            endereco = Global.PastaDeArquivo;
            arquivo = endereco + "\\Pedido" + Program.ped.pedido.ToString().Trim().PadLeft(6, '0').Trim() + ".TXT";

            impressora = Global.Impressora;
            if (Funcoes.existePasta(endereco))
            {

                StreamWriter ArqImprime = new StreamWriter(arquivo, false, Encoding.ASCII);
                ArqImprime.Write(strCupom);
                ArqImprime.Close();
                //if (MessageBox.Show("Confirma Impressão do pedido?", "Pedido", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                //{
                File.Copy(arquivo, impressora);
                //}
            }

        }
    }
}
