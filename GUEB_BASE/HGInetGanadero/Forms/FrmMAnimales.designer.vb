Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmMAnimales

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
        Dim XyDiagram1 As DevExpress.XtraCharts.XYDiagram = New DevExpress.XtraCharts.XYDiagram()
        Dim Series1 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim SideBySideBarSeriesLabel1 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel()
        Dim Series2 As DevExpress.XtraCharts.Series = New DevExpress.XtraCharts.Series()
        Dim SideBySideBarSeriesLabel2 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel()
        Dim SideBySideBarSeriesLabel3 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMAnimales))
        Me.ColorFondo1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtNombre = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.XtraTabControl2 = New FworkHgi.HgiTab()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelGeneral = New Dna2.Forms.AlphaGradientPanel()
        Me.TblPadre = New FworkHgi.HgiComboTabla()
        Me.TblTipo = New FworkHgi.HgiComboTabla()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.RdgEstado = New DevExpress.XtraEditors.RadioGroup()
        Me.RdgSexo = New DevExpress.XtraEditors.RadioGroup()
        Me.XGrupo2 = New FworkHgi.HgiComboTabla()
        Me.XGrupo1 = New FworkHgi.HgiComboTabla()
        Me.XMadre = New FworkHgi.HgiComboTabla()
        Me.TxtColor = New FworkHgi.HgiText()
        Me.TxtEdad = New FworkHgi.HgiText()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.DatFecBaja = New FworkHgi.HgiFecha()
        Me.DatFec1Parto = New FworkHgi.HgiFecha()
        Me.DatFecDestete = New FworkHgi.HgiFecha()
        Me.DatFecCompra = New FworkHgi.HgiFecha()
        Me.DatFec1Servicio = New FworkHgi.HgiFecha()
        Me.DatFecNac = New FworkHgi.HgiFecha()
        Me.TxtPesoBaja = New FworkHgi.HgiText()
        Me.TxtPesoCompra = New FworkHgi.HgiText()
        Me.TxtPeso1Parto = New FworkHgi.HgiText()
        Me.TxtPeso1Servicio = New FworkHgi.HgiText()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TxtPesoNac = New FworkHgi.HgiText()
        Me.TxtPesoDestete = New FworkHgi.HgiText()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TblLote = New FworkHgi.HgiComboTabla()
        Me.TxtPrecioVenta = New FworkHgi.HgiText()
        Me.TxtPrecioCompra = New FworkHgi.HgiText()
        Me.TxtOrigen = New FworkHgi.HgiText()
        Me.TxtProcedencia = New FworkHgi.HgiText()
        Me.TxtMicroship = New FworkHgi.HgiText()
        Me.TxtRegistro = New FworkHgi.HgiText()
        Me.TxtMotivoBaja = New FworkHgi.HgiText()
        Me.TxtHierro = New FworkHgi.HgiText()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.XRaza = New FworkHgi.HgiComboTabla()
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPPal2 = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtCrias1 = New FworkHgi.HgiText()
        Me.DgrServicios = New FworkHgi.HgiGrid()
        Me.DgrPartos = New FworkHgi.HgiGrid()
        Me.TxtMachos = New FworkHgi.HgiText()
        Me.TxtHembras = New FworkHgi.HgiText()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.XtraTabPage3 = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPPal3 = New Dna2.Forms.AlphaGradientPanel()
        Me.DgrProduccion = New FworkHgi.HgiGrid()
        Me.DgrLactancias = New FworkHgi.HgiGrid()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.ChartControl1 = New DevExpress.XtraCharts.ChartControl()
        Me.NavBarControl1 = New DevExpress.XtraNavBar.NavBarControl()
        Me.NavBarGroup1 = New DevExpress.XtraNavBar.NavBarGroup()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtNombre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl2.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        Me.PanelGeneral.SuspendLayout()
        CType(Me.RdgEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RdgSexo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtColor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEdad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.DatFecBaja.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecBaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFec1Parto.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFec1Parto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecDestete.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecDestete.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecCompra.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecCompra.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFec1Servicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFec1Servicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecNac.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecNac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPesoBaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPesoCompra.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPeso1Parto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPeso1Servicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPesoNac.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPesoDestete.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPrecioVenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPrecioCompra.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtOrigen.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtProcedencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMicroship.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRegistro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMotivoBaja.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtHierro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        Me.PanelPPal2.SuspendLayout()
        CType(Me.TxtCrias1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrServicios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrPartos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMachos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtHembras.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage3.SuspendLayout()
        Me.PanelPPal3.SuspendLayout()
        CType(Me.DgrProduccion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrLactancias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.ChartControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Series2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NavBarControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ColorFondo1
        '
        Me.ColorFondo1.Alpha = 255
        Me.ColorFondo1.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo1.Parent = Nothing
        '
        'ColorFondo2
        '
        Me.ColorFondo2.Alpha = 255
        Me.ColorFondo2.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo2.Parent = Nothing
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(1, 37)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(739, 338)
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
        Me.Registro.Size = New System.Drawing.Size(712, 333)
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TxtNombre)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.XtraTabControl2)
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
        Me.PanelPpal.Size = New System.Drawing.Size(712, 333)
        Me.PanelPpal.TabIndex = 0
        '
        'TxtNombre
        '
        Me.TxtNombre.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtNombre.EnterMoveNextControl = True
        Me.TxtNombre.Location = New System.Drawing.Point(183, 3)
        Me.TxtNombre.Name = "TxtNombre"
        Me.TxtNombre.P_Defecto = CType(0, Byte)
        Me.TxtNombre.P_Edicion = CType(1, Byte)
        Me.TxtNombre.P_HgiNavegar = Nothing
        Me.TxtNombre.P_Muestra = False
        Me.TxtNombre.P_Tabla = ""
        Me.TxtNombre.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtNombre.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtNombre.Properties.Appearance.Options.UseBackColor = True
        Me.TxtNombre.Properties.Appearance.Options.UseForeColor = True
        Me.TxtNombre.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNombre.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNombre.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtNombre.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtNombre.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtNombre.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtNombre.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtNombre.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtNombre.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtNombre.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtNombre.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNombre.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNombre.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNombre.Size = New System.Drawing.Size(320, 20)
        Me.TxtNombre.TabIndex = 2
        Me.TxtNombre.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(54, 3)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_HgiNavegar = Nothing
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = ""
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
        Me.HgiText1.Size = New System.Drawing.Size(73, 20)
        Me.HgiText1.TabIndex = 0
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(133, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(44, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Nombre"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Código"
        '
        'XtraTabControl2
        '
        Me.XtraTabControl2.Location = New System.Drawing.Point(3, 29)
        Me.XtraTabControl2.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl2.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl2.Name = "XtraTabControl2"
        Me.XtraTabControl2.SelectedTabPage = Me.XtraTabPage1
        Me.XtraTabControl2.Size = New System.Drawing.Size(709, 303)
        Me.XtraTabControl2.TabIndex = 4
        Me.XtraTabControl2.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2, Me.XtraTabPage3})
        Me.XtraTabControl2.TabStop = False
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.PanelGeneral)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(704, 277)
        Me.XtraTabPage1.Text = "General"
        '
        'PanelGeneral
        '
        Me.PanelGeneral.BackColor = System.Drawing.Color.Transparent
        Me.PanelGeneral.Border = True
        Me.PanelGeneral.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelGeneral.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelGeneral.Controls.Add(Me.TblPadre)
        Me.PanelGeneral.Controls.Add(Me.TblTipo)
        Me.PanelGeneral.Controls.Add(Me.Label5)
        Me.PanelGeneral.Controls.Add(Me.Label4)
        Me.PanelGeneral.Controls.Add(Me.RdgEstado)
        Me.PanelGeneral.Controls.Add(Me.RdgSexo)
        Me.PanelGeneral.Controls.Add(Me.XGrupo2)
        Me.PanelGeneral.Controls.Add(Me.XGrupo1)
        Me.PanelGeneral.Controls.Add(Me.XMadre)
        Me.PanelGeneral.Controls.Add(Me.TxtColor)
        Me.PanelGeneral.Controls.Add(Me.TxtEdad)
        Me.PanelGeneral.Controls.Add(Me.GroupControl1)
        Me.PanelGeneral.Controls.Add(Me.TblLote)
        Me.PanelGeneral.Controls.Add(Me.TxtPrecioVenta)
        Me.PanelGeneral.Controls.Add(Me.TxtPrecioCompra)
        Me.PanelGeneral.Controls.Add(Me.TxtOrigen)
        Me.PanelGeneral.Controls.Add(Me.TxtProcedencia)
        Me.PanelGeneral.Controls.Add(Me.TxtMicroship)
        Me.PanelGeneral.Controls.Add(Me.TxtRegistro)
        Me.PanelGeneral.Controls.Add(Me.TxtMotivoBaja)
        Me.PanelGeneral.Controls.Add(Me.TxtHierro)
        Me.PanelGeneral.Controls.Add(Me.Label19)
        Me.PanelGeneral.Controls.Add(Me.Label20)
        Me.PanelGeneral.Controls.Add(Me.Label21)
        Me.PanelGeneral.Controls.Add(Me.Label16)
        Me.PanelGeneral.Controls.Add(Me.Label17)
        Me.PanelGeneral.Controls.Add(Me.Label18)
        Me.PanelGeneral.Controls.Add(Me.Label15)
        Me.PanelGeneral.Controls.Add(Me.Label14)
        Me.PanelGeneral.Controls.Add(Me.Label13)
        Me.PanelGeneral.Controls.Add(Me.Label3)
        Me.PanelGeneral.Controls.Add(Me.XRaza)
        Me.PanelGeneral.CornerRadius = 20
        Me.PanelGeneral.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelGeneral.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelGeneral.Gradient = True
        Me.PanelGeneral.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelGeneral.GradientOffset = 1.0!
        Me.PanelGeneral.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelGeneral.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelGeneral.Grayscale = False
        Me.PanelGeneral.Image = Nothing
        Me.PanelGeneral.ImageAlpha = 75
        Me.PanelGeneral.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelGeneral.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelGeneral.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelGeneral.Location = New System.Drawing.Point(0, 0)
        Me.PanelGeneral.Name = "PanelGeneral"
        Me.PanelGeneral.Rounded = True
        Me.PanelGeneral.Size = New System.Drawing.Size(704, 277)
        Me.PanelGeneral.TabIndex = 0
        '
        'TblPadre
        '
        Me.TblPadre._EsConsulta = False
        Me.TblPadre._EsGrid = False
        Me.TblPadre._EsPersonaliza = False
        Me.TblPadre._EsTactil = False
        Me.TblPadre.BackColor = System.Drawing.Color.Transparent
        Me.TblPadre.CampoClave1 = Nothing
        Me.TblPadre.CampoDes = Nothing
        Me.TblPadre.Location = New System.Drawing.Point(3, 3)
        Me.TblPadre.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblPadre.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblPadre.Name = "TblPadre"
        Me.TblPadre.P_Edicion = CType(1, Byte)
        Me.TblPadre.P_STT = Nothing
        Me.TblPadre.P_Tooltip = Nothing
        Me.TblPadre.PReadOnly = False
        Me.TblPadre.Size = New System.Drawing.Size(336, 21)
        Me.TblPadre.TabIndex = 0
        Me.TblPadre.Tabla = "TblAnimales"
        Me.TblPadre.titulo = "Padre"
        '
        'TblTipo
        '
        Me.TblTipo._EsConsulta = False
        Me.TblTipo._EsGrid = False
        Me.TblTipo._EsPersonaliza = False
        Me.TblTipo._EsTactil = False
        Me.TblTipo.BackColor = System.Drawing.Color.Transparent
        Me.TblTipo.CampoClave1 = Nothing
        Me.TblTipo.CampoDes = Nothing
        Me.TblTipo.Location = New System.Drawing.Point(352, 25)
        Me.TblTipo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipo.Name = "TblTipo"
        Me.TblTipo.P_Edicion = CType(1, Byte)
        Me.TblTipo.P_STT = Nothing
        Me.TblTipo.P_Tooltip = Nothing
        Me.TblTipo.PReadOnly = False
        Me.TblTipo.Size = New System.Drawing.Size(336, 20)
        Me.TblTipo.TabIndex = 3
        Me.TblTipo.Tabla = "TblTiposAnimal"
        Me.TblTipo.titulo = "Tipo"
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(564, 50)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label5.Size = New System.Drawing.Size(40, 15)
        Me.Label5.TabIndex = 22
        Me.Label5.Text = "Estado"
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(564, 94)
        Me.Label4.Name = "Label4"
        Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label4.Size = New System.Drawing.Size(38, 15)
        Me.Label4.TabIndex = 24
        Me.Label4.Text = "Sexo"
        '
        'RdgEstado
        '
        Me.RdgEstado.EditValue = 0
        Me.RdgEstado.Location = New System.Drawing.Point(564, 59)
        Me.RdgEstado.Name = "RdgEstado"
        Me.RdgEstado.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RdgEstado.Properties.Appearance.Options.UseBackColor = True
        Me.RdgEstado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.RdgEstado.Properties.Columns = 2
        Me.RdgEstado.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Inactivo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Activo")})
        Me.RdgEstado.Size = New System.Drawing.Size(129, 27)
        Me.RdgEstado.TabIndex = 23
        '
        'RdgSexo
        '
        Me.RdgSexo.EditValue = 2
        Me.RdgSexo.Location = New System.Drawing.Point(567, 107)
        Me.RdgSexo.Name = "RdgSexo"
        Me.RdgSexo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RdgSexo.Properties.Appearance.Options.UseBackColor = True
        Me.RdgSexo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.RdgSexo.Properties.Columns = 2
        Me.RdgSexo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Macho"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Hembra")})
        Me.RdgSexo.Size = New System.Drawing.Size(129, 28)
        Me.RdgSexo.TabIndex = 25
        '
        'XGrupo2
        '
        Me.XGrupo2._EsConsulta = False
        Me.XGrupo2._EsGrid = False
        Me.XGrupo2._EsPersonaliza = False
        Me.XGrupo2._EsTactil = False
        Me.XGrupo2.BackColor = System.Drawing.Color.Transparent
        Me.XGrupo2.CampoClave1 = Nothing
        Me.XGrupo2.CampoDes = Nothing
        Me.XGrupo2.Location = New System.Drawing.Point(3, 248)
        Me.XGrupo2.MaximumSize = New System.Drawing.Size(500, 20)
        Me.XGrupo2.MinimumSize = New System.Drawing.Size(150, 20)
        Me.XGrupo2.Name = "XGrupo2"
        Me.XGrupo2.P_Edicion = CType(1, Byte)
        Me.XGrupo2.P_STT = Nothing
        Me.XGrupo2.P_Tooltip = Nothing
        Me.XGrupo2.PReadOnly = False
        Me.XGrupo2.Size = New System.Drawing.Size(219, 20)
        Me.XGrupo2.TabIndex = 31
        Me.XGrupo2.Tabla = "TblGrupos2"
        Me.XGrupo2.titulo = "Grupo 2"
        '
        'XGrupo1
        '
        Me.XGrupo1._EsConsulta = False
        Me.XGrupo1._EsGrid = False
        Me.XGrupo1._EsPersonaliza = False
        Me.XGrupo1._EsTactil = False
        Me.XGrupo1.BackColor = System.Drawing.Color.Transparent
        Me.XGrupo1.CampoClave1 = Nothing
        Me.XGrupo1.CampoDes = Nothing
        Me.XGrupo1.Location = New System.Drawing.Point(3, 225)
        Me.XGrupo1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.XGrupo1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.XGrupo1.Name = "XGrupo1"
        Me.XGrupo1.P_Edicion = CType(1, Byte)
        Me.XGrupo1.P_STT = Nothing
        Me.XGrupo1.P_Tooltip = Nothing
        Me.XGrupo1.PReadOnly = False
        Me.XGrupo1.Size = New System.Drawing.Size(219, 20)
        Me.XGrupo1.TabIndex = 30
        Me.XGrupo1.Tabla = "TblGrupos1"
        Me.XGrupo1.titulo = "Grupo 1"
        '
        'XMadre
        '
        Me.XMadre._EsConsulta = False
        Me.XMadre._EsGrid = False
        Me.XMadre._EsPersonaliza = False
        Me.XMadre._EsTactil = False
        Me.XMadre.BackColor = System.Drawing.Color.Transparent
        Me.XMadre.CampoClave1 = Nothing
        Me.XMadre.CampoDes = Nothing
        Me.XMadre.Location = New System.Drawing.Point(3, 26)
        Me.XMadre.MaximumSize = New System.Drawing.Size(500, 20)
        Me.XMadre.MinimumSize = New System.Drawing.Size(150, 20)
        Me.XMadre.Name = "XMadre"
        Me.XMadre.P_Edicion = CType(1, Byte)
        Me.XMadre.P_STT = Nothing
        Me.XMadre.P_Tooltip = Nothing
        Me.XMadre.PReadOnly = False
        Me.XMadre.Size = New System.Drawing.Size(336, 20)
        Me.XMadre.TabIndex = 2
        Me.XMadre.Tabla = "TblAnimales"
        Me.XMadre.titulo = "Madre"
        '
        'TxtColor
        '
        Me.TxtColor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtColor.EnterMoveNextControl = True
        Me.TxtColor.Location = New System.Drawing.Point(295, 74)
        Me.TxtColor.Name = "TxtColor"
        Me.TxtColor.P_Defecto = CType(0, Byte)
        Me.TxtColor.P_Edicion = CType(1, Byte)
        Me.TxtColor.P_HgiNavegar = Nothing
        Me.TxtColor.P_Muestra = False
        Me.TxtColor.P_Tabla = ""
        Me.TxtColor.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtColor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtColor.Properties.Appearance.Options.UseBackColor = True
        Me.TxtColor.Properties.Appearance.Options.UseForeColor = True
        Me.TxtColor.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtColor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtColor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtColor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtColor.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtColor.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtColor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtColor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtColor.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtColor.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtColor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtColor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtColor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtColor.Size = New System.Drawing.Size(73, 20)
        Me.TxtColor.TabIndex = 8
        Me.TxtColor.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtEdad
        '
        Me.TxtEdad.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEdad.EnterMoveNextControl = True
        Me.TxtEdad.Location = New System.Drawing.Point(295, 52)
        Me.TxtEdad.Name = "TxtEdad"
        Me.TxtEdad.P_Defecto = CType(0, Byte)
        Me.TxtEdad.P_Edicion = CType(1, Byte)
        Me.TxtEdad.P_HgiNavegar = Nothing
        Me.TxtEdad.P_Muestra = False
        Me.TxtEdad.P_Tabla = ""
        Me.TxtEdad.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEdad.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEdad.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEdad.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEdad.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEdad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEdad.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEdad.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEdad.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEdad.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEdad.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEdad.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEdad.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEdad.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEdad.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEdad.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEdad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEdad.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom
        Me.TxtEdad.Size = New System.Drawing.Size(73, 20)
        Me.TxtEdad.TabIndex = 6
        Me.TxtEdad.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'GroupControl1
        '
        Me.GroupControl1.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.GroupControl1.Appearance.BackColor2 = System.Drawing.Color.Transparent
        Me.GroupControl1.Appearance.Options.UseBackColor = True
        Me.GroupControl1.Controls.Add(Me.DatFecBaja)
        Me.GroupControl1.Controls.Add(Me.DatFec1Parto)
        Me.GroupControl1.Controls.Add(Me.DatFecDestete)
        Me.GroupControl1.Controls.Add(Me.DatFecCompra)
        Me.GroupControl1.Controls.Add(Me.DatFec1Servicio)
        Me.GroupControl1.Controls.Add(Me.DatFecNac)
        Me.GroupControl1.Controls.Add(Me.TxtPesoBaja)
        Me.GroupControl1.Controls.Add(Me.TxtPesoCompra)
        Me.GroupControl1.Controls.Add(Me.TxtPeso1Parto)
        Me.GroupControl1.Controls.Add(Me.TxtPeso1Servicio)
        Me.GroupControl1.Controls.Add(Me.Label12)
        Me.GroupControl1.Controls.Add(Me.Label11)
        Me.GroupControl1.Controls.Add(Me.Label10)
        Me.GroupControl1.Controls.Add(Me.Label9)
        Me.GroupControl1.Controls.Add(Me.TxtPesoNac)
        Me.GroupControl1.Controls.Add(Me.TxtPesoDestete)
        Me.GroupControl1.Controls.Add(Me.Label7)
        Me.GroupControl1.Controls.Add(Me.Label6)
        Me.GroupControl1.Location = New System.Drawing.Point(3, 52)
        Me.GroupControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(219, 170)
        Me.GroupControl1.TabIndex = 4
        Me.GroupControl1.Text = "Variable           Fecha                  Peso"
        '
        'DatFecBaja
        '
        Me.DatFecBaja.EditValue = Nothing
        Me.DatFecBaja.EnterMoveNextControl = True
        Me.DatFecBaja.Location = New System.Drawing.Point(74, 133)
        Me.DatFecBaja.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecBaja.Name = "DatFecBaja"
        Me.DatFecBaja.P_Defecto = CType(0, Byte)
        Me.DatFecBaja.P_HgiNavegar = Nothing
        Me.DatFecBaja.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecBaja.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecBaja.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecBaja.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecBaja.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecBaja.Properties.Appearance.Options.UseFont = True
        Me.DatFecBaja.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecBaja.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecBaja.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecBaja.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecBaja.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecBaja.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecBaja.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecBaja.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecBaja.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecBaja.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecBaja.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecBaja.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecBaja.Properties.NullDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFecBaja.Size = New System.Drawing.Size(81, 20)
        Me.DatFecBaja.TabIndex = 16
        '
        'DatFec1Parto
        '
        Me.DatFec1Parto.EditValue = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFec1Parto.EnterMoveNextControl = True
        Me.DatFec1Parto.Location = New System.Drawing.Point(74, 89)
        Me.DatFec1Parto.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFec1Parto.Name = "DatFec1Parto"
        Me.DatFec1Parto.P_Defecto = CType(0, Byte)
        Me.DatFec1Parto.P_HgiNavegar = Nothing
        Me.DatFec1Parto.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFec1Parto.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFec1Parto.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFec1Parto.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Parto.Properties.Appearance.Options.UseBackColor = True
        Me.DatFec1Parto.Properties.Appearance.Options.UseFont = True
        Me.DatFec1Parto.Properties.Appearance.Options.UseForeColor = True
        Me.DatFec1Parto.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFec1Parto.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Parto.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFec1Parto.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFec1Parto.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFec1Parto.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Parto.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFec1Parto.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFec1Parto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFec1Parto.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFec1Parto.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFec1Parto.Properties.NullDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFec1Parto.Size = New System.Drawing.Size(81, 20)
        Me.DatFec1Parto.TabIndex = 10
        '
        'DatFecDestete
        '
        Me.DatFecDestete.EditValue = Nothing
        Me.DatFecDestete.EnterMoveNextControl = True
        Me.DatFecDestete.Location = New System.Drawing.Point(75, 45)
        Me.DatFecDestete.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecDestete.Name = "DatFecDestete"
        Me.DatFecDestete.P_Defecto = CType(0, Byte)
        Me.DatFecDestete.P_HgiNavegar = Nothing
        Me.DatFecDestete.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecDestete.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecDestete.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecDestete.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecDestete.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecDestete.Properties.Appearance.Options.UseFont = True
        Me.DatFecDestete.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecDestete.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecDestete.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecDestete.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecDestete.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecDestete.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecDestete.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecDestete.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecDestete.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecDestete.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecDestete.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecDestete.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecDestete.Properties.NullDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFecDestete.Size = New System.Drawing.Size(81, 20)
        Me.DatFecDestete.TabIndex = 4
        '
        'DatFecCompra
        '
        Me.DatFecCompra.EditValue = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFecCompra.EnterMoveNextControl = True
        Me.DatFecCompra.Location = New System.Drawing.Point(74, 111)
        Me.DatFecCompra.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecCompra.Name = "DatFecCompra"
        Me.DatFecCompra.P_Defecto = CType(0, Byte)
        Me.DatFecCompra.P_HgiNavegar = Nothing
        Me.DatFecCompra.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFecCompra.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecCompra.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecCompra.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecCompra.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecCompra.Properties.Appearance.Options.UseFont = True
        Me.DatFecCompra.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecCompra.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecCompra.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecCompra.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecCompra.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecCompra.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecCompra.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecCompra.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecCompra.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecCompra.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecCompra.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecCompra.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecCompra.Properties.NullDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFecCompra.Size = New System.Drawing.Size(81, 20)
        Me.DatFecCompra.TabIndex = 13
        '
        'DatFec1Servicio
        '
        Me.DatFec1Servicio.EditValue = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFec1Servicio.EnterMoveNextControl = True
        Me.DatFec1Servicio.Location = New System.Drawing.Point(74, 67)
        Me.DatFec1Servicio.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFec1Servicio.Name = "DatFec1Servicio"
        Me.DatFec1Servicio.P_Defecto = CType(0, Byte)
        Me.DatFec1Servicio.P_HgiNavegar = Nothing
        Me.DatFec1Servicio.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFec1Servicio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFec1Servicio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFec1Servicio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Servicio.Properties.Appearance.Options.UseBackColor = True
        Me.DatFec1Servicio.Properties.Appearance.Options.UseFont = True
        Me.DatFec1Servicio.Properties.Appearance.Options.UseForeColor = True
        Me.DatFec1Servicio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFec1Servicio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Servicio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFec1Servicio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFec1Servicio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFec1Servicio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFec1Servicio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFec1Servicio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFec1Servicio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFec1Servicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFec1Servicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFec1Servicio.Properties.NullDate = New Date(1900, 1, 1, 0, 0, 0, 0)
        Me.DatFec1Servicio.Size = New System.Drawing.Size(81, 20)
        Me.DatFec1Servicio.TabIndex = 7
        '
        'DatFecNac
        '
        Me.DatFecNac.EditValue = Nothing
        Me.DatFecNac.EnterMoveNextControl = True
        Me.DatFecNac.Location = New System.Drawing.Point(75, 23)
        Me.DatFecNac.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecNac.Name = "DatFecNac"
        Me.DatFecNac.P_Defecto = CType(0, Byte)
        Me.DatFecNac.P_HgiNavegar = Nothing
        Me.DatFecNac.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[False]
        Me.DatFecNac.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecNac.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecNac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecNac.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecNac.Properties.Appearance.Options.UseFont = True
        Me.DatFecNac.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecNac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecNac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecNac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecNac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecNac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecNac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecNac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecNac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecNac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecNac.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecNac.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecNac.Properties.NullDate = "01/01/01 0:00:00"
        Me.DatFecNac.Properties.NullValuePromptShowForEmptyValue = True
        Me.DatFecNac.Size = New System.Drawing.Size(81, 20)
        Me.DatFecNac.TabIndex = 1
        '
        'TxtPesoBaja
        '
        Me.TxtPesoBaja.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPesoBaja.EnterMoveNextControl = True
        Me.TxtPesoBaja.Location = New System.Drawing.Point(156, 133)
        Me.TxtPesoBaja.Name = "TxtPesoBaja"
        Me.TxtPesoBaja.P_Defecto = CType(0, Byte)
        Me.TxtPesoBaja.P_Edicion = CType(1, Byte)
        Me.TxtPesoBaja.P_HgiNavegar = Nothing
        Me.TxtPesoBaja.P_Muestra = False
        Me.TxtPesoBaja.P_Tabla = ""
        Me.TxtPesoBaja.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPesoBaja.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoBaja.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPesoBaja.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPesoBaja.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPesoBaja.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoBaja.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPesoBaja.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoBaja.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPesoBaja.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPesoBaja.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoBaja.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPesoBaja.Size = New System.Drawing.Size(60, 20)
        Me.TxtPesoBaja.TabIndex = 17
        Me.TxtPesoBaja.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtPesoCompra
        '
        Me.TxtPesoCompra.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPesoCompra.EnterMoveNextControl = True
        Me.TxtPesoCompra.Location = New System.Drawing.Point(156, 111)
        Me.TxtPesoCompra.Name = "TxtPesoCompra"
        Me.TxtPesoCompra.P_Defecto = CType(0, Byte)
        Me.TxtPesoCompra.P_Edicion = CType(1, Byte)
        Me.TxtPesoCompra.P_HgiNavegar = Nothing
        Me.TxtPesoCompra.P_Muestra = False
        Me.TxtPesoCompra.P_Tabla = ""
        Me.TxtPesoCompra.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPesoCompra.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoCompra.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPesoCompra.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPesoCompra.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPesoCompra.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoCompra.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPesoCompra.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoCompra.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPesoCompra.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPesoCompra.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoCompra.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPesoCompra.Size = New System.Drawing.Size(60, 20)
        Me.TxtPesoCompra.TabIndex = 14
        Me.TxtPesoCompra.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtPeso1Parto
        '
        Me.TxtPeso1Parto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPeso1Parto.EnterMoveNextControl = True
        Me.TxtPeso1Parto.Location = New System.Drawing.Point(156, 89)
        Me.TxtPeso1Parto.Name = "TxtPeso1Parto"
        Me.TxtPeso1Parto.P_Defecto = CType(0, Byte)
        Me.TxtPeso1Parto.P_Edicion = CType(1, Byte)
        Me.TxtPeso1Parto.P_HgiNavegar = Nothing
        Me.TxtPeso1Parto.P_Muestra = False
        Me.TxtPeso1Parto.P_Tabla = ""
        Me.TxtPeso1Parto.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPeso1Parto.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPeso1Parto.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPeso1Parto.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPeso1Parto.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPeso1Parto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeso1Parto.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPeso1Parto.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPeso1Parto.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPeso1Parto.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPeso1Parto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeso1Parto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPeso1Parto.Size = New System.Drawing.Size(60, 20)
        Me.TxtPeso1Parto.TabIndex = 11
        Me.TxtPeso1Parto.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtPeso1Servicio
        '
        Me.TxtPeso1Servicio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPeso1Servicio.EnterMoveNextControl = True
        Me.TxtPeso1Servicio.Location = New System.Drawing.Point(156, 67)
        Me.TxtPeso1Servicio.Name = "TxtPeso1Servicio"
        Me.TxtPeso1Servicio.P_Defecto = CType(0, Byte)
        Me.TxtPeso1Servicio.P_Edicion = CType(1, Byte)
        Me.TxtPeso1Servicio.P_HgiNavegar = Nothing
        Me.TxtPeso1Servicio.P_Muestra = False
        Me.TxtPeso1Servicio.P_Tabla = ""
        Me.TxtPeso1Servicio.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPeso1Servicio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPeso1Servicio.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPeso1Servicio.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPeso1Servicio.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPeso1Servicio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeso1Servicio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPeso1Servicio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPeso1Servicio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPeso1Servicio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPeso1Servicio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPeso1Servicio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPeso1Servicio.Size = New System.Drawing.Size(60, 20)
        Me.TxtPeso1Servicio.TabIndex = 8
        Me.TxtPeso1Servicio.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(0, 133)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(28, 13)
        Me.Label12.TabIndex = 15
        Me.Label12.Text = "Baja"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(0, 111)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(44, 13)
        Me.Label11.TabIndex = 12
        Me.Label11.Text = "Compra"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(0, 89)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(52, 13)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "1er Parto"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(0, 67)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(63, 13)
        Me.Label9.TabIndex = 6
        Me.Label9.Text = "1er Servicio"
        '
        'TxtPesoNac
        '
        Me.TxtPesoNac.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPesoNac.EnterMoveNextControl = True
        Me.TxtPesoNac.Location = New System.Drawing.Point(157, 23)
        Me.TxtPesoNac.Name = "TxtPesoNac"
        Me.TxtPesoNac.P_Defecto = CType(0, Byte)
        Me.TxtPesoNac.P_Edicion = CType(1, Byte)
        Me.TxtPesoNac.P_HgiNavegar = Nothing
        Me.TxtPesoNac.P_Muestra = False
        Me.TxtPesoNac.P_Tabla = ""
        Me.TxtPesoNac.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPesoNac.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoNac.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPesoNac.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPesoNac.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPesoNac.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPesoNac.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPesoNac.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoNac.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPesoNac.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPesoNac.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPesoNac.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPesoNac.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPesoNac.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPesoNac.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPesoNac.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPesoNac.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPesoNac.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPesoNac.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPesoNac.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPesoNac.Size = New System.Drawing.Size(59, 20)
        Me.TxtPesoNac.TabIndex = 3
        Me.TxtPesoNac.TipoDato = FworkHgi.HgiText.TipoDatos.Cantidad
        '
        'TxtPesoDestete
        '
        Me.TxtPesoDestete.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPesoDestete.EnterMoveNextControl = True
        Me.TxtPesoDestete.Location = New System.Drawing.Point(157, 45)
        Me.TxtPesoDestete.Name = "TxtPesoDestete"
        Me.TxtPesoDestete.P_Defecto = CType(0, Byte)
        Me.TxtPesoDestete.P_Edicion = CType(1, Byte)
        Me.TxtPesoDestete.P_HgiNavegar = Nothing
        Me.TxtPesoDestete.P_Muestra = False
        Me.TxtPesoDestete.P_Tabla = ""
        Me.TxtPesoDestete.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPesoDestete.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoDestete.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPesoDestete.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPesoDestete.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPesoDestete.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoDestete.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPesoDestete.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPesoDestete.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPesoDestete.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPesoDestete.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtPesoDestete.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPesoDestete.Size = New System.Drawing.Size(60, 20)
        Me.TxtPesoDestete.TabIndex = 5
        Me.TxtPesoDestete.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(0, 45)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(45, 13)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Destete"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(0, 23)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(62, 13)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Nacimiento "
        '
        'TblLote
        '
        Me.TblLote._EsConsulta = False
        Me.TblLote._EsGrid = False
        Me.TblLote._EsPersonaliza = False
        Me.TblLote._EsTactil = False
        Me.TblLote.BackColor = System.Drawing.Color.Transparent
        Me.TblLote.CampoClave1 = Nothing
        Me.TblLote.CampoDes = Nothing
        Me.TblLote.Location = New System.Drawing.Point(223, 140)
        Me.TblLote.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLote.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLote.Name = "TblLote"
        Me.TblLote.P_Edicion = CType(1, Byte)
        Me.TblLote.P_STT = Nothing
        Me.TblLote.P_Tooltip = Nothing
        Me.TblLote.PReadOnly = False
        Me.TblLote.Size = New System.Drawing.Size(224, 20)
        Me.TblLote.TabIndex = 13
        Me.TblLote.Tabla = "TblLotesG"
        Me.TblLote.titulo = "Lote"
        '
        'TxtPrecioVenta
        '
        Me.TxtPrecioVenta.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPrecioVenta.EnterMoveNextControl = True
        Me.TxtPrecioVenta.Location = New System.Drawing.Point(534, 186)
        Me.TxtPrecioVenta.Name = "TxtPrecioVenta"
        Me.TxtPrecioVenta.P_Defecto = CType(0, Byte)
        Me.TxtPrecioVenta.P_Edicion = CType(1, Byte)
        Me.TxtPrecioVenta.P_HgiNavegar = Nothing
        Me.TxtPrecioVenta.P_Muestra = False
        Me.TxtPrecioVenta.P_Tabla = ""
        Me.TxtPrecioVenta.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPrecioVenta.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPrecioVenta.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPrecioVenta.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPrecioVenta.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrecioVenta.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecioVenta.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPrecioVenta.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPrecioVenta.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPrecioVenta.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrecioVenta.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecioVenta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrecioVenta.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPrecioVenta.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPrecioVenta.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPrecioVenta.Size = New System.Drawing.Size(60, 20)
        Me.TxtPrecioVenta.TabIndex = 29
        Me.TxtPrecioVenta.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtPrecioCompra
        '
        Me.TxtPrecioCompra.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPrecioCompra.EnterMoveNextControl = True
        Me.TxtPrecioCompra.Location = New System.Drawing.Point(534, 163)
        Me.TxtPrecioCompra.Name = "TxtPrecioCompra"
        Me.TxtPrecioCompra.P_Defecto = CType(0, Byte)
        Me.TxtPrecioCompra.P_Edicion = CType(1, Byte)
        Me.TxtPrecioCompra.P_HgiNavegar = Nothing
        Me.TxtPrecioCompra.P_Muestra = False
        Me.TxtPrecioCompra.P_Tabla = ""
        Me.TxtPrecioCompra.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtPrecioCompra.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPrecioCompra.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPrecioCompra.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPrecioCompra.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrecioCompra.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecioCompra.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPrecioCompra.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPrecioCompra.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPrecioCompra.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrecioCompra.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecioCompra.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrecioCompra.Properties.Mask.EditMask = "d"
        Me.TxtPrecioCompra.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPrecioCompra.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPrecioCompra.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPrecioCompra.Size = New System.Drawing.Size(60, 20)
        Me.TxtPrecioCompra.TabIndex = 27
        Me.TxtPrecioCompra.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtOrigen
        '
        Me.TxtOrigen.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtOrigen.EnterMoveNextControl = True
        Me.TxtOrigen.Location = New System.Drawing.Point(295, 163)
        Me.TxtOrigen.Name = "TxtOrigen"
        Me.TxtOrigen.P_Defecto = CType(0, Byte)
        Me.TxtOrigen.P_Edicion = CType(1, Byte)
        Me.TxtOrigen.P_HgiNavegar = Nothing
        Me.TxtOrigen.P_Muestra = False
        Me.TxtOrigen.P_Tabla = ""
        Me.TxtOrigen.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtOrigen.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtOrigen.Properties.Appearance.Options.UseBackColor = True
        Me.TxtOrigen.Properties.Appearance.Options.UseForeColor = True
        Me.TxtOrigen.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtOrigen.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtOrigen.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtOrigen.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtOrigen.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtOrigen.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtOrigen.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtOrigen.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtOrigen.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtOrigen.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtOrigen.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtOrigen.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtOrigen.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtOrigen.Size = New System.Drawing.Size(150, 20)
        Me.TxtOrigen.TabIndex = 15
        Me.TxtOrigen.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtProcedencia
        '
        Me.TxtProcedencia.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtProcedencia.EnterMoveNextControl = True
        Me.TxtProcedencia.Location = New System.Drawing.Point(295, 118)
        Me.TxtProcedencia.Name = "TxtProcedencia"
        Me.TxtProcedencia.P_Defecto = CType(0, Byte)
        Me.TxtProcedencia.P_Edicion = CType(1, Byte)
        Me.TxtProcedencia.P_HgiNavegar = Nothing
        Me.TxtProcedencia.P_Muestra = False
        Me.TxtProcedencia.P_Tabla = ""
        Me.TxtProcedencia.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtProcedencia.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtProcedencia.Properties.Appearance.Options.UseBackColor = True
        Me.TxtProcedencia.Properties.Appearance.Options.UseForeColor = True
        Me.TxtProcedencia.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtProcedencia.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtProcedencia.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtProcedencia.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtProcedencia.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtProcedencia.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtProcedencia.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtProcedencia.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtProcedencia.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtProcedencia.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtProcedencia.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtProcedencia.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtProcedencia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtProcedencia.Size = New System.Drawing.Size(73, 20)
        Me.TxtProcedencia.TabIndex = 12
        Me.TxtProcedencia.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtMicroship
        '
        Me.TxtMicroship.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMicroship.EnterMoveNextControl = True
        Me.TxtMicroship.Location = New System.Drawing.Point(444, 74)
        Me.TxtMicroship.Name = "TxtMicroship"
        Me.TxtMicroship.P_Defecto = CType(0, Byte)
        Me.TxtMicroship.P_Edicion = CType(1, Byte)
        Me.TxtMicroship.P_HgiNavegar = Nothing
        Me.TxtMicroship.P_Muestra = False
        Me.TxtMicroship.P_Tabla = ""
        Me.TxtMicroship.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtMicroship.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMicroship.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMicroship.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMicroship.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMicroship.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMicroship.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMicroship.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMicroship.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMicroship.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMicroship.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMicroship.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMicroship.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMicroship.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMicroship.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMicroship.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMicroship.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMicroship.Size = New System.Drawing.Size(66, 20)
        Me.TxtMicroship.TabIndex = 21
        Me.TxtMicroship.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtRegistro
        '
        Me.TxtRegistro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRegistro.EnterMoveNextControl = True
        Me.TxtRegistro.Location = New System.Drawing.Point(295, 96)
        Me.TxtRegistro.Name = "TxtRegistro"
        Me.TxtRegistro.P_Defecto = CType(0, Byte)
        Me.TxtRegistro.P_Edicion = CType(1, Byte)
        Me.TxtRegistro.P_HgiNavegar = Nothing
        Me.TxtRegistro.P_Muestra = False
        Me.TxtRegistro.P_Tabla = ""
        Me.TxtRegistro.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtRegistro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtRegistro.Properties.Appearance.Options.UseBackColor = True
        Me.TxtRegistro.Properties.Appearance.Options.UseForeColor = True
        Me.TxtRegistro.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRegistro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRegistro.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtRegistro.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtRegistro.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtRegistro.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtRegistro.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtRegistro.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtRegistro.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtRegistro.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtRegistro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRegistro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtRegistro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtRegistro.Size = New System.Drawing.Size(73, 20)
        Me.TxtRegistro.TabIndex = 10
        Me.TxtRegistro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtMotivoBaja
        '
        Me.TxtMotivoBaja.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMotivoBaja.EnterMoveNextControl = True
        Me.TxtMotivoBaja.Location = New System.Drawing.Point(295, 186)
        Me.TxtMotivoBaja.Name = "TxtMotivoBaja"
        Me.TxtMotivoBaja.P_Defecto = CType(0, Byte)
        Me.TxtMotivoBaja.P_Edicion = CType(1, Byte)
        Me.TxtMotivoBaja.P_HgiNavegar = Nothing
        Me.TxtMotivoBaja.P_Muestra = False
        Me.TxtMotivoBaja.P_Tabla = ""
        Me.TxtMotivoBaja.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtMotivoBaja.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMotivoBaja.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMotivoBaja.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMotivoBaja.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMotivoBaja.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMotivoBaja.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMotivoBaja.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMotivoBaja.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMotivoBaja.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMotivoBaja.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMotivoBaja.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMotivoBaja.Size = New System.Drawing.Size(150, 20)
        Me.TxtMotivoBaja.TabIndex = 17
        Me.TxtMotivoBaja.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtHierro
        '
        Me.TxtHierro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtHierro.EnterMoveNextControl = True
        Me.TxtHierro.Location = New System.Drawing.Point(444, 52)
        Me.TxtHierro.Name = "TxtHierro"
        Me.TxtHierro.P_Defecto = CType(0, Byte)
        Me.TxtHierro.P_Edicion = CType(1, Byte)
        Me.TxtHierro.P_HgiNavegar = Nothing
        Me.TxtHierro.P_Muestra = False
        Me.TxtHierro.P_Tabla = ""
        Me.TxtHierro.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtHierro.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtHierro.Properties.Appearance.Options.UseBackColor = True
        Me.TxtHierro.Properties.Appearance.Options.UseForeColor = True
        Me.TxtHierro.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtHierro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtHierro.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtHierro.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtHierro.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtHierro.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtHierro.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtHierro.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtHierro.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtHierro.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtHierro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtHierro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtHierro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtHierro.Size = New System.Drawing.Size(66, 20)
        Me.TxtHierro.TabIndex = 19
        Me.TxtHierro.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Location = New System.Drawing.Point(221, 52)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(31, 13)
        Me.Label19.TabIndex = 5
        Me.Label19.Text = "Edad"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Location = New System.Drawing.Point(452, 186)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(67, 13)
        Me.Label20.TabIndex = 28
        Me.Label20.Text = "Precio Venta"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Location = New System.Drawing.Point(454, 163)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(76, 13)
        Me.Label21.TabIndex = 26
        Me.Label21.Text = "Precio Compra"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(221, 163)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(39, 13)
        Me.Label16.TabIndex = 14
        Me.Label16.Text = "Origen"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(220, 118)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(65, 13)
        Me.Label17.TabIndex = 11
        Me.Label17.Text = "Procedencia"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Location = New System.Drawing.Point(221, 74)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(32, 13)
        Me.Label18.TabIndex = 7
        Me.Label18.Text = "Color"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(370, 74)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(52, 13)
        Me.Label15.TabIndex = 20
        Me.Label15.Text = "MicroShip"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(221, 96)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(47, 13)
        Me.Label14.TabIndex = 9
        Me.Label14.Text = "Registro"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(221, 186)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(63, 13)
        Me.Label13.TabIndex = 16
        Me.Label13.Text = "Motivo Baja"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(370, 52)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(36, 13)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "Hierro"
        '
        'XRaza
        '
        Me.XRaza._EsConsulta = False
        Me.XRaza._EsGrid = False
        Me.XRaza._EsPersonaliza = False
        Me.XRaza._EsTactil = False
        Me.XRaza.BackColor = System.Drawing.Color.Transparent
        Me.XRaza.CampoClave1 = Nothing
        Me.XRaza.CampoDes = Nothing
        Me.XRaza.Location = New System.Drawing.Point(352, 3)
        Me.XRaza.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XRaza.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XRaza.Name = "XRaza"
        Me.XRaza.P_Edicion = CType(1, Byte)
        Me.XRaza.P_STT = Nothing
        Me.XRaza.P_Tooltip = Nothing
        Me.XRaza.PReadOnly = False
        Me.XRaza.Size = New System.Drawing.Size(336, 21)
        Me.XRaza.TabIndex = 1
        Me.XRaza.Tabla = "TblRazas"
        Me.XRaza.titulo = "Raza"
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.PanelPPal2)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(704, 277)
        Me.XtraTabPage2.Text = "Reproduccion"
        '
        'PanelPPal2
        '
        Me.PanelPPal2.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal2.Border = True
        Me.PanelPPal2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal2.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal2.Controls.Add(Me.TxtCrias1)
        Me.PanelPPal2.Controls.Add(Me.DgrServicios)
        Me.PanelPPal2.Controls.Add(Me.DgrPartos)
        Me.PanelPPal2.Controls.Add(Me.TxtMachos)
        Me.PanelPPal2.Controls.Add(Me.TxtHembras)
        Me.PanelPPal2.Controls.Add(Me.Label24)
        Me.PanelPPal2.Controls.Add(Me.Label23)
        Me.PanelPPal2.Controls.Add(Me.Label22)
        Me.PanelPPal2.CornerRadius = 20
        Me.PanelPPal2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelPPal2.Gradient = True
        Me.PanelPPal2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal2.GradientOffset = 1.0!
        Me.PanelPPal2.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal2.Grayscale = False
        Me.PanelPPal2.Image = Nothing
        Me.PanelPPal2.ImageAlpha = 75
        Me.PanelPPal2.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal2.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal2.Location = New System.Drawing.Point(0, 0)
        Me.PanelPPal2.Name = "PanelPPal2"
        Me.PanelPPal2.Rounded = True
        Me.PanelPPal2.Size = New System.Drawing.Size(704, 277)
        Me.PanelPPal2.TabIndex = 0
        '
        'TxtCrias1
        '
        Me.TxtCrias1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCrias1.EnterMoveNextControl = True
        Me.TxtCrias1.Location = New System.Drawing.Point(603, 2)
        Me.TxtCrias1.Name = "TxtCrias1"
        Me.TxtCrias1.P_Defecto = CType(0, Byte)
        Me.TxtCrias1.P_Edicion = CType(1, Byte)
        Me.TxtCrias1.P_HgiNavegar = Nothing
        Me.TxtCrias1.P_Muestra = False
        Me.TxtCrias1.P_Tabla = ""
        Me.TxtCrias1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCrias1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCrias1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCrias1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCrias1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCrias1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCrias1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCrias1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCrias1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCrias1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCrias1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCrias1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCrias1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCrias1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCrias1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCrias1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCrias1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCrias1.Size = New System.Drawing.Size(56, 20)
        Me.TxtCrias1.TabIndex = 38
        Me.TxtCrias1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'DgrServicios
        '
        Me.DgrServicios.Adicionar = True
        Me.DgrServicios.AutoGuardar = False
        Me.DgrServicios.CamposAnt = True
        Me.DgrServicios.Defecto = True
        Me.DgrServicios.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrServicios.Location = New System.Drawing.Point(2, 165)
        Me.DgrServicios.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrServicios.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrServicios.MuestraGrupo = False
        Me.DgrServicios.MuestraTitulo = False
        Me.DgrServicios.Name = "DgrServicios"
        Me.DgrServicios.P_Edicion = CType(1, Byte)
        Me.DgrServicios.Size = New System.Drawing.Size(527, 97)
        Me.DgrServicios.SoloLectura = False
        Me.DgrServicios.SoloLecturaW = False
        Me.DgrServicios.TabIndex = 37
        Me.DgrServicios.TeclaMaestro = False
        Me.DgrServicios.Titulo = Nothing
        Me.DgrServicios.ValidaCeros = True
        '
        'DgrPartos
        '
        Me.DgrPartos.Adicionar = True
        Me.DgrPartos.AutoGuardar = False
        Me.DgrPartos.CamposAnt = True
        Me.DgrPartos.Defecto = True
        Me.DgrPartos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrPartos.Location = New System.Drawing.Point(3, 0)
        Me.DgrPartos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrPartos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrPartos.MuestraGrupo = False
        Me.DgrPartos.MuestraTitulo = False
        Me.DgrPartos.Name = "DgrPartos"
        Me.DgrPartos.P_Edicion = CType(1, Byte)
        Me.DgrPartos.Size = New System.Drawing.Size(526, 159)
        Me.DgrPartos.SoloLectura = False
        Me.DgrPartos.SoloLecturaW = False
        Me.DgrPartos.TabIndex = 36
        Me.DgrPartos.TeclaMaestro = False
        Me.DgrPartos.Titulo = Nothing
        Me.DgrPartos.ValidaCeros = True
        '
        'TxtMachos
        '
        Me.TxtMachos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtMachos.EnterMoveNextControl = True
        Me.TxtMachos.Location = New System.Drawing.Point(603, 52)
        Me.TxtMachos.Name = "TxtMachos"
        Me.TxtMachos.P_Defecto = CType(0, Byte)
        Me.TxtMachos.P_Edicion = CType(1, Byte)
        Me.TxtMachos.P_HgiNavegar = Nothing
        Me.TxtMachos.P_Muestra = False
        Me.TxtMachos.P_Tabla = ""
        Me.TxtMachos.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtMachos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMachos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMachos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMachos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMachos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMachos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMachos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMachos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMachos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMachos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMachos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMachos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMachos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMachos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMachos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtMachos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMachos.Size = New System.Drawing.Size(60, 20)
        Me.TxtMachos.TabIndex = 35
        Me.TxtMachos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtHembras
        '
        Me.TxtHembras.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtHembras.EnterMoveNextControl = True
        Me.TxtHembras.Location = New System.Drawing.Point(603, 26)
        Me.TxtHembras.Name = "TxtHembras"
        Me.TxtHembras.P_Defecto = CType(0, Byte)
        Me.TxtHembras.P_Edicion = CType(1, Byte)
        Me.TxtHembras.P_HgiNavegar = Nothing
        Me.TxtHembras.P_Muestra = False
        Me.TxtHembras.P_Tabla = ""
        Me.TxtHembras.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtHembras.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtHembras.Properties.Appearance.Options.UseBackColor = True
        Me.TxtHembras.Properties.Appearance.Options.UseForeColor = True
        Me.TxtHembras.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtHembras.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtHembras.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtHembras.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtHembras.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtHembras.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtHembras.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtHembras.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtHembras.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtHembras.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtHembras.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtHembras.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtHembras.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtHembras.Size = New System.Drawing.Size(60, 20)
        Me.TxtHembras.TabIndex = 33
        Me.TxtHembras.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Location = New System.Drawing.Point(548, 59)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(43, 13)
        Me.Label24.TabIndex = 34
        Me.Label24.Text = "Machos"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Location = New System.Drawing.Point(548, 33)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(49, 13)
        Me.Label23.TabIndex = 32
        Me.Label23.Text = "Hembras"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Location = New System.Drawing.Point(548, 7)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(31, 13)
        Me.Label22.TabIndex = 31
        Me.Label22.Text = "Crias"
        '
        'XtraTabPage3
        '
        Me.XtraTabPage3.Controls.Add(Me.PanelPPal3)
        Me.XtraTabPage3.Name = "XtraTabPage3"
        Me.XtraTabPage3.Size = New System.Drawing.Size(704, 277)
        Me.XtraTabPage3.Text = "Produccion"
        '
        'PanelPPal3
        '
        Me.PanelPPal3.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal3.Border = True
        Me.PanelPPal3.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal3.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal3.Controls.Add(Me.DgrProduccion)
        Me.PanelPPal3.Controls.Add(Me.DgrLactancias)
        Me.PanelPPal3.CornerRadius = 20
        Me.PanelPPal3.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelPPal3.Gradient = True
        Me.PanelPPal3.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal3.GradientOffset = 1.0!
        Me.PanelPPal3.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal3.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal3.Grayscale = False
        Me.PanelPPal3.Image = Nothing
        Me.PanelPPal3.ImageAlpha = 75
        Me.PanelPPal3.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal3.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal3.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal3.Location = New System.Drawing.Point(0, 0)
        Me.PanelPPal3.Name = "PanelPPal3"
        Me.PanelPPal3.Rounded = True
        Me.PanelPPal3.Size = New System.Drawing.Size(704, 277)
        Me.PanelPPal3.TabIndex = 0
        '
        'DgrProduccion
        '
        Me.DgrProduccion.Adicionar = True
        Me.DgrProduccion.AutoGuardar = False
        Me.DgrProduccion.CamposAnt = True
        Me.DgrProduccion.Defecto = True
        Me.DgrProduccion.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrProduccion.Location = New System.Drawing.Point(356, 3)
        Me.DgrProduccion.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrProduccion.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrProduccion.MuestraGrupo = False
        Me.DgrProduccion.MuestraTitulo = False
        Me.DgrProduccion.Name = "DgrProduccion"
        Me.DgrProduccion.P_Edicion = CType(1, Byte)
        Me.DgrProduccion.Size = New System.Drawing.Size(350, 258)
        Me.DgrProduccion.SoloLectura = False
        Me.DgrProduccion.SoloLecturaW = False
        Me.DgrProduccion.TabIndex = 2
        Me.DgrProduccion.TeclaMaestro = False
        Me.DgrProduccion.Titulo = Nothing
        Me.DgrProduccion.ValidaCeros = True
        '
        'DgrLactancias
        '
        Me.DgrLactancias.Adicionar = True
        Me.DgrLactancias.AutoGuardar = False
        Me.DgrLactancias.CamposAnt = True
        Me.DgrLactancias.Defecto = True
        Me.DgrLactancias.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrLactancias.Location = New System.Drawing.Point(3, 3)
        Me.DgrLactancias.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrLactancias.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrLactancias.MuestraGrupo = False
        Me.DgrLactancias.MuestraTitulo = False
        Me.DgrLactancias.Name = "DgrLactancias"
        Me.DgrLactancias.P_Edicion = CType(1, Byte)
        Me.DgrLactancias.Size = New System.Drawing.Size(350, 258)
        Me.DgrLactancias.SoloLectura = False
        Me.DgrLactancias.SoloLecturaW = False
        Me.DgrLactancias.TabIndex = 1
        Me.DgrLactancias.TeclaMaestro = False
        Me.DgrLactancias.Titulo = Nothing
        Me.DgrLactancias.ValidaCeros = True
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(712, 333)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = False
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.Size = New System.Drawing.Size(103, 81)
        Me.HgiGrid1.SoloLectura = False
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
        Me.PanelTitulo.Grayscale = True
        Me.PanelTitulo.Image = Nothing
        Me.PanelTitulo.ImageAlpha = 75
        Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(712, 35)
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
        'ChartControl1
        '
        XyDiagram1.AxisX.Label.TextPattern = "{V:n2}"
        XyDiagram1.AxisX.VisibleInPanesSerializable = "-1"
        XyDiagram1.AxisY.Label.TextPattern = "{V:n2}"
        XyDiagram1.AxisY.VisibleInPanesSerializable = "-1"
        Me.ChartControl1.Diagram = XyDiagram1
        Me.ChartControl1.Legend.Name = "Default Legend"
        Me.ChartControl1.Location = New System.Drawing.Point(0, 0)
        Me.ChartControl1.Name = "ChartControl1"
        SideBySideBarSeriesLabel1.TextPattern = "{V}"
        Series1.Label = SideBySideBarSeriesLabel1
        Series1.Name = "Series 1"
        SideBySideBarSeriesLabel2.TextPattern = "{V}"
        Series2.Label = SideBySideBarSeriesLabel2
        Series2.Name = "Series 2"
        Me.ChartControl1.SeriesSerializable = New DevExpress.XtraCharts.Series() {Series1, Series2}
        SideBySideBarSeriesLabel3.TextPattern = "{V}"
        Me.ChartControl1.SeriesTemplate.Label = SideBySideBarSeriesLabel3
        Me.ChartControl1.Size = New System.Drawing.Size(300, 200)
        Me.ChartControl1.TabIndex = 0
        '
        'NavBarControl1
        '
        Me.NavBarControl1.ActiveGroup = Me.NavBarGroup1
        Me.NavBarControl1.ContentButtonHint = Nothing
        Me.NavBarControl1.Groups.AddRange(New DevExpress.XtraNavBar.NavBarGroup() {Me.NavBarGroup1})
        Me.NavBarControl1.Location = New System.Drawing.Point(0, 0)
        Me.NavBarControl1.Name = "NavBarControl1"
        Me.NavBarControl1.OptionsNavPane.ExpandedWidth = 140
        Me.NavBarControl1.Size = New System.Drawing.Size(140, 300)
        Me.NavBarControl1.TabIndex = 0
        Me.NavBarControl1.Text = "NavBarControl1"
        '
        'NavBarGroup1
        '
        Me.NavBarGroup1.Caption = "NavBarGroup1"
        Me.NavBarGroup1.Expanded = True
        Me.NavBarGroup1.Name = "NavBarGroup1"
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(19, 372)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(491, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 58)
        Me.HgiNavegar1.TabIndex = 1
        '
        'FrmMAnimales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(747, 444)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmMAnimales"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AAnimales"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtNombre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.XtraTabControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl2.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.PanelGeneral.ResumeLayout(False)
        Me.PanelGeneral.PerformLayout()
        CType(Me.RdgEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RdgSexo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtColor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEdad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.GroupControl1.PerformLayout()
        CType(Me.DatFecBaja.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecBaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFec1Parto.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFec1Parto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecDestete.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecDestete.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecCompra.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecCompra.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFec1Servicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFec1Servicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecNac.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecNac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPesoBaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPesoCompra.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPeso1Parto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPeso1Servicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPesoNac.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPesoDestete.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPrecioVenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPrecioCompra.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtOrigen.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtProcedencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMicroship.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRegistro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMotivoBaja.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtHierro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.PanelPPal2.ResumeLayout(False)
        Me.PanelPPal2.PerformLayout()
        CType(Me.TxtCrias1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrServicios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrPartos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMachos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtHembras.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage3.ResumeLayout(False)
        Me.PanelPPal3.ResumeLayout(False)
        CType(Me.DgrProduccion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrLactancias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(XyDiagram1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Series1,System.ComponentModel.ISupportInitialize).EndInit
        CType(SideBySideBarSeriesLabel2,System.ComponentModel.ISupportInitialize).EndInit
        CType(Series2,System.ComponentModel.ISupportInitialize).EndInit
        CType(SideBySideBarSeriesLabel3,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ChartControl1,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.NavBarControl1,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo1 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo2 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents XtraTabControl2 As FworkHgi.HgiTab
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents PanelGeneral As Dna2.Forms.AlphaGradientPanel
    Public WithEvents TxtColor As FworkHgi.HgiText
    Public WithEvents TxtEdad As FworkHgi.HgiText
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents TxtPesoBaja As FworkHgi.HgiText
    Friend WithEvents TxtPesoCompra As FworkHgi.HgiText
    Friend WithEvents TxtPeso1Parto As FworkHgi.HgiText
    Friend WithEvents TxtPeso1Servicio As FworkHgi.HgiText
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents TxtPesoNac As FworkHgi.HgiText
    Friend WithEvents TxtPesoDestete As FworkHgi.HgiText
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TblLote As FworkHgi.HgiComboTabla
    Friend WithEvents TxtPrecioVenta As FworkHgi.HgiText
    Friend WithEvents TxtPrecioCompra As FworkHgi.HgiText
    Friend WithEvents TxtOrigen As FworkHgi.HgiText
    Friend WithEvents TxtProcedencia As FworkHgi.HgiText
    Friend WithEvents TxtMicroship As FworkHgi.HgiText
    Friend WithEvents TxtRegistro As FworkHgi.HgiText
    Friend WithEvents TxtMotivoBaja As FworkHgi.HgiText
    Friend WithEvents TxtHierro As FworkHgi.HgiText
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents XRaza As FworkHgi.HgiComboTabla
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage3 As DevExpress.XtraTab.XtraTabPage
    Public WithEvents TxtNombre As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PanelPPal2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtCrias1 As FworkHgi.HgiText
    Friend WithEvents DgrServicios As FworkHgi.HgiGrid
    Friend WithEvents DgrPartos As FworkHgi.HgiGrid
    Friend WithEvents TxtMachos As FworkHgi.HgiText
    Friend WithEvents TxtHembras As FworkHgi.HgiText
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents PanelPPal3 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrLactancias As FworkHgi.HgiGrid
    Friend WithEvents XMadre As FworkHgi.HgiComboTabla
    Friend WithEvents XGrupo2 As FworkHgi.HgiComboTabla
    Friend WithEvents XGrupo1 As FworkHgi.HgiComboTabla
    Friend WithEvents RdgSexo As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents RdgEstado As DevExpress.XtraEditors.RadioGroup
    Public WithEvents Label4 As System.Windows.Forms.Label
    Public WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents DatFecNac As FworkHgi.HgiFecha
    Friend WithEvents TblTipo As FworkHgi.HgiComboTabla
    Friend WithEvents ChartControl1 As DevExpress.XtraCharts.ChartControl
    Friend WithEvents NavBarControl1 As DevExpress.XtraNavBar.NavBarControl
    Friend WithEvents NavBarGroup1 As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents TblPadre As FworkHgi.HgiComboTabla
    Friend WithEvents DgrProduccion As FworkHgi.HgiGrid
    Friend WithEvents DatFecCompra As FworkHgi.HgiFecha
    Friend WithEvents DatFec1Servicio As FworkHgi.HgiFecha
    Friend WithEvents DatFecBaja As FworkHgi.HgiFecha
    Friend WithEvents DatFec1Parto As FworkHgi.HgiFecha
    Friend WithEvents DatFecDestete As FworkHgi.HgiFecha
    Public WithEvents HgiNavegar1 As HgiNavegar
#End Region
End Class