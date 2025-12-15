<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIAdministrativos
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.GBInforme = New System.Windows.Forms.GroupBox()
		Me.Informe = New FworkHgi.HgiInforme()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.TxtPag = New FworkHgi.HgiText()
		Me.LblPag = New FworkHgi.HgiLabel()
		Me.ChkFiltro2 = New FworkHgi.HgiCheck()
		Me.TxtPIzq = New FworkHgi.HgiText()
		Me.TxtPSup = New FworkHgi.HgiText()
		Me.TxtTIzq = New FworkHgi.HgiText()
		Me.TxtTSup = New FworkHgi.HgiText()
		Me.LblIzq = New FworkHgi.HgiLabel()
		Me.LblSup = New FworkHgi.HgiLabel()
		Me.LblPagina = New FworkHgi.HgiLabel()
		Me.LblTexto = New FworkHgi.HgiLabel()
		Me.TxtHasta = New FworkHgi.HgiText()
		Me.LblHasta = New FworkHgi.HgiLabel()
		Me.TxtDesde = New FworkHgi.HgiText()
		Me.LblDesde = New FworkHgi.HgiLabel()
		Me.TxtTexto = New FworkHgi.HgiText()
		Me.LblLibro = New FworkHgi.HgiLabel()
		Me.ChkFiltro1 = New FworkHgi.HgiCheck()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.ExpresadoEn = New FworkHgi.HgiCombo()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.GrupoReporte = New FworkHgi.GruposReporte()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GBInforme.SuspendLayout()
		Me.GroupBox1.SuspendLayout()
		CType(Me.TxtPag.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPIzq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPSup.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTIzq.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTSup.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtHasta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDesde.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtTexto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GroupBox2.SuspendLayout()
		Me.SuspendLayout()
		'
		'PanelTitulo
		'
		Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
		Me.PanelTitulo.Border = True
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
			Or Dna2.Forms.Corner.BottomLeft) _
			Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = True
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1.0!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = False
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(720, 35)
		Me.PanelTitulo.TabIndex = 2
		'
		'LblTitulo
		'
		Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(247, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "Titulo"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.Intervalo)
		Me.PanelPpal.Controls.Add(Me.GBInforme)
		Me.PanelPpal.Controls.Add(Me.GroupBox1)
		Me.PanelPpal.Controls.Add(Me.GroupBox2)
		Me.PanelPpal.Controls.Add(Me.BtnGenerar)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
			Or Dna2.Forms.Corner.BottomLeft) _
			Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
		Me.PanelPpal.Gradient = True
		Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPpal.GradientOffset = 1.0!
		Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPpal.Grayscale = False
		Me.PanelPpal.Image = Nothing
		Me.PanelPpal.ImageAlpha = 75
		Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(720, 380)
		Me.PanelPpal.TabIndex = 3
		'
		'GBInforme
		'
		Me.GBInforme.Controls.Add(Me.Informe)
		Me.GBInforme.Location = New System.Drawing.Point(10, 3)
		Me.GBInforme.Name = "GBInforme"
		Me.GBInforme.Size = New System.Drawing.Size(700, 88)
		Me.GBInforme.TabIndex = 0
		Me.GBInforme.TabStop = False
		Me.GBInforme.Text = "Seleccion del informe"
		'
		'Informe
		'
		Me.Informe.Dock = System.Windows.Forms.DockStyle.Fill
		Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.Informe.Location = New System.Drawing.Point(3, 17)
		Me.Informe.Name = "Informe"
		Me.Informe.P_Funcion = CType(0, Byte)
		Me.Informe.Size = New System.Drawing.Size(694, 68)
		Me.Informe.TabIndex = 0
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.TxtPag)
		Me.GroupBox1.Controls.Add(Me.LblPag)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro2)
		Me.GroupBox1.Controls.Add(Me.TxtPIzq)
		Me.GroupBox1.Controls.Add(Me.TxtPSup)
		Me.GroupBox1.Controls.Add(Me.TxtTIzq)
		Me.GroupBox1.Controls.Add(Me.TxtTSup)
		Me.GroupBox1.Controls.Add(Me.LblIzq)
		Me.GroupBox1.Controls.Add(Me.LblSup)
		Me.GroupBox1.Controls.Add(Me.LblPagina)
		Me.GroupBox1.Controls.Add(Me.LblTexto)
		Me.GroupBox1.Controls.Add(Me.TxtHasta)
		Me.GroupBox1.Controls.Add(Me.LblHasta)
		Me.GroupBox1.Controls.Add(Me.TxtDesde)
		Me.GroupBox1.Controls.Add(Me.LblDesde)
		Me.GroupBox1.Controls.Add(Me.TxtTexto)
		Me.GroupBox1.Controls.Add(Me.LblLibro)
		Me.GroupBox1.Controls.Add(Me.ChkFiltro1)
		Me.GroupBox1.Controls.Add(Me.HgiLabel1)
		Me.GroupBox1.Controls.Add(Me.ExpresadoEn)
		Me.GroupBox1.Location = New System.Drawing.Point(197, 270)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(403, 98)
		Me.GroupBox1.TabIndex = 2
		Me.GroupBox1.TabStop = False
		Me.GroupBox1.Text = "Opciones"
		'
		'TxtPag
		'
		Me.TxtPag.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPag.EditValue = "Pág."
		Me.TxtPag.EnterMoveNextControl = True
		Me.TxtPag.Location = New System.Drawing.Point(222, 71)
		Me.TxtPag.Name = "TxtPag"
		Me.TxtPag.P_Defecto = CType(0, Byte)
		Me.TxtPag.P_Edicion = CType(1, Byte)
		Me.TxtPag.P_HgiNavegar = Nothing
		Me.TxtPag.P_Muestra = True
		Me.TxtPag.P_Tabla = ""
		Me.TxtPag.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPag.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPag.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPag.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPag.Size = New System.Drawing.Size(81, 20)
		Me.TxtPag.TabIndex = 20
		Me.TxtPag.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtPag.Visible = False
		'
		'LblPag
		'
		Me.LblPag.Location = New System.Drawing.Point(179, 76)
		Me.LblPag.Name = "LblPag"
		Me.LblPag.P_Defecto = CType(0, Byte)
		Me.LblPag.P_Edicion = CType(1, Byte)
		Me.LblPag.Size = New System.Drawing.Size(32, 13)
		Me.LblPag.TabIndex = 19
		Me.LblPag.Text = "Página"
		Me.LblPag.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblPag.Visible = False
		'
		'ChkFiltro2
		'
		Me.ChkFiltro2.DeshabilitaM = True
		Me.ChkFiltro2.Location = New System.Drawing.Point(65, 64)
		Me.ChkFiltro2.Name = "ChkFiltro2"
		Me.ChkFiltro2.P_Edicion = CType(1, Byte)
		Me.ChkFiltro2.Properties.AutoHeight = False
		Me.ChkFiltro2.Properties.AutoWidth = True
		Me.ChkFiltro2.Properties.Caption = "Filtro2"
		Me.ChkFiltro2.Size = New System.Drawing.Size(52, 19)
		Me.ChkFiltro2.TabIndex = 18
		Me.ChkFiltro2.Visible = False
		'
		'TxtPIzq
		'
		Me.TxtPIzq.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPIzq.EditValue = "100"
		Me.TxtPIzq.EnterMoveNextControl = True
		Me.TxtPIzq.Location = New System.Drawing.Point(338, 46)
		Me.TxtPIzq.Name = "TxtPIzq"
		Me.TxtPIzq.P_Defecto = CType(0, Byte)
		Me.TxtPIzq.P_Edicion = CType(1, Byte)
		Me.TxtPIzq.P_HgiNavegar = Nothing
		Me.TxtPIzq.P_Muestra = True
		Me.TxtPIzq.P_Tabla = ""
		Me.TxtPIzq.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPIzq.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPIzq.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPIzq.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPIzq.Size = New System.Drawing.Size(32, 20)
		Me.TxtPIzq.TabIndex = 17
		Me.TxtPIzq.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtPIzq.Visible = False
		'
		'TxtPSup
		'
		Me.TxtPSup.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPSup.EditValue = "1"
		Me.TxtPSup.EnterMoveNextControl = True
		Me.TxtPSup.Location = New System.Drawing.Point(338, 27)
		Me.TxtPSup.Name = "TxtPSup"
		Me.TxtPSup.P_Defecto = CType(0, Byte)
		Me.TxtPSup.P_Edicion = CType(1, Byte)
		Me.TxtPSup.P_HgiNavegar = Nothing
		Me.TxtPSup.P_Muestra = True
		Me.TxtPSup.P_Tabla = ""
		Me.TxtPSup.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPSup.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPSup.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPSup.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPSup.Size = New System.Drawing.Size(32, 20)
		Me.TxtPSup.TabIndex = 16
		Me.TxtPSup.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtPSup.Visible = False
		'
		'TxtTIzq
		'
		Me.TxtTIzq.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTIzq.EditValue = "100"
		Me.TxtTIzq.EnterMoveNextControl = True
		Me.TxtTIzq.Location = New System.Drawing.Point(300, 46)
		Me.TxtTIzq.Name = "TxtTIzq"
		Me.TxtTIzq.P_Defecto = CType(0, Byte)
		Me.TxtTIzq.P_Edicion = CType(1, Byte)
		Me.TxtTIzq.P_HgiNavegar = Nothing
		Me.TxtTIzq.P_Muestra = True
		Me.TxtTIzq.P_Tabla = ""
		Me.TxtTIzq.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTIzq.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTIzq.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTIzq.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTIzq.Size = New System.Drawing.Size(32, 20)
		Me.TxtTIzq.TabIndex = 15
		Me.TxtTIzq.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTIzq.Visible = False
		'
		'TxtTSup
		'
		Me.TxtTSup.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTSup.EditValue = "1"
		Me.TxtTSup.EnterMoveNextControl = True
		Me.TxtTSup.Location = New System.Drawing.Point(300, 27)
		Me.TxtTSup.Name = "TxtTSup"
		Me.TxtTSup.P_Defecto = CType(0, Byte)
		Me.TxtTSup.P_Edicion = CType(1, Byte)
		Me.TxtTSup.P_HgiNavegar = Nothing
		Me.TxtTSup.P_Muestra = True
		Me.TxtTSup.P_Tabla = ""
		Me.TxtTSup.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTSup.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTSup.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTSup.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTSup.Size = New System.Drawing.Size(32, 20)
		Me.TxtTSup.TabIndex = 14
		Me.TxtTSup.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTSup.Visible = False
		'
		'LblIzq
		'
		Me.LblIzq.Location = New System.Drawing.Point(260, 52)
		Me.LblIzq.Name = "LblIzq"
		Me.LblIzq.P_Defecto = CType(0, Byte)
		Me.LblIzq.P_Edicion = CType(1, Byte)
		Me.LblIzq.Size = New System.Drawing.Size(15, 13)
		Me.LblIzq.TabIndex = 13
		Me.LblIzq.Text = "Izq"
		Me.LblIzq.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblIzq.Visible = False
		'
		'LblSup
		'
		Me.LblSup.Location = New System.Drawing.Point(260, 31)
		Me.LblSup.Name = "LblSup"
		Me.LblSup.P_Defecto = CType(0, Byte)
		Me.LblSup.P_Edicion = CType(1, Byte)
		Me.LblSup.Size = New System.Drawing.Size(18, 13)
		Me.LblSup.TabIndex = 12
		Me.LblSup.Text = "Sup"
		Me.LblSup.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblSup.Visible = False
		'
		'LblPagina
		'
		Me.LblPagina.Location = New System.Drawing.Point(338, 12)
		Me.LblPagina.Name = "LblPagina"
		Me.LblPagina.P_Defecto = CType(0, Byte)
		Me.LblPagina.P_Edicion = CType(1, Byte)
		Me.LblPagina.Size = New System.Drawing.Size(32, 13)
		Me.LblPagina.TabIndex = 11
		Me.LblPagina.Text = "Pagina"
		Me.LblPagina.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblPagina.Visible = False
		'
		'LblTexto
		'
		Me.LblTexto.Location = New System.Drawing.Point(298, 12)
		Me.LblTexto.Name = "LblTexto"
		Me.LblTexto.P_Defecto = CType(0, Byte)
		Me.LblTexto.P_Edicion = CType(1, Byte)
		Me.LblTexto.Size = New System.Drawing.Size(28, 13)
		Me.LblTexto.TabIndex = 10
		Me.LblTexto.Text = "Texto"
		Me.LblTexto.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblTexto.Visible = False
		'
		'TxtHasta
		'
		Me.TxtHasta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtHasta.EditValue = "100"
		Me.TxtHasta.EnterMoveNextControl = True
		Me.TxtHasta.Location = New System.Drawing.Point(222, 51)
		Me.TxtHasta.Name = "TxtHasta"
		Me.TxtHasta.P_Defecto = CType(0, Byte)
		Me.TxtHasta.P_Edicion = CType(1, Byte)
		Me.TxtHasta.P_HgiNavegar = Nothing
		Me.TxtHasta.P_Muestra = True
		Me.TxtHasta.P_Tabla = ""
		Me.TxtHasta.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtHasta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHasta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtHasta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtHasta.Size = New System.Drawing.Size(32, 20)
		Me.TxtHasta.TabIndex = 9
		Me.TxtHasta.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtHasta.Visible = False
		'
		'LblHasta
		'
		Me.LblHasta.Location = New System.Drawing.Point(179, 56)
		Me.LblHasta.Name = "LblHasta"
		Me.LblHasta.P_Defecto = CType(0, Byte)
		Me.LblHasta.P_Edicion = CType(1, Byte)
		Me.LblHasta.Size = New System.Drawing.Size(28, 13)
		Me.LblHasta.TabIndex = 8
		Me.LblHasta.Text = "Hasta"
		Me.LblHasta.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblHasta.Visible = False
		'
		'TxtDesde
		'
		Me.TxtDesde.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDesde.EditValue = "1"
		Me.TxtDesde.EnterMoveNextControl = True
		Me.TxtDesde.Location = New System.Drawing.Point(222, 32)
		Me.TxtDesde.Name = "TxtDesde"
		Me.TxtDesde.P_Defecto = CType(0, Byte)
		Me.TxtDesde.P_Edicion = CType(1, Byte)
		Me.TxtDesde.P_HgiNavegar = Nothing
		Me.TxtDesde.P_Muestra = True
		Me.TxtDesde.P_Tabla = ""
		Me.TxtDesde.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDesde.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDesde.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDesde.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDesde.Size = New System.Drawing.Size(32, 20)
		Me.TxtDesde.TabIndex = 7
		Me.TxtDesde.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtDesde.Visible = False
		'
		'LblDesde
		'
		Me.LblDesde.Location = New System.Drawing.Point(179, 36)
		Me.LblDesde.Name = "LblDesde"
		Me.LblDesde.P_Defecto = CType(0, Byte)
		Me.LblDesde.P_Edicion = CType(1, Byte)
		Me.LblDesde.Size = New System.Drawing.Size(30, 13)
		Me.LblDesde.TabIndex = 6
		Me.LblDesde.Text = "Desde"
		Me.LblDesde.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblDesde.Visible = False
		'
		'TxtTexto
		'
		Me.TxtTexto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtTexto.EditValue = "C D"
		Me.TxtTexto.EnterMoveNextControl = True
		Me.TxtTexto.Location = New System.Drawing.Point(222, 11)
		Me.TxtTexto.Name = "TxtTexto"
		Me.TxtTexto.P_Defecto = CType(0, Byte)
		Me.TxtTexto.P_Edicion = CType(1, Byte)
		Me.TxtTexto.P_HgiNavegar = Nothing
		Me.TxtTexto.P_Muestra = True
		Me.TxtTexto.P_Tabla = ""
		Me.TxtTexto.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtTexto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTexto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtTexto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtTexto.Size = New System.Drawing.Size(70, 20)
		Me.TxtTexto.TabIndex = 5
		Me.TxtTexto.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtTexto.Visible = False
		'
		'LblLibro
		'
		Me.LblLibro.Location = New System.Drawing.Point(179, 16)
		Me.LblLibro.Name = "LblLibro"
		Me.LblLibro.P_Defecto = CType(0, Byte)
		Me.LblLibro.P_Edicion = CType(1, Byte)
		Me.LblLibro.Size = New System.Drawing.Size(23, 13)
		Me.LblLibro.TabIndex = 4
		Me.LblLibro.Text = "Libro"
		Me.LblLibro.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblLibro.Visible = False
		'
		'ChkFiltro1
		'
		Me.ChkFiltro1.DeshabilitaM = True
		Me.ChkFiltro1.Location = New System.Drawing.Point(65, 48)
		Me.ChkFiltro1.Name = "ChkFiltro1"
		Me.ChkFiltro1.P_Edicion = CType(1, Byte)
		Me.ChkFiltro1.Properties.AutoHeight = False
		Me.ChkFiltro1.Properties.AutoWidth = True
		Me.ChkFiltro1.Properties.Caption = "Faltantes"
		Me.ChkFiltro1.Size = New System.Drawing.Size(67, 19)
		Me.ChkFiltro1.TabIndex = 3
		Me.ChkFiltro1.Visible = False
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(64, 7)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(66, 20)
		Me.HgiLabel1.TabIndex = 1
		Me.HgiLabel1.Text = "Expresado en"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'ExpresadoEn
		'
		Me.ExpresadoEn.EditValue = "Pesos"
		Me.ExpresadoEn.EnterMoveNextControl = True
		Me.ExpresadoEn.Location = New System.Drawing.Point(67, 28)
		Me.ExpresadoEn.MinimumSize = New System.Drawing.Size(0, 20)
		Me.ExpresadoEn.Name = "ExpresadoEn"
		Me.ExpresadoEn.P_Defecto = CType(0, Byte)
		Me.ExpresadoEn.P_Edicion = CType(1, Byte)
		Me.ExpresadoEn.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.ExpresadoEn.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn.Properties.Appearance.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.Appearance.Options.UseFont = True
		Me.ExpresadoEn.Properties.Appearance.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.ExpresadoEn.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.ExpresadoEn.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.ExpresadoEn.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.ExpresadoEn.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.ExpresadoEn.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.ExpresadoEn.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.ExpresadoEn.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.ExpresadoEn.Properties.Items.AddRange(New Object() {"Pesos", "Miles", "Millones"})
		Me.ExpresadoEn.Size = New System.Drawing.Size(70, 20)
		Me.ExpresadoEn.TabIndex = 2
		Me.ExpresadoEn.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.GrupoReporte)
		Me.GroupBox2.Location = New System.Drawing.Point(10, 96)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(700, 168)
		Me.GroupBox2.TabIndex = 1
		Me.GroupBox2.TabStop = False
		Me.GroupBox2.Text = "Filtros y Agrupamiento"
		'
		'GrupoReporte
		'
		Me.GrupoReporte.AutoScroll = True
		Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
		Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
		Me.GrupoReporte.Name = "GrupoReporte"
		Me.GrupoReporte.Size = New System.Drawing.Size(694, 148)
		Me.GrupoReporte.TabIndex = 0
		'
		'BtnGenerar
		'
		Me.BtnGenerar.Location = New System.Drawing.Point(601, 328)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 3
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(13, 275)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = False
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 4
		'
		'FrmIAdministrativos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(758, 468)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPpal)
		Me.Name = "FrmIAdministrativos"
		Me.Text = "Informes Administrativos"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.GBInforme.ResumeLayout(False)
		Me.GroupBox1.ResumeLayout(False)
		Me.GroupBox1.PerformLayout()
		CType(Me.TxtPag.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPIzq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPSup.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTIzq.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTSup.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtHasta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDesde.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtTexto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ExpresadoEn.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GroupBox2.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
	Public WithEvents Informe As FworkHgi.HgiInforme
	Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
	Friend WithEvents TxtPIzq As FworkHgi.HgiText
	Friend WithEvents TxtPSup As FworkHgi.HgiText
	Friend WithEvents TxtTIzq As FworkHgi.HgiText
	Friend WithEvents TxtTSup As FworkHgi.HgiText
	Friend WithEvents LblIzq As FworkHgi.HgiLabel
	Friend WithEvents LblSup As FworkHgi.HgiLabel
	Friend WithEvents LblPagina As FworkHgi.HgiLabel
	Friend WithEvents LblTexto As FworkHgi.HgiLabel
	Friend WithEvents TxtHasta As FworkHgi.HgiText
	Friend WithEvents LblHasta As FworkHgi.HgiLabel
	Friend WithEvents TxtDesde As FworkHgi.HgiText
	Friend WithEvents LblDesde As FworkHgi.HgiLabel
	Friend WithEvents TxtTexto As FworkHgi.HgiText
	Friend WithEvents LblLibro As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents ExpresadoEn As FworkHgi.HgiCombo
	Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
	Public WithEvents GrupoReporte As FworkHgi.GruposReporte
	Friend WithEvents BtnGenerar As System.Windows.Forms.Button
	Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
	Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
	Friend WithEvents TxtPag As FworkHgi.HgiText
	Friend WithEvents LblPag As FworkHgi.HgiLabel
	Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
End Class
