Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAsignarPrecioVenta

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAsignarPrecioVenta))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.CmdExcel = New FworkHgi.HgiBoton
        Me.SpnDecimales = New FworkHgi.HgiSpn
        Me.HgiLabel4 = New FworkHgi.HgiLabel
        Me.HgiGroup2 = New FworkHgi.HgiGroup
        Me.TblBodega = New FworkHgi.HgiComboTabla
        Me.TblTarifaIva = New FworkHgi.HgiComboTabla
        Me.TblUnidad = New FworkHgi.HgiComboTabla
        Me.TblProducto = New FworkHgi.HgiComboTabla
        Me.TblGrupo = New FworkHgi.HgiComboTabla
        Me.TblLinea = New FworkHgi.HgiComboTabla
        Me.CboBase = New FworkHgi.HgiCombo
        Me.HgiLabel2 = New FworkHgi.HgiLabel
        Me.CboPrecio = New FworkHgi.HgiCombo
        Me.CmdGenerar = New FworkHgi.HgiBoton
        Me.HgiGroup1 = New FworkHgi.HgiGroup
        Me.RgTipoPorcentaje = New FworkHgi.HgiRadioGrupo
        Me.HgiLabel3 = New FworkHgi.HgiLabel
        Me.HgiLabel1 = New FworkHgi.HgiLabel
        Me.TxtPorcentaje = New FworkHgi.HgiText
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelPpal.SuspendLayout()
        CType(Me.SpnDecimales.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.CboBase.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPrecio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.RgTipoPorcentaje.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPorcentaje.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdExcel)
        Me.PanelPpal.Controls.Add(Me.SpnDecimales)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.CboBase)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.CboPrecio)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtPorcentaje)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = Dna2.Forms.Corner.None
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(537, 280)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdExcel
        '
        Me.CmdExcel.Location = New System.Drawing.Point(454, 224)
        Me.CmdExcel.Name = "CmdExcel"
        Me.CmdExcel.Oculta = False
        Me.CmdExcel.P_Edicion = CType(1, Byte)
        Me.CmdExcel.Size = New System.Drawing.Size(77, 25)
        Me.CmdExcel.TabIndex = 11
        Me.CmdExcel.Text = "Leer de Excel"
        '
        'SpnDecimales
        '
        Me.SpnDecimales.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDecimales.Location = New System.Drawing.Point(276, 62)
        Me.SpnDecimales.Name = "SpnDecimales"
        Me.SpnDecimales.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.SpnDecimales.Size = New System.Drawing.Size(29, 20)
        Me.SpnDecimales.TabIndex = 7
        '
        'HgiLabel4
        '
        Me.HgiLabel4.AutoSize = True
        Me.HgiLabel4.Location = New System.Drawing.Point(204, 67)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel4.TabIndex = 6
        Me.HgiLabel4.Text = "Decimales"

        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.TblBodega)
        Me.HgiGroup2.Controls.Add(Me.TblTarifaIva)
        Me.HgiGroup2.Controls.Add(Me.TblUnidad)
        Me.HgiGroup2.Controls.Add(Me.TblProducto)
        Me.HgiGroup2.Controls.Add(Me.TblGrupo)
        Me.HgiGroup2.Controls.Add(Me.TblLinea)
        Me.HgiGroup2.Location = New System.Drawing.Point(12, 88)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(423, 161)
        Me.HgiGroup2.TabIndex = 9
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Filtros"
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = True
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(6, 125)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = CType(1, Byte)
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(410, 20)
        Me.TblBodega.TabIndex = 5
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'TblTarifaIva
        '
        Me.TblTarifaIva._EsConsulta = True
        Me.TblTarifaIva._EsGrid = False
        Me.TblTarifaIva._EsPersonaliza = False
        Me.TblTarifaIva.BackColor = System.Drawing.Color.Transparent
        Me.TblTarifaIva.CampoClave1 = Nothing
        Me.TblTarifaIva.CampoDes = Nothing
        Me.TblTarifaIva.Location = New System.Drawing.Point(6, 102)
        Me.TblTarifaIva.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTarifaIva.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTarifaIva.Name = "TblTarifaIva"
        Me.TblTarifaIva.P_Edicion = CType(1, Byte)
        Me.TblTarifaIva.PReadOnly = False
        Me.TblTarifaIva.Size = New System.Drawing.Size(410, 20)
        Me.TblTarifaIva.TabIndex = 4
        Me.TblTarifaIva.Tabla = "TblIvas"
        Me.TblTarifaIva.titulo = "Tarifa Iva"
        '
        'TblUnidad
        '
        Me.TblUnidad._EsConsulta = True
        Me.TblUnidad._EsGrid = False
        Me.TblUnidad._EsPersonaliza = False
        Me.TblUnidad.BackColor = System.Drawing.Color.Transparent
        Me.TblUnidad.CampoClave1 = Nothing
        Me.TblUnidad.CampoDes = Nothing
        Me.TblUnidad.Location = New System.Drawing.Point(6, 80)
        Me.TblUnidad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUnidad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUnidad.Name = "TblUnidad"
        Me.TblUnidad.P_Edicion = CType(1, Byte)
        Me.TblUnidad.PReadOnly = False
        Me.TblUnidad.Size = New System.Drawing.Size(410, 20)
        Me.TblUnidad.TabIndex = 3
        Me.TblUnidad.Tabla = "TblUnidades"
        Me.TblUnidad.titulo = "Unidad"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = False
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(6, 58)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = CType(1, Byte)
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(410, 20)
        Me.TblProducto.TabIndex = 2
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'TblGrupo
        '
        Me.TblGrupo._EsConsulta = True
        Me.TblGrupo._EsGrid = False
        Me.TblGrupo._EsPersonaliza = False
        Me.TblGrupo.BackColor = System.Drawing.Color.Transparent
        Me.TblGrupo.CampoClave1 = Nothing
        Me.TblGrupo.CampoDes = Nothing
        Me.TblGrupo.Location = New System.Drawing.Point(6, 37)
        Me.TblGrupo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblGrupo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblGrupo.Name = "TblGrupo"
        Me.TblGrupo.P_Edicion = CType(1, Byte)
        Me.TblGrupo.PReadOnly = False
        Me.TblGrupo.Size = New System.Drawing.Size(410, 20)
        Me.TblGrupo.TabIndex = 1
        Me.TblGrupo.Tabla = "TblGrupos"
        Me.TblGrupo.titulo = "Grupo"
        '
        'TblLinea
        '
        Me.TblLinea._EsConsulta = True
        Me.TblLinea._EsGrid = False
        Me.TblLinea._EsPersonaliza = False
        Me.TblLinea.BackColor = System.Drawing.Color.Transparent
        Me.TblLinea.CampoClave1 = Nothing
        Me.TblLinea.CampoDes = Nothing
        Me.TblLinea.Location = New System.Drawing.Point(6, 15)
        Me.TblLinea.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLinea.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLinea.Name = "TblLinea"
        Me.TblLinea.P_Edicion = CType(1, Byte)
        Me.TblLinea.PReadOnly = False
        Me.TblLinea.Size = New System.Drawing.Size(410, 20)
        Me.TblLinea.TabIndex = 0
        Me.TblLinea.Tabla = "TblLineas"
        Me.TblLinea.titulo = "Linea"
        '
        'CboBase
        '
        Me.CboBase.EditValue = "Costo"
        Me.CboBase.EnterMoveNextControl = True
        Me.CboBase.Location = New System.Drawing.Point(99, 40)
        Me.CboBase.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboBase.Name = "CboBase"
        Me.CboBase.P_Defecto = CType(0, Byte)
        Me.CboBase.P_Edicion = CType(1, Byte)
        Me.CboBase.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboBase.Properties.Appearance.Options.UseFont = True
        Me.CboBase.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboBase.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboBase.Properties.Items.AddRange(New Object() {"Precio 1", "Precio 2", "Precio 3", "Precio 4", "Precio 5", "Precio 6", "Precio 7", "Precio 8", "Costo"})
        Me.CboBase.Size = New System.Drawing.Size(102, 20)
        Me.CboBase.TabIndex = 3
        Me.CboBase.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'HgiLabel2
        '
        Me.HgiLabel2.AutoSize = True
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 46)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(30, 13)
        Me.HgiLabel2.TabIndex = 2
        Me.HgiLabel2.Text = "Base"
        '
        'CboPrecio
        '
        Me.CboPrecio.EditValue = "Precio 1"
        Me.CboPrecio.EnterMoveNextControl = True
        Me.CboPrecio.Location = New System.Drawing.Point(99, 18)
        Me.CboPrecio.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPrecio.Name = "CboPrecio"
        Me.CboPrecio.P_Defecto = CType(0, Byte)
        Me.CboPrecio.P_Edicion = CType(1, Byte)
        Me.CboPrecio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPrecio.Properties.Appearance.Options.UseFont = True
        Me.CboPrecio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPrecio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPrecio.Properties.Items.AddRange(New Object() {"Precio 1", "Precio 2", "Precio 3", "Precio 4", "Precio 5", "Precio 6", "Precio 7", "Precio 8"})
        Me.CboPrecio.Size = New System.Drawing.Size(102, 20)
        Me.CboPrecio.TabIndex = 1
        Me.CboPrecio.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CmdGenerar
        '
        Me.CmdGenerar.Location = New System.Drawing.Point(454, 188)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = CType(1, Byte)
        Me.CmdGenerar.Size = New System.Drawing.Size(77, 25)
        Me.CmdGenerar.TabIndex = 10
        Me.CmdGenerar.Text = "Generar"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.RgTipoPorcentaje)
        Me.HgiGroup1.Location = New System.Drawing.Point(207, 5)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(103, 55)
        Me.HgiGroup1.TabIndex = 8
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Tipo Porcentaje"
        Me.HgiGroup1.Visible = False
        '
        'RgTipoPorcentaje
        '
        Me.RgTipoPorcentaje.EditValue = 0
        Me.RgTipoPorcentaje.Location = New System.Drawing.Point(6, 13)
        Me.RgTipoPorcentaje.Name = "RgTipoPorcentaje"
        Me.RgTipoPorcentaje.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoPorcentaje.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoPorcentaje.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Manual"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Linea")})
        Me.RgTipoPorcentaje.Size = New System.Drawing.Size(92, 40)
        Me.RgTipoPorcentaje.TabIndex = 0
        '
        'HgiLabel3
        '
        Me.HgiLabel3.AutoSize = True
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 67)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel3.TabIndex = 4
        Me.HgiLabel3.Text = "Porcentaje"

        '
        'HgiLabel1
        '
        Me.HgiLabel1.AutoSize = True
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 24)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(87, 13)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Precio a Cambiar"
        '
        'TxtPorcentaje
        '
        Me.TxtPorcentaje.EditValue = "1"
        Me.TxtPorcentaje.EnterMoveNextControl = True
        Me.TxtPorcentaje.Location = New System.Drawing.Point(99, 62)
        Me.TxtPorcentaje.Name = "TxtPorcentaje"
        Me.TxtPorcentaje.P_Defecto = CType(0, Byte)
        Me.TxtPorcentaje.P_Edicion = CType(1, Byte)
        Me.TxtPorcentaje.P_HgiNavegar = Nothing
        Me.TxtPorcentaje.P_Muestra = True
        Me.TxtPorcentaje.P_Tabla = ""
        Me.TxtPorcentaje.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPorcentaje.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPorcentaje.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPorcentaje.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPorcentaje.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPorcentaje.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPorcentaje.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPorcentaje.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPorcentaje.Properties.Mask.EditMask = "p2"
        Me.TxtPorcentaje.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPorcentaje.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPorcentaje.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPorcentaje.Size = New System.Drawing.Size(60, 20)
        Me.TxtPorcentaje.TabIndex = 5
        Me.TxtPorcentaje.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
        '
        'ColorWithAlpha1
        '
        Me.ColorWithAlpha1.Alpha = 255
        Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha1.Parent = Nothing
        '
        'ColorWithAlpha2
        '
        Me.ColorWithAlpha2.Alpha = 255
        Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha2.Parent = Nothing
        '
        'ColorWithAlpha3
        '
        Me.ColorWithAlpha3.Alpha = 255
        Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha3.Parent = Nothing
        '
        'ColorWithAlpha4
        '
        Me.ColorWithAlpha4.Alpha = 255
        Me.ColorWithAlpha4.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha4.Parent = Nothing
        '
        'ColorWithAlpha5
        '
        Me.ColorWithAlpha5.Alpha = 255
        Me.ColorWithAlpha5.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha5.Parent = Nothing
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
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(537, 35)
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
        'FrmAsignarPrecioVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 397)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmAsignarPrecioVenta"
        Me.Opacity = 0
        Me.Text = "Asignacion de Precios de Venta"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.SpnDecimales.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        CType(Me.CboBase.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPrecio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.RgTipoPorcentaje.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPorcentaje.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtPorcentaje As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents RgTipoPorcentaje As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents TblLinea As FworkHgi.HgiComboTabla
    Friend WithEvents CboPrecio As FworkHgi.HgiCombo
    Friend WithEvents CboBase As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents TblGrupo As FworkHgi.HgiComboTabla
    Friend WithEvents SpnDecimales As FworkHgi.HgiSpn
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents CmdExcel As FworkHgi.HgiBoton
    Friend WithEvents TblTarifaIva As FworkHgi.HgiComboTabla
    Friend WithEvents TblUnidad As FworkHgi.HgiComboTabla
    Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla


End Class
