namespace SoldiDelivery
{
    partial class frmPedidoManutencao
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPedidoManutencao));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvItens = new System.Windows.Forms.DataGridView();
            this.col000 = new System.Windows.Forms.DataGridViewImageColumn();
            this.col001 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col002 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col003 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col004 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col005 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col006 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtPedido = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.txtCodCliente = new System.Windows.Forms.TextBox();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtDataCadastro = new System.Windows.Forms.TextBox();
            this.txtDataEntrega = new System.Windows.Forms.TextBox();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvRecebimento = new System.Windows.Forms.DataGridView();
            this.colf000 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colf001 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colf002 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colf003 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtEntregador = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnRecupera = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnImprimePedido = new System.Windows.Forms.Button();
            this.btnEntrega = new System.Windows.Forms.Button();
            this.dgvObservacao = new System.Windows.Forms.DataGridView();
            this.colo000 = new System.Windows.Forms.DataGridViewImageColumn();
            this.colo001 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colo002 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label11 = new System.Windows.Forms.Label();
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecebimento)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObservacao)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvItens
            // 
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.AllowUserToResizeColumns = false;
            this.dgvItens.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvItens.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItens.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col000,
            this.col001,
            this.col002,
            this.col003,
            this.col004,
            this.col005,
            this.col006});
            this.dgvItens.Location = new System.Drawing.Point(6, 70);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.RowHeadersVisible = false;
            this.dgvItens.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new System.Drawing.Size(555, 422);
            this.dgvItens.TabIndex = 0;
            this.dgvItens.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItens_CellClick);
            // 
            // col000
            // 
            this.col000.HeaderText = "";
            this.col000.Name = "col000";
            this.col000.ReadOnly = true;
            this.col000.Width = 20;
            // 
            // col001
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col001.DefaultCellStyle = dataGridViewCellStyle2;
            this.col001.HeaderText = "ID";
            this.col001.Name = "col001";
            this.col001.ReadOnly = true;
            this.col001.Width = 25;
            // 
            // col002
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.col002.DefaultCellStyle = dataGridViewCellStyle3;
            this.col002.HeaderText = "PLU";
            this.col002.Name = "col002";
            this.col002.ReadOnly = true;
            this.col002.Width = 60;
            // 
            // col003
            // 
            this.col003.HeaderText = "Descrição";
            this.col003.Name = "col003";
            this.col003.ReadOnly = true;
            this.col003.Width = 250;
            // 
            // col004
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N3";
            dataGridViewCellStyle4.NullValue = "0";
            this.col004.DefaultCellStyle = dataGridViewCellStyle4;
            this.col004.HeaderText = "Qtde";
            this.col004.Name = "col004";
            this.col004.ReadOnly = true;
            this.col004.Width = 50;
            // 
            // col005
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = "0";
            this.col005.DefaultCellStyle = dataGridViewCellStyle5;
            this.col005.HeaderText = "Prc Unitario";
            this.col005.Name = "col005";
            this.col005.ReadOnly = true;
            this.col005.Width = 60;
            // 
            // col006
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N2";
            dataGridViewCellStyle6.NullValue = "0";
            this.col006.DefaultCellStyle = dataGridViewCellStyle6;
            this.col006.HeaderText = "Total ITem";
            this.col006.Name = "col006";
            this.col006.ReadOnly = true;
            this.col006.Width = 60;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Pedido";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(262, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Nome Cliente";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(544, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Data Pedido";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(196, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Cod Cliente";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(621, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Data Entrega";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(74, 9);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(37, 13);
            this.label6.TabIndex = 6;
            this.label6.Text = "Status";
            // 
            // txtPedido
            // 
            this.txtPedido.Location = new System.Drawing.Point(7, 26);
            this.txtPedido.Name = "txtPedido";
            this.txtPedido.ReadOnly = true;
            this.txtPedido.Size = new System.Drawing.Size(57, 20);
            this.txtPedido.TabIndex = 7;
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(70, 26);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(122, 20);
            this.txtStatus.TabIndex = 8;
            // 
            // txtCodCliente
            // 
            this.txtCodCliente.Location = new System.Drawing.Point(197, 26);
            this.txtCodCliente.Name = "txtCodCliente";
            this.txtCodCliente.ReadOnly = true;
            this.txtCodCliente.Size = new System.Drawing.Size(57, 20);
            this.txtCodCliente.TabIndex = 9;
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(260, 26);
            this.txtNome.Name = "txtNome";
            this.txtNome.ReadOnly = true;
            this.txtNome.Size = new System.Drawing.Size(281, 20);
            this.txtNome.TabIndex = 10;
            // 
            // txtDataCadastro
            // 
            this.txtDataCadastro.Location = new System.Drawing.Point(547, 26);
            this.txtDataCadastro.Name = "txtDataCadastro";
            this.txtDataCadastro.ReadOnly = true;
            this.txtDataCadastro.Size = new System.Drawing.Size(71, 20);
            this.txtDataCadastro.TabIndex = 11;
            // 
            // txtDataEntrega
            // 
            this.txtDataEntrega.Location = new System.Drawing.Point(624, 26);
            this.txtDataEntrega.Name = "txtDataEntrega";
            this.txtDataEntrega.ReadOnly = true;
            this.txtDataEntrega.Size = new System.Drawing.Size(71, 20);
            this.txtDataEntrega.TabIndex = 12;
            // 
            // txtValor
            // 
            this.txtValor.Location = new System.Drawing.Point(701, 26);
            this.txtValor.Name = "txtValor";
            this.txtValor.ReadOnly = true;
            this.txtValor.Size = new System.Drawing.Size(71, 20);
            this.txtValor.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(698, 10);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(31, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "Valor";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(4, 54);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Itens";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(795, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "Recebimento";
            // 
            // dgvRecebimento
            // 
            this.dgvRecebimento.AllowUserToAddRows = false;
            this.dgvRecebimento.AllowUserToDeleteRows = false;
            this.dgvRecebimento.AllowUserToResizeColumns = false;
            this.dgvRecebimento.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvRecebimento.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvRecebimento.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecebimento.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecebimento.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colf000,
            this.colf001,
            this.colf002,
            this.colf003});
            this.dgvRecebimento.Location = new System.Drawing.Point(798, 69);
            this.dgvRecebimento.MultiSelect = false;
            this.dgvRecebimento.Name = "dgvRecebimento";
            this.dgvRecebimento.ReadOnly = true;
            this.dgvRecebimento.RowHeadersVisible = false;
            this.dgvRecebimento.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecebimento.Size = new System.Drawing.Size(262, 424);
            this.dgvRecebimento.TabIndex = 16;
            // 
            // colf000
            // 
            this.colf000.HeaderText = "Cod";
            this.colf000.Name = "colf000";
            this.colf000.ReadOnly = true;
            this.colf000.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colf000.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colf000.Width = 30;
            // 
            // colf001
            // 
            this.colf001.HeaderText = "Finalizadora";
            this.colf001.Name = "colf001";
            this.colf001.ReadOnly = true;
            this.colf001.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colf001.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colf001.Width = 120;
            // 
            // colf002
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N2";
            this.colf002.DefaultCellStyle = dataGridViewCellStyle8;
            this.colf002.HeaderText = "Valor";
            this.colf002.Name = "colf002";
            this.colf002.ReadOnly = true;
            this.colf002.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colf002.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colf002.Width = 60;
            // 
            // colf003
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle9.Format = "N2";
            dataGridViewCellStyle9.NullValue = "0";
            this.colf003.DefaultCellStyle = dataGridViewCellStyle9;
            this.colf003.HeaderText = "Troco";
            this.colf003.Name = "colf003";
            this.colf003.ReadOnly = true;
            this.colf003.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colf003.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colf003.Width = 40;
            // 
            // txtEntregador
            // 
            this.txtEntregador.Location = new System.Drawing.Point(778, 25);
            this.txtEntregador.Name = "txtEntregador";
            this.txtEntregador.ReadOnly = true;
            this.txtEntregador.Size = new System.Drawing.Size(96, 20);
            this.txtEntregador.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(775, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "Entregador";
            // 
            // btnRecupera
            // 
            this.btnRecupera.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRecupera.Enabled = false;
            this.btnRecupera.Image = ((System.Drawing.Image)(resources.GetObject("btnRecupera.Image")));
            this.btnRecupera.Location = new System.Drawing.Point(798, 499);
            this.btnRecupera.Name = "btnRecupera";
            this.btnRecupera.Size = new System.Drawing.Size(60, 60);
            this.btnRecupera.TabIndex = 34;
            this.btnRecupera.UseVisualStyleBackColor = true;
            this.btnRecupera.Click += new System.EventHandler(this.btnRecupera_Click);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.Image = ((System.Drawing.Image)(resources.GetObject("btnSair.Image")));
            this.btnSair.Location = new System.Drawing.Point(1000, 498);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(60, 60);
            this.btnSair.TabIndex = 31;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnImprimePedido
            // 
            this.btnImprimePedido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimePedido.Enabled = false;
            this.btnImprimePedido.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimePedido.Image")));
            this.btnImprimePedido.Location = new System.Drawing.Point(867, 499);
            this.btnImprimePedido.Name = "btnImprimePedido";
            this.btnImprimePedido.Size = new System.Drawing.Size(60, 60);
            this.btnImprimePedido.TabIndex = 33;
            this.btnImprimePedido.UseVisualStyleBackColor = true;
            this.btnImprimePedido.Click += new System.EventHandler(this.btnImprimePedido_Click);
            // 
            // btnEntrega
            // 
            this.btnEntrega.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEntrega.Enabled = false;
            this.btnEntrega.Image = ((System.Drawing.Image)(resources.GetObject("btnEntrega.Image")));
            this.btnEntrega.Location = new System.Drawing.Point(934, 498);
            this.btnEntrega.Name = "btnEntrega";
            this.btnEntrega.Size = new System.Drawing.Size(60, 60);
            this.btnEntrega.TabIndex = 32;
            this.btnEntrega.UseVisualStyleBackColor = true;
            // 
            // dgvObservacao
            // 
            this.dgvObservacao.AllowUserToAddRows = false;
            this.dgvObservacao.AllowUserToDeleteRows = false;
            this.dgvObservacao.AllowUserToResizeColumns = false;
            this.dgvObservacao.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvObservacao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvObservacao.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvObservacao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvObservacao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colo000,
            this.colo001,
            this.colo002});
            this.dgvObservacao.Location = new System.Drawing.Point(567, 68);
            this.dgvObservacao.MultiSelect = false;
            this.dgvObservacao.Name = "dgvObservacao";
            this.dgvObservacao.ReadOnly = true;
            this.dgvObservacao.RowHeadersVisible = false;
            this.dgvObservacao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvObservacao.Size = new System.Drawing.Size(225, 424);
            this.dgvObservacao.TabIndex = 35;
            // 
            // colo000
            // 
            this.colo000.HeaderText = "";
            this.colo000.Name = "colo000";
            this.colo000.ReadOnly = true;
            this.colo000.Width = 20;
            // 
            // colo001
            // 
            this.colo001.HeaderText = "Modo";
            this.colo001.Name = "colo001";
            this.colo001.ReadOnly = true;
            this.colo001.Width = 40;
            // 
            // colo002
            // 
            this.colo002.HeaderText = "Observação";
            this.colo002.Name = "colo002";
            this.colo002.ReadOnly = true;
            this.colo002.Width = 150;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(564, 54);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(52, 13);
            this.label11.TabIndex = 36;
            this.label11.Text = "Obs Itens";
            // 
            // imageList2
            // 
            this.imageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList2.ImageStream")));
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList2.Images.SetKeyName(0, "Cancel.png");
            // 
            // frmPedidoManutencao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 561);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.dgvObservacao);
            this.Controls.Add(this.btnRecupera);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.btnImprimePedido);
            this.Controls.Add(this.btnEntrega);
            this.Controls.Add(this.txtEntregador);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgvRecebimento);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtDataEntrega);
            this.Controls.Add(this.txtDataCadastro);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtCodCliente);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.txtPedido);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvItens);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPedidoManutencao";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pedido";
            this.Load += new System.EventHandler(this.frmPedidoManutencao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecebimento)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvObservacao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvItens;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtPedido;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.TextBox txtCodCliente;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtDataCadastro;
        private System.Windows.Forms.TextBox txtDataEntrega;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgvRecebimento;
        private System.Windows.Forms.TextBox txtEntregador;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnRecupera;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnImprimePedido;
        private System.Windows.Forms.Button btnEntrega;
        private System.Windows.Forms.DataGridView dgvObservacao;
        private System.Windows.Forms.DataGridViewImageColumn colo000;
        private System.Windows.Forms.DataGridViewTextBoxColumn colo001;
        private System.Windows.Forms.DataGridViewTextBoxColumn colo002;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.DataGridViewImageColumn col000;
        private System.Windows.Forms.DataGridViewTextBoxColumn col001;
        private System.Windows.Forms.DataGridViewTextBoxColumn col002;
        private System.Windows.Forms.DataGridViewTextBoxColumn col003;
        private System.Windows.Forms.DataGridViewTextBoxColumn col004;
        private System.Windows.Forms.DataGridViewTextBoxColumn col005;
        private System.Windows.Forms.DataGridViewTextBoxColumn col006;
        private System.Windows.Forms.DataGridViewTextBoxColumn colf000;
        private System.Windows.Forms.DataGridViewTextBoxColumn colf001;
        private System.Windows.Forms.DataGridViewTextBoxColumn colf002;
        private System.Windows.Forms.DataGridViewTextBoxColumn colf003;
    }
}