<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmExportarMvto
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
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmExportarMvto))
		Me.Generar = New DevExpress.XtraEditors.SimpleButton()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Importar = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel2 = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiGroup2 = New FworkHgi.HgiGroup()
		Me.RgrTipoImp = New FworkHgi.HgiRadioGrupo()
		Me.HgiArcImportar = New FworkHgi.HgiArchivo()
		Me.CmdImportar = New FworkHgi.HgiBoton()
		Me.Exportar = New DevExpress.XtraTab.XtraTabPage()
		Me.AlphaGradientPanel3 = New Dna2.Forms.AlphaGradientPanel()
		Me.ChkSegundaFecha = New FworkHgi.HgiCheck()
		Me.RgrTipo = New FworkHgi.HgiRadioGrupo()
		Me.TxtDocumento = New FworkHgi.HgiText()
		Me.ArcArchivo = New FworkHgi.HgiArchivo()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.ChkEditar = New FworkHgi.HgiCheck()
		Me.TblTercero = New FworkHgi.HgiComboTabla()
		Me.Intervalo = New FworkHgi.IntervaloReporte()
		Me.Timer1 = New System.Windows.Forms.Timer()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPpal.SuspendLayout
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.XtraTabControl1.SuspendLayout
		Me.Importar.SuspendLayout
		Me.AlphaGradientPanel2.SuspendLayout
		Me.HgiGroup2.SuspendLayout
		CType(Me.RgrTipoImp.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.Exportar.SuspendLayout
		Me.AlphaGradientPanel3.SuspendLayout
		CType(Me.ChkSegundaFecha.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.RgrTipo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtDocumento.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkEditar.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'Generar
		'
		Me.Generar.Location = New System.Drawing.Point(279, 179)
		Me.Generar.Name = "Generar"
		Me.Generar.Size = New System.Drawing.Size(96, 24)
		Me.Generar.TabIndex = 8
		Me.Generar.Text = "Generar"
		'
		'LblTitulo
		'
		Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "LabelControl1"
		'
		'PanelTitulo
		'
		Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
		Me.PanelTitulo.Border = true
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = true
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = false
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = true
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.XtraTabControl1)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPpal.Gradient = true
		Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPpal.GradientOffset = 1!
		Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPpal.Grayscale = false
		Me.PanelPpal.Image = Nothing
		Me.PanelPpal.ImageAlpha = 75
		Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPpal.Location = New System.Drawing.Point(2, 37)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = true
		Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
		Me.PanelPpal.TabIndex = 1
		'
		'XtraTabControl1
		'
		Me.XtraTabControl1.Dock = System.Windows.Forms.DockStyle.Top
		Me.XtraTabControl1.Location = New System.Drawing.Point(0, 0)
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Importar
		Me.XtraTabControl1.Size = New System.Drawing.Size(571, 425)
		Me.XtraTabControl1.TabIndex = 99
		Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Importar, Me.Exportar})
		Me.XtraTabControl1.TabStop = false
		'
		'Importar
		'
		Me.Importar.Controls.Add(Me.AlphaGradientPanel2)
		Me.Importar.Name = "Importar"
		Me.Importar.Size = New System.Drawing.Size(565, 397)
		Me.Importar.Tag = -1
		Me.Importar.Text = "Importar"
		'
		'AlphaGradientPanel2
		'
		Me.AlphaGradientPanel2.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel2.Border = true
		Me.AlphaGradientPanel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel2.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel2.Controls.Add(Me.HgiGroup2)
		Me.AlphaGradientPanel2.CornerRadius = 20
		Me.AlphaGradientPanel2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.AlphaGradientPanel2.Dock = System.Windows.Forms.DockStyle.Fill
		Me.AlphaGradientPanel2.Gradient = true
		Me.AlphaGradientPanel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel2.GradientOffset = 1!
		Me.AlphaGradientPanel2.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel2.Grayscale = false
		Me.AlphaGradientPanel2.Image = Nothing
		Me.AlphaGradientPanel2.ImageAlpha = 75
		Me.AlphaGradientPanel2.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel2.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel2.Location = New System.Drawing.Point(0, 0)
		Me.AlphaGradientPanel2.Name = "AlphaGradientPanel2"
		Me.AlphaGradientPanel2.Rounded = true
		Me.AlphaGradientPanel2.Size = New System.Drawing.Size(565, 397)
		Me.AlphaGradientPanel2.TabIndex = 29
		'
		'HgiGroup2
		'
		Me.HgiGroup2.Controls.Add(Me.RgrTipoImp)
		Me.HgiGroup2.Controls.Add(Me.HgiArcImportar)
		Me.HgiGroup2.Controls.Add(Me.CmdImportar)
		Me.HgiGroup2.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiGroup2.Location = New System.Drawing.Point(3, 10)
		Me.HgiGroup2.Name = "HgiGroup2"
		Me.HgiGroup2.P_Edicion = -1
		Me.HgiGroup2.Size = New System.Drawing.Size(526, 108)
		Me.HgiGroup2.TabIndex = 96
		Me.HgiGroup2.TabStop = false
		'
		'RgrTipoImp
		'
		Me.RgrTipoImp.DeshabilitaM = true
		Me.RgrTipoImp.EditValue = CType(0,Short)
		Me.RgrTipoImp.Location = New System.Drawing.Point(6, 40)
		Me.RgrTipoImp.Name = "RgrTipoImp"
		Me.RgrTipoImp.P_Edicion = -1
		Me.RgrTipoImp.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgrTipoImp.Properties.Appearance.Options.UseBackColor = true
		Me.RgrTipoImp.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1,Short), "Causaciones"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2,Short), "Documentos Formato Nuevo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(3,Short), "Documentos Formato Anterior")})
		Me.RgrTipoImp.Size = New System.Drawing.Size(372, 62)
		Me.RgrTipoImp.TabIndex = 14
		'
		'HgiArcImportar
		'
		Me.HgiArcImportar.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma ("& _ 
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
		Me.HgiArcImportar.EsCopia = false
		Me.HgiArcImportar.Location = New System.Drawing.Point(6, 12)
		Me.HgiArcImportar.Name = "HgiArcImportar"
		Me.HgiArcImportar.Size = New System.Drawing.Size(370, 20)
		Me.HgiArcImportar.TabIndex = 13
		Me.HgiArcImportar.TipoDialogo = CType(0,Byte)
		Me.HgiArcImportar.Titulo = "Archivo"
		'
		'CmdImportar
		'
		Me.CmdImportar.DeshabilitaM = true
		Me.CmdImportar.Location = New System.Drawing.Point(462, 61)
		Me.CmdImportar.Name = "CmdImportar"
		Me.CmdImportar.Oculta = false
		Me.CmdImportar.P_Edicion = -1
		Me.CmdImportar.Size = New System.Drawing.Size(56, 23)
		Me.CmdImportar.TabIndex = 12
		Me.CmdImportar.Text = "Importar"
		'
		'Exportar
		'
		Me.Exportar.Controls.Add(Me.AlphaGradientPanel3)
		Me.Exportar.Name = "Exportar"
		Me.Exportar.Size = New System.Drawing.Size(565, 397)
		Me.Exportar.Tag = "1"
		Me.Exportar.Text = "Exportar"
		'
		'AlphaGradientPanel3
		'
		Me.AlphaGradientPanel3.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel3.Border = true
		Me.AlphaGradientPanel3.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel3.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel3.Controls.Add(Me.ChkSegundaFecha)
		Me.AlphaGradientPanel3.Controls.Add(Me.RgrTipo)
		Me.AlphaGradientPanel3.Controls.Add(Me.TxtDocumento)
		Me.AlphaGradientPanel3.Controls.Add(Me.ArcArchivo)
		Me.AlphaGradientPanel3.Controls.Add(Me.HgiLabel1)
		Me.AlphaGradientPanel3.Controls.Add(Me.TblTransaccion)
		Me.AlphaGradientPanel3.Controls.Add(Me.ChkEditar)
		Me.AlphaGradientPanel3.Controls.Add(Me.TblTercero)
		Me.AlphaGradientPanel3.Controls.Add(Me.Intervalo)
		Me.AlphaGradientPanel3.Controls.Add(Me.Generar)
		Me.AlphaGradientPanel3.CornerRadius = 20
		Me.AlphaGradientPanel3.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.AlphaGradientPanel3.Dock = System.Windows.Forms.DockStyle.Fill
		Me.AlphaGradientPanel3.Gradient = true
		Me.AlphaGradientPanel3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel3.GradientOffset = 1!
		Me.AlphaGradientPanel3.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel3.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel3.Grayscale = false
		Me.AlphaGradientPanel3.Image = Nothing
		Me.AlphaGradientPanel3.ImageAlpha = 75
		Me.AlphaGradientPanel3.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel3.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel3.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel3.Location = New System.Drawing.Point(0, 0)
		Me.AlphaGradientPanel3.Name = "AlphaGradientPanel3"
		Me.AlphaGradientPanel3.Rounded = true
		Me.AlphaGradientPanel3.Size = New System.Drawing.Size(565, 397)
		Me.AlphaGradientPanel3.TabIndex = 29
		'
		'ChkSegundaFecha
		'
		Me.ChkSegundaFecha.DeshabilitaM = true
		Me.ChkSegundaFecha.Location = New System.Drawing.Point(277, 9)
		Me.ChkSegundaFecha.Name = "ChkSegundaFecha"
		Me.ChkSegundaFecha.P_Edicion = 1
		Me.ChkSegundaFecha.Properties.AutoHeight = false
		Me.ChkSegundaFecha.Properties.AutoWidth = true
		Me.ChkSegundaFecha.Properties.Caption = "Segunda Fecha"
		Me.ChkSegundaFecha.Size = New System.Drawing.Size(96, 19)
		ToolTipItem1.Text = "Envia Valores adicionales al archivo plano"
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkSegundaFecha.SuperTip = SuperToolTip1
		Me.ChkSegundaFecha.TabIndex = 9
		Me.ChkSegundaFecha.Visible = false
		'
		'RgrTipo
		'
		Me.RgrTipo.DeshabilitaM = true
		Me.RgrTipo.EditValue = CType(0,Short)
		Me.RgrTipo.Location = New System.Drawing.Point(9, 11)
		Me.RgrTipo.Name = "RgrTipo"
		Me.RgrTipo.P_Edicion = 1
		Me.RgrTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgrTipo.Properties.Appearance.Options.UseBackColor = true
		Me.RgrTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0,Short), "Expecon"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1,Short), "Etiquetas"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2,Short), "Entidad Recaudadora"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(3,Short), "PSE")})
		Me.RgrTipo.Size = New System.Drawing.Size(263, 57)
		Me.RgrTipo.TabIndex = 1
		'
		'TxtDocumento
		'
		Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDocumento.EditValue = "*"
		Me.TxtDocumento.EnterMoveNextControl = true
		Me.TxtDocumento.Location = New System.Drawing.Point(82, 137)
		Me.TxtDocumento.Name = "TxtDocumento"
		Me.TxtDocumento.P_Defecto = CType(0,Byte)
		Me.TxtDocumento.P_Edicion = 1
		Me.TxtDocumento.P_HgiNavegar = Nothing
		Me.TxtDocumento.P_Muestra = true
		Me.TxtDocumento.P_Tabla = ""
		Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDocumento.Size = New System.Drawing.Size(69, 20)
		Me.TxtDocumento.TabIndex = 5
		Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'ArcArchivo
		'
		Me.ArcArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma ("& _ 
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
		Me.ArcArchivo.EsCopia = false
		Me.ArcArchivo.Location = New System.Drawing.Point(9, 74)
		Me.ArcArchivo.Name = "ArcArchivo"
		Me.ArcArchivo.Size = New System.Drawing.Size(370, 20)
		Me.ArcArchivo.TabIndex = 1
		Me.ArcArchivo.TipoDialogo = CType(1,Byte)
		Me.ArcArchivo.Titulo = "Archivo"
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(11, 144)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(54, 13)
		Me.HgiLabel1.TabIndex = 4
		Me.HgiLabel1.Text = "Documento"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblTransaccion
		'
		Me.TblTransaccion._EsConsulta = true
		Me.TblTransaccion._EsGrid = false
		Me.TblTransaccion._EsPersonaliza = false
		Me.TblTransaccion._EsTactil = false
		Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
		Me.TblTransaccion.CampoClave1 = Nothing
		Me.TblTransaccion.CampoDes = Nothing
		Me.TblTransaccion.Location = New System.Drawing.Point(10, 95)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = 1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = false
		Me.TblTransaccion.Size = New System.Drawing.Size(366, 20)
		Me.TblTransaccion.TabIndex = 2
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "Transacción"
		'
		'ChkEditar
		'
		Me.ChkEditar.DeshabilitaM = true
		Me.ChkEditar.Location = New System.Drawing.Point(182, 181)
		Me.ChkEditar.Name = "ChkEditar"
		Me.ChkEditar.P_Edicion = 1
		Me.ChkEditar.Properties.AutoHeight = false
		Me.ChkEditar.Properties.AutoWidth = true
		Me.ChkEditar.Properties.Caption = "Editar Archivo"
		Me.ChkEditar.Size = New System.Drawing.Size(89, 19)
		Me.ChkEditar.TabIndex = 7
		'
		'TblTercero
		'
		Me.TblTercero._EsConsulta = true
		Me.TblTercero._EsGrid = false
		Me.TblTercero._EsPersonaliza = false
		Me.TblTercero._EsTactil = false
		Me.TblTercero.BackColor = System.Drawing.Color.Transparent
		Me.TblTercero.CampoClave1 = Nothing
		Me.TblTercero.CampoDes = Nothing
		Me.TblTercero.Location = New System.Drawing.Point(10, 116)
		Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTercero.Name = "TblTercero"
		Me.TblTercero.P_Edicion = 1
		Me.TblTercero.P_STT = Nothing
		Me.TblTercero.P_Tooltip = Nothing
		Me.TblTercero.PReadOnly = false
		Me.TblTercero.Size = New System.Drawing.Size(366, 20)
		Me.TblTercero.TabIndex = 3
		Me.TblTercero.Tabla = "TblTerceros"
		Me.TblTercero.titulo = "Tercero"
		'
		'Intervalo
		'
		Me.Intervalo.Location = New System.Drawing.Point(14, 173)
		Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
		Me.Intervalo.MuestraHora = false
		Me.Intervalo.Name = "Intervalo"
		Me.Intervalo.Size = New System.Drawing.Size(178, 85)
		Me.Intervalo.TabIndex = 6
		'
		'Timer1
		'
		Me.Timer1.Enabled = true
		Me.Timer1.Interval = 60000
		'
		'FrmExportarMvto
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(577, 460)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmExportarMvto"
		Me.Text = "Interfaz  Movimiento"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.PanelPpal.ResumeLayout(false)
		CType(Me.XtraTabControl1,System.ComponentModel.ISupportInitialize).EndInit
		Me.XtraTabControl1.ResumeLayout(false)
		Me.Importar.ResumeLayout(false)
		Me.AlphaGradientPanel2.ResumeLayout(false)
		Me.HgiGroup2.ResumeLayout(false)
		CType(Me.RgrTipoImp.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.Exportar.ResumeLayout(false)
		Me.AlphaGradientPanel3.ResumeLayout(false)
		Me.AlphaGradientPanel3.PerformLayout
		CType(Me.ChkSegundaFecha.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.RgrTipo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtDocumento.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkEditar.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
	Friend WithEvents Generar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents RgrTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Friend WithEvents ChkEditar As FworkHgi.HgiCheck
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Importar As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents Exportar As DevExpress.XtraTab.XtraTabPage
    Public WithEvents AlphaGradientPanel3 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents CmdImportar As FworkHgi.HgiBoton
    Friend WithEvents HgiArcImportar As FworkHgi.HgiArchivo
    Friend WithEvents RgrTipoImp As FworkHgi.HgiRadioGrupo
    Friend WithEvents ChkSegundaFecha As FworkHgi.HgiCheck
	Friend WithEvents Timer1 As Timer
End Class
