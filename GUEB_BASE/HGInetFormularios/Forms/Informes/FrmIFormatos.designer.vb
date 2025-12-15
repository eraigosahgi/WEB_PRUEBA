<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIFormatos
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIFormatos))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.GrFiltrosInmueble = New System.Windows.Forms.GroupBox()
		Me.GrFiltrosDocumento = New System.Windows.Forms.GroupBox()
		Me.GrFiltrosMaestro = New System.Windows.Forms.GroupBox()
		Me.ChkFiltrosInmueble = New FworkHgi.HgiCheck()
		Me.ChkDelegado = New FworkHgi.HgiCheck()
		Me.ChkAdministrador = New FworkHgi.HgiCheck()
		Me.ChkArrendatario = New FworkHgi.HgiCheck()
		Me.ChkPropietarioPpal = New FworkHgi.HgiCheck()
		Me.ChkPropietario = New FworkHgi.HgiCheck()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TblInmueble = New FworkHgi.HgiComboTabla()
		Me.ChkFiltrosDocumento = New FworkHgi.HgiCheck()
		Me.LblTxtDocF1 = New FworkHgi.HgiLblTxt()
		Me.LblTxtDocI1 = New FworkHgi.HgiLblTxt()
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.ChkFiltrosMaestro = New FworkHgi.HgiCheck()
		Me.LblLote = New FworkHgi.HgiLabel()
		Me.CboLote = New FworkHgi.HgiCombo()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.RgrEstado = New FworkHgi.HgiRadioGrupo()
		Me.TblMaestro2 = New FworkHgi.HgiComboTabla()
		Me.TblMaestro1 = New FworkHgi.HgiComboTabla()
		Me.CboFormato = New FworkHgi.HgiCombo()
		Me.RgrTipoInforme = New FworkHgi.HgiRadioGrupo()
		Me.TblTabla = New FworkHgi.HgiComboTabla()
		Me.CmdImprimir = New FworkHgi.HgiBoton()
		Me.HgiLabel43 = New FworkHgi.HgiLabel()
		Me.TimerDigitacion = New System.Windows.Forms.Timer()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		Me.GrFiltrosInmueble.SuspendLayout()
		Me.GrFiltrosDocumento.SuspendLayout()
		Me.GrFiltrosMaestro.SuspendLayout()
		CType(Me.ChkFiltrosInmueble.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkDelegado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkAdministrador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkArrendatario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkPropietarioPpal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkPropietario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltrosDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkFiltrosMaestro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboLote.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.RgrTipoInforme.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(640, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.ChkFiltrosInmueble)
		Me.PanelPpal.Controls.Add(Me.GrFiltrosInmueble)
		Me.PanelPpal.Controls.Add(Me.ChkFiltrosDocumento)
		Me.PanelPpal.Controls.Add(Me.GrFiltrosDocumento)
		Me.PanelPpal.Controls.Add(Me.ChkFiltrosMaestro)
		Me.PanelPpal.Controls.Add(Me.GrFiltrosMaestro)
		Me.PanelPpal.Controls.Add(Me.CboFormato)
		Me.PanelPpal.Controls.Add(Me.RgrTipoInforme)
		Me.PanelPpal.Controls.Add(Me.TblTabla)
		Me.PanelPpal.Controls.Add(Me.CmdImprimir)
		Me.PanelPpal.Controls.Add(Me.HgiLabel43)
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
		Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(640, 425)
		Me.PanelPpal.TabIndex = 1
		'
		'GrFiltrosInmueble
		'
		Me.GrFiltrosInmueble.Controls.Add(Me.ChkDelegado)
		Me.GrFiltrosInmueble.Controls.Add(Me.ChkAdministrador)
		Me.GrFiltrosInmueble.Controls.Add(Me.ChkArrendatario)
		Me.GrFiltrosInmueble.Controls.Add(Me.ChkPropietarioPpal)
		Me.GrFiltrosInmueble.Controls.Add(Me.ChkPropietario)
		Me.GrFiltrosInmueble.Controls.Add(Me.HgiLabel3)
		Me.GrFiltrosInmueble.Controls.Add(Me.TblInmueble)
		Me.GrFiltrosInmueble.Enabled = False
		Me.GrFiltrosInmueble.Location = New System.Drawing.Point(19, 302)
		Me.GrFiltrosInmueble.Name = "GrFiltrosInmueble"
		Me.GrFiltrosInmueble.Size = New System.Drawing.Size(507, 92)
		Me.GrFiltrosInmueble.TabIndex = 9
		Me.GrFiltrosInmueble.TabStop = False
		'
		'GrFiltrosDocumento
		'
		Me.GrFiltrosDocumento.Controls.Add(Me.LblTxtDocF1)
		Me.GrFiltrosDocumento.Controls.Add(Me.LblTxtDocI1)
		Me.GrFiltrosDocumento.Controls.Add(Me.TblTransaccion)
		Me.GrFiltrosDocumento.Enabled = False
		Me.GrFiltrosDocumento.Location = New System.Drawing.Point(19, 195)
		Me.GrFiltrosDocumento.Name = "GrFiltrosDocumento"
		Me.GrFiltrosDocumento.Size = New System.Drawing.Size(507, 92)
		Me.GrFiltrosDocumento.TabIndex = 7
		Me.GrFiltrosDocumento.TabStop = False
		'
		'GrFiltrosMaestro
		'
		Me.GrFiltrosMaestro.Controls.Add(Me.LblLote)
		Me.GrFiltrosMaestro.Controls.Add(Me.CboLote)
		Me.GrFiltrosMaestro.Controls.Add(Me.HgiLabel1)
		Me.GrFiltrosMaestro.Controls.Add(Me.RgrEstado)
		Me.GrFiltrosMaestro.Controls.Add(Me.TblMaestro2)
		Me.GrFiltrosMaestro.Controls.Add(Me.TblMaestro1)
		Me.GrFiltrosMaestro.Enabled = False
		Me.GrFiltrosMaestro.Location = New System.Drawing.Point(19, 89)
		Me.GrFiltrosMaestro.Name = "GrFiltrosMaestro"
		Me.GrFiltrosMaestro.Size = New System.Drawing.Size(507, 92)
		Me.GrFiltrosMaestro.TabIndex = 5
		Me.GrFiltrosMaestro.TabStop = False
		'
		'ChkFiltrosInmueble
		'
		Me.ChkFiltrosInmueble.DeshabilitaM = True
		Me.ChkFiltrosInmueble.Location = New System.Drawing.Point(17, 291)
		Me.ChkFiltrosInmueble.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosInmueble.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosInmueble.Name = "ChkFiltrosInmueble"
		Me.ChkFiltrosInmueble.P_Edicion = 1
		Me.ChkFiltrosInmueble.Properties.AutoHeight = False
		Me.ChkFiltrosInmueble.Properties.AutoWidth = True
		Me.ChkFiltrosInmueble.Properties.Caption = "Filtros Inmueble"
		Me.ChkFiltrosInmueble.Size = New System.Drawing.Size(98, 15)
		Me.ChkFiltrosInmueble.TabIndex = 8
		'
		'ChkDelegado
		'
		Me.ChkDelegado.DeshabilitaM = True
		Me.ChkDelegado.Location = New System.Drawing.Point(347, 39)
		Me.ChkDelegado.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkDelegado.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkDelegado.Name = "ChkDelegado"
		Me.ChkDelegado.P_Edicion = 1
		Me.ChkDelegado.Properties.AutoHeight = False
		Me.ChkDelegado.Properties.AutoWidth = True
		Me.ChkDelegado.Properties.Caption = "Delegado"
		Me.ChkDelegado.Size = New System.Drawing.Size(67, 15)
		Me.ChkDelegado.TabIndex = 6
		'
		'ChkAdministrador
		'
		Me.ChkAdministrador.DeshabilitaM = True
		Me.ChkAdministrador.Location = New System.Drawing.Point(252, 39)
		Me.ChkAdministrador.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkAdministrador.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkAdministrador.Name = "ChkAdministrador"
		Me.ChkAdministrador.P_Edicion = 1
		Me.ChkAdministrador.Properties.AutoHeight = False
		Me.ChkAdministrador.Properties.AutoWidth = True
		Me.ChkAdministrador.Properties.Caption = "Administrador"
		Me.ChkAdministrador.Size = New System.Drawing.Size(88, 15)
		Me.ChkAdministrador.TabIndex = 5
		'
		'ChkArrendatario
		'
		Me.ChkArrendatario.DeshabilitaM = True
		Me.ChkArrendatario.Location = New System.Drawing.Point(162, 39)
		Me.ChkArrendatario.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkArrendatario.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkArrendatario.Name = "ChkArrendatario"
		Me.ChkArrendatario.P_Edicion = 1
		Me.ChkArrendatario.Properties.AutoHeight = False
		Me.ChkArrendatario.Properties.AutoWidth = True
		Me.ChkArrendatario.Properties.Caption = "Arrendatario"
		Me.ChkArrendatario.Size = New System.Drawing.Size(83, 15)
		Me.ChkArrendatario.TabIndex = 4
		'
		'ChkPropietarioPpal
		'
		Me.ChkPropietarioPpal.DeshabilitaM = True
		Me.ChkPropietarioPpal.Location = New System.Drawing.Point(78, 54)
		Me.ChkPropietarioPpal.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkPropietarioPpal.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkPropietarioPpal.Name = "ChkPropietarioPpal"
		Me.ChkPropietarioPpal.P_Edicion = 1
		Me.ChkPropietarioPpal.Properties.AutoHeight = False
		Me.ChkPropietarioPpal.Properties.AutoWidth = True
		Me.ChkPropietarioPpal.Properties.Caption = "Propietario Ppal"
		Me.ChkPropietarioPpal.Size = New System.Drawing.Size(97, 15)
		Me.ChkPropietarioPpal.TabIndex = 3
		'
		'ChkPropietario
		'
		Me.ChkPropietario.DeshabilitaM = True
		Me.ChkPropietario.Location = New System.Drawing.Point(78, 39)
		Me.ChkPropietario.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkPropietario.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkPropietario.Name = "ChkPropietario"
		Me.ChkPropietario.P_Edicion = 1
		Me.ChkPropietario.Properties.AutoHeight = False
		Me.ChkPropietario.Properties.AutoWidth = True
		Me.ChkPropietario.Properties.Caption = "Propietarios"
		Me.ChkPropietario.Size = New System.Drawing.Size(79, 15)
		Me.ChkPropietario.TabIndex = 2
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(7, 42)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(15, 13)
		Me.HgiLabel3.TabIndex = 1
		Me.HgiLabel3.Text = "Rol"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblInmueble
		'
		Me.TblInmueble._EsConsulta = True
		Me.TblInmueble._EsGrid = False
		Me.TblInmueble._EsPersonaliza = False
		Me.TblInmueble._EsTactil = False
		Me.TblInmueble.BackColor = System.Drawing.Color.Transparent
		Me.TblInmueble.CampoClave1 = Nothing
		Me.TblInmueble.CampoDes = Nothing
		Me.TblInmueble.Location = New System.Drawing.Point(7, 13)
		Me.TblInmueble.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblInmueble.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblInmueble.Name = "TblInmueble"
		Me.TblInmueble.P_Edicion = 1
		Me.TblInmueble.P_STT = Nothing
		Me.TblInmueble.P_Tooltip = Nothing
		Me.TblInmueble.PReadOnly = False
		Me.TblInmueble.Size = New System.Drawing.Size(314, 20)
		Me.TblInmueble.TabIndex = 0
		Me.TblInmueble.Tabla = "TblLocales"
		Me.TblInmueble.titulo = "Inmueble"
		'
		'ChkFiltrosDocumento
		'
		Me.ChkFiltrosDocumento.DeshabilitaM = True
		Me.ChkFiltrosDocumento.Location = New System.Drawing.Point(17, 184)
		Me.ChkFiltrosDocumento.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosDocumento.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosDocumento.Name = "ChkFiltrosDocumento"
		Me.ChkFiltrosDocumento.P_Edicion = 1
		Me.ChkFiltrosDocumento.Properties.AutoHeight = False
		Me.ChkFiltrosDocumento.Properties.AutoWidth = True
		Me.ChkFiltrosDocumento.Properties.Caption = "Filtros Documento"
		Me.ChkFiltrosDocumento.Size = New System.Drawing.Size(108, 15)
		Me.ChkFiltrosDocumento.TabIndex = 6
		'
		'LblTxtDocF1
		'
		Me.LblTxtDocF1.BackColor = System.Drawing.Color.Transparent
		Me.LblTxtDocF1.Location = New System.Drawing.Point(164, 35)
		Me.LblTxtDocF1.Name = "LblTxtDocF1"
		Me.LblTxtDocF1.P_Defecto = CType(0, Byte)
		Me.LblTxtDocF1.Size = New System.Drawing.Size(150, 29)
		Me.LblTxtDocF1.TabIndex = 2
		Me.LblTxtDocF1.titulo = "Doc Final"
		'
		'LblTxtDocI1
		'
		Me.LblTxtDocI1.BackColor = System.Drawing.Color.Transparent
		Me.LblTxtDocI1.Location = New System.Drawing.Point(7, 35)
		Me.LblTxtDocI1.Name = "LblTxtDocI1"
		Me.LblTxtDocI1.P_Defecto = CType(0, Byte)
		Me.LblTxtDocI1.Size = New System.Drawing.Size(150, 29)
		Me.LblTxtDocI1.TabIndex = 1
		Me.LblTxtDocI1.titulo = "Doc Inicial"
		'
		'TblTransaccion
		'
		Me.TblTransaccion._EsConsulta = True
		Me.TblTransaccion._EsGrid = False
		Me.TblTransaccion._EsPersonaliza = False
		Me.TblTransaccion._EsTactil = False
		Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
		Me.TblTransaccion.CampoClave1 = Nothing
		Me.TblTransaccion.CampoDes = Nothing
		Me.TblTransaccion.Location = New System.Drawing.Point(7, 13)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = 1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = False
		Me.TblTransaccion.Size = New System.Drawing.Size(331, 20)
		Me.TblTransaccion.TabIndex = 0
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "Transaccion"
		'
		'ChkFiltrosMaestro
		'
		Me.ChkFiltrosMaestro.DeshabilitaM = True
		Me.ChkFiltrosMaestro.Location = New System.Drawing.Point(17, 78)
		Me.ChkFiltrosMaestro.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosMaestro.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkFiltrosMaestro.Name = "ChkFiltrosMaestro"
		Me.ChkFiltrosMaestro.P_Edicion = 1
		Me.ChkFiltrosMaestro.Properties.AutoHeight = False
		Me.ChkFiltrosMaestro.Properties.AutoWidth = True
		Me.ChkFiltrosMaestro.Properties.Caption = "Filtros"
		Me.ChkFiltrosMaestro.Size = New System.Drawing.Size(51, 15)
		Me.ChkFiltrosMaestro.TabIndex = 4
		'
		'LblLote
		'
		Me.LblLote.Location = New System.Drawing.Point(345, 16)
		Me.LblLote.Name = "LblLote"
		Me.LblLote.P_Defecto = CType(0, Byte)
		Me.LblLote.P_Edicion = 1
		Me.LblLote.Size = New System.Drawing.Size(21, 13)
		Me.LblLote.TabIndex = 5
		Me.LblLote.Text = "Lote"
		Me.LblLote.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboLote
		'
		Me.CboLote.EnterMoveNextControl = True
		Me.CboLote.Location = New System.Drawing.Point(378, 13)
		Me.CboLote.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboLote.Name = "CboLote"
		Me.CboLote.P_Defecto = CType(0, Byte)
		Me.CboLote.P_Edicion = 1
		Me.CboLote.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboLote.Properties.Appearance.Options.UseFont = True
		Me.CboLote.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboLote.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboLote.Size = New System.Drawing.Size(109, 20)
		Me.CboLote.TabIndex = 4
		Me.CboLote.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(7, 63)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
		Me.HgiLabel1.TabIndex = 2
		Me.HgiLabel1.Text = "Estado"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'RgrEstado
		'
		Me.RgrEstado.DeshabilitaM = True
		Me.RgrEstado.EditValue = CType(1, Short)
		Me.RgrEstado.Location = New System.Drawing.Point(80, 58)
		Me.RgrEstado.Name = "RgrEstado"
		Me.RgrEstado.P_Edicion = 1
		Me.RgrEstado.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgrEstado.Properties.Appearance.Options.UseBackColor = True
		Me.RgrEstado.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Activo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Inactivo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "Todos")})
		Me.RgrEstado.Size = New System.Drawing.Size(187, 22)
		Me.RgrEstado.TabIndex = 3
		'
		'TblMaestro2
		'
		Me.TblMaestro2._EsConsulta = True
		Me.TblMaestro2._EsGrid = False
		Me.TblMaestro2._EsPersonaliza = False
		Me.TblMaestro2._EsTactil = False
		Me.TblMaestro2.BackColor = System.Drawing.Color.Transparent
		Me.TblMaestro2.CampoClave1 = Nothing
		Me.TblMaestro2.CampoDes = Nothing
		Me.TblMaestro2.Location = New System.Drawing.Point(7, 35)
		Me.TblMaestro2.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblMaestro2.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblMaestro2.Name = "TblMaestro2"
		Me.TblMaestro2.P_Edicion = 1
		Me.TblMaestro2.P_STT = Nothing
		Me.TblMaestro2.P_Tooltip = Nothing
		Me.TblMaestro2.PReadOnly = False
		Me.TblMaestro2.Size = New System.Drawing.Size(314, 20)
		Me.TblMaestro2.TabIndex = 1
		Me.TblMaestro2.Tabla = "TblVendedores"
		Me.TblMaestro2.titulo = "Vendedor"
		'
		'TblMaestro1
		'
		Me.TblMaestro1._EsConsulta = True
		Me.TblMaestro1._EsGrid = False
		Me.TblMaestro1._EsPersonaliza = False
		Me.TblMaestro1._EsTactil = False
		Me.TblMaestro1.BackColor = System.Drawing.Color.Transparent
		Me.TblMaestro1.CampoClave1 = Nothing
		Me.TblMaestro1.CampoDes = Nothing
		Me.TblMaestro1.Location = New System.Drawing.Point(7, 13)
		Me.TblMaestro1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblMaestro1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblMaestro1.Name = "TblMaestro1"
		Me.TblMaestro1.P_Edicion = 1
		Me.TblMaestro1.P_STT = Nothing
		Me.TblMaestro1.P_Tooltip = Nothing
		Me.TblMaestro1.PReadOnly = False
		Me.TblMaestro1.Size = New System.Drawing.Size(314, 20)
		Me.TblMaestro1.TabIndex = 0
		Me.TblMaestro1.Tabla = "TblTiposTercero"
		Me.TblMaestro1.titulo = "Tipo Tercero"
		'
		'CboFormato
		'
		Me.CboFormato.EnterMoveNextControl = True
		Me.CboFormato.Location = New System.Drawing.Point(84, 31)
		Me.CboFormato.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboFormato.Name = "CboFormato"
		Me.CboFormato.P_Defecto = CType(0, Byte)
		Me.CboFormato.P_Edicion = 1
		Me.CboFormato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboFormato.Properties.Appearance.Options.UseFont = True
		Me.CboFormato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboFormato.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboFormato.Size = New System.Drawing.Size(37, 20)
		Me.CboFormato.TabIndex = 2
		Me.CboFormato.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'RgrTipoInforme
		'
		Me.RgrTipoInforme.DeshabilitaM = True
		Me.RgrTipoInforme.EditValue = CType(1, Short)
		Me.RgrTipoInforme.Location = New System.Drawing.Point(12, 6)
		Me.RgrTipoInforme.Name = "RgrTipoInforme"
		Me.RgrTipoInforme.P_Edicion = 1
		Me.RgrTipoInforme.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgrTipoInforme.Properties.Appearance.Options.UseBackColor = True
		Me.RgrTipoInforme.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Terceros"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "Productos")})
		Me.RgrTipoInforme.Size = New System.Drawing.Size(153, 22)
		Me.RgrTipoInforme.TabIndex = 0
		'
		'TblTabla
		'
		Me.TblTabla._EsConsulta = True
		Me.TblTabla._EsGrid = False
		Me.TblTabla._EsPersonaliza = False
		Me.TblTabla._EsTactil = False
		Me.TblTabla.BackColor = System.Drawing.Color.Transparent
		Me.TblTabla.CampoClave1 = Nothing
		Me.TblTabla.CampoDes = Nothing
		Me.TblTabla.Location = New System.Drawing.Point(12, 53)
		Me.TblTabla.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblTabla.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblTabla.Name = "TblTabla"
		Me.TblTabla.P_Edicion = 1
		Me.TblTabla.P_STT = Nothing
		Me.TblTabla.P_Tooltip = Nothing
		Me.TblTabla.PReadOnly = False
		Me.TblTabla.Size = New System.Drawing.Size(328, 20)
		Me.TblTabla.TabIndex = 3
		Me.TblTabla.Tabla = "TblProductos"
		Me.TblTabla.titulo = "Producto"
		'
		'CmdImprimir
		'
		Me.CmdImprimir.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdImprimir.DeshabilitaM = True
		Me.CmdImprimir.Enabled = False
		Me.CmdImprimir.ImageOptions.Image = CType(resources.GetObject("CmdImprimir.ImageOptions.Image"), System.Drawing.Image)
		Me.CmdImprimir.Location = New System.Drawing.Point(538, 367)
		Me.CmdImprimir.Name = "CmdImprimir"
		Me.CmdImprimir.Oculta = False
		Me.CmdImprimir.P_Edicion = 1
		Me.CmdImprimir.Size = New System.Drawing.Size(93, 28)
		Me.CmdImprimir.TabIndex = 10
		Me.CmdImprimir.Text = "Imprimir"
		'
		'HgiLabel43
		'
		Me.HgiLabel43.Location = New System.Drawing.Point(12, 37)
		Me.HgiLabel43.Name = "HgiLabel43"
		Me.HgiLabel43.P_Defecto = CType(0, Byte)
		Me.HgiLabel43.P_Edicion = 1
		Me.HgiLabel43.Size = New System.Drawing.Size(40, 13)
		Me.HgiLabel43.TabIndex = 1
		Me.HgiLabel43.Text = "Formato"
		Me.HgiLabel43.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TimerDigitacion
		'
		Me.TimerDigitacion.Interval = 500
		'
		'FrmIFormatos
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(711, 491)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmIFormatos"
		Me.Text = "Impresion de Formatos"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		Me.GrFiltrosInmueble.ResumeLayout(False)
		Me.GrFiltrosInmueble.PerformLayout()
		Me.GrFiltrosDocumento.ResumeLayout(False)
		Me.GrFiltrosMaestro.ResumeLayout(False)
		Me.GrFiltrosMaestro.PerformLayout()
		CType(Me.ChkFiltrosInmueble.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkDelegado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkAdministrador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkArrendatario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkPropietarioPpal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkPropietario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltrosDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkFiltrosMaestro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboLote.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.RgrTipoInforme.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiLabel43 As FworkHgi.HgiLabel
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents TblTabla As FworkHgi.HgiComboTabla
    Friend WithEvents RgrTipoInforme As FworkHgi.HgiRadioGrupo
    Friend WithEvents CboFormato As FworkHgi.HgiCombo
    Friend WithEvents ChkFiltrosMaestro As FworkHgi.HgiCheck
    Friend WithEvents GrFiltrosMaestro As System.Windows.Forms.GroupBox
    Friend WithEvents TblMaestro2 As FworkHgi.HgiComboTabla
    Friend WithEvents TblMaestro1 As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents RgrEstado As FworkHgi.HgiRadioGrupo
    Friend WithEvents ChkFiltrosDocumento As FworkHgi.HgiCheck
    Friend WithEvents GrFiltrosDocumento As System.Windows.Forms.GroupBox
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents LblTxtDocI1 As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtDocF1 As FworkHgi.HgiLblTxt
    Friend WithEvents ChkFiltrosInmueble As FworkHgi.HgiCheck
    Friend WithEvents GrFiltrosInmueble As System.Windows.Forms.GroupBox
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TblInmueble As FworkHgi.HgiComboTabla
    Friend WithEvents ChkDelegado As FworkHgi.HgiCheck
    Friend WithEvents ChkAdministrador As FworkHgi.HgiCheck
    Friend WithEvents ChkArrendatario As FworkHgi.HgiCheck
    Friend WithEvents ChkPropietarioPpal As FworkHgi.HgiCheck
    Friend WithEvents ChkPropietario As FworkHgi.HgiCheck
	Friend WithEvents LblLote As FworkHgi.HgiLabel
	Friend WithEvents CboLote As FworkHgi.HgiCombo
	Friend WithEvents TimerDigitacion As Timer
End Class
