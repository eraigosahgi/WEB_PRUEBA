Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmReferencias

#Region "Código generado por el Diseñador de Windows Forms "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReferencias))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.ChkMarcado = New FworkHgi.HgiCheck()
        Me.HgiLabel67 = New FworkHgi.HgiLabel()
        Me.CboValidacion = New FworkHgi.HgiComboMultiple()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.DatFecha4 = New FworkHgi.HgiFecha()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.DatFecha3 = New FworkHgi.HgiFecha()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.DatFecha2 = New FworkHgi.HgiFecha()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.DatFecha1 = New FworkHgi.HgiFecha()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.ChkConcatena = New FworkHgi.HgiCheck()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.LblTxtCapacidad = New FworkHgi.HgiLblTxt()
        Me.LblTxtTComb = New FworkHgi.HgiLblTxt()
        Me.LblTxtControl = New FworkHgi.HgiLblTxt()
        Me.LblTxtMastil = New FworkHgi.HgiLblTxt()
        Me.LblTxtControlActual = New FworkHgi.HgiLblTxt()
        Me.LblTxtChasis = New FworkHgi.HgiLblTxt()
        Me.LblTxtMotor = New FworkHgi.HgiLblTxt()
        Me.LblTxtSerie = New FworkHgi.HgiLblTxt()
        Me.LblTxtModelo = New FworkHgi.HgiLblTxt()
        Me.TblLineaRef = New FworkHgi.HgiComboTabla()
        Me.TblMarcaRef = New FworkHgi.HgiComboTabla()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkMarcado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboValidacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkConcatena.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(14, 386)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 60)
        Me.HgiNavegar1.TabIndex = 30
        '
        'ColorFondo3
        '
        Me.ColorFondo3.Alpha = 255
        Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo3.Parent = Nothing
        '
        'ColorFondo4
        '
        Me.ColorFondo4.Alpha = 255
        Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo4.Parent = Nothing
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(12, 42)
        Me.XtraTabControl1.LookAndFeel.UseWindowsXPTheme = True
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(496, 323)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(470, 321)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.ChkMarcado)
        Me.PanelPpal.Controls.Add(Me.HgiLabel67)
        Me.PanelPpal.Controls.Add(Me.CboValidacion)
        Me.PanelPpal.Controls.Add(Me.TblTercero)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.ChkConcatena)
        Me.PanelPpal.Controls.Add(Me.DatFecha)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.LblTxtCapacidad)
        Me.PanelPpal.Controls.Add(Me.LblTxtTComb)
        Me.PanelPpal.Controls.Add(Me.LblTxtControl)
        Me.PanelPpal.Controls.Add(Me.LblTxtMastil)
        Me.PanelPpal.Controls.Add(Me.LblTxtControlActual)
        Me.PanelPpal.Controls.Add(Me.LblTxtChasis)
        Me.PanelPpal.Controls.Add(Me.LblTxtMotor)
        Me.PanelPpal.Controls.Add(Me.LblTxtSerie)
        Me.PanelPpal.Controls.Add(Me.LblTxtModelo)
        Me.PanelPpal.Controls.Add(Me.TblLineaRef)
        Me.PanelPpal.Controls.Add(Me.TblMarcaRef)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(470, 321)
        Me.PanelPpal.TabIndex = 0
        '
        'ChkMarcado
        '
        Me.ChkMarcado.DeshabilitaM = True
        Me.ChkMarcado.Location = New System.Drawing.Point(250, 221)
        Me.ChkMarcado.Name = "ChkMarcado"
        Me.ChkMarcado.P_Edicion = 1
        Me.ChkMarcado.Properties.Appearance.ForeColor = System.Drawing.SystemColors.ControlText
        Me.ChkMarcado.Properties.Appearance.Options.UseForeColor = True
        Me.ChkMarcado.Properties.AutoHeight = False
        Me.ChkMarcado.Properties.AutoWidth = True
        Me.ChkMarcado.Properties.Caption = "Marcado"
        Me.ChkMarcado.Size = New System.Drawing.Size(63, 19)
        Me.ChkMarcado.TabIndex = 17
        '
        'HgiLabel67
        '
        Me.HgiLabel67.Location = New System.Drawing.Point(4, 224)
        Me.HgiLabel67.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel67.Name = "HgiLabel67"
        Me.HgiLabel67.P_Defecto = CType(0, Byte)
        Me.HgiLabel67.P_Edicion = 1
        Me.HgiLabel67.Size = New System.Drawing.Size(47, 20)
        Me.HgiLabel67.TabIndex = 13
        Me.HgiLabel67.Text = "validacion"
        Me.HgiLabel67.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboValidacion
        '
        Me.CboValidacion.EnterMoveNextControl = True
        Me.CboValidacion.Location = New System.Drawing.Point(76, 224)
        Me.CboValidacion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboValidacion.Name = "CboValidacion"
        Me.CboValidacion.P_Defecto = CType(0, Byte)
        Me.CboValidacion.P_Edicion = 1
        Me.CboValidacion.P_HgiNavegar = Me.HgiNavegar1
        Me.CboValidacion.P_OcultarColumna0 = True
        Me.CboValidacion.P_OcultarColumna2 = True
        Me.CboValidacion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboValidacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboValidacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboValidacion.Properties.Appearance.Options.UseBackColor = True
        Me.CboValidacion.Properties.Appearance.Options.UseFont = True
        Me.CboValidacion.Properties.Appearance.Options.UseForeColor = True
        Me.CboValidacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboValidacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboValidacion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboValidacion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboValidacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboValidacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboValidacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboValidacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboValidacion.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboValidacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboValidacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboValidacion.Size = New System.Drawing.Size(83, 20)
        Me.CboValidacion.TabIndex = 16
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(4, 96)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = 1
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(309, 20)
        Me.TblTercero.TabIndex = 5
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.DatFecha4)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel6)
        Me.HgiGroup1.Controls.Add(Me.DatFecha3)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel7)
        Me.HgiGroup1.Controls.Add(Me.DatFecha2)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel5)
        Me.HgiGroup1.Controls.Add(Me.DatFecha1)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel4)
        Me.HgiGroup1.Location = New System.Drawing.Point(4, 252)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(298, 57)
        Me.HgiGroup1.TabIndex = 25
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Fechas"
        '
        'DatFecha4
        '
        Me.DatFecha4.EditValue = Nothing
        Me.DatFecha4.EnterMoveNextControl = True
        Me.DatFecha4.Location = New System.Drawing.Point(210, 33)
        Me.DatFecha4.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha4.Name = "DatFecha4"
        Me.DatFecha4.P_Defecto = CType(0, Byte)
        Me.DatFecha4.P_HgiNavegar = Nothing
        Me.DatFecha4.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha4.Properties.Appearance.Options.UseFont = True
        Me.DatFecha4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha4.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha4.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha4.Size = New System.Drawing.Size(82, 20)
        Me.DatFecha4.TabIndex = 21
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(159, 40)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(38, 13)
        Me.HgiLabel6.TabIndex = 5
        Me.HgiLabel6.Text = "Fecha 4"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha3
        '
        Me.DatFecha3.EditValue = Nothing
        Me.DatFecha3.EnterMoveNextControl = True
        Me.DatFecha3.Location = New System.Drawing.Point(210, 12)
        Me.DatFecha3.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha3.Name = "DatFecha3"
        Me.DatFecha3.P_Defecto = CType(0, Byte)
        Me.DatFecha3.P_HgiNavegar = Nothing
        Me.DatFecha3.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha3.Properties.Appearance.Options.UseFont = True
        Me.DatFecha3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha3.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha3.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha3.Size = New System.Drawing.Size(82, 20)
        Me.DatFecha3.TabIndex = 20
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(159, 19)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(38, 13)
        Me.HgiLabel7.TabIndex = 4
        Me.HgiLabel7.Text = "Fecha 3"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha2
        '
        Me.DatFecha2.EditValue = Nothing
        Me.DatFecha2.EnterMoveNextControl = True
        Me.DatFecha2.Location = New System.Drawing.Point(74, 33)
        Me.DatFecha2.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha2.Name = "DatFecha2"
        Me.DatFecha2.P_Defecto = CType(0, Byte)
        Me.DatFecha2.P_HgiNavegar = Nothing
        Me.DatFecha2.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha2.Properties.Appearance.Options.UseFont = True
        Me.DatFecha2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha2.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha2.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha2.Size = New System.Drawing.Size(82, 20)
        Me.DatFecha2.TabIndex = 19
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(6, 40)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(38, 13)
        Me.HgiLabel5.TabIndex = 1
        Me.HgiLabel5.Text = "Fecha 2"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha1
        '
        Me.DatFecha1.EditValue = Nothing
        Me.DatFecha1.EnterMoveNextControl = True
        Me.DatFecha1.Location = New System.Drawing.Point(74, 12)
        Me.DatFecha1.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha1.Name = "DatFecha1"
        Me.DatFecha1.P_Defecto = CType(0, Byte)
        Me.DatFecha1.P_HgiNavegar = Nothing
        Me.DatFecha1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha1.Properties.Appearance.Options.UseFont = True
        Me.DatFecha1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha1.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha1.Size = New System.Drawing.Size(82, 20)
        Me.DatFecha1.TabIndex = 18
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(6, 19)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(38, 13)
        Me.HgiLabel4.TabIndex = 0
        Me.HgiLabel4.Text = "Fecha 1"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkConcatena
        '
        Me.ChkConcatena.DeshabilitaM = True
        Me.ChkConcatena.EditValue = True
        Me.ChkConcatena.Location = New System.Drawing.Point(276, 12)
        Me.ChkConcatena.Name = "ChkConcatena"
        Me.ChkConcatena.P_Edicion = 1
        Me.ChkConcatena.Properties.AutoHeight = False
        Me.ChkConcatena.Properties.AutoWidth = True
        Me.ChkConcatena.Properties.Caption = "Concatena"
        Me.ChkConcatena.Size = New System.Drawing.Size(74, 19)
        Me.ChkConcatena.TabIndex = 4
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(230, 202)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(80, 20)
        Me.DatFecha.TabIndex = 15
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(163, 202)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 13)
        Me.HgiLabel3.TabIndex = 19
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblTxtCapacidad
        '
        Me.LblTxtCapacidad.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtCapacidad.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtCapacidad.Location = New System.Drawing.Point(4, 202)
        Me.LblTxtCapacidad.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtCapacidad.Name = "LblTxtCapacidad"
        Me.LblTxtCapacidad.P_Defecto = CType(0, Byte)
        Me.LblTxtCapacidad.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtCapacidad.TabIndex = 14
        Me.LblTxtCapacidad.titulo = "Capacidad"
        '
        'LblTxtTComb
        '
        Me.LblTxtTComb.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtTComb.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtTComb.Location = New System.Drawing.Point(158, 181)
        Me.LblTxtTComb.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtTComb.Name = "LblTxtTComb"
        Me.LblTxtTComb.P_Defecto = CType(0, Byte)
        Me.LblTxtTComb.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtTComb.TabIndex = 13
        Me.LblTxtTComb.titulo = "T.Combustib"
        '
        'LblTxtControl
        '
        Me.LblTxtControl.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtControl.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtControl.Location = New System.Drawing.Point(158, 160)
        Me.LblTxtControl.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtControl.Name = "LblTxtControl"
        Me.LblTxtControl.P_Defecto = CType(0, Byte)
        Me.LblTxtControl.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtControl.TabIndex = 11
        Me.LblTxtControl.titulo = "Control"
        '
        'LblTxtMastil
        '
        Me.LblTxtMastil.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtMastil.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtMastil.Location = New System.Drawing.Point(158, 139)
        Me.LblTxtMastil.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtMastil.Name = "LblTxtMastil"
        Me.LblTxtMastil.P_Defecto = CType(0, Byte)
        Me.LblTxtMastil.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtMastil.TabIndex = 9
        Me.LblTxtMastil.titulo = "Mastil"
        '
        'LblTxtControlActual
        '
        Me.LblTxtControlActual.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtControlActual.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtControlActual.Location = New System.Drawing.Point(158, 118)
        Me.LblTxtControlActual.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtControlActual.Name = "LblTxtControlActual"
        Me.LblTxtControlActual.P_Defecto = CType(0, Byte)
        Me.LblTxtControlActual.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtControlActual.TabIndex = 7
        Me.LblTxtControlActual.titulo = "C.Actual"
        '
        'LblTxtChasis
        '
        Me.LblTxtChasis.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtChasis.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtChasis.Location = New System.Drawing.Point(4, 181)
        Me.LblTxtChasis.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtChasis.Name = "LblTxtChasis"
        Me.LblTxtChasis.P_Defecto = CType(0, Byte)
        Me.LblTxtChasis.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtChasis.TabIndex = 12
        Me.LblTxtChasis.titulo = "Chasis"
        '
        'LblTxtMotor
        '
        Me.LblTxtMotor.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtMotor.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtMotor.Location = New System.Drawing.Point(4, 160)
        Me.LblTxtMotor.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtMotor.Name = "LblTxtMotor"
        Me.LblTxtMotor.P_Defecto = CType(1, Byte)
        Me.LblTxtMotor.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtMotor.TabIndex = 10
        Me.LblTxtMotor.titulo = "Motor"
        '
        'LblTxtSerie
        '
        Me.LblTxtSerie.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtSerie.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtSerie.Location = New System.Drawing.Point(4, 139)
        Me.LblTxtSerie.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtSerie.Name = "LblTxtSerie"
        Me.LblTxtSerie.P_Defecto = CType(0, Byte)
        Me.LblTxtSerie.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtSerie.TabIndex = 8
        Me.LblTxtSerie.titulo = "Serie"
        '
        'LblTxtModelo
        '
        Me.LblTxtModelo.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtModelo.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtModelo.Location = New System.Drawing.Point(4, 118)
        Me.LblTxtModelo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtModelo.Name = "LblTxtModelo"
        Me.LblTxtModelo.P_Defecto = CType(0, Byte)
        Me.LblTxtModelo.Size = New System.Drawing.Size(155, 20)
        Me.LblTxtModelo.TabIndex = 6
        Me.LblTxtModelo.titulo = "Modelo"
        '
        'TblLineaRef
        '
        Me.TblLineaRef._EsConsulta = False
        Me.TblLineaRef._EsGrid = False
        Me.TblLineaRef._EsPersonaliza = False
        Me.TblLineaRef._EsTactil = False
        Me.TblLineaRef.BackColor = System.Drawing.Color.Transparent
        Me.TblLineaRef.CampoClave1 = Nothing
        Me.TblLineaRef.CampoDes = Nothing
        Me.TblLineaRef.Location = New System.Drawing.Point(4, 74)
        Me.TblLineaRef.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLineaRef.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLineaRef.Name = "TblLineaRef"
        Me.TblLineaRef.P_Edicion = 1
        Me.TblLineaRef.P_STT = Nothing
        Me.TblLineaRef.P_Tooltip = Nothing
        Me.TblLineaRef.PReadOnly = False
        Me.TblLineaRef.Size = New System.Drawing.Size(309, 20)
        Me.TblLineaRef.TabIndex = 4
        Me.TblLineaRef.Tabla = "TblReferenciaLinea"
        Me.TblLineaRef.titulo = "Linea"
        '
        'TblMarcaRef
        '
        Me.TblMarcaRef._EsConsulta = False
        Me.TblMarcaRef._EsGrid = False
        Me.TblMarcaRef._EsPersonaliza = False
        Me.TblMarcaRef._EsTactil = False
        Me.TblMarcaRef.BackColor = System.Drawing.Color.Transparent
        Me.TblMarcaRef.CampoClave1 = Nothing
        Me.TblMarcaRef.CampoDes = Nothing
        Me.TblMarcaRef.Location = New System.Drawing.Point(4, 53)
        Me.TblMarcaRef.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblMarcaRef.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblMarcaRef.Name = "TblMarcaRef"
        Me.TblMarcaRef.P_Edicion = 1
        Me.TblMarcaRef.P_STT = Nothing
        Me.TblMarcaRef.P_Tooltip = Nothing
        Me.TblMarcaRef.PReadOnly = False
        Me.TblMarcaRef.Size = New System.Drawing.Size(309, 20)
        Me.TblMarcaRef.TabIndex = 3
        Me.TblMarcaRef.Tabla = "TblReferenciaMarca"
        Me.TblMarcaRef.titulo = "Marca"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(1, 32)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 2
        Me.HgiLabel2.Text = "Descripcion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(1, 10)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Codigo"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(76, 32)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(0, Byte)
        Me.TxtDescripcion.P_Edicion = 1
        Me.TxtDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescripcion.P_Muestra = True
        Me.TxtDescripcion.P_Tabla = ""
        Me.TxtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescripcion.Properties.ValidateOnEnterKey = True
        Me.TxtDescripcion.Size = New System.Drawing.Size(362, 20)
        Me.TxtDescripcion.TabIndex = 2
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 10)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = ""
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiText1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(66, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(470, 321)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.DesactivarEvento = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGrid1.LookAndFeel.SkinName = "Office 2016 Dark"
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.Size = New System.Drawing.Size(319, 187)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(496, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmReferencias
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(526, 456)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmReferencias"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "CRMReferencia"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.ChkMarcado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboValidacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.DatFecha4.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha3.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha2.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkConcatena.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TblMarcaRef As FworkHgi.HgiComboTabla
    Friend WithEvents LblTxtModelo As FworkHgi.HgiLblTxt
    Friend WithEvents TblLineaRef As FworkHgi.HgiComboTabla
    Friend WithEvents LblTxtTComb As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtControl As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtMastil As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtControlActual As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtChasis As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtMotor As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtSerie As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtCapacidad As FworkHgi.HgiLblTxt
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents ChkConcatena As FworkHgi.HgiCheck
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents DatFecha4 As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha3 As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha2 As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha1 As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TblTercero As HgiComboTabla
    Friend WithEvents HgiLabel67 As HgiLabel
    Friend WithEvents CboValidacion As HgiComboMultiple
    Friend WithEvents ChkMarcado As HgiCheck
#End Region
End Class