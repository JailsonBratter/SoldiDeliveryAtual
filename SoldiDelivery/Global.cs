using System.Configuration;
using SoldiDelivery.Classes;

public static class Global
{

    //Variável para controle de número de vias a serem impressas
    public static int pedNroVias = int.Parse(ConfigurationSettings.AppSettings["PedNroVias"]);
    //Variáveis papa controle da etiqueta de balança
    public static int BalancaCodigoDe = int.Parse(ConfigurationSettings.AppSettings["BalancaCodigoDe"]);
    public static int BalancaCodigoColunas = int.Parse(ConfigurationSettings.AppSettings["BalancaCodigoColunas"]);
    public static int BalancaValorInicio = int.Parse(ConfigurationSettings.AppSettings["BalancaValorInicio"]);
    public static int BalancaValorColunas = int.Parse(ConfigurationSettings.AppSettings["BalancaValorColunas"]);
    public static bool BalancaEtiquetaPeso = (int.Parse(ConfigurationSettings.AppSettings["BalancaEtiquetaPeso"]) == 1 ? true : false);
    public static bool ObservacaoItem = (int.Parse(ConfigurationSettings.AppSettings["ObservacaoItem"]) == 1 ? true : false);
    //Dados DEFAULT
    public static string strCidadeDefault = ConfigurationSettings.AppSettings["CidadeDefault"];
    public static string strUFDefault = ConfigurationSettings.AppSettings["UFDefault"];
    public static bool bolPedRecebido = false;
    public static int LinhasPorColunaProdutos = int.Parse(ConfigurationSettings.AppSettings["LinhasPorColunaProdutos"]);
    public static bool DepartamentosTabelaGrafica = (int.Parse(ConfigurationSettings.AppSettings["DepartamentosTabelaGrafica"]) == 1 ? true : false);
    public static double TaxaEntrega = double.Parse(ConfigurationSettings.AppSettings["TaxaEntrega"]);
    public static bool ImpressoraRemota = (int.Parse(ConfigurationSettings.AppSettings["ImpressoraRemota"]) == 1 ? true : false);

    //Endereco on será gravado o arquivo antes de imprimir
    public static string PastaDeArquivo = ConfigurationSettings.AppSettings["PastaDeArquivo"];

    public static string Impressora = ConfigurationSettings.AppSettings["Impressora"];
    public static string Impressora2 = ConfigurationSettings.AppSettings["Impressora2"];

    public static string EntregaImpressora1 = ConfigurationSettings.AppSettings["EntregaImpressora1"];
    public static string EntregaImpressora2 = ConfigurationSettings.AppSettings["EntregaImpressora2"];

    //Colunas para impressão
    public static int ColunasCupom = int.Parse(ConfigurationSettings.AppSettings["ColunasCupom"]);
    public static int Pesquisar = int.Parse(ConfigurationSettings.AppSettings["Pesquisar"]);
    
    //Cliente Padrao
    public static int ClientePadrao = int.Parse(ConfigurationSettings.AppSettings["ClientePadrao"]);
    public static bool EntregaComoPadrao = (int.Parse(ConfigurationSettings.AppSettings["EntregaComoPadrao"]) == 1 ? true : false);

    public static bool ObrigaLeituraComanda = (int.Parse(ConfigurationSettings.AppSettings["ObrigaLeituraComanda"]) == 1 ? true : false);

    //SAT
    public static bool SATIntegrado = (int.Parse(ConfigurationSettings.AppSettings["SATIntegrado"]) == 1 ? true : false);
    public static bool SATProducao = (int.Parse(ConfigurationSettings.AppSettings["SATProducao"]) == 1 ? true : false);
    public static int SATNumeroCaixa = int.Parse(ConfigurationSettings.AppSettings["SATNumeroCaixa"]);

    public static string PLUTaxaEntrega = ConfigurationSettings.AppSettings["PLUTaxaEntrega"];

    public static int TelaDePedido = (int.Parse(ConfigurationSettings.AppSettings["TelaDePedido"]));

    //Cliente em Cloud
    public static bool ControlaClienteINCloud = (int.Parse(ConfigurationSettings.AppSettings["ControlaClienteINCloud"]) == 1 ? true : false);
    public static string URLWSCloud = ConfigurationSettings.AppSettings["URLWSCloud"];

    public static string RappiAPI = ConfigurationSettings.AppSettings["RappiAPI"];
    public static string Filial = ConfigurationSettings.AppSettings["Filial"];

    public static bool PedRecebido
    {
        get
        {
            return bolPedRecebido;
        }
        set
        {
            bolPedRecebido = value;
        }
    }

    public static int[,] arrCores = new int[97, 3]{
            {224,224,224 },
            {255,255,0},
            {153,204,50},
            {112,219,147},
            {56,176,222},
            {216,191,216},
            {112,147,219},
            {0,255,0},
            {0,255,127},
            {204,50,153},
            {50,205,50},
            {217,217,25},
            {159,95,159},
            {254,255,0},
            {160,204,50},
            {120,219,147},
            {60,176,222},
            {220,191,216},
            {120,147,219},
            {10,255,0},
            {10,255,127},
            {210,50,153},
            {60,205,50},
            {220,217,25},
            {160,95,159},
            {255,255,0},
            {153,204,50},
            {112,219,147},
            {56,176,222},
            {216,191,216},
            {112,147,219},
            {0,255,0},
            {0,255,127},
            {204,50,153},
            {50,205,50},
            {217,217,25},
            {159,95,159},
            {254,255,0},
            {160,204,50},
            {120,219,147},
            {60,176,222},
            {220,191,216},
            {120,147,219},
            {10,255,0},
            {10,255,127},
            {210,50,153},
            {60,205,50},
            {220,217,25},
            {160,95,159},
            {255,255,0},
            {153,204,50},
            {112,219,147},
            {56,176,222},
            {216,191,216},
            {112,147,219},
            {0,255,0},
            {0,255,127},
            {204,50,153},
            {50,205,50},
            {217,217,25},
            {159,95,159},
            {254,255,0},
            {160,204,50},
            {120,219,147},
            {60,176,222},
            {220,191,216},
            {120,147,219},
            {10,255,0},
            {10,255,127},
            {210,50,153},
            {60,205,50},
            {220,217,25},
            {160,95,159},
            {255,255,0},
            {153,204,50},
            {112,219,147},
            {56,176,222},
            {216,191,216},
            {112,147,219},
            {0,255,0},
            {0,255,127},
            {204,50,153},
            {50,205,50},
            {217,217,25},
            {159,95,159},
            {254,255,0},
            {160,204,50},
            {120,219,147},
            {60,176,222},
            {220,191,216},
            {120,147,219},
            {10,255,0},
            {10,255,127},
            {210,50,153},
            {60,205,50},
            {220,217,25},
            {160,95,159}
        };
}