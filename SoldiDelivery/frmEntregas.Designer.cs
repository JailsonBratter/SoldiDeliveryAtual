namespace SoldiDelivery
{
    partial class frmEntregas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEntregas));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPedidos = new System.Windows.Forms.DataGridView();
            this.btnSair = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblPedido = new System.Windows.Forms.Label();
            this.txtNroPedido = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnObs = new System.Windows.Forms.Button();
            this.btnImprimePedido = new System.Windows.Forms.Button();
            this.btnEntrega = new System.Windows.Forms.Button();
            this.btnBaixar = new System.Windows.Forms.Button();
            this.tmrAtualizar = new System.Windows.Forms.Timer(this.components);
            this.btnCancelarPedido = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpDataPedido = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTelefone = new System.Windows.Forms.TextBox();
            this.btnTransfere = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpDataAte = new System.Windows.Forms.DateTimePicker();
            this.cmbStatus = new SoldiDelivery.Classes.myComboBox();
            this.btnRappi = new System.Windows.Forms.Button();
            this.colStatus = new System.Windows.Forms.DataGridViewImageColumn();
            this.colPedido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNomeCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCadastro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHora = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntrega = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEntregador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusNro = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOperador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colObservacao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoraSaida = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHoraBaixax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPedidoOrigem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatusAPI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPedidos
            // 
            this.dgvPedidos.AllowUserToAddRows = false;
            this.dgvPedidos.AllowUserToDeleteRows = false;
            this.dgvPedidos.AllowUserToResizeColumns = false;
            this.dgvPedidos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.dgvPedidos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPedidos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPedidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPedidos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStatus,
            this.colPedido,
            this.colCodigo,
            this.colNomeCliente,
            this.colCadastro,
            this.colHora,
            this.colEntrega,
            this.colTotal,
            this.colEntregador,
            this.colStatusNro,
            this.colOperador,
            this.colObservacao,
            this.colHoraSaida,
            this.colHoraBaixax,
            this.colPedidoOrigem,
            this.colStatusAPI});
            this.dgvPedidos.Location = new System.Drawing.Point(11, 47);
            this.dgvPedidos.Name = "dgvPedidos";
            this.dgvPedidos.ReadOnly = true;
            this.dgvPedidos.RowHeadersVisible = false;
            this.dgvPedidos.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgvPedidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPedidos.Size = new System.Drawing.Size(1006, 361);
            this.dgvPedidos.TabIndex = 0;
            this.dgvPedidos.DoubleClick += new System.EventHandler(this.dgvPedidos_DoubleClick);
            this.dgvPedidos.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvPedidos_KeyDown);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSair.Image = ((System.Drawing.Image)(resources.GetObject("btnSair.Image")));
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSair.Location = new System.Drawing.Point(949, 416);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(67, 67);
            this.btnSair.TabIndex = 18;
            this.btnSair.Text = "Fechar";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "CirculoAmarelo.png");
            this.imageList1.Images.SetKeyName(1, "CirculoVerde.png");
            this.imageList1.Images.SetKeyName(2, "CirculoVermelho.png");
            this.imageList1.Images.SetKeyName(3, "CirculoPreto.png");
            this.imageList1.Images.SetKeyName(4, "CirculoAzul.png");
            this.imageList1.Images.SetKeyName(5, "CirculoPB.png");
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(97, 5);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(35, 13);
            this.lblNome.TabIndex = 29;
            this.lblNome.Text = "Nome";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(97, 21);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(278, 20);
            this.txtNome.TabIndex = 28;
            this.txtNome.TextChanged += new System.EventHandler(this.txtNome_TextChanged);
            // 
            // lblPedido
            // 
            this.lblPedido.AutoSize = true;
            this.lblPedido.Location = new System.Drawing.Point(12, 5);
            this.lblPedido.Name = "lblPedido";
            this.lblPedido.Size = new System.Drawing.Size(40, 13);
            this.lblPedido.TabIndex = 27;
            this.lblPedido.Text = "Pedido";
            // 
            // txtNroPedido
            // 
            this.txtNroPedido.Location = new System.Drawing.Point(12, 21);
            this.txtNroPedido.Name = "txtNroPedido";
            this.txtNroPedido.Size = new System.Drawing.Size(80, 20);
            this.txtNroPedido.TabIndex = 26;
            this.txtNroPedido.TextChanged += new System.EventHandler(this.txtNroPedido_TextChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(501, 5);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 31;
            this.lblStatus.Text = "Status";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(12, 418);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(135, 13);
            this.label1.TabIndex = 33;
            this.label1.Text = "Aguardando Liberação";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label2.Location = new System.Drawing.Point(12, 434);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 13);
            this.label2.TabIndex = 34;
            this.label2.Text = "Entregue";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkOrange;
            this.label3.Location = new System.Drawing.Point(12, 450);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 13);
            this.label3.TabIndex = 35;
            this.label3.Text = "Em Trânsito";
            // 
            // btnObs
            // 
            this.btnObs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnObs.Enabled = false;
            this.btnObs.Image = ((System.Drawing.Image)(resources.GetObject("btnObs.Image")));
            this.btnObs.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnObs.Location = new System.Drawing.Point(738, 416);
            this.btnObs.Name = "btnObs";
            this.btnObs.Size = new System.Drawing.Size(67, 67);
            this.btnObs.TabIndex = 38;
            this.btnObs.Text = "Obs";
            this.btnObs.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnObs.UseVisualStyleBackColor = true;
            this.btnObs.Click += new System.EventHandler(this.btnObs_Click);
            // 
            // btnImprimePedido
            // 
            this.btnImprimePedido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimePedido.Image = ((System.Drawing.Image)(resources.GetObject("btnImprimePedido.Image")));
            this.btnImprimePedido.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnImprimePedido.Location = new System.Drawing.Point(809, 416);
            this.btnImprimePedido.Name = "btnImprimePedido";
            this.btnImprimePedido.Size = new System.Drawing.Size(67, 67);
            this.btnImprimePedido.TabIndex = 37;
            this.btnImprimePedido.Text = "Imprimir";
            this.btnImprimePedido.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnImprimePedido.UseVisualStyleBackColor = true;
            this.btnImprimePedido.Click += new System.EventHandler(this.btnImprimePedido_Click);
            // 
            // btnEntrega
            // 
            this.btnEntrega.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEntrega.Image = ((System.Drawing.Image)(resources.GetObject("btnEntrega.Image")));
            this.btnEntrega.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEntrega.Location = new System.Drawing.Point(879, 415);
            this.btnEntrega.Name = "btnEntrega";
            this.btnEntrega.Size = new System.Drawing.Size(67, 67);
            this.btnEntrega.TabIndex = 36;
            this.btnEntrega.Text = "Entrega";
            this.btnEntrega.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnEntrega.UseVisualStyleBackColor = true;
            this.btnEntrega.Click += new System.EventHandler(this.btnEntrega_Click);
            // 
            // btnBaixar
            // 
            this.btnBaixar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBaixar.Image = ((System.Drawing.Image)(resources.GetObject("btnBaixar.Image")));
            this.btnBaixar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnBaixar.Location = new System.Drawing.Point(597, 417);
            this.btnBaixar.Name = "btnBaixar";
            this.btnBaixar.Size = new System.Drawing.Size(67, 67);
            this.btnBaixar.TabIndex = 39;
            this.btnBaixar.Text = "Baixar";
            this.btnBaixar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnBaixar.UseVisualStyleBackColor = true;
            this.btnBaixar.Click += new System.EventHandler(this.btnBaixar_Click);
            // 
            // tmrAtualizar
            // 
            this.tmrAtualizar.Enabled = true;
            this.tmrAtualizar.Interval = 30000;
            this.tmrAtualizar.Tick += new System.EventHandler(this.tmrAtualizar_Tick);
            // 
            // btnCancelarPedido
            // 
            this.btnCancelarPedido.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelarPedido.Image = ((System.Drawing.Image)(resources.GetObject("btnCancelarPedido.Image")));
            this.btnCancelarPedido.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCancelarPedido.Location = new System.Drawing.Point(668, 417);
            this.btnCancelarPedido.Name = "btnCancelarPedido";
            this.btnCancelarPedido.Size = new System.Drawing.Size(67, 67);
            this.btnCancelarPedido.TabIndex = 40;
            this.btnCancelarPedido.Text = "Cancelar";
            this.btnCancelarPedido.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCancelarPedido.UseVisualStyleBackColor = true;
            this.btnCancelarPedido.Click += new System.EventHandler(this.btnCancelarPedido_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(12, 464);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 13);
            this.label4.TabIndex = 41;
            this.label4.Text = "Cancelado";
            // 
            // dtpDataPedido
            // 
            this.dtpDataPedido.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataPedido.Location = new System.Drawing.Point(651, 21);
            this.dtpDataPedido.Name = "dtpDataPedido";
            this.dtpDataPedido.Size = new System.Drawing.Size(107, 20);
            this.dtpDataPedido.TabIndex = 42;
            this.dtpDataPedido.ValueChanged += new System.EventHandler(this.dtpDataPedido_ValueChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(648, 5);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 13);
            this.label5.TabIndex = 43;
            this.label5.Text = "Data de";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(381, 5);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(49, 13);
            this.label6.TabIndex = 45;
            this.label6.Text = "Telefone";
            // 
            // txtTelefone
            // 
            this.txtTelefone.Location = new System.Drawing.Point(381, 21);
            this.txtTelefone.Name = "txtTelefone";
            this.txtTelefone.Size = new System.Drawing.Size(117, 20);
            this.txtTelefone.TabIndex = 44;
            this.txtTelefone.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTelefone_KeyDown);
            // 
            // btnTransfere
            // 
            this.btnTransfere.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTransfere.Image = ((System.Drawing.Image)(resources.GetObject("btnTransfere.Image")));
            this.btnTransfere.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnTransfere.Location = new System.Drawing.Point(526, 417);
            this.btnTransfere.Name = "btnTransfere";
            this.btnTransfere.Size = new System.Drawing.Size(67, 67);
            this.btnTransfere.TabIndex = 46;
            this.btnTransfere.Text = "Transfere";
            this.btnTransfere.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnTransfere.UseVisualStyleBackColor = true;
            this.btnTransfere.Click += new System.EventHandler(this.btnTransfere_Click);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(12, 478);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 13);
            this.label7.TabIndex = 47;
            this.label7.Text = "Transferido Comanda";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(761, 5);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 13);
            this.label8.TabIndex = 49;
            this.label8.Text = "Data até";
            // 
            // dtpDataAte
            // 
            this.dtpDataAte.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDataAte.Location = new System.Drawing.Point(764, 21);
            this.dtpDataAte.Name = "dtpDataAte";
            this.dtpDataAte.Size = new System.Drawing.Size(107, 20);
            this.dtpDataAte.TabIndex = 48;
            // 
            // cmbStatus
            // 
            this.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.ImageList = null;
            this.cmbStatus.ItemHeight = 16;
            this.cmbStatus.Location = new System.Drawing.Point(504, 19);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(140, 22);
            this.cmbStatus.TabIndex = 32;
            this.cmbStatus.SelectedIndexChanged += new System.EventHandler(this.cmbStatus_SelectedIndexChanged);
            // 
            // btnRappi
            // 
            this.btnRappi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRappi.Image = ((System.Drawing.Image)(resources.GetObject("btnRappi.Image")));
            this.btnRappi.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnRappi.Location = new System.Drawing.Point(431, 417);
            this.btnRappi.Name = "btnRappi";
            this.btnRappi.Size = new System.Drawing.Size(67, 67);
            this.btnRappi.TabIndex = 50;
            this.btnRappi.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnRappi.UseVisualStyleBackColor = true;
            this.btnRappi.Click += new System.EventHandler(this.btnRappi_Click);
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 20;
            // 
            // colPedido
            // 
            this.colPedido.HeaderText = "Pedido";
            this.colPedido.Name = "colPedido";
            this.colPedido.ReadOnly = true;
            this.colPedido.Width = 60;
            // 
            // colCodigo
            // 
            this.colCodigo.HeaderText = "CodCli";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.Width = 60;
            // 
            // colNomeCliente
            // 
            this.colNomeCliente.HeaderText = "Nome";
            this.colNomeCliente.Name = "colNomeCliente";
            this.colNomeCliente.ReadOnly = true;
            this.colNomeCliente.Width = 350;
            // 
            // colCadastro
            // 
            this.colCadastro.HeaderText = "Cadastro";
            this.colCadastro.Name = "colCadastro";
            this.colCadastro.ReadOnly = true;
            this.colCadastro.Width = 80;
            // 
            // colHora
            // 
            this.colHora.HeaderText = "Hora";
            this.colHora.Name = "colHora";
            this.colHora.ReadOnly = true;
            this.colHora.Width = 40;
            // 
            // colEntrega
            // 
            this.colEntrega.HeaderText = "Entrega";
            this.colEntrega.Name = "colEntrega";
            this.colEntrega.ReadOnly = true;
            this.colEntrega.Width = 80;
            // 
            // colTotal
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N2";
            dataGridViewCellStyle2.NullValue = "0";
            this.colTotal.DefaultCellStyle = dataGridViewCellStyle2;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            this.colTotal.Width = 80;
            // 
            // colEntregador
            // 
            this.colEntregador.HeaderText = "Entregador";
            this.colEntregador.Name = "colEntregador";
            this.colEntregador.ReadOnly = true;
            this.colEntregador.Width = 130;
            // 
            // colStatusNro
            // 
            this.colStatusNro.HeaderText = "Status";
            this.colStatusNro.Name = "colStatusNro";
            this.colStatusNro.ReadOnly = true;
            this.colStatusNro.Visible = false;
            // 
            // colOperador
            // 
            this.colOperador.HeaderText = "Operador";
            this.colOperador.Name = "colOperador";
            this.colOperador.ReadOnly = true;
            this.colOperador.Visible = false;
            // 
            // colObservacao
            // 
            this.colObservacao.HeaderText = "Observação";
            this.colObservacao.Name = "colObservacao";
            this.colObservacao.ReadOnly = true;
            this.colObservacao.Width = 300;
            // 
            // colHoraSaida
            // 
            this.colHoraSaida.HeaderText = "Hora Saída";
            this.colHoraSaida.Name = "colHoraSaida";
            this.colHoraSaida.ReadOnly = true;
            this.colHoraSaida.Width = 40;
            // 
            // colHoraBaixax
            // 
            this.colHoraBaixax.HeaderText = "Hora Baixa";
            this.colHoraBaixax.Name = "colHoraBaixax";
            this.colHoraBaixax.ReadOnly = true;
            this.colHoraBaixax.Width = 40;
            // 
            // colPedidoOrigem
            // 
            this.colPedidoOrigem.HeaderText = "Numero Origem";
            this.colPedidoOrigem.Name = "colPedidoOrigem";
            this.colPedidoOrigem.ReadOnly = true;
            // 
            // colStatusAPI
            // 
            this.colStatusAPI.HeaderText = "Status API";
            this.colStatusAPI.Name = "colStatusAPI";
            this.colStatusAPI.ReadOnly = true;
            this.colStatusAPI.Width = 50;
            // 
            // frmEntregas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1021, 496);
            this.Controls.Add(this.btnRappi);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpDataAte);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnTransfere);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtTelefone);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dtpDataPedido);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnCancelarPedido);
            this.Controls.Add(this.btnBaixar);
            this.Controls.Add(this.btnObs);
            this.Controls.Add(this.btnImprimePedido);
            this.Controls.Add(this.btnEntrega);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.lblPedido);
            this.Controls.Add(this.txtNroPedido);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.dgvPedidos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmEntregas";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pedidos";
            this.Activated += new System.EventHandler(this.frmEntregas_Activated);
            this.Load += new System.EventHandler(this.frmEntregas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPedidos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPedidos;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblPedido;
        public System.Windows.Forms.TextBox txtNroPedido;
        private System.Windows.Forms.Label lblStatus;
        private Classes.myComboBox cmbStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnObs;
        private System.Windows.Forms.Button btnImprimePedido;
        private System.Windows.Forms.Button btnEntrega;
        private System.Windows.Forms.Button btnBaixar;
        private System.Windows.Forms.Timer tmrAtualizar;
        private System.Windows.Forms.Button btnCancelarPedido;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpDataPedido;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtTelefone;
        private System.Windows.Forms.Button btnTransfere;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDataAte;
        private System.Windows.Forms.Button btnRappi;
        private System.Windows.Forms.DataGridViewImageColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomeCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCadastro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntrega;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEntregador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusNro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOperador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colObservacao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoraSaida;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoraBaixax;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPedidoOrigem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatusAPI;
    }
}