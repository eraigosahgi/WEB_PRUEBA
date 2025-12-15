<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPlanillaUnica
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
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPlanillaUnica))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.ChkSucursalPlano = New FworkHgi.HgiCheck()
		Me.GbSucursal = New FworkHgi.HgiGroup()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.TxtNombreSucursal = New FworkHgi.HgiText()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.TxtCodigoSucursal = New FworkHgi.HgiText()
		Me.TblEmpleados = New FworkHgi.HgiComboTabla()
		Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
		Me.CboSucursal = New FworkHgi.HgiComboTabla()
		Me.CmdActualizarDatos = New System.Windows.Forms.Button()
		Me.TblCCosto1 = New FworkHgi.HgiComboTabla()
		Me.CboTipoPlanilla = New FworkHgi.HgiComboMultiple()
		Me.UrlResolucion = New FworkHgi.HgiUrl()
		Me.TblFondo = New FworkHgi.HgiComboTabla()
		Me.TxtPlanilla = New FworkHgi.HgiText()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.CboDetalle1 = New FworkHgi.HgiCombo()
		Me.HgiLabel7 = New FworkHgi.HgiLabel()
		Me.ArcArchivo = New FworkHgi.HgiArchivo()
		Me.CmdCalcular = New System.Windows.Forms.Button()
		Me.CmdCargar = New System.Windows.Forms.Button()
		Me.BtnGenerar = New System.Windows.Forms.Button()
		Me.DgrEps = New FworkHgi.HgiGrid()
		Me.DgrEmpleados = New FworkHgi.HgiGrid()
		Me.DgrArp = New FworkHgi.HgiGrid()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.ChkSucursalPlano.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.GbSucursal.SuspendLayout()
		CType(Me.TxtNombreSucursal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCodigoSucursal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboTipoPlanilla.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtPlanilla.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboDetalle1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrEps, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrEmpleados, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DgrArp, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 2)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(911, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.ChkSucursalPlano)
		Me.PanelPpal.Controls.Add(Me.GbSucursal)
		Me.PanelPpal.Controls.Add(Me.TblEmpleados)
		Me.PanelPpal.Controls.Add(Me.TblSubCCosto)
		Me.PanelPpal.Controls.Add(Me.CboSucursal)
		Me.PanelPpal.Controls.Add(Me.CmdActualizarDatos)
		Me.PanelPpal.Controls.Add(Me.TblCCosto1)
		Me.PanelPpal.Controls.Add(Me.CboTipoPlanilla)
		Me.PanelPpal.Controls.Add(Me.UrlResolucion)
		Me.PanelPpal.Controls.Add(Me.TblFondo)
		Me.PanelPpal.Controls.Add(Me.TxtPlanilla)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.CboDetalle1)
		Me.PanelPpal.Controls.Add(Me.HgiLabel7)
		Me.PanelPpal.Controls.Add(Me.ArcArchivo)
		Me.PanelPpal.Controls.Add(Me.CmdCalcular)
		Me.PanelPpal.Controls.Add(Me.CmdCargar)
		Me.PanelPpal.Controls.Add(Me.BtnGenerar)
		Me.PanelPpal.Controls.Add(Me.DgrEps)
		Me.PanelPpal.Controls.Add(Me.DgrEmpleados)
		Me.PanelPpal.Controls.Add(Me.DgrArp)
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
		Me.PanelPpal.Location = New System.Drawing.Point(3, 38)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(911, 469)
		Me.PanelPpal.TabIndex = 1
		'
		'ChkSucursalPlano
		'
		Me.ChkSucursalPlano.Cursor = System.Windows.Forms.Cursors.Hand
		Me.ChkSucursalPlano.DeshabilitaM = True
		Me.ChkSucursalPlano.Location = New System.Drawing.Point(672, 392)
		Me.ChkSucursalPlano.Name = "ChkSucursalPlano"
		Me.ChkSucursalPlano.P_Edicion = 1
		Me.ChkSucursalPlano.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.ChkSucursalPlano.Properties.Appearance.Options.UseForeColor = True
		Me.ChkSucursalPlano.Properties.AutoHeight = False
		Me.ChkSucursalPlano.Properties.AutoWidth = True
		Me.ChkSucursalPlano.Properties.Caption = "Sucursal Plano"
		Me.ChkSucursalPlano.Size = New System.Drawing.Size(91, 19)
		ToolTipTitleItem1.Text = "Sucursal Plano"
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Permite digitar un Código y Nombre para la sucursal que aparecerá en el encabezad" &
	"o del archivo plano."
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkSucursalPlano.SuperTip = SuperToolTip1
		Me.ChkSucursalPlano.TabIndex = 16
		'
		'GbSucursal
		'
		Me.GbSucursal.Controls.Add(Me.HgiLabel3)
		Me.GbSucursal.Controls.Add(Me.TxtNombreSucursal)
		Me.GbSucursal.Controls.Add(Me.HgiLabel2)
		Me.GbSucursal.Controls.Add(Me.TxtCodigoSucursal)
		Me.GbSucursal.Location = New System.Drawing.Point(608, 394)
		Me.GbSucursal.Name = "GbSucursal"
		Me.GbSucursal.P_Edicion = 1
		Me.GbSucursal.Size = New System.Drawing.Size(188, 66)
		Me.GbSucursal.TabIndex = 21
		Me.GbSucursal.TabStop = False
		Me.GbSucursal.Text = "Sucursal General."
		Me.GbSucursal.Visible = False
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel3.Appearance.Options.UseForeColor = True
		Me.HgiLabel3.Location = New System.Drawing.Point(76, 16)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(37, 20)
		Me.HgiLabel3.TabIndex = 20
		Me.HgiLabel3.Text = "Nombre"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtNombreSucursal
		'
		Me.TxtNombreSucursal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNombreSucursal.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TxtNombreSucursal.EditValue = "General"
		Me.TxtNombreSucursal.EnterMoveNextControl = True
		Me.TxtNombreSucursal.Location = New System.Drawing.Point(75, 38)
		Me.TxtNombreSucursal.Name = "TxtNombreSucursal"
		Me.TxtNombreSucursal.P_Defecto = CType(0, Byte)
		Me.TxtNombreSucursal.P_Edicion = 1
		Me.TxtNombreSucursal.P_HgiNavegar = Nothing
		Me.TxtNombreSucursal.P_Muestra = False
		Me.TxtNombreSucursal.P_Tabla = ""
		Me.TxtNombreSucursal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtNombreSucursal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNombreSucursal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtNombreSucursal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNombreSucursal.Size = New System.Drawing.Size(104, 20)
		Me.TxtNombreSucursal.TabIndex = 19
		Me.TxtNombreSucursal.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel2.Appearance.Options.UseForeColor = True
		Me.HgiLabel2.Location = New System.Drawing.Point(12, 17)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel2.TabIndex = 19
		Me.HgiLabel2.Text = "Codigo"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtCodigoSucursal
		'
		Me.TxtCodigoSucursal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCodigoSucursal.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TxtCodigoSucursal.EditValue = "0"
		Me.TxtCodigoSucursal.EnterMoveNextControl = True
		Me.TxtCodigoSucursal.Location = New System.Drawing.Point(9, 38)
		Me.TxtCodigoSucursal.Name = "TxtCodigoSucursal"
		Me.TxtCodigoSucursal.P_Defecto = CType(0, Byte)
		Me.TxtCodigoSucursal.P_Edicion = 1
		Me.TxtCodigoSucursal.P_HgiNavegar = Nothing
		Me.TxtCodigoSucursal.P_Muestra = False
		Me.TxtCodigoSucursal.P_Tabla = ""
		Me.TxtCodigoSucursal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCodigoSucursal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCodigoSucursal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCodigoSucursal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCodigoSucursal.Properties.MaxLength = 10
		Me.TxtCodigoSucursal.Size = New System.Drawing.Size(64, 20)
		Me.TxtCodigoSucursal.TabIndex = 18
		Me.TxtCodigoSucursal.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'TblEmpleados
		'
		Me.TblEmpleados._EsConsulta = True
		Me.TblEmpleados._EsGrid = False
		Me.TblEmpleados._EsPersonaliza = False
		Me.TblEmpleados._EsTactil = False
		Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
		Me.TblEmpleados.CampoClave1 = Nothing
		Me.TblEmpleados.CampoDes = Nothing
		Me.TblEmpleados.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TblEmpleados.Location = New System.Drawing.Point(5, 72)
		Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblEmpleados.Name = "TblEmpleados"
		Me.TblEmpleados.P_Edicion = 1
		Me.TblEmpleados.P_STT = Nothing
		Me.TblEmpleados.P_Tooltip = Nothing
		Me.TblEmpleados.PReadOnly = False
		Me.TblEmpleados.Size = New System.Drawing.Size(328, 20)
		Me.TblEmpleados.TabIndex = 3
		Me.TblEmpleados.Tabla = "TblEmpleados"
		Me.TblEmpleados.titulo = "Empleado"
		'
		'TblSubCCosto
		'
		Me.TblSubCCosto._EsConsulta = True
		Me.TblSubCCosto._EsGrid = False
		Me.TblSubCCosto._EsPersonaliza = False
		Me.TblSubCCosto._EsTactil = False
		Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
		Me.TblSubCCosto.CampoClave1 = Nothing
		Me.TblSubCCosto.CampoDes = Nothing
		Me.TblSubCCosto.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TblSubCCosto.Location = New System.Drawing.Point(5, 49)
		Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblSubCCosto.Name = "TblSubCCosto"
		Me.TblSubCCosto.P_Edicion = 1
		Me.TblSubCCosto.P_STT = Nothing
		Me.TblSubCCosto.P_Tooltip = Nothing
		Me.TblSubCCosto.PReadOnly = False
		Me.TblSubCCosto.Size = New System.Drawing.Size(328, 20)
		Me.TblSubCCosto.TabIndex = 2
		Me.TblSubCCosto.Tabla = "TblSubCCosto"
		Me.TblSubCCosto.titulo = "Sub CCosto"
		'
		'CboSucursal
		'
		Me.CboSucursal._EsConsulta = True
		Me.CboSucursal._EsGrid = False
		Me.CboSucursal._EsPersonaliza = False
		Me.CboSucursal._EsTactil = False
		Me.CboSucursal.BackColor = System.Drawing.Color.Transparent
		Me.CboSucursal.CampoClave1 = Nothing
		Me.CboSucursal.CampoDes = Nothing
		Me.CboSucursal.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CboSucursal.Location = New System.Drawing.Point(5, 5)
		Me.CboSucursal.MaximumSize = New System.Drawing.Size(500, 20)
		Me.CboSucursal.MinimumSize = New System.Drawing.Size(150, 20)
		Me.CboSucursal.Name = "CboSucursal"
		Me.CboSucursal.P_Edicion = 1
		Me.CboSucursal.P_STT = Nothing
		Me.CboSucursal.P_Tooltip = Nothing
		Me.CboSucursal.PReadOnly = False
		Me.CboSucursal.Size = New System.Drawing.Size(328, 20)
		Me.CboSucursal.TabIndex = 0
		Me.CboSucursal.Tabla = "TblSucursales"
		Me.CboSucursal.titulo = "Sucursal"
		'
		'CmdActualizarDatos
		'
		Me.CmdActualizarDatos.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdActualizarDatos.Location = New System.Drawing.Point(670, 351)
		Me.CmdActualizarDatos.Name = "CmdActualizarDatos"
		Me.CmdActualizarDatos.Size = New System.Drawing.Size(126, 32)
		Me.CmdActualizarDatos.TabIndex = 13
		Me.CmdActualizarDatos.Text = "Actualizar Datos UGPP"
		Me.CmdActualizarDatos.UseVisualStyleBackColor = True
		'
		'TblCCosto1
		'
		Me.TblCCosto1._EsConsulta = True
		Me.TblCCosto1._EsGrid = False
		Me.TblCCosto1._EsPersonaliza = False
		Me.TblCCosto1._EsTactil = False
		Me.TblCCosto1.BackColor = System.Drawing.Color.Transparent
		Me.TblCCosto1.CampoClave1 = Nothing
		Me.TblCCosto1.CampoDes = Nothing
		Me.TblCCosto1.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TblCCosto1.Location = New System.Drawing.Point(5, 27)
		Me.TblCCosto1.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCCosto1.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCCosto1.Name = "TblCCosto1"
		Me.TblCCosto1.P_Edicion = 1
		Me.TblCCosto1.P_STT = Nothing
		Me.TblCCosto1.P_Tooltip = Nothing
		Me.TblCCosto1.PReadOnly = False
		Me.TblCCosto1.Size = New System.Drawing.Size(328, 20)
		Me.TblCCosto1.TabIndex = 1
		Me.TblCCosto1.Tabla = "TblCCosto"
		Me.TblCCosto1.titulo = "CCosto"
		'
		'CboTipoPlanilla
		'
		Me.CboTipoPlanilla.EnterMoveNextControl = True
		Me.CboTipoPlanilla.Location = New System.Drawing.Point(397, 52)
		Me.CboTipoPlanilla.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboTipoPlanilla.Name = "CboTipoPlanilla"
		Me.CboTipoPlanilla.P_Defecto = CType(0, Byte)
		Me.CboTipoPlanilla.P_Edicion = 1
		Me.CboTipoPlanilla.P_HgiNavegar = Nothing
		Me.CboTipoPlanilla.P_OcultarColumna0 = True
		Me.CboTipoPlanilla.P_OcultarColumna2 = True
		Me.CboTipoPlanilla.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboTipoPlanilla.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboTipoPlanilla.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboTipoPlanilla.Properties.Appearance.Options.UseBackColor = True
		Me.CboTipoPlanilla.Properties.Appearance.Options.UseFont = True
		Me.CboTipoPlanilla.Properties.Appearance.Options.UseForeColor = True
		Me.CboTipoPlanilla.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboTipoPlanilla.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboTipoPlanilla.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboTipoPlanilla.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboTipoPlanilla.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboTipoPlanilla.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboTipoPlanilla.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboTipoPlanilla.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboTipoPlanilla.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboTipoPlanilla.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboTipoPlanilla.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboTipoPlanilla.Size = New System.Drawing.Size(30, 20)
		Me.CboTipoPlanilla.TabIndex = 5
		'
		'UrlResolucion
		'
		Me.UrlResolucion.Direccion = "http://www.mintrabajo.gov.co/component/docman/doc_download/2058-resolucion2634de2" &
	"014.html"
		Me.UrlResolucion.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.UrlResolucion.ForeColor = System.Drawing.Color.Black
		Me.UrlResolucion.Location = New System.Drawing.Point(10, 365)
		Me.UrlResolucion.Name = "UrlResolucion"
		Me.UrlResolucion.Size = New System.Drawing.Size(305, 13)
		Me.UrlResolucion.TabIndex = 14
		Me.UrlResolucion.Text = "Actualizado Según Resolución 2634 de 2014"
		Me.UrlResolucion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.UrlResolucion.Visible = False
		'
		'TblFondo
		'
		Me.TblFondo._EsConsulta = False
		Me.TblFondo._EsGrid = False
		Me.TblFondo._EsPersonaliza = False
		Me.TblFondo._EsTactil = False
		Me.TblFondo.BackColor = System.Drawing.Color.Transparent
		Me.TblFondo.CampoClave1 = Nothing
		Me.TblFondo.CampoDes = Nothing
		Me.TblFondo.Location = New System.Drawing.Point(14, 386)
		Me.TblFondo.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblFondo.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblFondo.Name = "TblFondo"
		Me.TblFondo.P_Edicion = 1
		Me.TblFondo.P_STT = Nothing
		Me.TblFondo.P_Tooltip = Nothing
		Me.TblFondo.PReadOnly = False
		Me.TblFondo.Size = New System.Drawing.Size(408, 20)
		Me.TblFondo.TabIndex = 15
		Me.TblFondo.Tabla = "TblFondos"
		Me.TblFondo.titulo = "Fondo"
		'
		'TxtPlanilla
		'
		Me.TxtPlanilla.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPlanilla.Cursor = System.Windows.Forms.Cursors.Hand
		Me.TxtPlanilla.EditValue = "0"
		Me.TxtPlanilla.EnterMoveNextControl = True
		Me.TxtPlanilla.Location = New System.Drawing.Point(429, 52)
		Me.TxtPlanilla.Name = "TxtPlanilla"
		Me.TxtPlanilla.P_Defecto = CType(0, Byte)
		Me.TxtPlanilla.P_Edicion = 1
		Me.TxtPlanilla.P_HgiNavegar = Nothing
		Me.TxtPlanilla.P_Muestra = False
		Me.TxtPlanilla.P_Tabla = ""
		Me.TxtPlanilla.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtPlanilla.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPlanilla.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtPlanilla.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPlanilla.Size = New System.Drawing.Size(126, 20)
		Me.TxtPlanilla.TabIndex = 6
		Me.TxtPlanilla.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtPlanilla.Visible = False
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(359, 52)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(32, 20)
		Me.HgiLabel1.TabIndex = 4
		Me.HgiLabel1.Text = "Planilla"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboDetalle1
		'
		Me.CboDetalle1.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CboDetalle1.EditValue = "Empleados"
		Me.CboDetalle1.EnterMoveNextControl = True
		Me.CboDetalle1.Location = New System.Drawing.Point(609, 52)
		Me.CboDetalle1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboDetalle1.Name = "CboDetalle1"
		Me.CboDetalle1.P_Defecto = CType(0, Byte)
		Me.CboDetalle1.P_Edicion = 1
		Me.CboDetalle1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboDetalle1.Properties.Appearance.Options.UseFont = True
		Me.CboDetalle1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboDetalle1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboDetalle1.Properties.Items.AddRange(New Object() {"Empleados", "Eps", "Arp"})
		Me.CboDetalle1.Size = New System.Drawing.Size(82, 20)
		Me.CboDetalle1.TabIndex = 8
		Me.CboDetalle1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'HgiLabel7
		'
		Me.HgiLabel7.Location = New System.Drawing.Point(564, 52)
		Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel7.Name = "HgiLabel7"
		Me.HgiLabel7.P_Defecto = CType(0, Byte)
		Me.HgiLabel7.P_Edicion = 1
		Me.HgiLabel7.Size = New System.Drawing.Size(39, 20)
		Me.HgiLabel7.TabIndex = 7
		Me.HgiLabel7.Text = "Muestra"
		Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'ArcArchivo
		'
		Me.ArcArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" &
	"*.csv)|*.csv|EDI (*.hse)|*.hse"
		Me.ArcArchivo.Cursor = System.Windows.Forms.Cursors.Hand
		Me.ArcArchivo.EsCopia = False
		Me.ArcArchivo.Location = New System.Drawing.Point(13, 409)
		Me.ArcArchivo.Name = "ArcArchivo"
		Me.ArcArchivo.Size = New System.Drawing.Size(409, 21)
		Me.ArcArchivo.TabIndex = 17
		Me.ArcArchivo.TipoDialogo = CType(1, Byte)
		Me.ArcArchivo.Titulo = "Archivo"
		'
		'CmdCalcular
		'
		Me.CmdCalcular.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdCalcular.Location = New System.Drawing.Point(802, 389)
		Me.CmdCalcular.Name = "CmdCalcular"
		Me.CmdCalcular.Size = New System.Drawing.Size(106, 32)
		Me.CmdCalcular.TabIndex = 11
		Me.CmdCalcular.Text = "Liquidar"
		Me.CmdCalcular.UseVisualStyleBackColor = True
		'
		'CmdCargar
		'
		Me.CmdCargar.Cursor = System.Windows.Forms.Cursors.Hand
		Me.CmdCargar.Location = New System.Drawing.Point(802, 351)
		Me.CmdCargar.Name = "CmdCargar"
		Me.CmdCargar.Size = New System.Drawing.Size(106, 32)
		Me.CmdCargar.TabIndex = 10
		Me.CmdCargar.Text = "Cargar"
		Me.CmdCargar.UseVisualStyleBackColor = True
		'
		'BtnGenerar
		'
		Me.BtnGenerar.Cursor = System.Windows.Forms.Cursors.Hand
		Me.BtnGenerar.Location = New System.Drawing.Point(802, 426)
		Me.BtnGenerar.Name = "BtnGenerar"
		Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
		Me.BtnGenerar.TabIndex = 12
		Me.BtnGenerar.Text = "Generar"
		Me.BtnGenerar.UseVisualStyleBackColor = True
		'
		'DgrEps
		'
		Me.DgrEps.Adicionar = True
		Me.DgrEps.AutoGuardar = False
		Me.DgrEps.CamposAnt = False
		Me.DgrEps.Defecto = True
		Me.DgrEps.DesactivarEvento = False
		Me.DgrEps.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrEps.Location = New System.Drawing.Point(3, 93)
		Me.DgrEps.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrEps.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrEps.MuestraGrupo = False
		Me.DgrEps.MuestraTitulo = False
		Me.DgrEps.Name = "DgrEps"
		Me.DgrEps.P_Edicion = 1
		Me.DgrEps.Size = New System.Drawing.Size(550, 186)
		Me.DgrEps.SoloLectura = False
		Me.DgrEps.SoloLecturaW = False
		Me.DgrEps.TabIndex = 9
		Me.DgrEps.TeclaMaestro = False
		Me.DgrEps.Titulo = Nothing
		Me.DgrEps.ValidaCeros = True
		'
		'DgrEmpleados
		'
		Me.DgrEmpleados.Adicionar = True
		Me.DgrEmpleados.AutoGuardar = False
		Me.DgrEmpleados.CamposAnt = False
		Me.DgrEmpleados.Defecto = True
		Me.DgrEmpleados.DesactivarEvento = False
		Me.DgrEmpleados.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrEmpleados.Location = New System.Drawing.Point(3, 93)
		Me.DgrEmpleados.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrEmpleados.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrEmpleados.MuestraGrupo = False
		Me.DgrEmpleados.MuestraTitulo = False
		Me.DgrEmpleados.Name = "DgrEmpleados"
		Me.DgrEmpleados.P_Edicion = 1
		Me.DgrEmpleados.Size = New System.Drawing.Size(550, 186)
		Me.DgrEmpleados.SoloLectura = False
		Me.DgrEmpleados.SoloLecturaW = False
		Me.DgrEmpleados.TabIndex = 1
		Me.DgrEmpleados.TeclaMaestro = False
		Me.DgrEmpleados.Titulo = Nothing
		Me.DgrEmpleados.ValidaCeros = True
		'
		'DgrArp
		'
		Me.DgrArp.Adicionar = True
		Me.DgrArp.AutoGuardar = False
		Me.DgrArp.CamposAnt = False
		Me.DgrArp.Defecto = True
		Me.DgrArp.DesactivarEvento = False
		Me.DgrArp.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrArp.Location = New System.Drawing.Point(3, 93)
		Me.DgrArp.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrArp.LookAndFeel.UseDefaultLookAndFeel = False
		Me.DgrArp.MuestraGrupo = False
		Me.DgrArp.MuestraTitulo = False
		Me.DgrArp.Name = "DgrArp"
		Me.DgrArp.P_Edicion = 1
		Me.DgrArp.Size = New System.Drawing.Size(550, 186)
		Me.DgrArp.SoloLectura = False
		Me.DgrArp.SoloLecturaW = False
		Me.DgrArp.TabIndex = 1
		Me.DgrArp.TeclaMaestro = False
		Me.DgrArp.Titulo = Nothing
		Me.DgrArp.ValidaCeros = True
		'
		'FrmPlanillaUnica
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(919, 510)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmPlanillaUnica"
		Me.Text = "Planilla Unica"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		CType(Me.ChkSucursalPlano.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.GbSucursal.ResumeLayout(False)
		Me.GbSucursal.PerformLayout()
		CType(Me.TxtNombreSucursal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCodigoSucursal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboTipoPlanilla.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtPlanilla.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboDetalle1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrEps, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrEmpleados, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DgrArp, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents DgrEmpleados As FworkHgi.HgiGrid
	Friend WithEvents BtnGenerar As System.Windows.Forms.Button
	Friend WithEvents CmdCargar As System.Windows.Forms.Button
	Friend WithEvents CmdCalcular As System.Windows.Forms.Button
	Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
	Friend WithEvents CboDetalle1 As FworkHgi.HgiCombo
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents TxtPlanilla As FworkHgi.HgiText
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents DgrArp As FworkHgi.HgiGrid
	Friend WithEvents DgrEps As FworkHgi.HgiGrid
	Friend WithEvents TblFondo As FworkHgi.HgiComboTabla
	Friend WithEvents UrlResolucion As FworkHgi.HgiUrl
	Friend WithEvents CboTipoPlanilla As FworkHgi.HgiComboMultiple
	Friend WithEvents TblCCosto1 As FworkHgi.HgiComboTabla
	Friend WithEvents CmdActualizarDatos As System.Windows.Forms.Button
	Friend WithEvents CboSucursal As FworkHgi.HgiComboTabla
	Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
	Friend WithEvents GbSucursal As FworkHgi.HgiGroup
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents TxtNombreSucursal As FworkHgi.HgiText
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents TxtCodigoSucursal As FworkHgi.HgiText
	Friend WithEvents ChkSucursalPlano As FworkHgi.HgiCheck
End Class
