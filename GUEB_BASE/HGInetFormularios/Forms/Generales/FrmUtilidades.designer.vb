Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUtilidades
    Inherits System.Windows.Forms.Form
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUtilidades))
		Me.TblTransaccion = New FworkHgi.HgiComboTabla()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel()
		Me.ChkActualizaCuota = New FworkHgi.HgiCheck()
		Me.ChkEliminarTodo = New FworkHgi.HgiCheck()
		Me.GBRecomendación = New FworkHgi.HgiGroup()
		Me.Label5 = New System.Windows.Forms.Label()
		Me.Label4 = New System.Windows.Forms.Label()
		Me.Label3 = New System.Windows.Forms.Label()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.GBFecha = New System.Windows.Forms.GroupBox()
		Me.DatFechaF = New FworkHgi.HgiFecha()
		Me.DatFechaI = New FworkHgi.HgiFecha()
		Me.LblFechaF = New FworkHgi.HgiLabel()
		Me.LblFechaI = New FworkHgi.HgiLabel()
		Me.DgrSaldosCartera = New FworkHgi.HgiGrid()
		Me.CboAno = New FworkHgi.HgiCombo()
		Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
		Me.DgrDetalle = New FworkHgi.HgiGrid()
		Me.LblDescripcion = New FworkHgi.HgiLabel()
		Me.CboMUtilidad = New FworkHgi.HgiComboMultiple()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.CmdConsulta = New FworkHgi.HgiBoton()
		Me.PanelTitulo.SuspendLayout
		Me.PanelPPal.SuspendLayout
		CType(Me.ChkActualizaCuota.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkEliminarTodo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.GBRecomendación.SuspendLayout
		Me.GBFecha.SuspendLayout
		CType(Me.DatFechaF.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaF.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaI.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DatFechaI.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DgrSaldosCartera,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.CboAno.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.CboMUtilidad.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'TblTransaccion
		'
		Me.TblTransaccion._EsConsulta = false
		Me.TblTransaccion._EsGrid = false
		Me.TblTransaccion._EsPersonaliza = false
		Me.TblTransaccion._EsTactil = false
		Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
		Me.TblTransaccion.CampoClave1 = "0"
		Me.TblTransaccion.CampoDes = Nothing
		Me.TblTransaccion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TblTransaccion.Location = New System.Drawing.Point(3, 39)
		Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
		Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
		Me.TblTransaccion.Name = "TblTransaccion"
		Me.TblTransaccion.P_Edicion = -1
		Me.TblTransaccion.P_STT = Nothing
		Me.TblTransaccion.P_Tooltip = Nothing
		Me.TblTransaccion.PReadOnly = false
		Me.TblTransaccion.Size = New System.Drawing.Size(406, 24)
		Me.TblTransaccion.TabIndex = 35
		Me.TblTransaccion.Tabla = "TblTransacciones"
		Me.TblTransaccion.titulo = "Transacción"
		Me.TblTransaccion.Visible = false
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
		Me.PanelTitulo.Size = New System.Drawing.Size(582, 35)
		Me.PanelTitulo.TabIndex = 25
		'
		'LblTitulo
		'
		Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
		Me.LblTitulo.Appearance.Options.UseTextOptions = true
		Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(109, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "Titulo"
		'
		'PanelPPal
		'
		Me.PanelPPal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPPal.Border = true
		Me.PanelPPal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPPal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPPal.Controls.Add(Me.ChkActualizaCuota)
		Me.PanelPPal.Controls.Add(Me.ChkEliminarTodo)
		Me.PanelPPal.Controls.Add(Me.GBRecomendación)
		Me.PanelPPal.Controls.Add(Me.GBFecha)
		Me.PanelPPal.Controls.Add(Me.TblTransaccion)
		Me.PanelPPal.Controls.Add(Me.DgrSaldosCartera)
		Me.PanelPPal.Controls.Add(Me.CboAno)
		Me.PanelPPal.Controls.Add(Me.LabelControl2)
		Me.PanelPPal.Controls.Add(Me.DgrDetalle)
		Me.PanelPPal.Controls.Add(Me.LblDescripcion)
		Me.PanelPPal.Controls.Add(Me.CboMUtilidad)
		Me.PanelPPal.Controls.Add(Me.HgiLabel1)
		Me.PanelPPal.Controls.Add(Me.CmdConsulta)
		Me.PanelPPal.CornerRadius = 20
		Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelPPal.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.PanelPPal.Gradient = true
		Me.PanelPPal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelPPal.GradientOffset = 1!
		Me.PanelPPal.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelPPal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelPPal.Grayscale = false
		Me.PanelPPal.Image = Nothing
		Me.PanelPPal.ImageAlpha = 75
		Me.PanelPPal.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelPPal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelPPal.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelPPal.Location = New System.Drawing.Point(2, 37)
		Me.PanelPPal.Name = "PanelPPal"
		Me.PanelPPal.Rounded = true
		Me.PanelPPal.Size = New System.Drawing.Size(582, 371)
		Me.PanelPPal.TabIndex = 22
		'
		'ChkActualizaCuota
		'
		Me.ChkActualizaCuota.DeshabilitaM = true
		Me.ChkActualizaCuota.Location = New System.Drawing.Point(179, 69)
		Me.ChkActualizaCuota.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkActualizaCuota.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkActualizaCuota.Name = "ChkActualizaCuota"
		Me.ChkActualizaCuota.P_Edicion = 1
		Me.ChkActualizaCuota.Properties.AutoHeight = false
		Me.ChkActualizaCuota.Properties.AutoWidth = true
		Me.ChkActualizaCuota.Properties.Caption = "Actualizar Cuota"
		Me.ChkActualizaCuota.Size = New System.Drawing.Size(101, 15)
		ToolTipTitleItem1.Text = "Actualiza Cuota Genérica:"
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Indica al sistema que actualice el valor de la cuota genérica con el total del do"& _ 
    "cumento "
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.ChkActualizaCuota.SuperTip = SuperToolTip1
		Me.ChkActualizaCuota.TabIndex = 125
		Me.ChkActualizaCuota.Visible = false
		'
		'ChkEliminarTodo
		'
		Me.ChkEliminarTodo.DeshabilitaM = true
		Me.ChkEliminarTodo.Location = New System.Drawing.Point(3, 66)
		Me.ChkEliminarTodo.MaximumSize = New System.Drawing.Size(0, 15)
		Me.ChkEliminarTodo.MinimumSize = New System.Drawing.Size(0, 15)
		Me.ChkEliminarTodo.Name = "ChkEliminarTodo"
		Me.ChkEliminarTodo.P_Edicion = 1
		Me.ChkEliminarTodo.Properties.AutoHeight = false
		Me.ChkEliminarTodo.Properties.AutoWidth = true
		Me.ChkEliminarTodo.Properties.Caption = "Eliminar todos los registros"
		Me.ChkEliminarTodo.Size = New System.Drawing.Size(149, 15)
		ToolTipTitleItem2.Text = "Envios Gratis"
		ToolTipItem2.LeftIndent = 6
		ToolTipItem2.Text = "Indica si los envíos son gratis"
		SuperToolTip2.Items.Add(ToolTipTitleItem2)
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.ChkEliminarTodo.SuperTip = SuperToolTip2
		Me.ChkEliminarTodo.TabIndex = 124
		Me.ChkEliminarTodo.ToolTip = "si esta seleccionado elimina los registro de la balanza facturados y  no facturad"& _ 
    "os"
		Me.ChkEliminarTodo.Visible = false
		'
		'GBRecomendación
		'
		Me.GBRecomendación.Controls.Add(Me.Label5)
		Me.GBRecomendación.Controls.Add(Me.Label4)
		Me.GBRecomendación.Controls.Add(Me.Label3)
		Me.GBRecomendación.Controls.Add(Me.Label1)
		Me.GBRecomendación.Controls.Add(Me.Label2)
		Me.GBRecomendación.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.GBRecomendación.Location = New System.Drawing.Point(10, 181)
		Me.GBRecomendación.Name = "GBRecomendación"
		Me.GBRecomendación.P_Edicion = 1
		Me.GBRecomendación.Size = New System.Drawing.Size(543, 159)
		Me.GBRecomendación.TabIndex = 123
		Me.GBRecomendación.TabStop = false
		Me.GBRecomendación.Text = "Recomendaciones"
		Me.GBRecomendación.Visible = false
		'
		'Label5
		'
		Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label5.Location = New System.Drawing.Point(14, 124)
		Me.Label5.Name = "Label5"
		Me.Label5.Size = New System.Drawing.Size(497, 19)
		Me.Label5.TabIndex = 127
		Me.Label5.Text = "- Si habilita Actualizar Cuota, el sistema llevará el valor total del documento a"& _ 
    "l valor de la cuota genérica "
		Me.Label5.Visible = false
		'
		'Label4
		'
		Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label4.Location = New System.Drawing.Point(14, 105)
		Me.Label4.Name = "Label4"
		Me.Label4.Size = New System.Drawing.Size(497, 19)
		Me.Label4.TabIndex = 125
		Me.Label4.Text = "- Para este proceso unicamente se puede seleccionar una transacción."&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)
		'
		'Label3
		'
		Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label3.Location = New System.Drawing.Point(14, 83)
		Me.Label3.Name = "Label3"
		Me.Label3.Size = New System.Drawing.Size(497, 19)
		Me.Label3.TabIndex = 124
		Me.Label3.Text = "- Se recomienda generar una copia de seguriradad antes de realizar el proceso."
		'
		'Label1
		'
		Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label1.Location = New System.Drawing.Point(14, 64)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(497, 19)
		Me.Label1.TabIndex = 122
		Me.Label1.Text = "- Este proceso es unicamente para cuando  se tiene configurada la cartera por cuo"& _ 
    "tas."
		'
		'Label2
		'
		Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label2.Location = New System.Drawing.Point(14, 19)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(497, 62)
		Me.Label2.TabIndex = 126
		Me.Label2.Text = resources.GetString("Label2.Text")
		'
		'GBFecha
		'
		Me.GBFecha.Controls.Add(Me.DatFechaF)
		Me.GBFecha.Controls.Add(Me.DatFechaI)
		Me.GBFecha.Controls.Add(Me.LblFechaF)
		Me.GBFecha.Controls.Add(Me.LblFechaI)
		Me.GBFecha.Font = New System.Drawing.Font("Microsoft Sans Serif", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.GBFecha.Location = New System.Drawing.Point(408, 50)
		Me.GBFecha.Name = "GBFecha"
		Me.GBFecha.Size = New System.Drawing.Size(166, 86)
		Me.GBFecha.TabIndex = 121
		Me.GBFecha.TabStop = false
		Me.GBFecha.Text = "Rango de Generación"
		Me.GBFecha.Visible = false
		'
		'DatFechaF
		'
		Me.DatFechaF.EditValue = Nothing
		Me.DatFechaF.EnterMoveNextControl = true
		Me.DatFechaF.Location = New System.Drawing.Point(76, 51)
		Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaF.Name = "DatFechaF"
		Me.DatFechaF.P_Defecto = CType(0,Byte)
		Me.DatFechaF.P_HgiNavegar = Nothing
		Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFechaF.Properties.Appearance.Options.UseFont = true
		Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaF.Size = New System.Drawing.Size(78, 20)
		Me.DatFechaF.TabIndex = 123
		'
		'DatFechaI
		'
		Me.DatFechaI.EditValue = Nothing
		Me.DatFechaI.EnterMoveNextControl = true
		Me.DatFechaI.Location = New System.Drawing.Point(76, 29)
		Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
		Me.DatFechaI.Name = "DatFechaI"
		Me.DatFechaI.P_Defecto = CType(0,Byte)
		Me.DatFechaI.P_HgiNavegar = Nothing
		Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.DatFechaI.Properties.Appearance.Options.UseFont = true
		Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFechaI.Size = New System.Drawing.Size(78, 20)
		Me.DatFechaI.TabIndex = 122
		'
		'LblFechaF
		'
		Me.LblFechaF.Location = New System.Drawing.Point(6, 53)
		Me.LblFechaF.Name = "LblFechaF"
		Me.LblFechaF.P_Defecto = CType(0,Byte)
		Me.LblFechaF.P_Edicion = 1
		Me.LblFechaF.Size = New System.Drawing.Size(54, 13)
		Me.LblFechaF.TabIndex = 121
		Me.LblFechaF.Text = "Fecha Final"
		Me.LblFechaF.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFechaI
		'
		Me.LblFechaI.Location = New System.Drawing.Point(6, 31)
		Me.LblFechaI.Name = "LblFechaI"
		Me.LblFechaI.P_Defecto = CType(0,Byte)
		Me.LblFechaI.P_Edicion = 1
		Me.LblFechaI.Size = New System.Drawing.Size(59, 13)
		Me.LblFechaI.TabIndex = 121
		Me.LblFechaI.Text = "Fecha Inicial"
		Me.LblFechaI.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'DgrSaldosCartera
		'
		Me.DgrSaldosCartera.Adicionar = true
		Me.DgrSaldosCartera.AutoGuardar = false
		Me.DgrSaldosCartera.CamposAnt = true
		Me.DgrSaldosCartera.Defecto = true
		Me.DgrSaldosCartera.DesactivarEvento = false
		Me.DgrSaldosCartera.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrSaldosCartera.Location = New System.Drawing.Point(234, 138)
		Me.DgrSaldosCartera.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrSaldosCartera.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrSaldosCartera.MuestraGrupo = false
		Me.DgrSaldosCartera.MuestraTitulo = false
		Me.DgrSaldosCartera.Name = "DgrSaldosCartera"
		Me.DgrSaldosCartera.P_Edicion = 1
		Me.DgrSaldosCartera.Size = New System.Drawing.Size(340, 164)
		Me.DgrSaldosCartera.SoloLectura = false
		Me.DgrSaldosCartera.SoloLecturaW = false
		Me.DgrSaldosCartera.TabIndex = 34
		Me.DgrSaldosCartera.TeclaMaestro = false
		Me.DgrSaldosCartera.Titulo = Nothing
		Me.DgrSaldosCartera.ValidaCeros = true
		Me.DgrSaldosCartera.Visible = false
		'
		'CboAno
		'
		Me.CboAno.EnterMoveNextControl = true
		Me.CboAno.Location = New System.Drawing.Point(44, 66)
		Me.CboAno.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboAno.Name = "CboAno"
		Me.CboAno.P_Defecto = CType(0,Byte)
		Me.CboAno.P_Edicion = -1
		Me.CboAno.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.CboAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboAno.Properties.Appearance.Options.UseBackColor = true
		Me.CboAno.Properties.Appearance.Options.UseFont = true
		Me.CboAno.Properties.Appearance.Options.UseForeColor = true
		Me.CboAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboAno.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.CboAno.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.CboAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboAno.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.CboAno.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.CboAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboAno.Size = New System.Drawing.Size(56, 20)
		Me.CboAno.TabIndex = 33
		Me.CboAno.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		Me.CboAno.Visible = false
		'
		'LabelControl2
		'
		Me.LabelControl2.Location = New System.Drawing.Point(19, 69)
		Me.LabelControl2.Name = "LabelControl2"
		Me.LabelControl2.Size = New System.Drawing.Size(19, 13)
		Me.LabelControl2.TabIndex = 32
		Me.LabelControl2.Text = "Año"
		Me.LabelControl2.Visible = false
		'
		'DgrDetalle
		'
		Me.DgrDetalle.Adicionar = true
		Me.DgrDetalle.AutoGuardar = false
		Me.DgrDetalle.CamposAnt = true
		Me.DgrDetalle.Defecto = true
		Me.DgrDetalle.DesactivarEvento = false
		Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
		Me.DgrDetalle.Location = New System.Drawing.Point(10, 118)
		Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = false
		Me.DgrDetalle.MuestraGrupo = false
		Me.DgrDetalle.MuestraTitulo = false
		Me.DgrDetalle.Name = "DgrDetalle"
		Me.DgrDetalle.P_Edicion = 1
		Me.DgrDetalle.Size = New System.Drawing.Size(340, 164)
		Me.DgrDetalle.SoloLectura = false
		Me.DgrDetalle.SoloLecturaW = false
		Me.DgrDetalle.TabIndex = 31
		Me.DgrDetalle.TeclaMaestro = false
		Me.DgrDetalle.Titulo = Nothing
		Me.DgrDetalle.ValidaCeros = true
		Me.DgrDetalle.Visible = false
		'
		'LblDescripcion
		'
		Me.LblDescripcion.Location = New System.Drawing.Point(63, 41)
		Me.LblDescripcion.Name = "LblDescripcion"
		Me.LblDescripcion.P_Defecto = CType(0,Byte)
		Me.LblDescripcion.P_Edicion = 1
		Me.LblDescripcion.Size = New System.Drawing.Size(0, 13)
		Me.LblDescripcion.TabIndex = 30
		Me.LblDescripcion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboMUtilidad
		'
		Me.CboMUtilidad.EnterMoveNextControl = true
		Me.CboMUtilidad.Location = New System.Drawing.Point(66, 18)
		Me.CboMUtilidad.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboMUtilidad.Name = "CboMUtilidad"
		Me.CboMUtilidad.P_Defecto = CType(0,Byte)
		Me.CboMUtilidad.P_Edicion = 1
		Me.CboMUtilidad.P_HgiNavegar = Nothing
		Me.CboMUtilidad.P_OcultarColumna0 = true
		Me.CboMUtilidad.P_OcultarColumna2 = true
		Me.CboMUtilidad.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.CboMUtilidad.Properties.Appearance.Options.UseFont = true
		Me.CboMUtilidad.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboMUtilidad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboMUtilidad.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboMUtilidad.Size = New System.Drawing.Size(343, 20)
		Me.CboMUtilidad.TabIndex = 29
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(3, 23)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0,Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(35, 13)
		Me.HgiLabel1.TabIndex = 28
		Me.HgiLabel1.Text = "Utilidad"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CmdConsulta
		'
		Me.CmdConsulta.DeshabilitaM = true
		Me.CmdConsulta.Location = New System.Drawing.Point(446, 13)
		Me.CmdConsulta.Name = "CmdConsulta"
		Me.CmdConsulta.Oculta = false
		Me.CmdConsulta.P_Edicion = 1
		Me.CmdConsulta.Size = New System.Drawing.Size(63, 33)
		Me.CmdConsulta.TabIndex = 26
		Me.CmdConsulta.Text = "Ejecutar"
		'
		'FrmUtilidades
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackColor = System.Drawing.Color.WhiteSmoke
		Me.ClientSize = New System.Drawing.Size(588, 411)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.PanelPPal)
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmUtilidades"
		Me.Text = "Utilidades Generales"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelPPal.ResumeLayout(false)
		Me.PanelPPal.PerformLayout
		CType(Me.ChkActualizaCuota.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkEliminarTodo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.GBRecomendación.ResumeLayout(false)
		Me.GBFecha.ResumeLayout(false)
		Me.GBFecha.PerformLayout
		CType(Me.DatFechaF.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaF.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaI.Properties.CalendarTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DatFechaI.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DgrSaldosCartera,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.CboAno.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.CboMUtilidad.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblDescripcion As FworkHgi.HgiLabel
    Friend WithEvents DgrDetalle As HgiGrid
    Friend WithEvents CboAno As HgiCombo
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents DgrSaldosCartera As HgiGrid
    Friend WithEvents CboMUtilidad As HgiComboMultiple
    Friend WithEvents GBFecha As GroupBox
    Friend WithEvents DatFechaF As HgiFecha
    Friend WithEvents DatFechaI As HgiFecha
    Friend WithEvents LblFechaF As HgiLabel
    Friend WithEvents LblFechaI As HgiLabel
    Friend WithEvents Label1 As Label
    Friend WithEvents GBRecomendación As HgiGroup
    Friend WithEvents Label3 As Label
    Friend WithEvents TblTransaccion As HgiComboTabla
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents ChkEliminarTodo As HgiCheck
	Friend WithEvents ChkActualizaCuota As HgiCheck
	Friend WithEvents Label5 As Label
End Class
