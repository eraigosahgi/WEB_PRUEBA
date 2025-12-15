<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultaProducto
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
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultaProducto))
		Me.Panel1 = New DevExpress.XtraEditors.PanelControl()
		Me.Panel2 = New DevExpress.XtraEditors.PanelControl()
		Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
		Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
		Me.PanelControl5 = New DevExpress.XtraEditors.PanelControl()
		Me.PanelControl4 = New DevExpress.XtraEditors.PanelControl()
		Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
		Me.txtDesProducto = New System.Windows.Forms.TextBox()
		Me.ColeccionImagenes = New DevExpress.Utils.ImageCollection(Me.components)
		Me.DigitalBackgroundLayerComponent2 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.Panel4 = New DevExpress.XtraEditors.PanelControl()
		Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
		Me.PanelPrueba = New DevExpress.XtraEditors.PanelControl()
		Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.HgiImagen = New FworkHgi.CtrHgiImagen()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.LblExistencia = New FworkHgi.HgiLabel()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.LblPrecio = New FworkHgi.HgiLabel()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.LblEmpresa = New FworkHgi.HgiLabel()
		Me.LblFecha = New FworkHgi.HgiLabel()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.TxtProductoCodigio = New FworkHgi.HgiText()
		Me.CmdSalir = New FworkHgi.HgiBoton()
		Me.DatFecha = New FworkHgi.HgiFecha()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.HgiLblTitulo = New FworkHgi.HgiLabel()
		Me.LblUsuario = New FworkHgi.HgiLabel()
		Me.HgiLabel12 = New FworkHgi.HgiLabel()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		CType(Me.Panel1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel1.SuspendLayout()
		CType(Me.Panel2, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel2.SuspendLayout()
		CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl2.SuspendLayout()
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl1.SuspendLayout()
		CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl5.SuspendLayout()
		CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl4.SuspendLayout()
		CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl3.SuspendLayout()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.Panel4, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Panel4.SuspendLayout()
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelPrueba, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelPrueba.SuspendLayout()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtProductoCodigio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'Panel1
		'
		Me.Panel1.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.Panel1.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.Panel1.Appearance.Options.UseBackColor = True
		Me.Panel1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.Panel1.Controls.Add(Me.HgiLabel1)
		Me.Panel1.Controls.Add(Me.HgiLblTitulo)
		Me.Panel1.Controls.Add(Me.LblUsuario)
		Me.Panel1.Controls.Add(Me.HgiLabel12)
		Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
		Me.Panel1.Location = New System.Drawing.Point(0, 0)
		Me.Panel1.Name = "Panel1"
		Me.Panel1.Size = New System.Drawing.Size(1020, 40)
		Me.Panel1.TabIndex = 1
		'
		'Panel2
		'
		Me.Panel2.Controls.Add(Me.PanelControl2)
		Me.Panel2.Controls.Add(Me.PanelControl1)
		Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
		Me.Panel2.Location = New System.Drawing.Point(0, 98)
		Me.Panel2.Name = "Panel2"
		Me.Panel2.Size = New System.Drawing.Size(1020, 528)
		Me.Panel2.TabIndex = 2
		'
		'PanelControl2
		'
		Me.PanelControl2.Controls.Add(Me.HgiImagen)
		Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Left
		Me.PanelControl2.Location = New System.Drawing.Point(2, 2)
		Me.PanelControl2.Name = "PanelControl2"
		Me.PanelControl2.Size = New System.Drawing.Size(460, 524)
		Me.PanelControl2.TabIndex = 78
		'
		'PanelControl1
		'
		Me.PanelControl1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
			Or System.Windows.Forms.AnchorStyles.Left) _
			Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.PanelControl1.Controls.Add(Me.PanelControl5)
		Me.PanelControl1.Controls.Add(Me.PanelControl4)
		Me.PanelControl1.Controls.Add(Me.PanelControl3)
		Me.PanelControl1.Location = New System.Drawing.Point(463, 2)
		Me.PanelControl1.Name = "PanelControl1"
		Me.PanelControl1.Size = New System.Drawing.Size(555, 524)
		Me.PanelControl1.TabIndex = 77
		'
		'PanelControl5
		'
		Me.PanelControl5.Controls.Add(Me.HgiLabel4)
		Me.PanelControl5.Controls.Add(Me.LblExistencia)
		Me.PanelControl5.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelControl5.Location = New System.Drawing.Point(2, 295)
		Me.PanelControl5.Name = "PanelControl5"
		Me.PanelControl5.Size = New System.Drawing.Size(551, 241)
		Me.PanelControl5.TabIndex = 80
		'
		'PanelControl4
		'
		Me.PanelControl4.Controls.Add(Me.HgiLabel3)
		Me.PanelControl4.Controls.Add(Me.LblPrecio)
		Me.PanelControl4.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelControl4.Location = New System.Drawing.Point(2, 180)
		Me.PanelControl4.Name = "PanelControl4"
		Me.PanelControl4.Size = New System.Drawing.Size(551, 115)
		Me.PanelControl4.TabIndex = 79
		'
		'PanelControl3
		'
		Me.PanelControl3.Controls.Add(Me.txtDesProducto)
		Me.PanelControl3.Controls.Add(Me.HgiLabel2)
		Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelControl3.Location = New System.Drawing.Point(2, 2)
		Me.PanelControl3.Name = "PanelControl3"
		Me.PanelControl3.Size = New System.Drawing.Size(551, 178)
		Me.PanelControl3.TabIndex = 78
		'
		'txtDesProducto
		'
		Me.txtDesProducto.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.txtDesProducto.Location = New System.Drawing.Point(2, 40)
		Me.txtDesProducto.Multiline = True
		Me.txtDesProducto.Name = "txtDesProducto"
		Me.txtDesProducto.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
		Me.txtDesProducto.Size = New System.Drawing.Size(547, 136)
		Me.txtDesProducto.TabIndex = 75
		'
		'ColeccionImagenes
		'
		Me.ColeccionImagenes.ImageSize = New System.Drawing.Size(32, 32)
		Me.ColeccionImagenes.ImageStream = CType(resources.GetObject("ColeccionImagenes.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
		Me.ColeccionImagenes.TransparentColor = System.Drawing.Color.Transparent
		Me.ColeccionImagenes.Images.SetKeyName(0, "HGIunirdocumentos.png")
		Me.ColeccionImagenes.Images.SetKeyName(1, "HGIterminardocumento.png")
		Me.ColeccionImagenes.Images.SetKeyName(2, "HGIprefacturacion.png")
		Me.ColeccionImagenes.Images.SetKeyName(3, "HGIabrircajonmonedero.png")
		Me.ColeccionImagenes.Images.SetKeyName(4, "HGISalir.png")
		Me.ColeccionImagenes.Images.SetKeyName(5, "HGIverventascongeladas.png")
		Me.ColeccionImagenes.Images.SetKeyName(6, "HGIcongelarventa.png")
		Me.ColeccionImagenes.Images.SetKeyName(7, "HGIcerrarcaja32.png")
		Me.ColeccionImagenes.Images.SetKeyName(8, "HGIretiroparcial.png")
		Me.ColeccionImagenes.Images.SetKeyName(9, "HGIestadodecaja.png")
		'
		'DigitalBackgroundLayerComponent2
		'
		Me.DigitalBackgroundLayerComponent2.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(390.2!, 106.075!)
		Me.DigitalBackgroundLayerComponent2.Name = "digitalBackgroundLayerComponent6"
		Me.DigitalBackgroundLayerComponent2.Shader = New DevExpress.XtraGauges.Core.Drawing.OpacityShader("")
		Me.DigitalBackgroundLayerComponent2.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style8
		Me.DigitalBackgroundLayerComponent2.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0.0!)
		Me.DigitalBackgroundLayerComponent2.ZOrder = 1000
		'
		'Panel4
		'
		Me.Panel4.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.Panel4.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
		Me.Panel4.Appearance.Options.UseBackColor = True
		Me.Panel4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.Panel4.Controls.Add(Me.HgiLabel6)
		Me.Panel4.Controls.Add(Me.TxtProductoCodigio)
		Me.Panel4.Controls.Add(Me.CmdSalir)
		Me.Panel4.Controls.Add(Me.DatFecha)
		Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
		Me.Panel4.Location = New System.Drawing.Point(0, 40)
		Me.Panel4.Name = "Panel4"
		Me.Panel4.Size = New System.Drawing.Size(1020, 58)
		Me.Panel4.TabIndex = 0
		'
		'DigitalBackgroundLayerComponent1
		'
		Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(436.475!, 150.0!)
		Me.DigitalBackgroundLayerComponent1.Name = "b1"
		Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0.0!)
		Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
		'
		'LabelControl1
		'
		Me.LabelControl1.Location = New System.Drawing.Point(0, 0)
		Me.LabelControl1.Name = "LabelControl1"
		Me.LabelControl1.Size = New System.Drawing.Size(0, 13)
		Me.LabelControl1.TabIndex = 0
		'
		'PanelPrueba
		'
		Me.PanelPrueba.Appearance.BackColor = System.Drawing.Color.LightSlateGray
		Me.PanelPrueba.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.PanelPrueba.Appearance.Options.UseBackColor = True
		Me.PanelPrueba.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelPrueba.Controls.Add(Me.LblEmpresa)
		Me.PanelPrueba.Controls.Add(Me.LblFecha)
		Me.PanelPrueba.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.PanelPrueba.Location = New System.Drawing.Point(0, 626)
		Me.PanelPrueba.Name = "PanelPrueba"
		Me.PanelPrueba.Size = New System.Drawing.Size(1020, 21)
		Me.PanelPrueba.TabIndex = 6
		'
		'Timer1
		'
		Me.Timer1.Enabled = True
		Me.Timer1.Interval = 1000
		'
		'DxErrorProvider1
		'
		Me.DxErrorProvider1.ContainerControl = Me
		'
		'HgiImagen
		'
		Me.HgiImagen.Dock = System.Windows.Forms.DockStyle.Top
		Me.HgiImagen.Location = New System.Drawing.Point(2, 2)
		Me.HgiImagen.Name = "HgiImagen"
		Me.HgiImagen.Size = New System.Drawing.Size(456, 439)
		Me.HgiImagen.TabIndex = 70
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel4.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel4.Location = New System.Drawing.Point(11, 23)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = CType(1, Byte)
		Me.HgiLabel4.Size = New System.Drawing.Size(112, 29)
		Me.HgiLabel4.TabIndex = 76
		Me.HgiLabel4.Text = "Existencia:"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'LblExistencia
		'
		Me.LblExistencia.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblExistencia.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblExistencia.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblExistencia.Location = New System.Drawing.Point(14, 73)
		Me.LblExistencia.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblExistencia.Name = "LblExistencia"
		Me.LblExistencia.P_Defecto = CType(0, Byte)
		Me.LblExistencia.P_Edicion = CType(1, Byte)
		Me.LblExistencia.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
		Me.LblExistencia.Size = New System.Drawing.Size(21, 38)
		Me.LblExistencia.TabIndex = 73
		Me.LblExistencia.Text = "0"
		Me.LblExistencia.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel3.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel3.Dock = System.Windows.Forms.DockStyle.Top
		Me.HgiLabel3.Location = New System.Drawing.Point(2, 2)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = CType(1, Byte)
		Me.HgiLabel3.Size = New System.Drawing.Size(96, 29)
		Me.HgiLabel3.TabIndex = 75
		Me.HgiLabel3.Text = "Precio:   "
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'LblPrecio
		'
		Me.LblPrecio.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblPrecio.Appearance.Font = New System.Drawing.Font("Tahoma", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblPrecio.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Bottom
		Me.LblPrecio.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblPrecio.Location = New System.Drawing.Point(2, 68)
		Me.LblPrecio.MinimumSize = New System.Drawing.Size(0, 38)
		Me.LblPrecio.Name = "LblPrecio"
		Me.LblPrecio.P_Defecto = CType(0, Byte)
		Me.LblPrecio.P_Edicion = CType(1, Byte)
		Me.LblPrecio.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
		Me.LblPrecio.Size = New System.Drawing.Size(34, 45)
		Me.LblPrecio.TabIndex = 72
		Me.LblPrecio.Text = "0"
		Me.LblPrecio.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel2.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel2.Location = New System.Drawing.Point(11, 5)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = CType(1, Byte)
		Me.HgiLabel2.Size = New System.Drawing.Size(117, 29)
		Me.HgiLabel2.TabIndex = 74
		Me.HgiLabel2.Text = "Producto:  "
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'LblEmpresa
		'
		Me.LblEmpresa.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblEmpresa.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblEmpresa.Appearance.ForeColor = System.Drawing.Color.White
		Me.LblEmpresa.Dock = System.Windows.Forms.DockStyle.Left
		Me.LblEmpresa.Location = New System.Drawing.Point(0, 0)
		Me.LblEmpresa.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblEmpresa.Name = "LblEmpresa"
		Me.LblEmpresa.P_Defecto = CType(0, Byte)
		Me.LblEmpresa.P_Edicion = CType(1, Byte)
		Me.LblEmpresa.Size = New System.Drawing.Size(171, 20)
		Me.LblEmpresa.TabIndex = 0
		Me.LblEmpresa.Text = "Empresa: Empresa de Prueba"
		Me.LblEmpresa.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'LblFecha
		'
		Me.LblFecha.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LblFecha.Appearance.ForeColor = System.Drawing.Color.White
		Me.LblFecha.Dock = System.Windows.Forms.DockStyle.Right
		Me.LblFecha.Location = New System.Drawing.Point(874, 0)
		Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblFecha.Name = "LblFecha"
		Me.LblFecha.P_Defecto = CType(0, Byte)
		Me.LblFecha.P_Edicion = CType(1, Byte)
		Me.LblFecha.Size = New System.Drawing.Size(146, 20)
		Me.LblFecha.TabIndex = 2
		Me.LblFecha.Text = "Fecha: 2010-10-01 14:00"
		Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel6.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLabel6.Location = New System.Drawing.Point(92, 12)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = CType(1, Byte)
		Me.HgiLabel6.Size = New System.Drawing.Size(113, 29)
		Me.HgiLabel6.TabIndex = 76
		Me.HgiLabel6.Text = "Código:   "
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'TxtProductoCodigio
		'
		Me.TxtProductoCodigio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtProductoCodigio.EnterMoveNextControl = True
		Me.TxtProductoCodigio.Location = New System.Drawing.Point(211, 6)
		Me.TxtProductoCodigio.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtProductoCodigio.Name = "TxtProductoCodigio"
		Me.TxtProductoCodigio.P_Defecto = CType(0, Byte)
		Me.TxtProductoCodigio.P_Edicion = CType(1, Byte)
		Me.TxtProductoCodigio.P_HgiNavegar = Nothing
		Me.TxtProductoCodigio.P_Muestra = False
		Me.TxtProductoCodigio.P_Tabla = ""
		Me.TxtProductoCodigio.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtProductoCodigio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtProductoCodigio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtProductoCodigio.Properties.Appearance.Options.UseBackColor = True
		Me.TxtProductoCodigio.Properties.Appearance.Options.UseFont = True
		Me.TxtProductoCodigio.Properties.Appearance.Options.UseForeColor = True
		Me.TxtProductoCodigio.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtProductoCodigio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.Options.UseTextOptions = True
		Me.TxtProductoCodigio.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtProductoCodigio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtProductoCodigio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtProductoCodigio.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtProductoCodigio.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtProductoCodigio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtProductoCodigio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtProductoCodigio.Size = New System.Drawing.Size(212, 40)
		Me.TxtProductoCodigio.TabIndex = 11
		Me.TxtProductoCodigio.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'CmdSalir
		'
		Me.CmdSalir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CmdSalir.Appearance.Options.UseFont = True
		Me.CmdSalir.Appearance.Options.UseImage = True
		Me.CmdSalir.Appearance.Options.UseTextOptions = True
		Me.CmdSalir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.CmdSalir.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.CmdSalir.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.CmdSalir.DeshabilitaM = True
		Me.CmdSalir.Dock = System.Windows.Forms.DockStyle.Left
		Me.CmdSalir.ImageIndex = 4
		Me.CmdSalir.ImageList = Me.ColeccionImagenes
		Me.CmdSalir.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdSalir.Location = New System.Drawing.Point(0, 0)
		Me.CmdSalir.Name = "CmdSalir"
		Me.CmdSalir.Oculta = False
		Me.CmdSalir.P_Edicion = CType(1, Byte)
		Me.CmdSalir.Size = New System.Drawing.Size(86, 58)
		Me.CmdSalir.TabIndex = 10
		Me.CmdSalir.Text = "&Salir "
		'
		'DatFecha
		'
		Me.DatFecha.Dock = System.Windows.Forms.DockStyle.Right
		Me.DatFecha.EditValue = New Date(2010, 10, 13, 16, 6, 34, 0)
		Me.DatFecha.EnterMoveNextControl = True
		Me.DatFecha.Location = New System.Drawing.Point(837, 0)
		Me.DatFecha.MaximumSize = New System.Drawing.Size(183, 40)
		Me.DatFecha.MinimumSize = New System.Drawing.Size(183, 40)
		Me.DatFecha.Name = "DatFecha"
		Me.DatFecha.P_Defecto = CType(0, Byte)
		Me.DatFecha.P_HgiNavegar = Nothing
		Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.DatFecha.Properties.Appearance.Options.UseFont = True
		Me.DatFecha.Properties.Appearance.Options.UseTextOptions = True
		Me.DatFecha.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
		Me.DatFecha.Properties.ValidateOnEnterKey = True
		Me.DatFecha.Size = New System.Drawing.Size(183, 40)
		Me.DatFecha.TabIndex = 2
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel1.Appearance.ForeColor = System.Drawing.Color.White
		Me.HgiLabel1.Location = New System.Drawing.Point(431, 0)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(129, 33)
		Me.HgiLabel1.TabIndex = 5
		Me.HgiLabel1.Text = "Empresa : "
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'HgiLblTitulo
		'
		Me.HgiLblTitulo.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLblTitulo.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiLblTitulo.Location = New System.Drawing.Point(0, 6)
		Me.HgiLblTitulo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLblTitulo.Name = "HgiLblTitulo"
		Me.HgiLblTitulo.P_Defecto = CType(0, Byte)
		Me.HgiLblTitulo.P_Edicion = CType(1, Byte)
		Me.HgiLblTitulo.Size = New System.Drawing.Size(274, 29)
		Me.HgiLblTitulo.TabIndex = 4
		Me.HgiLblTitulo.Text = "Consulta de productos "
		Me.HgiLblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'LblUsuario
		'
		Me.LblUsuario.Location = New System.Drawing.Point(0, 0)
		Me.LblUsuario.Name = "LblUsuario"
		Me.LblUsuario.P_Defecto = CType(0, Byte)
		Me.LblUsuario.P_Edicion = CType(1, Byte)
		Me.LblUsuario.Size = New System.Drawing.Size(0, 13)
		Me.LblUsuario.TabIndex = 0
		Me.LblUsuario.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel12
		'
		Me.HgiLabel12.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 20.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel12.Appearance.ForeColor = System.Drawing.Color.White
		Me.HgiLabel12.Dock = System.Windows.Forms.DockStyle.Right
		Me.HgiLabel12.Location = New System.Drawing.Point(841, 0)
		Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel12.Name = "HgiLabel12"
		Me.HgiLabel12.P_Defecto = CType(0, Byte)
		Me.HgiLabel12.P_Edicion = CType(1, Byte)
		Me.HgiLabel12.Padding = New System.Windows.Forms.Padding(100, 0, 0, 0)
		Me.HgiLabel12.Size = New System.Drawing.Size(179, 33)
		Me.HgiLabel12.TabIndex = 3
		Me.HgiLabel12.Text = "FECHA"
		Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Location = New System.Drawing.Point(0, 0)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = CType(1, Byte)
		Me.HgiLabel5.Size = New System.Drawing.Size(0, 13)
		Me.HgiLabel5.TabIndex = 0
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'FrmConsultaProducto
		'
		Me.Appearance.BackColor = System.Drawing.Color.White
		Me.Appearance.Options.UseBackColor = True
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1020, 647)
		Me.Controls.Add(Me.Panel2)
		Me.Controls.Add(Me.PanelPrueba)
		Me.Controls.Add(Me.Panel4)
		Me.Controls.Add(Me.Panel1)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmConsultaProducto"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "+"
		Me.TopMost = True
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		CType(Me.Panel1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel1.ResumeLayout(False)
		Me.Panel1.PerformLayout()
		CType(Me.Panel2, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel2.ResumeLayout(False)
		CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl2.ResumeLayout(False)
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl1.ResumeLayout(False)
		CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl5.ResumeLayout(False)
		Me.PanelControl5.PerformLayout()
		CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl4.ResumeLayout(False)
		Me.PanelControl4.PerformLayout()
		CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl3.ResumeLayout(False)
		Me.PanelControl3.PerformLayout()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.Panel4, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Panel4.ResumeLayout(False)
		Me.Panel4.PerformLayout()
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelPrueba, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelPrueba.ResumeLayout(False)
		Me.PanelPrueba.PerformLayout()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtProductoCodigio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents Panel1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents Panel2 As DevExpress.XtraEditors.PanelControl
	Public WithEvents Panel4 As DevExpress.XtraEditors.PanelControl
	Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
	Private WithEvents DigitalBackgroundLayerComponent2 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
	Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
	Public WithEvents ColeccionImagenes As DevExpress.Utils.ImageCollection
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel

	Friend WithEvents PanelPrueba As DevExpress.XtraEditors.PanelControl
	Friend WithEvents DatFecha As FworkHgi.HgiFecha
	Public WithEvents LblUsuario As FworkHgi.HgiLabel
	Public WithEvents LblEmpresa As FworkHgi.HgiLabel
	Public WithEvents LblFecha As FworkHgi.HgiLabel
	Public WithEvents Timer1 As System.Windows.Forms.Timer
	Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Friend WithEvents CmdSalir As FworkHgi.HgiBoton
	Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
	Friend WithEvents HgiLblTitulo As FworkHgi.HgiLabel
	Public WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents HgiImagen As FworkHgi.CtrHgiImagen
	Friend WithEvents LblPrecio As FworkHgi.HgiLabel
	Friend WithEvents LblExistencia As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents TxtProductoCodigio As FworkHgi.HgiText
	Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelControl5 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelControl4 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl
	Friend WithEvents txtDesProducto As System.Windows.Forms.TextBox
End Class
