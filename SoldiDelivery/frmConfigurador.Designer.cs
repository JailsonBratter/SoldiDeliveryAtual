namespace SoldiDelivery.Classes
{
    partial class frmConfigurador
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfigurador));
            this.btnConfirma = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboEntregaImpressora2 = new System.Windows.Forms.ComboBox();
            this.cboEntregaImpressora1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.chkImpressaoRemota = new System.Windows.Forms.CheckBox();
            this.cboVias = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboImpressoraSegundaVia = new System.Windows.Forms.ComboBox();
            this.cboImpressoraPrimeiraVia = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.chkComanda = new System.Windows.Forms.CheckBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnConfirma
            // 
            this.btnConfirma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirma.Image = ((System.Drawing.Image)(resources.GetObject("btnConfirma.Image")));
            this.btnConfirma.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnConfirma.Location = new System.Drawing.Point(645, 371);
            this.btnConfirma.Name = "btnConfirma";
            this.btnConfirma.Size = new System.Drawing.Size(67, 67);
            this.btnConfirma.TabIndex = 40;
            this.btnConfirma.Text = "OK";
            this.btnConfirma.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnConfirma.UseVisualStyleBackColor = true;
            this.btnConfirma.Click += new System.EventHandler(this.btnConfirma_Click);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.Image = ((System.Drawing.Image)(resources.GetObject("btnSair.Image")));
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSair.Location = new System.Drawing.Point(718, 371);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(67, 67);
            this.btnSair.TabIndex = 39;
            this.btnSair.Text = "Fechar";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(788, 353);
            this.tabControl1.TabIndex = 41;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.cboEntregaImpressora2);
            this.tabPage1.Controls.Add(this.cboEntregaImpressora1);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.chkImpressaoRemota);
            this.tabPage1.Controls.Add(this.cboVias);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.cboImpressoraSegundaVia);
            this.tabPage1.Controls.Add(this.cboImpressoraPrimeiraVia);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(780, 327);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Impressora";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(16, 68);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(41, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Retira";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(16, 185);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Entrega";
            // 
            // cboEntregaImpressora2
            // 
            this.cboEntregaImpressora2.FormattingEnabled = true;
            this.cboEntregaImpressora2.Location = new System.Drawing.Point(114, 242);
            this.cboEntregaImpressora2.Name = "cboEntregaImpressora2";
            this.cboEntregaImpressora2.Size = new System.Drawing.Size(453, 21);
            this.cboEntregaImpressora2.TabIndex = 11;
            // 
            // cboEntregaImpressora1
            // 
            this.cboEntregaImpressora1.FormattingEnabled = true;
            this.cboEntregaImpressora1.Location = new System.Drawing.Point(114, 213);
            this.cboEntregaImpressora1.Name = "cboEntregaImpressora1";
            this.cboEntregaImpressora1.Size = new System.Drawing.Size(453, 21);
            this.cboEntregaImpressora1.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Impressora 2ª VIA";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 213);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Impressora 1ª VIA";
            // 
            // chkImpressaoRemota
            // 
            this.chkImpressaoRemota.AutoSize = true;
            this.chkImpressaoRemota.Location = new System.Drawing.Point(19, 304);
            this.chkImpressaoRemota.Name = "chkImpressaoRemota";
            this.chkImpressaoRemota.Size = new System.Drawing.Size(152, 17);
            this.chkImpressaoRemota.TabIndex = 7;
            this.chkImpressaoRemota.Text = "Habilita Impressão Remota";
            this.chkImpressaoRemota.UseVisualStyleBackColor = true;
            // 
            // cboVias
            // 
            this.cboVias.FormattingEnabled = true;
            this.cboVias.Items.AddRange(new object[] {
            "1",
            "2"});
            this.cboVias.Location = new System.Drawing.Point(114, 13);
            this.cboVias.Name = "cboVias";
            this.cboVias.Size = new System.Drawing.Size(59, 21);
            this.cboVias.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Número de vias";
            // 
            // cboImpressoraSegundaVia
            // 
            this.cboImpressoraSegundaVia.FormattingEnabled = true;
            this.cboImpressoraSegundaVia.Location = new System.Drawing.Point(114, 122);
            this.cboImpressoraSegundaVia.Name = "cboImpressoraSegundaVia";
            this.cboImpressoraSegundaVia.Size = new System.Drawing.Size(453, 21);
            this.cboImpressoraSegundaVia.TabIndex = 3;
            // 
            // cboImpressoraPrimeiraVia
            // 
            this.cboImpressoraPrimeiraVia.FormattingEnabled = true;
            this.cboImpressoraPrimeiraVia.Location = new System.Drawing.Point(114, 93);
            this.cboImpressoraPrimeiraVia.Name = "cboImpressoraPrimeiraVia";
            this.cboImpressoraPrimeiraVia.Size = new System.Drawing.Size(453, 21);
            this.cboImpressoraPrimeiraVia.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Impressora 2ª VIA";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 93);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Impressora 1ª VIA";
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(780, 327);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Balança";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.chkComanda);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(780, 327);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Geral";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // chkComanda
            // 
            this.chkComanda.AutoSize = true;
            this.chkComanda.Location = new System.Drawing.Point(6, 6);
            this.chkComanda.Name = "chkComanda";
            this.chkComanda.Size = new System.Drawing.Size(190, 17);
            this.chkComanda.TabIndex = 8;
            this.chkComanda.Text = "Obriga a LEITURA DA COMANDA";
            this.chkComanda.UseVisualStyleBackColor = true;
            // 
            // frmConfigurador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnConfirma);
            this.Controls.Add(this.btnSair);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConfigurador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Configuração";
            this.Load += new System.EventHandler(this.frmConfigurador_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnConfirma;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ComboBox cboImpressoraSegundaVia;
        private System.Windows.Forms.ComboBox cboImpressoraPrimeiraVia;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ComboBox cboVias;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkImpressaoRemota;
        private System.Windows.Forms.CheckBox chkComanda;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboEntregaImpressora2;
        private System.Windows.Forms.ComboBox cboEntregaImpressora1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}