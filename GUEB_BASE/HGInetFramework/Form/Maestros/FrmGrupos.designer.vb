Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmGrupos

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
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGrupos))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblProducto2 = New FworkHgi.HgiComboTabla()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtDescuentoMax = New FworkHgi.HgiText()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.TblConcepto = New FworkHgi.HgiComboTabla()
        Me.TxtPrioridad = New FworkHgi.HgiText()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtTipoGrupo = New FworkHgi.HgiText()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.TxtDescuento = New FworkHgi.HgiText()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.HgiImagen = New FworkHgi.CtrHgiImagen()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtDescuentoMax.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.TxtPrioridad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTipoGrupo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(2, 272)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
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
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(1, 43)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(584, 229)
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
        Me.Registro.Size = New System.Drawing.Size(555, 223)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblProducto2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.TxtDescuentoMax)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtTipoGrupo)
        Me.PanelPpal.Controls.Add(Me.TblProducto)
        Me.PanelPpal.Controls.Add(Me.TxtDescuento)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.Controls.Add(Me.HgiImagen)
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
        Me.PanelPpal.Size = New System.Drawing.Size(555, 223)
        Me.PanelPpal.TabIndex = 0
        '
        'TblProducto2
        '
        Me.TblProducto2._EsConsulta = False
        Me.TblProducto2._EsGrid = False
        Me.TblProducto2._EsPersonaliza = False
        Me.TblProducto2._EsTactil = False
        Me.TblProducto2.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto2.CampoClave1 = Nothing
        Me.TblProducto2.CampoDes = Nothing
        Me.TblProducto2.Enabled = False
        Me.TblProducto2.Location = New System.Drawing.Point(8, 109)
        Me.TblProducto2.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto2.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto2.Name = "TblProducto2"
        Me.TblProducto2.P_Edicion = 3
        Me.TblProducto2.P_STT = Nothing
        Me.TblProducto2.P_Tooltip = Nothing
        Me.TblProducto2.PReadOnly = False
        Me.TblProducto2.Size = New System.Drawing.Size(351, 20)
        Me.TblProducto2.TabIndex = 13
        Me.TblProducto2.Tabla = "TblProductos"
        Me.TblProducto2.titulo = "Producto 2"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(8, 130)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 2
        Me.HgiLabel3.Size = New System.Drawing.Size(52, 20)
        ToolTipTitleItem1.Text = "Tipo de Grupo"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Campo asociado a la facturación generada por PH, en el maestro de locales."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.HgiLabel3.SuperTip = SuperToolTip1
        Me.HgiLabel3.TabIndex = 9
        Me.HgiLabel3.Text = "Tipo Grupo"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(7, 67)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 2
        Me.HgiLabel2.Size = New System.Drawing.Size(50, 20)
        Me.HgiLabel2.TabIndex = 6
        Me.HgiLabel2.Text = "Desc. Max"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(7, 49)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 2
        Me.HgiLabel4.Size = New System.Drawing.Size(51, 20)
        Me.HgiLabel4.TabIndex = 4
        Me.HgiLabel4.Text = "&Descuento"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescuentoMax
        '
        Me.TxtDescuentoMax.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescuentoMax.EnterMoveNextControl = True
        Me.TxtDescuentoMax.Location = New System.Drawing.Point(80, 67)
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
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.TblConcepto)
        Me.HgiGroup1.Controls.Add(Me.TxtPrioridad)
        Me.HgiGroup1.Controls.Add(Me.Label3)
        Me.HgiGroup1.Location = New System.Drawing.Point(8, 155)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 2
        Me.HgiGroup1.Size = New System.Drawing.Size(316, 59)
        Me.HgiGroup1.TabIndex = 11
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Cartera"
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = False
        Me.TblConcepto._EsGrid = False
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto._EsTactil = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(0, 12)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = 1
        Me.TblConcepto.P_STT = Nothing
        Me.TblConcepto.P_Tooltip = Nothing
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(303, 20)
        Me.TblConcepto.TabIndex = 0
        Me.TblConcepto.Tabla = "TblConceptosPago"
        Me.TblConcepto.titulo = "Concepto"
        '
        'TxtPrioridad
        '
        Me.TxtPrioridad.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPrioridad.EnterMoveNextControl = True
        Me.TxtPrioridad.Location = New System.Drawing.Point(73, 33)
        Me.TxtPrioridad.Name = "TxtPrioridad"
        Me.TxtPrioridad.P_Defecto = CType(0, Byte)
        Me.TxtPrioridad.P_Edicion = 1
        Me.TxtPrioridad.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtPrioridad.P_Muestra = False
        Me.TxtPrioridad.P_Tabla = ""
        Me.TxtPrioridad.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPrioridad.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPrioridad.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPrioridad.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPrioridad.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrioridad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrioridad.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPrioridad.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPrioridad.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPrioridad.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPrioridad.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPrioridad.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPrioridad.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPrioridad.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPrioridad.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrioridad.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrioridad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrioridad.Properties.Mask.EditMask = "n"
        Me.TxtPrioridad.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPrioridad.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPrioridad.Properties.ValidateOnEnterKey = True
        Me.TxtPrioridad.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPrioridad.Size = New System.Drawing.Size(34, 20)
        Me.TxtPrioridad.TabIndex = 2
        Me.TxtPrioridad.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(2, 37)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(65, 16)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "Prioridad"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(7, 11)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Codigo"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTipoGrupo
        '
        Me.TxtTipoGrupo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTipoGrupo.EnterMoveNextControl = True
        Me.TxtTipoGrupo.Location = New System.Drawing.Point(80, 130)
        Me.TxtTipoGrupo.Name = "TxtTipoGrupo"
        Me.TxtTipoGrupo.P_Defecto = CType(0, Byte)
        Me.TxtTipoGrupo.P_Edicion = 3
        Me.TxtTipoGrupo.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtTipoGrupo.P_Muestra = True
        Me.TxtTipoGrupo.P_Tabla = ""
        Me.TxtTipoGrupo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTipoGrupo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTipoGrupo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTipoGrupo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTipoGrupo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTipoGrupo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTipoGrupo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTipoGrupo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTipoGrupo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTipoGrupo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTipoGrupo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTipoGrupo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTipoGrupo.Size = New System.Drawing.Size(66, 20)
        Me.TxtTipoGrupo.TabIndex = 10
        Me.TxtTipoGrupo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = False
        Me.TblProducto._EsGrid = False
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto._EsTactil = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(8, 88)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 3
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(351, 20)
        Me.TblProducto.TabIndex = 8
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'TxtDescuento
        '
        Me.TxtDescuento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescuento.EnterMoveNextControl = True
        Me.TxtDescuento.Location = New System.Drawing.Point(80, 46)
        Me.TxtDescuento.Name = "TxtDescuento"
        Me.TxtDescuento.P_Defecto = CType(0, Byte)
        Me.TxtDescuento.P_Edicion = 2
        Me.TxtDescuento.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescuento.P_Muestra = True
        Me.TxtDescuento.P_Tabla = ""
        Me.TxtDescuento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescuento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescuento.Properties.Appearance.Options.UseBackColor = True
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
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(80, 25)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = True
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
        Me.HgiTextDescripcion.Size = New System.Drawing.Size(309, 20)
        Me.HgiTextDescripcion.TabIndex = 3
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(80, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblGrupos"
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
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(7, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "&Descripción"
        '
        'HgiImagen
        '
        Me.HgiImagen.Location = New System.Drawing.Point(393, 11)
        Me.HgiImagen.Name = "HgiImagen"
        Me.HgiImagen.Size = New System.Drawing.Size(155, 163)
        Me.HgiImagen.TabIndex = 12
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(555, 223)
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
        Me.HgiGrid1.Size = New System.Drawing.Size(555, 223)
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(578, 35)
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
        'FrmGrupos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(591, 344)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmGrupos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AGrupos"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtDescuentoMax.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.TxtPrioridad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTipoGrupo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescuento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents TxtDescuento As FworkHgi.HgiText
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents TxtTipoGrupo As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents TxtPrioridad As FworkHgi.HgiText
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents TxtDescuentoMax As FworkHgi.HgiText
    Friend WithEvents HgiImagen As FworkHgi.CtrHgiImagen
    Friend WithEvents HgiLabel3 As HgiLabel
    Friend WithEvents HgiLabel2 As HgiLabel
    Friend WithEvents HgiLabel4 As HgiLabel
    Friend WithEvents TblProducto2 As HgiComboTabla
#End Region
End Class