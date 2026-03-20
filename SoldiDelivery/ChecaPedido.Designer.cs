namespace SoldiDelivery
{
    partial class ChecaPedido
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChecaPedido));
            this.pct01 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct01)).BeginInit();
            this.SuspendLayout();
            // 
            // pct01
            // 
            this.pct01.Image = ((System.Drawing.Image)(resources.GetObject("pct01.Image")));
            this.pct01.Location = new System.Drawing.Point(4, 4);
            this.pct01.Name = "pct01";
            this.pct01.Size = new System.Drawing.Size(29, 25);
            this.pct01.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pct01.TabIndex = 0;
            this.pct01.TabStop = false;
            this.pct01.Visible = false;
            // 
            // ChecaPedido
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDark;
            this.Controls.Add(this.pct01);
            this.Name = "ChecaPedido";
            this.Size = new System.Drawing.Size(38, 35);
            ((System.ComponentModel.ISupportInitialize)(this.pct01)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.PictureBox pct01;
    }
}
