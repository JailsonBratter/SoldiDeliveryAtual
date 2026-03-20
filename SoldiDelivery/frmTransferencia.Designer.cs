namespace SoldiDelivery
{
    partial class frmTransferencia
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTransferencia));
            this.btnConfirma = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.txtComanda = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.chkEntrega = new System.Windows.Forms.CheckBox();
            this.txtTaxaEntrega = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnConfirma
            // 
            this.btnConfirma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirma.Image = ((System.Drawing.Image)(resources.GetObject("btnConfirma.Image")));
            this.btnConfirma.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnConfirma.Location = new System.Drawing.Point(14, 148);
            this.btnConfirma.Name = "btnConfirma";
            this.btnConfirma.Size = new System.Drawing.Size(67, 67);
            this.btnConfirma.TabIndex = 38;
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
            this.btnSair.Location = new System.Drawing.Point(87, 148);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(67, 67);
            this.btnSair.TabIndex = 37;
            this.btnSair.Text = "Fechar";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // txtComanda
            // 
            this.txtComanda.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComanda.Location = new System.Drawing.Point(14, 25);
            this.txtComanda.Name = "txtComanda";
            this.txtComanda.Size = new System.Drawing.Size(140, 31);
            this.txtComanda.TabIndex = 40;
            this.txtComanda.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtComanda.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtComanda_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(45, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 16);
            this.label1.TabIndex = 39;
            this.label1.Text = "Comanda";
            // 
            // lblResultado
            // 
            this.lblResultado.BackColor = System.Drawing.Color.Silver;
            this.lblResultado.Location = new System.Drawing.Point(7, 88);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(154, 44);
            this.lblResultado.TabIndex = 41;
            this.lblResultado.Text = "Resultado:";
            // 
            // chkEntrega
            // 
            this.chkEntrega.AutoSize = true;
            this.chkEntrega.Location = new System.Drawing.Point(3, 63);
            this.chkEntrega.Name = "chkEntrega";
            this.chkEntrega.Size = new System.Drawing.Size(104, 17);
            this.chkEntrega.TabIndex = 42;
            this.chkEntrega.Text = "Taxa de entrega";
            this.chkEntrega.UseVisualStyleBackColor = true;
            this.chkEntrega.CheckedChanged += new System.EventHandler(this.chkEntrega_CheckedChanged);
            this.chkEntrega.CheckStateChanged += new System.EventHandler(this.chkEntrega_CheckStateChanged);
            // 
            // txtTaxaEntrega
            // 
            this.txtTaxaEntrega.Enabled = false;
            this.txtTaxaEntrega.Location = new System.Drawing.Point(113, 61);
            this.txtTaxaEntrega.Name = "txtTaxaEntrega";
            this.txtTaxaEntrega.Size = new System.Drawing.Size(47, 20);
            this.txtTaxaEntrega.TabIndex = 43;
            this.txtTaxaEntrega.Text = "0,00";
            this.txtTaxaEntrega.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmTransferencia
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(168, 221);
            this.Controls.Add(this.txtTaxaEntrega);
            this.Controls.Add(this.chkEntrega);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.txtComanda);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnConfirma);
            this.Controls.Add(this.btnSair);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmTransferencia";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Comanda";
            this.Activated += new System.EventHandler(this.frmTransferencia_Activated);
            this.Load += new System.EventHandler(this.frmTransferencia_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnConfirma;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.TextBox txtComanda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.CheckBox chkEntrega;
        private System.Windows.Forms.TextBox txtTaxaEntrega;
    }
}