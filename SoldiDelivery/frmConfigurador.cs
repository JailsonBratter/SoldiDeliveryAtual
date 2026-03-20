using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Xml;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Configuration;
using SoldiDelivery.Code;
using System.IO;

namespace SoldiDelivery.Classes
{
    public partial class frmConfigurador : Form
    {
        public frmConfigurador()
        {
            InitializeComponent();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmConfigurador_Load(object sender, EventArgs e)
        {
            XmlDocument docXML = new XmlDocument();

            string caminhoExecutavel = System.AppDomain.CurrentDomain.BaseDirectory.ToString();
            string arquivoXMLCFG = caminhoExecutavel + "SoldiDelivery.XML";

            //Balança
            cboImpressoraPrimeiraVia.Items.Clear();
            cboImpressoraSegundaVia.Items.Clear();
            cboEntregaImpressora1.Items.Clear();
            cboEntregaImpressora2.Items.Clear();

            if (File.Exists(arquivoXMLCFG))
            {
                docXML.Load(arquivoXMLCFG);
            }
            else
            {
                MessageBox.Show("Não existe arquivo SoldiDelivery.XML", "Configurador", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }

            XmlNodeList impressoras = docXML.GetElementsByTagName("IMPRESSORAS");
            
            //Adiciona lsita de impressoras do windows nos combos
            //foreach (string impressora in PrinterSettings.InstalledPrinters)
            for (int i = 0; i < impressoras.Count; i++)
            {
                for (int j= 0; j < impressoras.Item(0).ChildNodes.Count; j++)
                {
                    cboImpressoraPrimeiraVia.Items.Add(impressoras.Item(i).ChildNodes[j].Attributes["NOME"].InnerText + "|" + impressoras.Item(i).ChildNodes[j].Attributes["CAMINHO"].InnerText);
                    cboImpressoraSegundaVia.Items.Add(impressoras.Item(i).ChildNodes[j].Attributes["NOME"].InnerText + "|" + impressoras.Item(i).ChildNodes[j].Attributes["CAMINHO"].InnerText);
                    cboEntregaImpressora1.Items.Add(impressoras.Item(i).ChildNodes[j].Attributes["NOME"].InnerText + "|" + impressoras.Item(i).ChildNodes[j].Attributes["CAMINHO"].InnerText);
                    cboEntregaImpressora2.Items.Add(impressoras.Item(i).ChildNodes[j].Attributes["NOME"].InnerText + "|" + impressoras.Item(i).ChildNodes[j].Attributes["CAMINHO"].InnerText);
                }
            }
            cboVias.Text = Global.pedNroVias.ToString();
            cboImpressoraPrimeiraVia.Text = Global.Impressora;
            cboImpressoraSegundaVia.Text = Global.Impressora2;

            cboEntregaImpressora1.Text = Global.EntregaImpressora1;
            cboEntregaImpressora2.Text = Global.EntregaImpressora2;

            chkImpressaoRemota.Checked = Global.ImpressoraRemota;
        }

        private void btnConfirma_Click(object sender, EventArgs e)
        {
            //Validando parâmetros
            if (cboImpressoraPrimeiraVia.Text.Trim().Equals("") || cboImpressoraSegundaVia.Text.Trim().Equals("") || Funcoes.ConvertstrToInt(cboVias.Text) <= 0)
            {
                MessageBox.Show("Impressoras não podem conter valorez vazios.", "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //Salvando no configurador
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            int colunaNome = 0;
            //Número de vias
            config.AppSettings.Settings.Remove("PedNroVias");
            config.AppSettings.Settings.Add("PedNroVias", cboVias.Text);

            //Impressora 1ª via
            config.AppSettings.Settings.Remove("Impressora");
            colunaNome = cboImpressoraPrimeiraVia.Text.IndexOf('|');
            if (colunaNome < 0)
            {
                config.AppSettings.Settings.Add("Impressora", cboImpressoraPrimeiraVia.Text);
            }
            else
            {
                config.AppSettings.Settings.Add("Impressora", cboImpressoraPrimeiraVia.Text.Substring(colunaNome+1));
            }
            //Impressora 2ª via
            config.AppSettings.Settings.Remove("Impressora2");
            colunaNome = cboImpressoraSegundaVia.Text.IndexOf('|');
            if (colunaNome < 0)
            {
                config.AppSettings.Settings.Add("Impressora2", cboImpressoraSegundaVia.Text);
            }
            else
            {
                config.AppSettings.Settings.Add("Impressora2", cboImpressoraSegundaVia.Text.Substring(colunaNome+1));
            }

            //Impressora Entrega primeira via
            config.AppSettings.Settings.Remove("EntregaImpressora1");
            colunaNome = cboEntregaImpressora1.Text.IndexOf('|');
            if (colunaNome < 0)
            {
                config.AppSettings.Settings.Add("EntregaImpressora1", cboEntregaImpressora1.Text);
            }
            else
            {
                config.AppSettings.Settings.Add("EntregaImpressora1", cboEntregaImpressora1.Text.Substring(colunaNome + 1));
            }

            //Impressora Entrega segunda via
            config.AppSettings.Settings.Remove("EntregaImpressora2");
            colunaNome = cboEntregaImpressora2.Text.IndexOf('|');
            if (colunaNome < 0)
            {
                config.AppSettings.Settings.Add("EntregaImpressora2", cboEntregaImpressora2.Text);
            }
            else
            {
                config.AppSettings.Settings.Add("EntregaImpressora2", cboEntregaImpressora2.Text.Substring(colunaNome + 1));
            }


            //Habilita/Desabilita impressão remota
            config.AppSettings.Settings.Remove("ImpressoraRemota");
            config.AppSettings.Settings.Add("ImpressoraRemota", (chkImpressaoRemota.CheckState == CheckState.Checked ? "1" : "0"));

            //Número de vias
            config.AppSettings.Settings.Remove("ObrigaLeituraComanda");
            config.AppSettings.Settings.Add("ObrigaLeituraComanda", cboVias.Text);

            //Salvando o arquivo de configuração
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");

            //Alterando objetos 
            Global.pedNroVias = int.Parse(ConfigurationSettings.AppSettings["PedNroVias"]);
            Global.Impressora = ConfigurationSettings.AppSettings["Impressora"];
            Global.Impressora2 = ConfigurationSettings.AppSettings["Impressora2"];
            Global.EntregaImpressora1 = ConfigurationSettings.AppSettings["EntregaImpressora1"];
            Global.EntregaImpressora2 = ConfigurationSettings.AppSettings["EntregaImpressora2"];
            Global.ImpressoraRemota = (int.Parse(ConfigurationSettings.AppSettings["ImpressoraRemota"]) == 1 ? true : false);


            MessageBox.Show("Configurações salvas com sucesso", "Configuração", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
    }
}
