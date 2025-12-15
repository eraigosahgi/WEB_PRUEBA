namespace HgiBalanzas
{
	partial class FrmConfiguracion
	{
		/// <summary>
		/// Variable del diseñador necesaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Limpiar los recursos que se estén usando.
		/// </summary>
		/// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Código generado por el Diseñador de Windows Forms

		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido de este método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConfiguracion));
            this.label1 = new System.Windows.Forms.Label();
            this.TxtUrlServicio = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CboBodega = new System.Windows.Forms.ComboBox();
            this.TxtTiempo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.btnConsultarBodegas = new System.Windows.Forms.Button();
            this.CboBalanza = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.TxtRutaArchivos = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.BtnIniciar = new System.Windows.Forms.Button();
            this.timerProceso = new System.Windows.Forms.Timer(this.components);
            this.dtgPruebaArchivos = new System.Windows.Forms.DataGridView();
            this.BtnPrueba = new System.Windows.Forms.Button();
            this.lblmensaje = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TxtEANHasta = new System.Windows.Forms.TextBox();
            this.TxtEANDesde = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.CboUNDGramos = new System.Windows.Forms.ComboBox();
            this.CboUnidades = new System.Windows.Forms.ComboBox();
            this.lblimportehasta = new System.Windows.Forms.Label();
            this.lblimportedesde = new System.Windows.Forms.Label();
            this.lblImporteTotal = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.TxtCantidadHasta = new System.Windows.Forms.TextBox();
            this.TxtCantidadDesde = new System.Windows.Forms.TextBox();
            this.lblPeso_Precio = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.TxtProductoHasta = new System.Windows.Forms.TextBox();
            this.TxtProductoDesde = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.ChkLog = new System.Windows.Forms.CheckBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.TxtVendedorHasta = new System.Windows.Forms.TextBox();
            this.TxtVendedorDesde = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtgPruebaArchivos)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Url Servicio";
            // 
            // TxtUrlServicio
            // 
            this.TxtUrlServicio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtUrlServicio.Location = new System.Drawing.Point(242, 39);
            this.TxtUrlServicio.Margin = new System.Windows.Forms.Padding(6);
            this.TxtUrlServicio.MinimumSize = new System.Drawing.Size(4, 40);
            this.TxtUrlServicio.Name = "TxtUrlServicio";
            this.TxtUrlServicio.Size = new System.Drawing.Size(519, 34);
            this.TxtUrlServicio.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 71);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "Bodega";
            // 
            // CboBodega
            // 
            this.CboBodega.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CboBodega.FormattingEnabled = true;
            this.CboBodega.Location = new System.Drawing.Point(242, 68);
            this.CboBodega.Margin = new System.Windows.Forms.Padding(6);
            this.CboBodega.Name = "CboBodega";
            this.CboBodega.Size = new System.Drawing.Size(556, 37);
            this.CboBodega.TabIndex = 3;
            // 
            // TxtTiempo
            // 
            this.TxtTiempo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtTiempo.Location = new System.Drawing.Point(242, 10);
            this.TxtTiempo.Margin = new System.Windows.Forms.Padding(6);
            this.TxtTiempo.Name = "TxtTiempo";
            this.TxtTiempo.Size = new System.Drawing.Size(120, 34);
            this.TxtTiempo.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 13);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(229, 29);
            this.label3.TabIndex = 4;
            this.label3.Text = "Tiempo (Segundos)";
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnGuardar.Location = new System.Drawing.Point(445, 447);
            this.BtnGuardar.Margin = new System.Windows.Forms.Padding(6);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(161, 42);
            this.BtnGuardar.TabIndex = 21;
            this.BtnGuardar.Text = "Guardar";
            this.BtnGuardar.UseVisualStyleBackColor = true;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // btnConsultarBodegas
            // 
            this.btnConsultarBodegas.AutoSize = true;
            this.btnConsultarBodegas.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConsultarBodegas.Image = ((System.Drawing.Image)(resources.GetObject("btnConsultarBodegas.Image")));
            this.btnConsultarBodegas.Location = new System.Drawing.Point(768, 37);
            this.btnConsultarBodegas.Margin = new System.Windows.Forms.Padding(6);
            this.btnConsultarBodegas.Name = "btnConsultarBodegas";
            this.btnConsultarBodegas.Size = new System.Drawing.Size(30, 30);
            this.btnConsultarBodegas.TabIndex = 2;
            this.btnConsultarBodegas.UseVisualStyleBackColor = true;
            this.btnConsultarBodegas.Click += new System.EventHandler(this.btnConsultarBodegas_Click);
            // 
            // CboBalanza
            // 
            this.CboBalanza.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CboBalanza.FormattingEnabled = true;
            this.CboBalanza.Location = new System.Drawing.Point(242, 99);
            this.CboBalanza.Margin = new System.Windows.Forms.Padding(6);
            this.CboBalanza.Name = "CboBalanza";
            this.CboBalanza.Size = new System.Drawing.Size(556, 37);
            this.CboBalanza.TabIndex = 4;
            this.CboBalanza.SelectedIndexChanged += new System.EventHandler(this.CboBalanza_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(22, 100);
            this.label13.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(204, 29);
            this.label13.TabIndex = 22;
            this.label13.Text = "Marca de Balanza";
            // 
            // TxtRutaArchivos
            // 
            this.TxtRutaArchivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtRutaArchivos.Location = new System.Drawing.Point(242, 127);
            this.TxtRutaArchivos.Margin = new System.Windows.Forms.Padding(6);
            this.TxtRutaArchivos.MinimumSize = new System.Drawing.Size(4, 40);
            this.TxtRutaArchivos.Name = "TxtRutaArchivos";
            this.TxtRutaArchivos.Size = new System.Drawing.Size(556, 34);
            this.TxtRutaArchivos.TabIndex = 5;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(22, 129);
            this.label14.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(159, 29);
            this.label14.TabIndex = 24;
            this.label14.Text = "Ruta Archivos";
            // 
            // BtnIniciar
            // 
            this.BtnIniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnIniciar.Location = new System.Drawing.Point(637, 447);
            this.BtnIniciar.Margin = new System.Windows.Forms.Padding(6);
            this.BtnIniciar.Name = "BtnIniciar";
            this.BtnIniciar.Size = new System.Drawing.Size(161, 42);
            this.BtnIniciar.TabIndex = 25;
            this.BtnIniciar.Text = "Iniciar";
            this.BtnIniciar.UseVisualStyleBackColor = true;
            this.BtnIniciar.Click += new System.EventHandler(this.BtnIniciar_Click);
            // 
            // timerProceso
            // 
            this.timerProceso.Tick += new System.EventHandler(this.timerProceso_Tick);
            // 
            // dtgPruebaArchivos
            // 
            this.dtgPruebaArchivos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.ColumnHeader;
            this.dtgPruebaArchivos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dtgPruebaArchivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgPruebaArchivos.Location = new System.Drawing.Point(26, 490);
            this.dtgPruebaArchivos.Name = "dtgPruebaArchivos";
            this.dtgPruebaArchivos.Size = new System.Drawing.Size(772, 111);
            this.dtgPruebaArchivos.TabIndex = 26;
            // 
            // BtnPrueba
            // 
            this.BtnPrueba.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnPrueba.Location = new System.Drawing.Point(272, 447);
            this.BtnPrueba.Margin = new System.Windows.Forms.Padding(6);
            this.BtnPrueba.Name = "BtnPrueba";
            this.BtnPrueba.Size = new System.Drawing.Size(161, 42);
            this.BtnPrueba.TabIndex = 27;
            this.BtnPrueba.Text = "Probar";
            this.BtnPrueba.UseVisualStyleBackColor = true;
            this.BtnPrueba.Click += new System.EventHandler(this.BtnPrueba_Click);
            // 
            // lblmensaje
            // 
            this.lblmensaje.AutoSize = true;
            this.lblmensaje.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmensaje.Location = new System.Drawing.Point(22, 609);
            this.lblmensaje.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblmensaje.Name = "lblmensaje";
            this.lblmensaje.Size = new System.Drawing.Size(103, 29);
            this.lblmensaje.TabIndex = 28;
            this.lblmensaje.Text = "Proceso";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.TxtEANHasta);
            this.panel1.Controls.Add(this.TxtEANDesde);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(12, 199);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(789, 60);
            this.panel1.TabIndex = 29;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(467, 22);
            this.label6.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(183, 29);
            this.label6.TabIndex = 15;
            this.label6.Text = "# de Caracteres";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(226, 22);
            this.label5.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(70, 29);
            this.label5.TabIndex = 14;
            this.label5.Text = "Inicio";
            // 
            // TxtEANHasta
            // 
            this.TxtEANHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtEANHasta.Location = new System.Drawing.Point(614, 19);
            this.TxtEANHasta.Margin = new System.Windows.Forms.Padding(6);
            this.TxtEANHasta.Name = "TxtEANHasta";
            this.TxtEANHasta.Size = new System.Drawing.Size(168, 34);
            this.TxtEANHasta.TabIndex = 13;
            // 
            // TxtEANDesde
            // 
            this.TxtEANDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtEANDesde.Location = new System.Drawing.Point(296, 19);
            this.TxtEANDesde.Margin = new System.Windows.Forms.Padding(6);
            this.TxtEANDesde.Name = "TxtEANDesde";
            this.TxtEANDesde.Size = new System.Drawing.Size(168, 34);
            this.TxtEANDesde.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 25);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(150, 29);
            this.label4.TabIndex = 11;
            this.label4.Text = "Ticket (EAN)";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.TxtVendedorHasta);
            this.panel2.Controls.Add(this.TxtVendedorDesde);
            this.panel2.Controls.Add(this.label18);
            this.panel2.Controls.Add(this.CboUNDGramos);
            this.panel2.Controls.Add(this.CboUnidades);
            this.panel2.Controls.Add(this.lblimportehasta);
            this.panel2.Controls.Add(this.lblimportedesde);
            this.panel2.Controls.Add(this.lblImporteTotal);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.TxtCantidadHasta);
            this.panel2.Controls.Add(this.TxtCantidadDesde);
            this.panel2.Controls.Add(this.lblPeso_Precio);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.TxtProductoHasta);
            this.panel2.Controls.Add(this.TxtProductoDesde);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Location = new System.Drawing.Point(13, 275);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(788, 165);
            this.panel2.TabIndex = 30;
            // 
            // CboUNDGramos
            // 
            this.CboUNDGramos.FormattingEnabled = true;
            this.CboUNDGramos.Location = new System.Drawing.Point(614, 123);
            this.CboUNDGramos.Name = "CboUNDGramos";
            this.CboUNDGramos.Size = new System.Drawing.Size(168, 37);
            this.CboUNDGramos.TabIndex = 37;
            // 
            // CboUnidades
            // 
            this.CboUnidades.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CboUnidades.FormattingEnabled = true;
            this.CboUnidades.Location = new System.Drawing.Point(296, 123);
            this.CboUnidades.Margin = new System.Windows.Forms.Padding(6);
            this.CboUnidades.Name = "CboUnidades";
            this.CboUnidades.Size = new System.Drawing.Size(168, 37);
            this.CboUnidades.TabIndex = 36;
            // 
            // lblimportehasta
            // 
            this.lblimportehasta.AutoSize = true;
            this.lblimportehasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblimportehasta.Location = new System.Drawing.Point(467, 126);
            this.lblimportehasta.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblimportehasta.Name = "lblimportehasta";
            this.lblimportehasta.Size = new System.Drawing.Size(43, 29);
            this.lblimportehasta.TabIndex = 35;
            this.lblimportehasta.Text = "Kg";
            // 
            // lblimportedesde
            // 
            this.lblimportedesde.AutoSize = true;
            this.lblimportedesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblimportedesde.Location = new System.Drawing.Point(226, 126);
            this.lblimportedesde.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblimportedesde.Name = "lblimportedesde";
            this.lblimportedesde.Size = new System.Drawing.Size(57, 29);
            this.lblimportedesde.TabIndex = 34;
            this.lblimportedesde.Text = "Und";
            // 
            // lblImporteTotal
            // 
            this.lblImporteTotal.AutoSize = true;
            this.lblImporteTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImporteTotal.Location = new System.Drawing.Point(6, 125);
            this.lblImporteTotal.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblImporteTotal.Name = "lblImporteTotal";
            this.lblImporteTotal.Size = new System.Drawing.Size(211, 29);
            this.lblImporteTotal.TabIndex = 31;
            this.lblImporteTotal.Text = "Unidad de Medida";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(467, 58);
            this.label10.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(183, 29);
            this.label10.TabIndex = 30;
            this.label10.Text = "# de Caracteres";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(226, 58);
            this.label11.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(70, 29);
            this.label11.TabIndex = 29;
            this.label11.Text = "Inicio";
            // 
            // TxtCantidadHasta
            // 
            this.TxtCantidadHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCantidadHasta.Location = new System.Drawing.Point(614, 55);
            this.TxtCantidadHasta.Margin = new System.Windows.Forms.Padding(6);
            this.TxtCantidadHasta.Name = "TxtCantidadHasta";
            this.TxtCantidadHasta.Size = new System.Drawing.Size(168, 34);
            this.TxtCantidadHasta.TabIndex = 28;
            // 
            // TxtCantidadDesde
            // 
            this.TxtCantidadDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtCantidadDesde.Location = new System.Drawing.Point(296, 55);
            this.TxtCantidadDesde.Margin = new System.Windows.Forms.Padding(6);
            this.TxtCantidadDesde.Name = "TxtCantidadDesde";
            this.TxtCantidadDesde.Size = new System.Drawing.Size(168, 34);
            this.TxtCantidadDesde.TabIndex = 27;
            // 
            // lblPeso_Precio
            // 
            this.lblPeso_Precio.AutoSize = true;
            this.lblPeso_Precio.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPeso_Precio.Location = new System.Drawing.Point(6, 59);
            this.lblPeso_Precio.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblPeso_Precio.Name = "lblPeso_Precio";
            this.lblPeso_Precio.Size = new System.Drawing.Size(191, 29);
            this.lblPeso_Precio.TabIndex = 26;
            this.lblPeso_Precio.Text = "Peso / Unidades";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(467, 24);
            this.label7.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(183, 29);
            this.label7.TabIndex = 25;
            this.label7.Text = "# de Caracteres";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(226, 24);
            this.label8.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 29);
            this.label8.TabIndex = 24;
            this.label8.Text = "Inicio";
            // 
            // TxtProductoHasta
            // 
            this.TxtProductoHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtProductoHasta.Location = new System.Drawing.Point(614, 21);
            this.TxtProductoHasta.Margin = new System.Windows.Forms.Padding(6);
            this.TxtProductoHasta.Name = "TxtProductoHasta";
            this.TxtProductoHasta.Size = new System.Drawing.Size(168, 34);
            this.TxtProductoHasta.TabIndex = 23;
            // 
            // TxtProductoDesde
            // 
            this.TxtProductoDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtProductoDesde.Location = new System.Drawing.Point(296, 21);
            this.TxtProductoDesde.Margin = new System.Windows.Forms.Padding(6);
            this.TxtProductoDesde.Name = "TxtProductoDesde";
            this.TxtProductoDesde.Size = new System.Drawing.Size(168, 34);
            this.TxtProductoDesde.TabIndex = 22;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 26);
            this.label9.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 29);
            this.label9.TabIndex = 21;
            this.label9.Text = "Producto";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(22, 184);
            this.label15.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(581, 29);
            this.label15.TabIndex = 32;
            this.label15.Text = "Esta información se obtiene en el nombre del archivo";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(22, 262);
            this.label16.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(604, 29);
            this.label16.TabIndex = 33;
            this.label16.Text = "Esta información se obtiene en el contenido del archivo";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(604, 162);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(195, 34);
            this.button1.TabIndex = 34;
            this.button1.Text = "Valores por Defecto";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ChkLog
            // 
            this.ChkLog.AutoSize = true;
            this.ChkLog.Location = new System.Drawing.Point(26, 458);
            this.ChkLog.Name = "ChkLog";
            this.ChkLog.Size = new System.Drawing.Size(153, 33);
            this.ChkLog.TabIndex = 35;
            this.ChkLog.Text = "Activar Log";
            this.ChkLog.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(466, 92);
            this.label12.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(183, 29);
            this.label12.TabIndex = 42;
            this.label12.Text = "# de Caracteres";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(225, 92);
            this.label17.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(70, 29);
            this.label17.TabIndex = 41;
            this.label17.Text = "Inicio";
            // 
            // TxtVendedorHasta
            // 
            this.TxtVendedorHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtVendedorHasta.Location = new System.Drawing.Point(614, 89);
            this.TxtVendedorHasta.Margin = new System.Windows.Forms.Padding(6);
            this.TxtVendedorHasta.Name = "TxtVendedorHasta";
            this.TxtVendedorHasta.Size = new System.Drawing.Size(168, 34);
            this.TxtVendedorHasta.TabIndex = 40;
            // 
            // TxtVendedorDesde
            // 
            this.TxtVendedorDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtVendedorDesde.Location = new System.Drawing.Point(296, 89);
            this.TxtVendedorDesde.Margin = new System.Windows.Forms.Padding(6);
            this.TxtVendedorDesde.Name = "TxtVendedorDesde";
            this.TxtVendedorDesde.Size = new System.Drawing.Size(168, 34);
            this.TxtVendedorDesde.TabIndex = 39;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(5, 92);
            this.label18.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(119, 29);
            this.label18.TabIndex = 38;
            this.label18.Text = "Vendedor";
            // 
            // FrmConfiguracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(827, 715);
            this.Controls.Add(this.ChkLog);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblmensaje);
            this.Controls.Add(this.BtnPrueba);
            this.Controls.Add(this.dtgPruebaArchivos);
            this.Controls.Add(this.BtnIniciar);
            this.Controls.Add(this.TxtRutaArchivos);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.CboBalanza);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.btnConsultarBodegas);
            this.Controls.Add(this.BtnGuardar);
            this.Controls.Add(this.TxtTiempo);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CboBodega);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TxtUrlServicio);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "FrmConfiguracion";
            this.Text = "Configuración";
            this.Load += new System.EventHandler(this.FrmConfiguracion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgPruebaArchivos)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox TxtUrlServicio;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.ComboBox CboBodega;
		private System.Windows.Forms.TextBox TxtTiempo;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.NotifyIcon notifyIcon1;
		private System.Windows.Forms.Button BtnGuardar;
		private System.Windows.Forms.Button btnConsultarBodegas;
		private System.Windows.Forms.ComboBox CboBalanza;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.TextBox TxtRutaArchivos;
		private System.Windows.Forms.Label label14;
		private System.Windows.Forms.Button BtnIniciar;
		private System.Windows.Forms.Timer timerProceso;
		private System.Windows.Forms.DataGridView dtgPruebaArchivos;
		private System.Windows.Forms.Button BtnPrueba;
		private System.Windows.Forms.Label lblmensaje;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox TxtEANHasta;
		private System.Windows.Forms.TextBox TxtEANDesde;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Panel panel2;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label11;
		private System.Windows.Forms.TextBox TxtCantidadHasta;
		private System.Windows.Forms.TextBox TxtCantidadDesde;
		private System.Windows.Forms.Label lblPeso_Precio;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.TextBox TxtProductoHasta;
		private System.Windows.Forms.TextBox TxtProductoDesde;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.Label label15;
		private System.Windows.Forms.Label label16;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Label lblimportehasta;
		private System.Windows.Forms.Label lblimportedesde;
		private System.Windows.Forms.Label lblImporteTotal;
		private System.Windows.Forms.ComboBox CboUnidades;
		private System.Windows.Forms.ComboBox CboUNDGramos;
		private System.Windows.Forms.CheckBox ChkLog;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox TxtVendedorHasta;
        private System.Windows.Forms.TextBox TxtVendedorDesde;
        private System.Windows.Forms.Label label18;
    }
}

