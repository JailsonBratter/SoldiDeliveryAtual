namespace SoldiDelivery
{
    partial class frmEntregador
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvEntregador = new System.Windows.Forms.DataGridView();
            this.COL001 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEntregador = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntregador)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvEntregador
            // 
            this.dgvEntregador.AllowUserToAddRows = false;
            this.dgvEntregador.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvEntregador.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEntregador.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvEntregador.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntregador.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.COL001});
            this.dgvEntregador.Location = new System.Drawing.Point(5, 31);
            this.dgvEntregador.Name = "dgvEntregador";
            this.dgvEntregador.ReadOnly = true;
            this.dgvEntregador.RowHeadersVisible = false;
            this.dgvEntregador.Size = new System.Drawing.Size(219, 354);
            this.dgvEntregador.TabIndex = 0;
            this.dgvEntregador.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvEntregador_KeyDown);
            // 
            // COL001
            // 
            this.COL001.HeaderText = "Entregador";
            this.COL001.Name = "COL001";
            this.COL001.ReadOnly = true;
            this.COL001.Width = 200;
            // 
            // txtEntregador
            // 
            this.txtEntregador.Location = new System.Drawing.Point(5, 5);
            this.txtEntregador.Name = "txtEntregador";
            this.txtEntregador.Size = new System.Drawing.Size(213, 20);
            this.txtEntregador.TabIndex = 1;
            this.txtEntregador.TextChanged += new System.EventHandler(this.txtEntregador_TextChanged);
            this.txtEntregador.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtEntregador_KeyDown);
            // 
            // frmEntregador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(230, 390);
            this.ControlBox = false;
            this.Controls.Add(this.txtEntregador);
            this.Controls.Add(this.dgvEntregador);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmEntregador";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Entregador";
            this.Activated += new System.EventHandler(this.frmEntregador_Activated);
            this.Load += new System.EventHandler(this.frmEntregador_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntregador)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEntregador;
        private System.Windows.Forms.DataGridViewTextBoxColumn COL001;
        private System.Windows.Forms.TextBox txtEntregador;
    }
}