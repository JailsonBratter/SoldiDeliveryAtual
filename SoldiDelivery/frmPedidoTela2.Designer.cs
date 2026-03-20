namespace SoldiDelivery
{
    partial class frmPedidoTela2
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidoTela2));
            this.pnlProdutos = new System.Windows.Forms.Panel();
            this.pnlDepartamentos = new System.Windows.Forms.Panel();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAtivarMultiplos = new System.Windows.Forms.Button();
            this.btnConfirmaFracionamento = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnCancelaFracionamento = new System.Windows.Forms.Button();
            this.lblFracionamento = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnlProdutos
            // 
            this.pnlProdutos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProdutos.AutoScroll = true;
            this.pnlProdutos.BackColor = System.Drawing.Color.Gray;
            this.pnlProdutos.Location = new System.Drawing.Point(5, 37);
            this.pnlProdutos.Name = "pnlProdutos";
            this.pnlProdutos.Size = new System.Drawing.Size(754, 528);
            this.pnlProdutos.TabIndex = 0;
            // 
            // pnlDepartamentos
            // 
            this.pnlDepartamentos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDepartamentos.AutoScroll = true;
            this.pnlDepartamentos.BackColor = System.Drawing.Color.Gray;
            this.pnlDepartamentos.Location = new System.Drawing.Point(5, 572);
            this.pnlDepartamentos.Name = "pnlDepartamentos";
            this.pnlDepartamentos.Size = new System.Drawing.Size(754, 155);
            this.pnlDepartamentos.TabIndex = 1;
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPesquisa.Location = new System.Drawing.Point(190, 5);
            this.txtPesquisa.MaxLength = 60;
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new System.Drawing.Size(371, 26);
            this.txtPesquisa.TabIndex = 2;
            this.txtPesquisa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPesquisa_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(178, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Consulta PLU / EAN / DESCRIÇÃO";
            // 
            // btnAtivarMultiplos
            // 
            this.btnAtivarMultiplos.Location = new System.Drawing.Point(567, 2);
            this.btnAtivarMultiplos.Name = "btnAtivarMultiplos";
            this.btnAtivarMultiplos.Size = new System.Drawing.Size(70, 34);
            this.btnAtivarMultiplos.TabIndex = 4;
            this.btnAtivarMultiplos.Text = "Ativar Multiplos";
            this.btnAtivarMultiplos.UseVisualStyleBackColor = true;
            this.btnAtivarMultiplos.Visible = false;
            this.btnAtivarMultiplos.Click += new System.EventHandler(this.btnAtivarMultiplos_Click);
            // 
            // btnConfirmaFracionamento
            // 
            this.btnConfirmaFracionamento.BackColor = System.Drawing.Color.White;
            this.btnConfirmaFracionamento.ImageIndex = 1;
            this.btnConfirmaFracionamento.ImageList = this.imageList1;
            this.btnConfirmaFracionamento.Location = new System.Drawing.Point(640, 2);
            this.btnConfirmaFracionamento.Name = "btnConfirmaFracionamento";
            this.btnConfirmaFracionamento.Size = new System.Drawing.Size(56, 34);
            this.btnConfirmaFracionamento.TabIndex = 5;
            this.btnConfirmaFracionamento.UseVisualStyleBackColor = false;
            this.btnConfirmaFracionamento.Visible = false;
            this.btnConfirmaFracionamento.Click += new System.EventHandler(this.btnConfirmaFracionamento_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Ico_recycle.png");
            this.imageList1.Images.SetKeyName(1, "Ok.png");
            // 
            // btnCancelaFracionamento
            // 
            this.btnCancelaFracionamento.BackColor = System.Drawing.Color.White;
            this.btnCancelaFracionamento.ImageIndex = 0;
            this.btnCancelaFracionamento.ImageList = this.imageList1;
            this.btnCancelaFracionamento.Location = new System.Drawing.Point(703, 2);
            this.btnCancelaFracionamento.Name = "btnCancelaFracionamento";
            this.btnCancelaFracionamento.Size = new System.Drawing.Size(56, 34);
            this.btnCancelaFracionamento.TabIndex = 6;
            this.btnCancelaFracionamento.UseVisualStyleBackColor = false;
            this.btnCancelaFracionamento.Visible = false;
            this.btnCancelaFracionamento.Click += new System.EventHandler(this.btnCancelaFracionamento_Click);
            // 
            // lblFracionamento
            // 
            this.lblFracionamento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFracionamento.Location = new System.Drawing.Point(9, 5);
            this.lblFracionamento.Name = "lblFracionamento";
            this.lblFracionamento.Size = new System.Drawing.Size(552, 26);
            this.lblFracionamento.TabIndex = 7;
            this.lblFracionamento.Visible = false;
            // 
            // frmPedidoTela2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ClientSize = new System.Drawing.Size(771, 735);
            this.Controls.Add(this.lblFracionamento);
            this.Controls.Add(this.btnCancelaFracionamento);
            this.Controls.Add(this.btnConfirmaFracionamento);
            this.Controls.Add(this.btnAtivarMultiplos);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPesquisa);
            this.Controls.Add(this.pnlDepartamentos);
            this.Controls.Add(this.pnlProdutos);
            this.Name = "frmPedidoTela2";
            this.Text = "frmPedidoTela2";
            this.Load += new System.EventHandler(this.frmPedidoTela2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlProdutos;
        private System.Windows.Forms.Panel pnlDepartamentos;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAtivarMultiplos;
        private System.Windows.Forms.Button btnConfirmaFracionamento;
        private System.Windows.Forms.Button btnCancelaFracionamento;
        private System.Windows.Forms.Label lblFracionamento;
        public System.Windows.Forms.ImageList imageList1;
    }
}