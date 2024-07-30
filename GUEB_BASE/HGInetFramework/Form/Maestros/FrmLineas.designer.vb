Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmLineas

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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLineas))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtUVT = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.ChkVerGrupo = New FworkHgi.HgiCheck()
        Me.HgiImagen = New FworkHgi.CtrHgiImagen()
        Me.TxtDescuentoMax = New FworkHgi.HgiText()
        Me.ChkVendedor = New FworkHgi.HgiCheck()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.TxtDescuento = New FworkHgi.HgiText()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.DataSetAgenda1 = New FworkHgi.DataSetAgenda()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.AlphaGradientPanel1.SuspendLayout()
        CType(Me.TxtUVT.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkVerGrupo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescuentoMax.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkVendedor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataSetAgenda1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(6, 268)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.TabIndex = 1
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
        Me.PanelTitulo.Location = New System.Drawing.Point(6, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(529, 35)
        Me.PanelTitulo.TabIndex = 0
        Me.PanelTitulo.Tag = "-1"
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'HgiTab1
        '
        Me.HgiTab1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.HgiTab1.Location = New System.Drawing.Point(6, 41)
        Me.HgiTab1.LookAndFeel.SkinName = "Black"
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Registro
        Me.HgiTab1.Size = New System.Drawing.Size(529, 225)
        Me.HgiTab1.TabIndex = 1
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.HgiTab1.TabStop = False
        Me.HgiTab1.Tag = "3"
        '
        'Registro
        '
        Me.Registro.Controls.Add(Me.AlphaGradientPanel1)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(500, 219)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'AlphaGradientPanel1
        '
        Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.AlphaGradientPanel1.Border = True
        Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel2)
        Me.AlphaGradientPanel1.Controls.Add(Me.TxtUVT)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel1)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkVerGrupo)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiImagen)
        Me.AlphaGradientPanel1.Controls.Add(Me.TxtDescuentoMax)
        Me.AlphaGradientPanel1.Controls.Add(Me.ChkVendedor)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel4)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel5)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiLabel6)
        Me.AlphaGradientPanel1.Controls.Add(Me.TxtDescuento)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiTextDescripcion)
        Me.AlphaGradientPanel1.Controls.Add(Me.HgiText1)
        Me.AlphaGradientPanel1.CornerRadius = 20
        Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.AlphaGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.AlphaGradientPanel1.Gradient = True
        Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.AlphaGradientPanel1.GradientOffset = 1.0!
        Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
        Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.AlphaGradientPanel1.Grayscale = False
        Me.AlphaGradientPanel1.Image = Nothing
        Me.AlphaGradientPanel1.ImageAlpha = 75
        Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
        Me.AlphaGradientPanel1.Location = New System.Drawing.Point(0, 0)
        Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
        Me.AlphaGradientPanel1.Rounded = True
        Me.AlphaGradientPanel1.Size = New System.Drawing.Size(500, 219)
        Me.AlphaGradientPanel1.TabIndex = 0
        Me.AlphaGradientPanel1.Tag = "-1"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 93)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel2.TabIndex = 8
        Me.HgiLabel2.Text = "Vr. UVT Max"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtUVT
        '
        Me.TxtUVT.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtUVT.EnterMoveNextControl = True
        Me.TxtUVT.Location = New System.Drawing.Point(76, 93)
        Me.TxtUVT.Name = "TxtUVT"
        Me.TxtUVT.P_Defecto = CType(0, Byte)
        Me.TxtUVT.P_Edicion = 1
        Me.TxtUVT.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtUVT.P_Muestra = True
        Me.TxtUVT.P_Tabla = ""
        Me.TxtUVT.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtUVT.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtUVT.Properties.Appearance.Options.UseBackColor = True
        Me.TxtUVT.Properties.Appearance.Options.UseForeColor = True
        Me.TxtUVT.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtUVT.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtUVT.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtUVT.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtUVT.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtUVT.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtUVT.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtUVT.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtUVT.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtUVT.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtUVT.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtUVT.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtUVT.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtUVT.Properties.Mask.EditMask = "p2"
        Me.TxtUVT.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtUVT.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtUVT.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtUVT.Size = New System.Drawing.Size(66, 20)
        Me.TxtUVT.TabIndex = 9
        Me.TxtUVT.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 68)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 2
        Me.HgiLabel1.Size = New System.Drawing.Size(50, 20)
        Me.HgiLabel1.TabIndex = 6
        Me.HgiLabel1.Text = "Desc. Max"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkVerGrupo
        '
        Me.ChkVerGrupo.DeshabilitaM = True
        Me.ChkVerGrupo.Location = New System.Drawing.Point(6, 137)
        Me.ChkVerGrupo.Name = "ChkVerGrupo"
        Me.ChkVerGrupo.P_Edicion = 1
        Me.ChkVerGrupo.Properties.Caption = "Mostrar Grupos"
        Me.ChkVerGrupo.Size = New System.Drawing.Size(124, 19)
        ToolTipItem1.Text = "Muestra los grupos asociados a la línea en el punto de venta Táctil"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkVerGrupo.SuperTip = SuperToolTip1
        Me.ChkVerGrupo.TabIndex = 11
        '
        'HgiImagen
        '
        Me.HgiImagen.Location = New System.Drawing.Point(336, 15)
        Me.HgiImagen.Name = "HgiImagen"
        Me.HgiImagen.Size = New System.Drawing.Size(155, 163)
        Me.HgiImagen.TabIndex = 12
        '
        'TxtDescuentoMax
        '
        Me.TxtDescuentoMax.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescuentoMax.EnterMoveNextControl = True
        Me.TxtDescuentoMax.Location = New System.Drawing.Point(76, 68)
        Me.TxtDescuentoMax.Name = "TxtDescuentoMax"
        Me.TxtDescuentoMax.P_Defecto = CType(0, Byte)
        Me.TxtDescuentoMax.P_Edicion = 2
        Me.TxtDescuentoMax.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescuentoMax.P_Muestra = True
        Me.TxtDescuentoMax.P_Tabla = ""
        Me.TxtDescuentoMax.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescuentoMax.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescuentoMax.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescuentoMax.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescuentoMax.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescuentoMax.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDescuentoMax.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDescuentoMax.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDescuentoMax.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDescuentoMax.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescuentoMax.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDescuentoMax.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescuentoMax.Properties.Mask.EditMask = "p2"
        Me.TxtDescuentoMax.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDescuentoMax.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDescuentoMax.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDescuentoMax.Size = New System.Drawing.Size(66, 20)
        Me.TxtDescuentoMax.TabIndex = 7
        Me.TxtDescuentoMax.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
        '
        'ChkVendedor
        '
        Me.ChkVendedor.DeshabilitaM = True
        Me.ChkVendedor.Location = New System.Drawing.Point(6, 118)
        Me.ChkVendedor.Name = "ChkVendedor"
        Me.ChkVendedor.P_Edicion = 1
        Me.ChkVendedor.Properties.Caption = "Vendedor Detalle"
        Me.ChkVendedor.Size = New System.Drawing.Size(124, 19)
        ToolTipTitleItem1.Text = "Vendedor en Detalle"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Indica si los productos que pertenecen a la linea piden vendedor en el detalle de" &
    " los documentos"
        SuperToolTip2.Items.Add(ToolTipTitleItem1)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkVendedor.SuperTip = SuperToolTip2
        Me.ChkVendedor.TabIndex = 10
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(5, 46)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 2
        Me.HgiLabel4.Size = New System.Drawing.Size(51, 20)
        Me.HgiLabel4.TabIndex = 4
        Me.HgiLabel4.Text = "&Descuento"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(5, 4)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel5.TabIndex = 0
        Me.HgiLabel5.Text = "&Código"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(5, 25)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel6.TabIndex = 2
        Me.HgiLabel6.Text = "&Descripción"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescuento
        '
        Me.TxtDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescuento.EnterMoveNextControl = True
        Me.TxtDescuento.Location = New System.Drawing.Point(76, 46)
        Me.TxtDescuento.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDescuento.Name = "TxtDescuento"
        Me.TxtDescuento.P_Defecto = CType(0, Byte)
        Me.TxtDescuento.P_Edicion = 2
        Me.TxtDescuento.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescuento.P_Muestra = True
        Me.TxtDescuento.P_Tabla = ""
        Me.TxtDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescuento.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDescuento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescuento.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescuento.Properties.Appearance.Options.UseFont = True
        Me.TxtDescuento.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescuento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescuento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDescuento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDescuento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDescuento.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDescuento.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDescuento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDescuento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDescuento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescuento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDescuento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescuento.Properties.Mask.EditMask = "p2"
        Me.TxtDescuento.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDescuento.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDescuento.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDescuento.Size = New System.Drawing.Size(66, 20)
        Me.TxtDescuento.TabIndex = 5
        Me.TxtDescuento.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(76, 25)
        Me.HgiTextDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = True
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseFont = True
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
        Me.HgiTextDescripcion.TabIndex = 3
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 4)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblLineas"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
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
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(500, 219)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.DataMember = "Datos"
        Me.HgiGrid1.DataSource = Me.DataSetAgenda1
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
        Me.HgiGrid1.Size = New System.Drawing.Size(500, 219)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 1
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'DataSetAgenda1
        '
        Me.DataSetAgenda1.DataSetName = "DataSetAgenda"
        Me.DataSetAgenda1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema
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
        'FrmLineas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(555, 340)
        Me.Controls.Add(Me.HgiTab1)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmLineas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ALineas"
        Me.Text = "Titulo"
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.AlphaGradientPanel1.ResumeLayout(False)
        Me.AlphaGradientPanel1.PerformLayout()
        CType(Me.TxtUVT.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkVerGrupo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescuentoMax.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkVendedor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataSetAgenda1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents ChkVendedor As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents TxtDescuentoMax As FworkHgi.HgiText
    Friend WithEvents TxtDescuento As FworkHgi.HgiText
    Friend WithEvents HgiImagen As FworkHgi.CtrHgiImagen
    Friend WithEvents ChkVerGrupo As FworkHgi.HgiCheck
    Friend WithEvents DataSetAgenda1 As DataSetAgenda
    Friend WithEvents HgiLabel1 As HgiLabel
    Friend WithEvents HgiLabel2 As HgiLabel
    Friend WithEvents TxtUVT As HgiText
#End Region
End Class