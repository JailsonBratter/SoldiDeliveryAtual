namespace SoldiDelivery
{
    partial class frmPagamento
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPagamento));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTroco = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTotalRecebido = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblTotalPagar = new System.Windows.Forms.Label();
            this.txtRecebido = new System.Windows.Forms.TextBox();
            this.txtObservacao = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtForma = new System.Windows.Forms.TextBox();
            this.dgvPagamentos = new System.Windows.Forms.DataGridView();
            this.col01 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col02 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col03 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvForma = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCFeSAT = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForma)).BeginInit();
            this.SuspendLayout();
            // 
            // btnImprimir
            // 
            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.Enabled = false;
            this.btnImprimir.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimir.Image")));
            this.btnImprimir.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnImprimir.Location = new System.Drawing.Point(614, 469);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(68, 67);
            this.btnImprimir.TabIndex = 34;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnImprimir.UseVisualStyleBackColor = true;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSair.ImageIndex = 0;
            this.btnSair.Location = new System.Drawing.Point(687, 469);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(68, 67);
            this.btnSair.TabIndex = 32;
            this.btnSair.Text = "Sair";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(639, 174);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 16);
            this.label8.TabIndex = 43;
            this.label8.Text = "Troco";
            // 
            // lblTroco
            // 
            this.lblTroco.BackColor = System.Drawing.Color.Silver;
            this.lblTroco.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTroco.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTroco.ForeColor = System.Drawing.Color.Red;
            this.lblTroco.Location = new System.Drawing.Point(565, 196);
            this.lblTroco.Name = "lblTroco";
            this.lblTroco.Size = new System.Drawing.Size(190, 56);
            this.lblTroco.TabIndex = 42;
            this.lblTroco.Text = "0,00";
            this.lblTroco.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(607, 89);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 16);
            this.label6.TabIndex = 41;
            this.label6.Text = "Total Recebido";
            // 
            // lblTotalRecebido
            // 
            this.lblTotalRecebido.BackColor = System.Drawing.Color.Silver;
            this.lblTotalRecebido.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTotalRecebido.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRecebido.Location = new System.Drawing.Point(565, 111);
            this.lblTotalRecebido.Name = "lblTotalRecebido";
            this.lblTotalRecebido.Size = new System.Drawing.Size(190, 56);
            this.lblTotalRecebido.TabIndex = 40;
            this.lblTotalRecebido.Text = "0,00";
            this.lblTotalRecebido.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(397, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 16);
            this.label3.TabIndex = 39;
            this.label3.Text = "Valor Recebido";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(607, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 38;
            this.label2.Text = "Total a Pagar";
            // 
            // lblTotalPagar
            // 
            this.lblTotalPagar.BackColor = System.Drawing.Color.Silver;
            this.lblTotalPagar.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTotalPagar.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPagar.Location = new System.Drawing.Point(565, 28);
            this.lblTotalPagar.Name = "lblTotalPagar";
            this.lblTotalPagar.Size = new System.Drawing.Size(190, 56);
            this.lblTotalPagar.TabIndex = 37;
            this.lblTotalPagar.Text = "0,00";
            this.lblTotalPagar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRecebido
            // 
            this.txtRecebido.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRecebido.Location = new System.Drawing.Point(363, 27);
            this.txtRecebido.Name = "txtRecebido";
            this.txtRecebido.Size = new System.Drawing.Size(188, 56);
            this.txtRecebido.TabIndex = 36;
            this.txtRecebido.Text = "0,00";
            this.txtRecebido.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRecebido.WordWrap = false;
            this.txtRecebido.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRecebido_KeyPress);
            // 
            // txtObservacao
            // 
            this.txtObservacao.Location = new System.Drawing.Point(295, 279);
            this.txtObservacao.Multiline = true;
            this.txtObservacao.Name = "txtObservacao";
            this.txtObservacao.Size = new System.Drawing.Size(460, 184);
            this.txtObservacao.TabIndex = 44;
            this.txtObservacao.TextChanged += new System.EventHandler(this.txtObservacao_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(298, 256);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 45;
            this.label1.Text = "Observações";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(295, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 16);
            this.label4.TabIndex = 47;
            this.label4.Text = "Forma";
            // 
            // txtForma
            // 
            this.txtForma.Font = new System.Drawing.Font("Microsoft Sans Serif", 32F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtForma.Location = new System.Drawing.Point(295, 28);
            this.txtForma.Name = "txtForma";
            this.txtForma.Size = new System.Drawing.Size(57, 56);
            this.txtForma.TabIndex = 46;
            this.txtForma.Text = "9";
            this.txtForma.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtForma.TextChanged += new System.EventHandler(this.txtForma_TextChanged);
            this.txtForma.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtForma_KeyPress);
            // 
            // dgvPagamentos
            // 
            this.dgvPagamentos.AllowUserToAddRows = false;
            this.dgvPagamentos.AllowUserToDeleteRows = false;
            this.dgvPagamentos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPagamentos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col01,
            this.col02,
            this.col03});
            this.dgvPagamentos.Location = new System.Drawing.Point(295, 89);
            this.dgvPagamentos.Name = "dgvPagamentos";
            this.dgvPagamentos.ReadOnly = true;
            this.dgvPagamentos.RowHeadersVisible = false;
            this.dgvPagamentos.Size = new System.Drawing.Size(256, 161);
            this.dgvPagamentos.TabIndex = 48;
            // 
            // col01
            // 
            this.col01.HeaderText = "ID";
            this.col01.Name = "col01";
            this.col01.ReadOnly = true;
            this.col01.Width = 30;
            // 
            // col02
            // 
            this.col02.HeaderText = "Finalizadora";
            this.col02.Name = "col02";
            this.col02.ReadOnly = true;
            this.col02.Width = 150;
            // 
            // col03
            // 
            dataGridViewCellStyle1.Format = "N2";
            dataGridViewCellStyle1.NullValue = null;
            this.col03.DefaultCellStyle = dataGridViewCellStyle1;
            this.col03.HeaderText = "Valor";
            this.col03.Name = "col03";
            this.col03.ReadOnly = true;
            this.col03.Width = 60;
            // 
            // dgvForma
            // 
            this.dgvForma.AllowUserToAddRows = false;
            this.dgvForma.AllowUserToDeleteRows = false;
            this.dgvForma.AllowUserToResizeColumns = false;
            this.dgvForma.AllowUserToResizeRows = false;
            this.dgvForma.BackgroundColor = System.Drawing.Color.White;
            this.dgvForma.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dgvForma.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvForma.ColumnHeadersVisible = false;
            this.dgvForma.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.dgvForma.Location = new System.Drawing.Point(12, 12);
            this.dgvForma.Name = "dgvForma";
            this.dgvForma.ReadOnly = true;
            this.dgvForma.RowHeadersVisible = false;
            this.dgvForma.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvForma.Size = new System.Drawing.Size(274, 451);
            this.dgvForma.TabIndex = 49;
            this.dgvForma.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvForma_CellClick);
            this.dgvForma.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvForma_CellLeave);
            this.dgvForma.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvForma_KeyDown);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Column1";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Column2";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // btnCFeSAT
            // 
            this.btnCFeSAT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCFeSAT.Enabled = false;
            this.btnCFeSAT.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCFeSAT.Location = new System.Drawing.Point(12, 469);
            this.btnCFeSAT.Name = "btnCFeSAT";
            this.btnCFeSAT.Size = new System.Drawing.Size(68, 67);
            this.btnCFeSAT.TabIndex = 50;
            this.btnCFeSAT.Text = "CFe-SAT";
            this.btnCFeSAT.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCFeSAT.UseVisualStyleBackColor = true;
            this.btnCFeSAT.Click += new System.EventHandler(this.btnCFeSAT_Click);
            // 
            // frmPagamento
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(762, 543);
            this.ControlBox = false;
            this.Controls.Add(this.btnCFeSAT);
            this.Controls.Add(this.dgvForma);
            this.Controls.Add(this.dgvPagamentos);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtForma);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtObservacao);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblTroco);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.lblTotalRecebido);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTotalPagar);
            this.Controls.Add(this.txtRecebido);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnSair);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmPagamento";
            this.Text = "frmPagamento";
            this.Activated += new System.EventHandler(this.frmPagamento_Activated);
            this.Load += new System.EventHandler(this.frmPagamento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPagamentos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvForma)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblTroco;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblTotalRecebido;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblTotalPagar;
        private System.Windows.Forms.TextBox txtRecebido;
        private System.Windows.Forms.TextBox txtObservacao;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtForma;
        private System.Windows.Forms.DataGridView dgvPagamentos;
        private System.Windows.Forms.DataGridViewTextBoxColumn col01;
        private System.Windows.Forms.DataGridViewTextBoxColumn col02;
        private System.Windows.Forms.DataGridViewTextBoxColumn col03;
        private System.Windows.Forms.DataGridView dgvForma;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.Button btnCFeSAT;
    }
}