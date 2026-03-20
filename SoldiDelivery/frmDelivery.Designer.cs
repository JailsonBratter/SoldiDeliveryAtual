namespace SoldiDelivery
{
    partial class frmDelivery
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDelivery));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblComanda = new System.Windows.Forms.Label();
            this.lblEnderecoEntrega = new System.Windows.Forms.Label();
            this.txtTxEntrega = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnCliente = new System.Windows.Forms.Button();
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.lblTotalPedido = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvItens = new System.Windows.Forms.DataGridView();
            this.colPLU = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescricao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQtde = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotalItem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.imgExclui = new System.Windows.Forms.DataGridViewImageColumn();
            this.imgObs = new System.Windows.Forms.DataGridViewImageColumn();
            this.colID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.IDSeq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPLUObs = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipoPizza = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnNovo = new System.Windows.Forms.Button();
            this.btnPgto = new System.Windows.Forms.Button();
            this.btnObservacao = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnSair = new System.Windows.Forms.Button();
            this.pnlDinamico = new System.Windows.Forms.Panel();
            this.tmrAjustarControles = new System.Windows.Forms.Timer(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lblNumeroPedido = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblDados = new System.Windows.Forms.Label();
            this.imageList3 = new System.Windows.Forms.ImageList(this.components);
            this.rdbBalcao = new System.Windows.Forms.RadioButton();
            this.rdbEntrega = new System.Windows.Forms.RadioButton();
            this.dtpEmissao = new System.Windows.Forms.DateTimePicker();
            this.dtpEntrega = new System.Windows.Forms.DateTimePicker();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panel1.Controls.Add(this.lblComanda);
            this.panel1.Controls.Add(this.lblEnderecoEntrega);
            this.panel1.Controls.Add(this.txtTxEntrega);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.btnCliente);
            this.panel1.Controls.Add(this.lblTotalPedido);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dgvItens);
            this.panel1.Controls.Add(this.btnNovo);
            this.panel1.Controls.Add(this.btnPgto);
            this.panel1.Controls.Add(this.btnObservacao);
            this.panel1.Controls.Add(this.btnCancelar);
            this.panel1.Controls.Add(this.btnSair);
            this.panel1.Location = new System.Drawing.Point(5, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(450, 704);
            this.panel1.TabIndex = 0;
            // 
            // lblComanda
            // 
            this.lblComanda.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComanda.Location = new System.Drawing.Point(8, 554);
            this.lblComanda.Name = "lblComanda";
            this.lblComanda.Size = new System.Drawing.Size(176, 23);
            this.lblComanda.TabIndex = 48;
            // 
            // lblEnderecoEntrega
            // 
            this.lblEnderecoEntrega.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            this.lblEnderecoEntrega.ForeColor = System.Drawing.Color.Red;
            this.lblEnderecoEntrega.Location = new System.Drawing.Point(3, 21);
            this.lblEnderecoEntrega.Name = "lblEnderecoEntrega";
            this.lblEnderecoEntrega.Size = new System.Drawing.Size(447, 14);
            this.lblEnderecoEntrega.TabIndex = 47;
            this.lblEnderecoEntrega.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTxEntrega
            // 
            this.txtTxEntrega.Enabled = false;
            this.txtTxEntrega.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTxEntrega.Location = new System.Drawing.Point(357, 567);
            this.txtTxEntrega.Name = "txtTxEntrega";
            this.txtTxEntrega.Size = new System.Drawing.Size(79, 22);
            this.txtTxEntrega.TabIndex = 46;
            this.txtTxEntrega.Text = "8,00";
            this.txtTxEntrega.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtTxEntrega.TextChanged += new System.EventHandler(this.txtTxEntrega_TextChanged);
            this.txtTxEntrega.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTxEntrega_KeyPress);
            this.txtTxEntrega.Validating += new System.ComponentModel.CancelEventHandler(this.txtTxEntrega_Validating);
            // 
            // label11
            // 
            this.label11.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(102, 685);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(23, 16);
            this.label11.TabIndex = 45;
            this.label11.Text = "F3";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(175, 685);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(23, 16);
            this.label10.TabIndex = 44;
            this.label10.Text = "F4";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(394, 685);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(23, 16);
            this.label9.TabIndex = 43;
            this.label9.Text = "F7";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(320, 685);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(23, 16);
            this.label8.TabIndex = 42;
            this.label8.Text = "F6";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(251, 685);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(23, 16);
            this.label7.TabIndex = 41;
            this.label7.Text = "F5";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(28, 685);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(23, 16);
            this.label6.TabIndex = 40;
            this.label6.Text = "F2";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 9.75F);
            this.label5.Location = new System.Drawing.Point(239, 568);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(104, 16);
            this.label5.TabIndex = 38;
            this.label5.Text = "Taxa de entrega:";
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Arial", 9.75F);
            this.label1.Location = new System.Drawing.Point(357, 550);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 16);
            this.label1.TabIndex = 37;
            this.label1.Text = "0,00";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 9.75F);
            this.label3.Location = new System.Drawing.Point(239, 550);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 36;
            this.label3.Text = "Produtos:";
            // 
            // btnCliente
            // 
            this.btnCliente.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCliente.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCliente.ImageIndex = 3;
            this.btnCliente.ImageList = this.imageList2;
            this.btnCliente.Location = new System.Drawing.Point(299, 615);
            this.btnCliente.Name = "btnCliente";
            this.btnCliente.Size = new System.Drawing.Size(68, 67);
            this.btnCliente.TabIndex = 35;
            this.btnCliente.Text = "Clientes";
            this.btnCliente.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCliente.UseVisualStyleBackColor = true;
            this.btnCliente.Click += new System.EventHandler(this.btnCliente_Click);
            // 
            // imageList2
            // 
            this.imageList2.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList2.ImageStream")));
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList2.Images.SetKeyName(0, "Ico_Sair.PNG");
            this.imageList2.Images.SetKeyName(1, "Novo.png");
            this.imageList2.Images.SetKeyName(2, "ImpressoraTMT20.png");
            this.imageList2.Images.SetKeyName(3, "ProcuraCliente.png");
            this.imageList2.Images.SetKeyName(4, "Cancel.png");
            this.imageList2.Images.SetKeyName(5, "Ok.png");
            this.imageList2.Images.SetKeyName(6, "Calculadora.png");
            // 
            // lblTotalPedido
            // 
            this.lblTotalPedido.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPedido.Location = new System.Drawing.Point(357, 589);
            this.lblTotalPedido.Name = "lblTotalPedido";
            this.lblTotalPedido.Size = new System.Drawing.Size(82, 23);
            this.lblTotalPedido.TabIndex = 34;
            this.lblTotalPedido.Text = "0,00";
            this.lblTotalPedido.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblTotalPedido.TextChanged += new System.EventHandler(this.lblTotalPedido_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(239, 589);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(112, 16);
            this.label2.TabIndex = 33;
            this.label2.Text = "Total do Pedido:";
            // 
            // dgvItens
            // 
            this.dgvItens.AllowUserToAddRows = false;
            this.dgvItens.AllowUserToDeleteRows = false;
            this.dgvItens.AllowUserToResizeColumns = false;
            this.dgvItens.AllowUserToResizeRows = false;
            this.dgvItens.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItens.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItens.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPLU,
            this.colDescricao,
            this.colQtde,
            this.colTotalItem,
            this.imgExclui,
            this.imgObs,
            this.colID,
            this.IDSeq,
            this.colPLUObs,
            this.colTipoPizza});
            this.dgvItens.Location = new System.Drawing.Point(4, 38);
            this.dgvItens.MultiSelect = false;
            this.dgvItens.Name = "dgvItens";
            this.dgvItens.ReadOnly = true;
            this.dgvItens.RowHeadersVisible = false;
            this.dgvItens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItens.Size = new System.Drawing.Size(435, 509);
            this.dgvItens.TabIndex = 32;
            this.dgvItens.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvItens_CellClick);
            // 
            // colPLU
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "0";
            dataGridViewCellStyle2.NullValue = null;
            this.colPLU.DefaultCellStyle = dataGridViewCellStyle2;
            this.colPLU.HeaderText = "PLU";
            this.colPLU.Name = "colPLU";
            this.colPLU.ReadOnly = true;
            this.colPLU.Width = 45;
            // 
            // colDescricao
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.colDescricao.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDescricao.HeaderText = "Descrição";
            this.colDescricao.Name = "colDescricao";
            this.colDescricao.ReadOnly = true;
            this.colDescricao.Width = 200;
            // 
            // colQtde
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colQtde.DefaultCellStyle = dataGridViewCellStyle4;
            this.colQtde.HeaderText = "Qtde";
            this.colQtde.Name = "colQtde";
            this.colQtde.ReadOnly = true;
            this.colQtde.Width = 40;
            // 
            // colTotalItem
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N2";
            dataGridViewCellStyle5.NullValue = null;
            this.colTotalItem.DefaultCellStyle = dataGridViewCellStyle5;
            this.colTotalItem.HeaderText = "Vlr Item";
            this.colTotalItem.Name = "colTotalItem";
            this.colTotalItem.ReadOnly = true;
            this.colTotalItem.Width = 50;
            // 
            // imgExclui
            // 
            this.imgExclui.HeaderText = "Del";
            this.imgExclui.Name = "imgExclui";
            this.imgExclui.ReadOnly = true;
            this.imgExclui.Width = 35;
            // 
            // imgObs
            // 
            this.imgObs.HeaderText = "Obs";
            this.imgObs.Name = "imgObs";
            this.imgObs.ReadOnly = true;
            this.imgObs.Width = 35;
            // 
            // colID
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.Format = "N0";
            dataGridViewCellStyle6.NullValue = null;
            this.colID.DefaultCellStyle = dataGridViewCellStyle6;
            this.colID.HeaderText = "ID";
            this.colID.Name = "colID";
            this.colID.ReadOnly = true;
            // 
            // IDSeq
            // 
            dataGridViewCellStyle7.Format = "N0";
            dataGridViewCellStyle7.NullValue = null;
            this.IDSeq.DefaultCellStyle = dataGridViewCellStyle7;
            this.IDSeq.HeaderText = "colIDSeq";
            this.IDSeq.Name = "IDSeq";
            this.IDSeq.ReadOnly = true;
            // 
            // colPLUObs
            // 
            this.colPLUObs.HeaderText = "PLUObs";
            this.colPLUObs.Name = "colPLUObs";
            this.colPLUObs.ReadOnly = true;
            // 
            // colTipoPizza
            // 
            this.colTipoPizza.HeaderText = "IDTipoPizza";
            this.colTipoPizza.Name = "colTipoPizza";
            this.colTipoPizza.ReadOnly = true;
            this.colTipoPizza.Width = 200;
            // 
            // btnNovo
            // 
            this.btnNovo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNovo.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnNovo.ImageIndex = 1;
            this.btnNovo.ImageList = this.imageList2;
            this.btnNovo.Location = new System.Drawing.Point(7, 615);
            this.btnNovo.Name = "btnNovo";
            this.btnNovo.Size = new System.Drawing.Size(68, 67);
            this.btnNovo.TabIndex = 31;
            this.btnNovo.Text = "Novo";
            this.btnNovo.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnNovo.UseVisualStyleBackColor = true;
            this.btnNovo.Click += new System.EventHandler(this.brtnNovo_Click);
            // 
            // btnPgto
            // 
            this.btnPgto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPgto.Enabled = false;
            this.btnPgto.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnPgto.ImageIndex = 6;
            this.btnPgto.ImageList = this.imageList2;
            this.btnPgto.Location = new System.Drawing.Point(226, 615);
            this.btnPgto.Name = "btnPgto";
            this.btnPgto.Size = new System.Drawing.Size(68, 67);
            this.btnPgto.TabIndex = 30;
            this.btnPgto.Text = "Pgto";
            this.btnPgto.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPgto.UseVisualStyleBackColor = true;
            this.btnPgto.Click += new System.EventHandler(this.btnPgto_Click);
            // 
            // btnObservacao
            // 
            this.btnObservacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnObservacao.Enabled = false;
            this.btnObservacao.Image = ((System.Drawing.Image)(resources.GetObject("btnObservacao.Image")));
            this.btnObservacao.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnObservacao.Location = new System.Drawing.Point(153, 615);
            this.btnObservacao.Name = "btnObservacao";
            this.btnObservacao.Size = new System.Drawing.Size(68, 67);
            this.btnObservacao.TabIndex = 29;
            this.btnObservacao.Text = "Comanda";
            this.btnObservacao.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnObservacao.UseVisualStyleBackColor = true;
            this.btnObservacao.Click += new System.EventHandler(this.btnObservacao_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelar.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnCancelar.ImageIndex = 4;
            this.btnCancelar.ImageList = this.imageList2;
            this.btnCancelar.Location = new System.Drawing.Point(80, 615);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(68, 67);
            this.btnCancelar.TabIndex = 28;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnSair
            // 
            this.btnSair.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSair.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnSair.ImageIndex = 0;
            this.btnSair.ImageList = this.imageList2;
            this.btnSair.Location = new System.Drawing.Point(373, 615);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(68, 67);
            this.btnSair.TabIndex = 27;
            this.btnSair.Text = "Sair";
            this.btnSair.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // pnlDinamico
            // 
            this.pnlDinamico.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDinamico.BackColor = System.Drawing.Color.White;
            this.pnlDinamico.Location = new System.Drawing.Point(461, 22);
            this.pnlDinamico.Name = "pnlDinamico";
            this.pnlDinamico.Size = new System.Drawing.Size(704, 734);
            this.pnlDinamico.TabIndex = 2;
            this.pnlDinamico.Visible = false;
            // 
            // tmrAjustarControles
            // 
            this.tmrAjustarControles.Enabled = true;
            this.tmrAjustarControles.Tick += new System.EventHandler(this.tmrAjustarControles_Tick);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Analise.png");
            this.imageList1.Images.SetKeyName(1, "Ico_recycle.png");
            this.imageList1.Images.SetKeyName(2, "Ok.png");
            // 
            // lblNumeroPedido
            // 
            this.lblNumeroPedido.AutoSize = true;
            this.lblNumeroPedido.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroPedido.Location = new System.Drawing.Point(8, 3);
            this.lblNumeroPedido.Name = "lblNumeroPedido";
            this.lblNumeroPedido.Size = new System.Drawing.Size(111, 16);
            this.lblNumeroPedido.TabIndex = 4;
            this.lblNumeroPedido.Text = "Número Pedido:";
            // 
            // label
            // 
            this.label.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.label.Location = new System.Drawing.Point(9, 56);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(78, 17);
            this.label.TabIndex = 6;
            this.label.Text = "Cliente:";
            this.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCliente
            // 
            this.lblCliente.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCliente.Location = new System.Drawing.Point(89, 57);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(361, 16);
            this.lblCliente.TabIndex = 7;
            this.lblCliente.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDados
            // 
            this.lblDados.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDados.BackColor = System.Drawing.Color.DarkGray;
            this.lblDados.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDados.ForeColor = System.Drawing.Color.Navy;
            this.lblDados.Location = new System.Drawing.Point(507, 6);
            this.lblDados.Name = "lblDados";
            this.lblDados.Size = new System.Drawing.Size(658, 13);
            this.lblDados.TabIndex = 9;
            this.lblDados.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // imageList3
            // 
            this.imageList3.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList3.ImageStream")));
            this.imageList3.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList3.Images.SetKeyName(0, "Cancel.png");
            this.imageList3.Images.SetKeyName(1, "LinhaObs.png");
            // 
            // rdbBalcao
            // 
            this.rdbBalcao.AutoSize = true;
            this.rdbBalcao.BackColor = System.Drawing.Color.DarkGray;
            this.rdbBalcao.Checked = true;
            this.rdbBalcao.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbBalcao.Location = new System.Drawing.Point(9, 25);
            this.rdbBalcao.Name = "rdbBalcao";
            this.rdbBalcao.Size = new System.Drawing.Size(69, 24);
            this.rdbBalcao.TabIndex = 11;
            this.rdbBalcao.TabStop = true;
            this.rdbBalcao.Text = "Balcão";
            this.rdbBalcao.UseVisualStyleBackColor = false;
            this.rdbBalcao.CheckedChanged += new System.EventHandler(this.rdbBalcao_CheckedChanged);
            this.rdbBalcao.Click += new System.EventHandler(this.rdbBalcao_Click);
            // 
            // rdbEntrega
            // 
            this.rdbEntrega.AutoSize = true;
            this.rdbEntrega.BackColor = System.Drawing.Color.DarkGray;
            this.rdbEntrega.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdbEntrega.ForeColor = System.Drawing.Color.Black;
            this.rdbEntrega.Location = new System.Drawing.Point(93, 25);
            this.rdbEntrega.Name = "rdbEntrega";
            this.rdbEntrega.Size = new System.Drawing.Size(75, 24);
            this.rdbEntrega.TabIndex = 12;
            this.rdbEntrega.Text = "Entrega";
            this.rdbEntrega.UseVisualStyleBackColor = false;
            this.rdbEntrega.CheckedChanged += new System.EventHandler(this.rdbEntrega_CheckedChanged);
            // 
            // dtpEmissao
            // 
            this.dtpEmissao.Enabled = false;
            this.dtpEmissao.Font = new System.Drawing.Font("Arial", 10F);
            this.dtpEmissao.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEmissao.Location = new System.Drawing.Point(184, 25);
            this.dtpEmissao.Name = "dtpEmissao";
            this.dtpEmissao.Size = new System.Drawing.Size(108, 23);
            this.dtpEmissao.TabIndex = 13;
            // 
            // dtpEntrega
            // 
            this.dtpEntrega.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpEntrega.Font = new System.Drawing.Font("Arial", 10F);
            this.dtpEntrega.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEntrega.Location = new System.Drawing.Point(298, 25);
            this.dtpEntrega.Name = "dtpEntrega";
            this.dtpEntrega.Size = new System.Drawing.Size(156, 23);
            this.dtpEntrega.TabIndex = 14;
            this.dtpEntrega.ValueChanged += new System.EventHandler(this.dtpEntrega_ValueChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BackColor = System.Drawing.Color.DarkGray;
            this.label12.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(187, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(60, 16);
            this.label12.TabIndex = 15;
            this.label12.Text = "Emissão";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BackColor = System.Drawing.Color.DarkGray;
            this.label13.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(302, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(57, 16);
            this.label13.TabIndex = 16;
            this.label13.Text = "Entrega";
            // 
            // frmDelivery
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1170, 772);
            this.ControlBox = false;
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.dtpEntrega);
            this.Controls.Add(this.dtpEmissao);
            this.Controls.Add(this.rdbEntrega);
            this.Controls.Add(this.rdbBalcao);
            this.Controls.Add(this.lblDados);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.label);
            this.Controls.Add(this.lblNumeroPedido);
            this.Controls.Add(this.pnlDinamico);
            this.Controls.Add(this.panel1);
            this.IsMdiContainer = true;
            this.KeyPreview = true;
            this.Name = "frmDelivery";
            this.Load += new System.EventHandler(this.frmDelivery_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDelivery_KeyDown);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItens)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnNovo;
        private System.Windows.Forms.Button btnPgto;
        private System.Windows.Forms.Button btnObservacao;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Panel pnlDinamico;
        private System.Windows.Forms.Timer tmrAjustarControles;
        public System.Windows.Forms.DataGridView dgvItens;
        public System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label lblNumeroPedido;
        private System.Windows.Forms.ImageList imageList2;
        public System.Windows.Forms.Label lblTotalPedido;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnCliente;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPLU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescricao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQtde;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotalItem;
        private System.Windows.Forms.DataGridViewImageColumn imgExclui;
        private System.Windows.Forms.DataGridViewImageColumn imgObs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colID;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDSeq;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPLUObs;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipoPizza;
        private System.Windows.Forms.Label lblDados;
        private System.Windows.Forms.ImageList imageList3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rdbBalcao;
        private System.Windows.Forms.RadioButton rdbEntrega;
        private System.Windows.Forms.DateTimePicker dtpEmissao;
        private System.Windows.Forms.DateTimePicker dtpEntrega;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtTxEntrega;
        public System.Windows.Forms.Label lblEnderecoEntrega;
        private System.Windows.Forms.Label lblComanda;
    }
}