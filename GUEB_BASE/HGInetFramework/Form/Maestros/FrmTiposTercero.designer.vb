Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmTiposTercero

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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTiposTercero))
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.GroupBox20 = New System.Windows.Forms.GroupBox()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtValorMinimo = New FworkHgi.HgiText()
        Me.TxtCantidadMinima = New FworkHgi.HgiText()
        Me.ChkAgrupa = New FworkHgi.HgiCheck()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.RGModoValor = New FworkHgi.HgiRadioGrupo()
        Me.TxtDiasBloqueoCartera = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.HgiLabel24 = New FworkHgi.HgiLabel()
        Me.CboListaPrecios = New FworkHgi.HgiComboMultiple()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GroupBox20.SuspendLayout()
        CType(Me.TxtValorMinimo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCantidadMinima.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkAgrupa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RGModoValor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDiasBloqueoCartera.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(6, 40)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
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
        Me.Registro.Size = New System.Drawing.Size(502, 224)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.GroupBox20)
        Me.PanelPpal.Controls.Add(Me.Label18)
        Me.PanelPpal.Controls.Add(Me.RGModoValor)
        Me.PanelPpal.Controls.Add(Me.TxtDiasBloqueoCartera)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel24)
        Me.PanelPpal.Controls.Add(Me.CboListaPrecios)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.Label2)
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
        Me.PanelPpal.Size = New System.Drawing.Size(502, 224)
        Me.PanelPpal.TabIndex = 2
        '
        'GroupBox20
        '
        Me.GroupBox20.Controls.Add(Me.HgiLabel2)
        Me.GroupBox20.Controls.Add(Me.HgiLabel1)
        Me.GroupBox20.Controls.Add(Me.TxtValorMinimo)
        Me.GroupBox20.Controls.Add(Me.TxtCantidadMinima)
        Me.GroupBox20.Controls.Add(Me.ChkAgrupa)
        Me.GroupBox20.Location = New System.Drawing.Point(251, 84)
        Me.GroupBox20.Name = "GroupBox20"
        Me.GroupBox20.Size = New System.Drawing.Size(220, 88)
        Me.GroupBox20.TabIndex = 127
        Me.GroupBox20.TabStop = False
        Me.GroupBox20.Text = "Agrupación"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 57)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel2.TabIndex = 130
        Me.HgiLabel2.Text = "Valor mínimo"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 34)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(78, 20)
        Me.HgiLabel1.TabIndex = 129
        Me.HgiLabel1.Text = "Cantidad mínima"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorMinimo
        '
        Me.TxtValorMinimo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtValorMinimo.EnterMoveNextControl = True
        Me.TxtValorMinimo.Location = New System.Drawing.Point(92, 57)
        Me.TxtValorMinimo.Name = "TxtValorMinimo"
        Me.TxtValorMinimo.P_Defecto = CType(0, Byte)
        Me.TxtValorMinimo.P_Edicion = 1
        Me.TxtValorMinimo.P_HgiNavegar = Nothing
        Me.TxtValorMinimo.P_Muestra = False
        Me.TxtValorMinimo.P_Tabla = ""
        Me.TxtValorMinimo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorMinimo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorMinimo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorMinimo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorMinimo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorMinimo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorMinimo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorMinimo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorMinimo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorMinimo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorMinimo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorMinimo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorMinimo.Properties.Mask.EditMask = "n"
        Me.TxtValorMinimo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorMinimo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorMinimo.Properties.ValidateOnEnterKey = True
        Me.TxtValorMinimo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorMinimo.Size = New System.Drawing.Size(80, 20)
        Me.TxtValorMinimo.TabIndex = 128
        Me.TxtValorMinimo.TipoDato = FworkHgi.HgiText.TipoDatos.ValorDet
        Me.TxtValorMinimo.ToolTip = "Indica el valor mínimo a facturar"
        '
        'TxtCantidadMinima
        '
        Me.TxtCantidadMinima.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtCantidadMinima.EnterMoveNextControl = True
        Me.TxtCantidadMinima.Location = New System.Drawing.Point(92, 34)
        Me.TxtCantidadMinima.Name = "TxtCantidadMinima"
        Me.TxtCantidadMinima.P_Defecto = CType(0, Byte)
        Me.TxtCantidadMinima.P_Edicion = 1
        Me.TxtCantidadMinima.P_HgiNavegar = Nothing
        Me.TxtCantidadMinima.P_Muestra = False
        Me.TxtCantidadMinima.P_Tabla = ""
        Me.TxtCantidadMinima.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCantidadMinima.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCantidadMinima.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCantidadMinima.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCantidadMinima.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCantidadMinima.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCantidadMinima.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCantidadMinima.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCantidadMinima.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCantidadMinima.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCantidadMinima.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCantidadMinima.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCantidadMinima.Properties.Mask.EditMask = "n"
        Me.TxtCantidadMinima.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtCantidadMinima.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtCantidadMinima.Properties.ValidateOnEnterKey = True
        Me.TxtCantidadMinima.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCantidadMinima.Size = New System.Drawing.Size(80, 20)
        Me.TxtCantidadMinima.TabIndex = 127
        Me.TxtCantidadMinima.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
        Me.TxtCantidadMinima.ToolTip = "Indica la cantidad mínima a facturar"
        '
        'ChkAgrupa
        '
        Me.ChkAgrupa.DeshabilitaM = True
        Me.ChkAgrupa.EditValue = 0
        Me.ChkAgrupa.Location = New System.Drawing.Point(6, 18)
        Me.ChkAgrupa.Name = "ChkAgrupa"
        Me.ChkAgrupa.P_Edicion = 1
        Me.ChkAgrupa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkAgrupa.Properties.Appearance.Options.UseFont = True
        Me.ChkAgrupa.Properties.AutoHeight = False
        Me.ChkAgrupa.Properties.AutoWidth = True
        Me.ChkAgrupa.Properties.Caption = "Agrupa"
        Me.ChkAgrupa.Properties.DisplayValueChecked = "si"
        Me.ChkAgrupa.Properties.DisplayValueUnchecked = "no"
        Me.ChkAgrupa.Properties.ValueChecked = 1
        Me.ChkAgrupa.Properties.ValueGrayed = 0
        Me.ChkAgrupa.Properties.ValueUnchecked = 0
        Me.ChkAgrupa.Size = New System.Drawing.Size(57, 19)
        ToolTipItem1.Text = "Agrupa las cantidades para saber el precio unitario según el rango en el proceso " &
    "de generación de novedades por pedidos"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkAgrupa.SuperTip = SuperToolTip1
        Me.ChkAgrupa.TabIndex = 126
        '
        'Label18
        '
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label18.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label18.Location = New System.Drawing.Point(154, 71)
        Me.Label18.Name = "Label18"
        Me.Label18.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label18.Size = New System.Drawing.Size(82, 15)
        Me.Label18.TabIndex = 125
        Me.Label18.Text = "Valor Unitario"
        '
        'RGModoValor
        '
        Me.RGModoValor.DeshabilitaM = True
        Me.RGModoValor.Location = New System.Drawing.Point(154, 89)
        Me.RGModoValor.Name = "RGModoValor"
        Me.RGModoValor.P_Edicion = 3
        Me.RGModoValor.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RGModoValor.Properties.Appearance.Options.UseBackColor = True
        Me.RGModoValor.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Por Lista"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Por Rango")})
        Me.RGModoValor.Size = New System.Drawing.Size(91, 49)
        Me.RGModoValor.TabIndex = 124
        '
        'TxtDiasBloqueoCartera
        '
        Me.TxtDiasBloqueoCartera.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDiasBloqueoCartera.EnterMoveNextControl = True
        Me.TxtDiasBloqueoCartera.Location = New System.Drawing.Point(81, 68)
        Me.TxtDiasBloqueoCartera.Name = "TxtDiasBloqueoCartera"
        Me.TxtDiasBloqueoCartera.P_Defecto = CType(0, Byte)
        Me.TxtDiasBloqueoCartera.P_Edicion = 1
        Me.TxtDiasBloqueoCartera.P_HgiNavegar = Nothing
        Me.TxtDiasBloqueoCartera.P_Muestra = False
        Me.TxtDiasBloqueoCartera.P_Tabla = ""
        Me.TxtDiasBloqueoCartera.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDiasBloqueoCartera.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasBloqueoCartera.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDiasBloqueoCartera.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDiasBloqueoCartera.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDiasBloqueoCartera.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasBloqueoCartera.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDiasBloqueoCartera.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDiasBloqueoCartera.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDiasBloqueoCartera.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDiasBloqueoCartera.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDiasBloqueoCartera.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDiasBloqueoCartera.Properties.Mask.EditMask = "n"
        Me.TxtDiasBloqueoCartera.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDiasBloqueoCartera.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDiasBloqueoCartera.Properties.ValidateOnEnterKey = True
        Me.TxtDiasBloqueoCartera.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDiasBloqueoCartera.Size = New System.Drawing.Size(36, 20)
        Me.TxtDiasBloqueoCartera.TabIndex = 81
        Me.TxtDiasBloqueoCartera.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        Me.TxtDiasBloqueoCartera.ToolTip = "Indica los días para el bloqueo de cartera."
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(5, 73)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(65, 16)
        Me.Label1.TabIndex = 82
        Me.Label1.Text = "Dias Cartera"
        '
        'HgiLabel24
        '
        Me.HgiLabel24.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel24.Appearance.Options.UseFont = True
        Me.HgiLabel24.Location = New System.Drawing.Point(5, 46)
        Me.HgiLabel24.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel24.Name = "HgiLabel24"
        Me.HgiLabel24.P_Defecto = CType(0, Byte)
        Me.HgiLabel24.P_Edicion = 1
        Me.HgiLabel24.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel24.TabIndex = 79
        Me.HgiLabel24.Text = "Lista Precios"
        Me.HgiLabel24.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboListaPrecios
        '
        Me.CboListaPrecios.EnterMoveNextControl = True
        Me.CboListaPrecios.Location = New System.Drawing.Point(81, 46)
        Me.CboListaPrecios.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboListaPrecios.Name = "CboListaPrecios"
        Me.CboListaPrecios.P_Defecto = CType(0, Byte)
        Me.CboListaPrecios.P_Edicion = 1
        Me.CboListaPrecios.P_HgiNavegar = Nothing
        Me.CboListaPrecios.P_OcultarColumna0 = True
        Me.CboListaPrecios.P_OcultarColumna2 = True
        Me.CboListaPrecios.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboListaPrecios.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboListaPrecios.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboListaPrecios.Properties.Appearance.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.Appearance.Options.UseFont = True
        Me.CboListaPrecios.Properties.Appearance.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboListaPrecios.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboListaPrecios.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboListaPrecios.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboListaPrecios.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboListaPrecios.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboListaPrecios.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboListaPrecios.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboListaPrecios.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboListaPrecios.Size = New System.Drawing.Size(132, 20)
        Me.CboListaPrecios.TabIndex = 80
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(81, 25)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Nothing
        Me.HgiTextDescripcion.P_Muestra = False
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextDescripcion.Properties.ValidateOnEnterKey = True
        Me.HgiTextDescripcion.Size = New System.Drawing.Size(387, 20)
        Me.HgiTextDescripcion.TabIndex = 5
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(81, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Nothing
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblTiposTercero"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        Me.HgiText1.TabIndex = 4
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 9)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 3
        Me._LAbel1_1.Text = "Código "
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "Descripción"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(502, 224)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(502, 224)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemTimeEdit1
        '
        Me.RepositoryItemTimeEdit1.AutoHeight = False
        Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(7, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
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
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(6, 271)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 54)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 54)
        Me.HgiNavegar1.TabIndex = 30
        '
        'FrmTiposTercero
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(540, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmTiposTercero"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ATiposTercero"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        Me.GroupBox20.ResumeLayout(False)
        Me.GroupBox20.PerformLayout()
        CType(Me.TxtValorMinimo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCantidadMinima.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkAgrupa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RGModoValor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDiasBloqueoCartera.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboListaPrecios.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents HgiLabel24 As FworkHgi.HgiLabel
    Friend WithEvents CboListaPrecios As FworkHgi.HgiComboMultiple
    Friend WithEvents TxtDiasBloqueoCartera As FworkHgi.HgiText
    Public WithEvents Label1 As System.Windows.Forms.Label
    Public WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents RGModoValor As FworkHgi.HgiRadioGrupo
    Friend WithEvents ChkAgrupa As FworkHgi.HgiCheck
    Friend WithEvents GroupBox20 As GroupBox
    Friend WithEvents HgiLabel2 As HgiLabel
    Friend WithEvents HgiLabel1 As HgiLabel
    Friend WithEvents TxtValorMinimo As HgiText
    Friend WithEvents TxtCantidadMinima As HgiText
    Public WithEvents HgiNavegar1 As HgiNavegar
#End Region
End Class