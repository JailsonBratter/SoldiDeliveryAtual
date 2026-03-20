namespace SoldiDelivery
{
    partial class frmPedidoItemObservacao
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
            this.pnlProdutos = new System.Windows.Forms.Panel();
            this.btnConfirma = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtObservacoesAdicionais = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // pnlProdutos
            // 
            this.pnlProdutos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProdutos.BackColor = System.Drawing.Color.Gray;
            this.pnlProdutos.Location = new System.Drawing.Point(4, 68);
            this.pnlProdutos.Name = "pnlProdutos";
            this.pnlProdutos.Size = new System.Drawing.Size(465, 355);
            this.pnlProdutos.TabIndex = 0;
            // 
            // btnConfirma
            // 
            this.btnConfirma.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirma.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnConfirma.ImageIndex = 1;
            this.btnConfirma.Location = new System.Drawing.Point(327, 428);
            this.btnConfirma.Name = "btnConfirma";
            this.btnConfirma.Size = new System.Drawing.Size(68, 67);
            this.btnConfirma.TabIndex = 33;
            this.btnConfirma.Text = "Confirma";
            this.btnConfirma.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnConfirma.UseVisualStyleBackColor = true;
            this.btnConfirma.Click += new System.EventHandler(this.btnConfirma_Click);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSair.ImageIndex = 0;
            this.btnSair.Location = new System.Drawing.Point(401, 428);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(68, 67);
            this.btnSair.TabIndex = 32;
            this.btnSair.Text = "Sair";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 13);
            this.label1.TabIndex = 34;
            this.label1.Text = "Observações adicionais: (Máximo 40 caracteres):";
            // 
            // txtObservacoesAdicionais
            // 
            this.txtObservacoesAdicionais.Location = new System.Drawing.Point(241, 45);
            this.txtObservacoesAdicionais.MaxLength = 40;
            this.txtObservacoesAdicionais.Name = "txtObservacoesAdicionais";
            this.txtObservacoesAdicionais.Size = new System.Drawing.Size(229, 20);
            this.txtObservacoesAdicionais.TabIndex = 35;
            this.txtObservacoesAdicionais.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtObservacoesAdicionais_KeyPress);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(1, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(434, 23);
            this.label2.TabIndex = 36;
            this.label2.Text = "label2";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmPedidoItemObservacao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(479, 497);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtObservacoesAdicionais);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnConfirma);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.pnlProdutos);
            this.Name = "frmPedidoItemObservacao";
            this.Text = "frmPedidoItemObservacao";
            this.Activated += new System.EventHandler(this.frmPedidoItemObservacao_Activated);
            this.Load += new System.EventHandler(this.frmPedidoItemObservacao_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlProdutos;
        private System.Windows.Forms.Button btnConfirma;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtObservacoesAdicionais;
        private System.Windows.Forms.Label label2;
    }
}