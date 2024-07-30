<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUMMGeneracion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUMMGeneracion))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.ChkTercero2 = New DevExpress.XtraEditors.CheckEdit()
        Me.CmdFinalizar = New FworkHgi.HgiBoton()
        Me.CmdParticipacion = New FworkHgi.HgiBoton()
        Me.DgrDetalle1 = New FworkHgi.HgiGrid()
        Me.UrlResolucion = New FworkHgi.HgiUrl()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.TxtArchivo = New FworkHgi.HgiText()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.TxtVersion = New FworkHgi.HgiText()
        Me.CboConcepto = New FworkHgi.HgiCombo()
        Me.CmdArchivo = New FworkHgi.HgiBoton()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtEnvio = New FworkHgi.HgiText()
        Me.RgSalida = New FworkHgi.HgiRadioGrupo()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.CmdValidar = New FworkHgi.HgiBoton()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.TblFormato = New FworkHgi.HgiComboTabla()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkTercero2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.TxtArchivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVersion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboConcepto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEnvio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgSalida.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 5)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(907, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.ChkTercero2)
        Me.PanelPpal.Controls.Add(Me.CmdFinalizar)
        Me.PanelPpal.Controls.Add(Me.CmdParticipacion)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle1)
        Me.PanelPpal.Controls.Add(Me.UrlResolucion)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.CmdValidar)
        Me.PanelPpal.Controls.Add(Me.CmdConsulta)
        Me.PanelPpal.Controls.Add(Me.HgiLabel6)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.DatFechaF)
        Me.PanelPpal.Controls.Add(Me.DatFechaI)
        Me.PanelPpal.Controls.Add(Me.TblFormato)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 43)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(907, 420)
        Me.PanelPpal.TabIndex = 1
        '
        'ChkTercero2
        '
        Me.ChkTercero2.Location = New System.Drawing.Point(518, 4)
        Me.ChkTercero2.Name = "ChkTercero2"
        Me.ChkTercero2.Properties.Caption = "Tercero 2"
        Me.ChkTercero2.Size = New System.Drawing.Size(73, 19)
        Me.ChkTercero2.TabIndex = 41
        Me.ChkTercero2.Visible = False
        '
        'CmdFinalizar
        '
        Me.CmdFinalizar.DeshabilitaM = True
        Me.CmdFinalizar.Location = New System.Drawing.Point(379, 29)
        Me.CmdFinalizar.Name = "CmdFinalizar"
        Me.CmdFinalizar.Oculta = False
        Me.CmdFinalizar.P_Edicion = 1
        Me.CmdFinalizar.Size = New System.Drawing.Size(53, 20)
        Me.CmdFinalizar.TabIndex = 40
        Me.CmdFinalizar.Text = "Finalizar"
        '
        'CmdParticipacion
        '
        Me.CmdParticipacion.DeshabilitaM = True
        Me.CmdParticipacion.Location = New System.Drawing.Point(452, 29)
        Me.CmdParticipacion.Name = "CmdParticipacion"
        Me.CmdParticipacion.Oculta = False
        Me.CmdParticipacion.P_Edicion = 1
        Me.CmdParticipacion.Size = New System.Drawing.Size(67, 20)
        Me.CmdParticipacion.TabIndex = 39
        Me.CmdParticipacion.Text = "Participacion"
        '
        'DgrDetalle1
        '
        Me.DgrDetalle1.Adicionar = True
        Me.DgrDetalle1.AutoGuardar = False
        Me.DgrDetalle1.CamposAnt = True
        Me.DgrDetalle1.Defecto = True
        Me.DgrDetalle1.DesactivarEvento = False
        Me.DgrDetalle1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle1.Location = New System.Drawing.Point(14, 73)
        Me.DgrDetalle1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle1.MuestraGrupo = False
        Me.DgrDetalle1.MuestraTitulo = False
        Me.DgrDetalle1.Name = "DgrDetalle1"
        Me.DgrDetalle1.P_Edicion = 1
        Me.DgrDetalle1.Size = New System.Drawing.Size(550, 186)
        Me.DgrDetalle1.SoloLectura = False
        Me.DgrDetalle1.SoloLecturaW = False
        Me.DgrDetalle1.TabIndex = 38
        Me.DgrDetalle1.TeclaMaestro = False
        Me.DgrDetalle1.Titulo = Nothing
        Me.DgrDetalle1.ValidaCeros = True
        '
        'UrlResolucion
        '
        Me.UrlResolucion.Direccion = "http://www.dian.gov.co/dian/13Normatividad.nsf/fa3eae82f6154e4a05256f88006679fd/6" &
    "d956c3ef93d41bc05257c3e00763a8f?OpenDocument"
        Me.UrlResolucion.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UrlResolucion.ForeColor = System.Drawing.Color.Black
        Me.UrlResolucion.Location = New System.Drawing.Point(15, 56)
        Me.UrlResolucion.Name = "UrlResolucion"
        Me.UrlResolucion.Size = New System.Drawing.Size(428, 13)
        Me.UrlResolucion.TabIndex = 37
        Me.UrlResolucion.Text = "Actualizado Segun Resolucion 000045 de Agosto 22 de 2018"
        Me.UrlResolucion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.TxtArchivo)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel5)
        Me.HgiGroup1.Controls.Add(Me.TxtVersion)
        Me.HgiGroup1.Controls.Add(Me.CboConcepto)
        Me.HgiGroup1.Controls.Add(Me.CmdArchivo)
        Me.HgiGroup1.Controls.Add(Me.CmdGenerar)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel2)
        Me.HgiGroup1.Controls.Add(Me.TxtEnvio)
        Me.HgiGroup1.Controls.Add(Me.RgSalida)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel3)
        Me.HgiGroup1.Location = New System.Drawing.Point(14, 346)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(593, 69)
        Me.HgiGroup1.TabIndex = 36
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Generación del Archivo"
        '
        'TxtArchivo
        '
        Me.TxtArchivo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtArchivo.EnterMoveNextControl = True
        Me.TxtArchivo.Location = New System.Drawing.Point(86, 16)
        Me.TxtArchivo.Name = "TxtArchivo"
        Me.TxtArchivo.P_Defecto = CType(0, Byte)
        Me.TxtArchivo.P_Edicion = 1
        Me.TxtArchivo.P_HgiNavegar = Nothing
        Me.TxtArchivo.P_Muestra = False
        Me.TxtArchivo.P_Tabla = ""
        Me.TxtArchivo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtArchivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtArchivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtArchivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtArchivo.Size = New System.Drawing.Size(332, 20)
        Me.TxtArchivo.TabIndex = 23
        Me.TxtArchivo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(9, 16)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(36, 13)
        Me.HgiLabel5.TabIndex = 24
        Me.HgiLabel5.Text = "Archivo"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVersion
        '
        Me.TxtVersion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVersion.EnterMoveNextControl = True
        Me.TxtVersion.Location = New System.Drawing.Point(237, 39)
        Me.TxtVersion.Name = "TxtVersion"
        Me.TxtVersion.P_Defecto = CType(0, Byte)
        Me.TxtVersion.P_Edicion = 1
        Me.TxtVersion.P_HgiNavegar = Nothing
        Me.TxtVersion.P_Muestra = False
        Me.TxtVersion.P_Tabla = ""
        Me.TxtVersion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVersion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtVersion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVersion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtVersion.Size = New System.Drawing.Size(31, 20)
        Me.TxtVersion.TabIndex = 19
        Me.TxtVersion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CboConcepto
        '
        Me.CboConcepto.EditValue = "Inserción"
        Me.CboConcepto.EnterMoveNextControl = True
        Me.CboConcepto.Location = New System.Drawing.Point(86, 39)
        Me.CboConcepto.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboConcepto.Name = "CboConcepto"
        Me.CboConcepto.P_Defecto = CType(0, Byte)
        Me.CboConcepto.P_Edicion = 1
        Me.CboConcepto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboConcepto.Properties.Appearance.Options.UseFont = True
        Me.CboConcepto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboConcepto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboConcepto.Properties.Items.AddRange(New Object() {"Inserción", "Reemplazo"})
        Me.CboConcepto.Size = New System.Drawing.Size(78, 20)
        Me.CboConcepto.TabIndex = 17
        Me.CboConcepto.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CmdArchivo
        '
        Me.CmdArchivo.DeshabilitaM = True
        Me.CmdArchivo.Location = New System.Drawing.Point(424, 16)
        Me.CmdArchivo.Name = "CmdArchivo"
        Me.CmdArchivo.Oculta = False
        Me.CmdArchivo.P_Edicion = 1
        Me.CmdArchivo.Size = New System.Drawing.Size(26, 17)
        Me.CmdArchivo.TabIndex = 30
        Me.CmdArchivo.Text = "..."
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(524, 39)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = 1
        Me.CmdGenerar.Size = New System.Drawing.Size(53, 20)
        Me.CmdGenerar.TabIndex = 31
        Me.CmdGenerar.Text = "Generar"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(9, 36)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(46, 13)
        Me.HgiLabel1.TabIndex = 18
        Me.HgiLabel1.Text = "Concepto"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(193, 43)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(35, 13)
        Me.HgiLabel2.TabIndex = 20
        Me.HgiLabel2.Text = "Versión"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtEnvio
        '
        Me.TxtEnvio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEnvio.EnterMoveNextControl = True
        Me.TxtEnvio.Location = New System.Drawing.Point(322, 39)
        Me.TxtEnvio.Name = "TxtEnvio"
        Me.TxtEnvio.P_Defecto = CType(0, Byte)
        Me.TxtEnvio.P_Edicion = 1
        Me.TxtEnvio.P_HgiNavegar = Nothing
        Me.TxtEnvio.P_Muestra = False
        Me.TxtEnvio.P_Tabla = ""
        Me.TxtEnvio.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEnvio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEnvio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEnvio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEnvio.Size = New System.Drawing.Size(31, 20)
        Me.TxtEnvio.TabIndex = 21
        Me.TxtEnvio.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'RgSalida
        '
        Me.RgSalida.DeshabilitaM = True
        Me.RgSalida.EditValue = 2
        Me.RgSalida.Location = New System.Drawing.Point(459, 16)
        Me.RgSalida.Name = "RgSalida"
        Me.RgSalida.P_Edicion = 1
        Me.RgSalida.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgSalida.Properties.Appearance.Options.UseBackColor = True
        Me.RgSalida.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Xml"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Excel")})
        Me.RgSalida.Size = New System.Drawing.Size(59, 42)
        Me.RgSalida.TabIndex = 29
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(288, 43)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(26, 13)
        Me.HgiLabel3.TabIndex = 22
        Me.HgiLabel3.Text = "Envío"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdValidar
        '
        Me.CmdValidar.DeshabilitaM = True
        Me.CmdValidar.Location = New System.Drawing.Point(320, 29)
        Me.CmdValidar.Name = "CmdValidar"
        Me.CmdValidar.Oculta = False
        Me.CmdValidar.P_Edicion = 1
        Me.CmdValidar.Size = New System.Drawing.Size(53, 20)
        Me.CmdValidar.TabIndex = 34
        Me.CmdValidar.Text = "Validar"
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.Location = New System.Drawing.Point(452, 3)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = 1
        Me.CmdConsulta.Size = New System.Drawing.Size(53, 20)
        Me.CmdConsulta.TabIndex = 33
        Me.CmdConsulta.Text = "Cargar"
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(167, 29)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel6.TabIndex = 28
        Me.HgiLabel6.Text = "Fecha Final"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(11, 29)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel4.TabIndex = 27
        Me.HgiLabel4.Text = "Fecha Inicial"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(239, 25)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0, Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(75, 20)
        Me.DatFechaF.TabIndex = 26
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(83, 25)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(75, 20)
        Me.DatFechaI.TabIndex = 25
        '
        'TblFormato
        '
        Me.TblFormato._EsConsulta = False
        Me.TblFormato._EsGrid = False
        Me.TblFormato._EsPersonaliza = False
        Me.TblFormato._EsTactil = False
        Me.TblFormato.BackColor = System.Drawing.Color.Transparent
        Me.TblFormato.CampoClave1 = Nothing
        Me.TblFormato.CampoDes = Nothing
        Me.TblFormato.Location = New System.Drawing.Point(14, 3)
        Me.TblFormato.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFormato.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFormato.Name = "TblFormato"
        Me.TblFormato.P_Edicion = 1
        Me.TblFormato.P_STT = Nothing
        Me.TblFormato.P_Tooltip = Nothing
        Me.TblFormato.PReadOnly = False
        Me.TblFormato.Size = New System.Drawing.Size(432, 20)
        Me.TblFormato.TabIndex = 0
        Me.TblFormato.Tabla = "TblMMFormatos"
        Me.TblFormato.titulo = "Formato"
        '
        'FrmUMMGeneracion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(931, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUMMGeneracion"
        Me.Text = "Generación Medios Magnéticos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.ChkTercero2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.TxtArchivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVersion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboConcepto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEnvio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgSalida.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblFormato As FworkHgi.HgiComboTabla
    Friend WithEvents CboConcepto As FworkHgi.HgiCombo
    Friend WithEvents RgSalida As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents TxtArchivo As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TxtEnvio As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtVersion As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents CmdArchivo As FworkHgi.HgiBoton
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents CmdValidar As FworkHgi.HgiBoton
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents UrlResolucion As FworkHgi.HgiUrl
    Friend WithEvents DgrDetalle1 As FworkHgi.HgiGrid
	Friend WithEvents CmdParticipacion As FworkHgi.HgiBoton
	Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents ChkTercero2 As DevExpress.XtraEditors.CheckEdit
End Class
