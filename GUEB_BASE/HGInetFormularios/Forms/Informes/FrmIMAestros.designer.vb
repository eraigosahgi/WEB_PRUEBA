Option Explicit On
Option Strict On

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIMaestros
    'Inherits System.Windows.Forms.Form
    Inherits DevExpress.XtraEditors.XtraForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIMaestros))
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.Fuente = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtFuenteNom = New FworkHgi.HgiText()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkPV = New FworkHgi.HgiCheck()
        Me.SpnAncho8 = New FworkHgi.HgiSpn()
        Me.SpnAncho7 = New FworkHgi.HgiSpn()
        Me.LblColumna8 = New FworkHgi.HgiLabel()
        Me.CboColumna8 = New FworkHgi.HgiCombo()
        Me.LblColumna7 = New FworkHgi.HgiLabel()
        Me.CboColumna7 = New FworkHgi.HgiCombo()
        Me.SpnAncho6 = New FworkHgi.HgiSpn()
        Me.SpnAncho5 = New FworkHgi.HgiSpn()
        Me.SpnAncho4 = New FworkHgi.HgiSpn()
        Me.SpnAncho3 = New FworkHgi.HgiSpn()
        Me.SpnAncho2 = New FworkHgi.HgiSpn()
        Me.SpnAncho1 = New FworkHgi.HgiSpn()
        Me.LblColumna6 = New FworkHgi.HgiLabel()
        Me.CboColumna6 = New FworkHgi.HgiCombo()
        Me.LblColumna5 = New FworkHgi.HgiLabel()
        Me.CboColumna5 = New FworkHgi.HgiCombo()
        Me.LblColumna4 = New FworkHgi.HgiLabel()
        Me.CboColumna4 = New FworkHgi.HgiCombo()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.LblColumna3 = New FworkHgi.HgiLabel()
        Me.CboColumna3 = New FworkHgi.HgiCombo()
        Me.LblColumna2 = New FworkHgi.HgiLabel()
        Me.CboColumna2 = New FworkHgi.HgiCombo()
        Me.TxtFuenteTam = New FworkHgi.HgiText()
        Me.GBInforme = New System.Windows.Forms.GroupBox()
        Me.Informe = New FworkHgi.HgiInforme()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.FontDialog1 = New System.Windows.Forms.FontDialog()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtFuenteNom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkPV.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho8.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho7.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna8.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna7.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnAncho1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFuenteTam.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GBInforme.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnGenerar
        '
        Me.BtnGenerar.Location = New System.Drawing.Point(602, 339)
        Me.BtnGenerar.Name = "BtnGenerar"
        Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerar.TabIndex = 3
        Me.BtnGenerar.Text = "Generar"
        Me.BtnGenerar.UseVisualStyleBackColor = True
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Intervalo)
        Me.PanelPpal.Controls.Add(Me.Fuente)
        Me.PanelPpal.Controls.Add(Me.TxtFuenteNom)
        Me.PanelPpal.Controls.Add(Me.GroupBox1)
        Me.PanelPpal.Controls.Add(Me.TxtFuenteTam)
        Me.PanelPpal.Controls.Add(Me.GBInforme)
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(720, 396)
        Me.PanelPpal.TabIndex = 1
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(16, 267)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 113
        '
        'Fuente
        '
        Me.Fuente.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleCenter
        Me.Fuente.Location = New System.Drawing.Point(650, 286)
        Me.Fuente.Name = "Fuente"
        Me.Fuente.Size = New System.Drawing.Size(30, 19)
        Me.Fuente.TabIndex = 110
        Me.Fuente.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        '
        'TxtFuenteNom
        '
        Me.TxtFuenteNom.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtFuenteNom.EnterMoveNextControl = True
        Me.TxtFuenteNom.Location = New System.Drawing.Point(604, 264)
        Me.TxtFuenteNom.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtFuenteNom.Name = "TxtFuenteNom"
        Me.TxtFuenteNom.P_Defecto = CType(0, Byte)
        Me.TxtFuenteNom.P_Edicion = 1
        Me.TxtFuenteNom.P_HgiNavegar = Nothing
        Me.TxtFuenteNom.P_Muestra = False
        Me.TxtFuenteNom.P_Tabla = ""
        Me.TxtFuenteNom.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFuenteNom.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtFuenteNom.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFuenteNom.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFuenteNom.Properties.Appearance.Options.UseFont = True
        Me.TxtFuenteNom.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFuenteNom.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFuenteNom.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuenteNom.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtFuenteNom.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtFuenteNom.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtFuenteNom.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtFuenteNom.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFuenteNom.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFuenteNom.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFuenteNom.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFuenteNom.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuenteNom.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFuenteNom.Size = New System.Drawing.Size(104, 20)
        Me.TxtFuenteNom.TabIndex = 112
        Me.TxtFuenteNom.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.SpnAncho8)
        Me.GroupBox1.Controls.Add(Me.SpnAncho7)
        Me.GroupBox1.Controls.Add(Me.LblColumna8)
        Me.GroupBox1.Controls.Add(Me.CboColumna8)
        Me.GroupBox1.Controls.Add(Me.LblColumna7)
        Me.GroupBox1.Controls.Add(Me.CboColumna7)
        Me.GroupBox1.Controls.Add(Me.SpnAncho6)
        Me.GroupBox1.Controls.Add(Me.SpnAncho5)
        Me.GroupBox1.Controls.Add(Me.SpnAncho4)
        Me.GroupBox1.Controls.Add(Me.SpnAncho3)
        Me.GroupBox1.Controls.Add(Me.SpnAncho2)
        Me.GroupBox1.Controls.Add(Me.SpnAncho1)
        Me.GroupBox1.Controls.Add(Me.LblColumna6)
        Me.GroupBox1.Controls.Add(Me.CboColumna6)
        Me.GroupBox1.Controls.Add(Me.LblColumna5)
        Me.GroupBox1.Controls.Add(Me.CboColumna5)
        Me.GroupBox1.Controls.Add(Me.LblColumna4)
        Me.GroupBox1.Controls.Add(Me.CboColumna4)
        Me.GroupBox1.Controls.Add(Me.LblColumna1)
        Me.GroupBox1.Controls.Add(Me.CboColumna1)
        Me.GroupBox1.Controls.Add(Me.LblColumna3)
        Me.GroupBox1.Controls.Add(Me.CboColumna3)
        Me.GroupBox1.Controls.Add(Me.LblColumna2)
        Me.GroupBox1.Controls.Add(Me.CboColumna2)
        Me.GroupBox1.Controls.Add(Me.ChkPV)
        Me.GroupBox1.Location = New System.Drawing.Point(199, 259)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(381, 127)
        Me.GroupBox1.TabIndex = 2
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        '
        'ChkPV
        '
        Me.ChkPV.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ChkPV.DeshabilitaM = True
        Me.ChkPV.Location = New System.Drawing.Point(194, 83)
        Me.ChkPV.Name = "ChkPV"
        Me.ChkPV.P_Edicion = -1
        Me.ChkPV.Properties.AutoHeight = False
        Me.ChkPV.Properties.AutoWidth = True
        Me.ChkPV.Properties.Caption = "Punto de Venta"
        Me.ChkPV.Size = New System.Drawing.Size(96, 19)
        ToolTipItem1.Text = "Se tendran en cuenta las transaccion tipo punto de venta para la generación del i" &
    "nforme."
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkPV.SuperTip = SuperToolTip1
        Me.ChkPV.TabIndex = 25
        Me.ChkPV.Visible = False
        '
        'SpnAncho8
        '
        Me.SpnAncho8.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho8.Location = New System.Drawing.Point(333, 82)
        Me.SpnAncho8.Name = "SpnAncho8"
        Me.SpnAncho8.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho8.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho8.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho8.TabIndex = 24
        '
        'SpnAncho7
        '
        Me.SpnAncho7.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho7.Location = New System.Drawing.Point(333, 61)
        Me.SpnAncho7.Name = "SpnAncho7"
        Me.SpnAncho7.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho7.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho7.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho7.TabIndex = 21
        '
        'LblColumna8
        '
        Me.LblColumna8.Location = New System.Drawing.Point(194, 82)
        Me.LblColumna8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna8.Name = "LblColumna8"
        Me.LblColumna8.P_Defecto = CType(0, Byte)
        Me.LblColumna8.P_Edicion = -1
        Me.LblColumna8.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna8.TabIndex = 22
        Me.LblColumna8.Text = "Columna 8"
        Me.LblColumna8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna8
        '
        Me.CboColumna8.EditValue = ""
        Me.CboColumna8.EnterMoveNextControl = True
        Me.CboColumna8.Location = New System.Drawing.Point(257, 82)
        Me.CboColumna8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna8.Name = "CboColumna8"
        Me.CboColumna8.P_Defecto = CType(0, Byte)
        Me.CboColumna8.P_Edicion = -1
        Me.CboColumna8.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna8.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna8.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna8.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna8.Properties.Appearance.Options.UseFont = True
        Me.CboColumna8.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna8.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna8.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna8.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna8.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna8.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna8.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna8.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna8.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna8.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna8.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna8.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna8.Properties.Sorted = True
        Me.CboColumna8.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna8.TabIndex = 23
        Me.CboColumna8.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna7
        '
        Me.LblColumna7.Location = New System.Drawing.Point(194, 61)
        Me.LblColumna7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna7.Name = "LblColumna7"
        Me.LblColumna7.P_Defecto = CType(0, Byte)
        Me.LblColumna7.P_Edicion = -1
        Me.LblColumna7.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna7.TabIndex = 19
        Me.LblColumna7.Text = "Columna 7"
        Me.LblColumna7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna7
        '
        Me.CboColumna7.EditValue = ""
        Me.CboColumna7.EnterMoveNextControl = True
        Me.CboColumna7.Location = New System.Drawing.Point(257, 61)
        Me.CboColumna7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna7.Name = "CboColumna7"
        Me.CboColumna7.P_Defecto = CType(0, Byte)
        Me.CboColumna7.P_Edicion = -1
        Me.CboColumna7.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna7.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna7.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna7.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna7.Properties.Appearance.Options.UseFont = True
        Me.CboColumna7.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna7.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna7.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna7.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna7.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna7.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna7.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna7.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna7.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna7.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna7.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna7.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna7.Properties.Sorted = True
        Me.CboColumna7.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna7.TabIndex = 20
        Me.CboColumna7.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'SpnAncho6
        '
        Me.SpnAncho6.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho6.Location = New System.Drawing.Point(333, 40)
        Me.SpnAncho6.Name = "SpnAncho6"
        Me.SpnAncho6.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho6.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho6.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho6.TabIndex = 18
        '
        'SpnAncho5
        '
        Me.SpnAncho5.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho5.Location = New System.Drawing.Point(333, 19)
        Me.SpnAncho5.Name = "SpnAncho5"
        Me.SpnAncho5.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho5.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho5.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho5.TabIndex = 15
        '
        'SpnAncho4
        '
        Me.SpnAncho4.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho4.Location = New System.Drawing.Point(149, 82)
        Me.SpnAncho4.Name = "SpnAncho4"
        Me.SpnAncho4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho4.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho4.TabIndex = 12
        '
        'SpnAncho3
        '
        Me.SpnAncho3.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho3.Location = New System.Drawing.Point(149, 61)
        Me.SpnAncho3.Name = "SpnAncho3"
        Me.SpnAncho3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho3.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho3.TabIndex = 9
        '
        'SpnAncho2
        '
        Me.SpnAncho2.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho2.Location = New System.Drawing.Point(149, 40)
        Me.SpnAncho2.Name = "SpnAncho2"
        Me.SpnAncho2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho2.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho2.TabIndex = 6
        '
        'SpnAncho1
        '
        Me.SpnAncho1.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnAncho1.Location = New System.Drawing.Point(149, 19)
        Me.SpnAncho1.Name = "SpnAncho1"
        Me.SpnAncho1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.SpnAncho1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnAncho1.Size = New System.Drawing.Size(38, 20)
        Me.SpnAncho1.TabIndex = 3
        '
        'LblColumna6
        '
        Me.LblColumna6.Location = New System.Drawing.Point(194, 40)
        Me.LblColumna6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna6.Name = "LblColumna6"
        Me.LblColumna6.P_Defecto = CType(0, Byte)
        Me.LblColumna6.P_Edicion = -1
        Me.LblColumna6.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna6.TabIndex = 16
        Me.LblColumna6.Text = "Columna 6"
        Me.LblColumna6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna6
        '
        Me.CboColumna6.EditValue = ""
        Me.CboColumna6.EnterMoveNextControl = True
        Me.CboColumna6.Location = New System.Drawing.Point(257, 40)
        Me.CboColumna6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna6.Name = "CboColumna6"
        Me.CboColumna6.P_Defecto = CType(0, Byte)
        Me.CboColumna6.P_Edicion = -1
        Me.CboColumna6.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna6.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna6.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna6.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna6.Properties.Appearance.Options.UseFont = True
        Me.CboColumna6.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna6.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna6.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna6.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna6.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna6.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna6.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna6.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna6.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna6.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna6.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna6.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna6.Properties.Sorted = True
        Me.CboColumna6.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna6.TabIndex = 17
        Me.CboColumna6.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna5
        '
        Me.LblColumna5.Location = New System.Drawing.Point(194, 19)
        Me.LblColumna5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna5.Name = "LblColumna5"
        Me.LblColumna5.P_Defecto = CType(0, Byte)
        Me.LblColumna5.P_Edicion = -1
        Me.LblColumna5.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna5.TabIndex = 13
        Me.LblColumna5.Text = "Columna 5"
        Me.LblColumna5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna5
        '
        Me.CboColumna5.EditValue = ""
        Me.CboColumna5.EnterMoveNextControl = True
        Me.CboColumna5.Location = New System.Drawing.Point(257, 19)
        Me.CboColumna5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna5.Name = "CboColumna5"
        Me.CboColumna5.P_Defecto = CType(0, Byte)
        Me.CboColumna5.P_Edicion = -1
        Me.CboColumna5.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna5.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna5.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna5.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna5.Properties.Appearance.Options.UseFont = True
        Me.CboColumna5.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna5.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna5.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna5.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna5.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna5.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna5.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna5.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna5.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna5.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna5.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna5.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna5.Properties.Sorted = True
        Me.CboColumna5.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna5.TabIndex = 14
        Me.CboColumna5.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna4
        '
        Me.LblColumna4.Location = New System.Drawing.Point(10, 82)
        Me.LblColumna4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna4.Name = "LblColumna4"
        Me.LblColumna4.P_Defecto = CType(0, Byte)
        Me.LblColumna4.P_Edicion = -1
        Me.LblColumna4.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna4.TabIndex = 10
        Me.LblColumna4.Text = "Columna 4"
        Me.LblColumna4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna4
        '
        Me.CboColumna4.EditValue = ""
        Me.CboColumna4.EnterMoveNextControl = True
        Me.CboColumna4.Location = New System.Drawing.Point(73, 82)
        Me.CboColumna4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna4.Name = "CboColumna4"
        Me.CboColumna4.P_Defecto = CType(0, Byte)
        Me.CboColumna4.P_Edicion = -1
        Me.CboColumna4.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna4.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna4.Properties.Appearance.Options.UseFont = True
        Me.CboColumna4.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna4.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna4.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna4.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna4.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna4.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna4.Properties.Sorted = True
        Me.CboColumna4.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna4.TabIndex = 11
        Me.CboColumna4.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(10, 19)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = -1
        Me.LblColumna1.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna1.TabIndex = 1
        Me.LblColumna1.Text = "Columna 1"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = ""
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(73, 19)
        Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna1.Name = "CboColumna1"
        Me.CboColumna1.P_Defecto = CType(0, Byte)
        Me.CboColumna1.P_Edicion = -1
        Me.CboColumna1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna1.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna1.Properties.Appearance.Options.UseFont = True
        Me.CboColumna1.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna1.Properties.Sorted = True
        Me.CboColumna1.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna1.TabIndex = 2
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna3
        '
        Me.LblColumna3.Location = New System.Drawing.Point(10, 61)
        Me.LblColumna3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna3.Name = "LblColumna3"
        Me.LblColumna3.P_Defecto = CType(0, Byte)
        Me.LblColumna3.P_Edicion = -1
        Me.LblColumna3.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna3.TabIndex = 7
        Me.LblColumna3.Text = "Columna 3"
        Me.LblColumna3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna3
        '
        Me.CboColumna3.EditValue = ""
        Me.CboColumna3.EnterMoveNextControl = True
        Me.CboColumna3.Location = New System.Drawing.Point(73, 61)
        Me.CboColumna3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna3.Name = "CboColumna3"
        Me.CboColumna3.P_Defecto = CType(0, Byte)
        Me.CboColumna3.P_Edicion = -1
        Me.CboColumna3.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna3.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna3.Properties.Appearance.Options.UseFont = True
        Me.CboColumna3.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna3.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna3.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna3.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna3.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna3.Properties.Items.AddRange(New Object() {""})
        Me.CboColumna3.Properties.Sorted = True
        Me.CboColumna3.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna3.TabIndex = 8
        Me.CboColumna3.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LblColumna2
        '
        Me.LblColumna2.Location = New System.Drawing.Point(10, 40)
        Me.LblColumna2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna2.Name = "LblColumna2"
        Me.LblColumna2.P_Defecto = CType(0, Byte)
        Me.LblColumna2.P_Edicion = -1
        Me.LblColumna2.Size = New System.Drawing.Size(50, 20)
        Me.LblColumna2.TabIndex = 4
        Me.LblColumna2.Text = "Columna 2"
        Me.LblColumna2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna2
        '
        Me.CboColumna2.EditValue = ""
        Me.CboColumna2.EnterMoveNextControl = True
        Me.CboColumna2.Location = New System.Drawing.Point(73, 40)
        Me.CboColumna2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna2.Name = "CboColumna2"
        Me.CboColumna2.P_Defecto = CType(0, Byte)
        Me.CboColumna2.P_Edicion = -1
        Me.CboColumna2.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna2.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna2.Properties.Appearance.Options.UseFont = True
        Me.CboColumna2.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna2.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna2.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna2.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna2.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna2.Properties.Items.AddRange(New Object() {"SUBTOTAL", "VALOR"})
        Me.CboColumna2.Properties.Sorted = True
        Me.CboColumna2.Size = New System.Drawing.Size(75, 20)
        Me.CboColumna2.TabIndex = 5
        Me.CboColumna2.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'TxtFuenteTam
        '
        Me.TxtFuenteTam.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtFuenteTam.EnterMoveNextControl = True
        Me.TxtFuenteTam.Location = New System.Drawing.Point(604, 285)
        Me.TxtFuenteTam.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtFuenteTam.Name = "TxtFuenteTam"
        Me.TxtFuenteTam.P_Defecto = CType(0, Byte)
        Me.TxtFuenteTam.P_Edicion = 1
        Me.TxtFuenteTam.P_HgiNavegar = Nothing
        Me.TxtFuenteTam.P_Muestra = False
        Me.TxtFuenteTam.P_Tabla = ""
        Me.TxtFuenteTam.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFuenteTam.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtFuenteTam.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFuenteTam.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFuenteTam.Properties.Appearance.Options.UseFont = True
        Me.TxtFuenteTam.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFuenteTam.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFuenteTam.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuenteTam.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtFuenteTam.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtFuenteTam.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtFuenteTam.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtFuenteTam.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFuenteTam.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFuenteTam.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFuenteTam.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFuenteTam.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFuenteTam.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFuenteTam.Size = New System.Drawing.Size(41, 20)
        Me.TxtFuenteTam.TabIndex = 111
        Me.TxtFuenteTam.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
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
        Me.Informe.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Informe.Location = New System.Drawing.Point(6, 12)
        Me.Informe.Name = "Informe"
        Me.Informe.P_Funcion = CType(0, Byte)
        Me.Informe.Size = New System.Drawing.Size(664, 68)
        Me.Informe.TabIndex = 0
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 92)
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
        'LblTitulo
        '
        Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LblTitulo.Appearance.Options.UseTextOptions = True
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(247, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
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
        Me.PanelTitulo.TabIndex = 0
        '
        'FrmIMaestros
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(724, 446)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmIMaestros"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Informes Maestros"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.TxtFuenteNom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkPV.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho8.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho7.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna8.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna7.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnAncho1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFuenteTam.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GBInforme.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.PanelTitulo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GBInforme As System.Windows.Forms.GroupBox
    Public WithEvents Informe As FworkHgi.HgiInforme
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents LblColumna6 As FworkHgi.HgiLabel
    Public WithEvents CboColumna6 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna5 As FworkHgi.HgiLabel
    Public WithEvents CboColumna5 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna4 As FworkHgi.HgiLabel
    Public WithEvents CboColumna4 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna1 As FworkHgi.HgiLabel
    Public WithEvents CboColumna1 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna3 As FworkHgi.HgiLabel
    Public WithEvents CboColumna3 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna2 As FworkHgi.HgiLabel
    Public WithEvents CboColumna2 As FworkHgi.HgiCombo
    Public WithEvents SpnAncho6 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho5 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho4 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho3 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho2 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho1 As FworkHgi.HgiSpn
    Friend WithEvents Fuente As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents FontDialog1 As System.Windows.Forms.FontDialog
    Public WithEvents TxtFuenteNom As FworkHgi.HgiText
    Public WithEvents TxtFuenteTam As FworkHgi.HgiText
    Public WithEvents SpnAncho8 As FworkHgi.HgiSpn
    Public WithEvents SpnAncho7 As FworkHgi.HgiSpn
    Friend WithEvents LblColumna8 As FworkHgi.HgiLabel
    Public WithEvents CboColumna8 As FworkHgi.HgiCombo
    Friend WithEvents LblColumna7 As FworkHgi.HgiLabel
    Public WithEvents CboColumna7 As FworkHgi.HgiCombo
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents ChkPV As FworkHgi.HgiCheck
End Class
