<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmDisenoLocal1
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDisenoLocal1))
		Me.ColeccionImagenes = New DevExpress.Utils.ImageCollection(Me.components)
		Me.DigitalBackgroundLayerComponent2 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
		Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
		Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
		Me.ImgBorrar = New System.Windows.Forms.PictureBox()
		Me.BtnCambiaNombreMesa = New FworkHgi.HgiBoton()
		Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
		Me.btnActualizarPropiedades = New FworkHgi.HgiBoton()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.TxtAlto = New System.Windows.Forms.TextBox()
		Me.TxtAncho = New System.Windows.Forms.TextBox()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.BtnCambiaPiso = New FworkHgi.HgiBoton()
		Me.PBPiso = New System.Windows.Forms.PictureBox()
		Me.BtnCambiaBarra = New System.Windows.Forms.Button()
		Me.PBBarra = New System.Windows.Forms.PictureBox()
		Me.BtnCambiaMesaP = New FworkHgi.HgiBoton()
		Me.PBmesaP = New System.Windows.Forms.PictureBox()
		Me.CmdSalir = New FworkHgi.HgiBoton()
		Me.PanelSalon = New System.Windows.Forms.Panel()
		Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelBotones.SuspendLayout()
		CType(Me.ImgBorrar, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.PanelControl1.SuspendLayout()
		CType(Me.PBPiso, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PBBarra, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.PBmesaP, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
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
		Me.ColeccionImagenes.Images.SetKeyName(10, "HGInetdesunirmesas.png")
		Me.ColeccionImagenes.Images.SetKeyName(11, "HGInetunirmesas.png")
		'
		'DigitalBackgroundLayerComponent2
		'
		Me.DigitalBackgroundLayerComponent2.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(390.2!, 106.075!)
		Me.DigitalBackgroundLayerComponent2.Name = "digitalBackgroundLayerComponent6"
		Me.DigitalBackgroundLayerComponent2.Shader = New DevExpress.XtraGauges.Core.Drawing.OpacityShader("")
		Me.DigitalBackgroundLayerComponent2.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style8
		Me.DigitalBackgroundLayerComponent2.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
		Me.DigitalBackgroundLayerComponent2.ZOrder = 1000
		'
		'DigitalBackgroundLayerComponent1
		'
		Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(436.475!, 150.0!)
		Me.DigitalBackgroundLayerComponent1.Name = "b1"
		Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
		Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
		'
		'LabelControl1
		'
		Me.LabelControl1.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.LabelControl1.Appearance.Options.UseBackColor = True
		Me.LabelControl1.Appearance.Options.UseFont = True
		Me.LabelControl1.Appearance.Options.UseTextOptions = True
		Me.LabelControl1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.LabelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
		Me.LabelControl1.Location = New System.Drawing.Point(13, 79)
		Me.LabelControl1.Name = "LabelControl1"
		Me.LabelControl1.Size = New System.Drawing.Size(250, 19)
		Me.LabelControl1.TabIndex = 0
		Me.LabelControl1.Text = "TOTAL"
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
		'PanelBotones
		'
		Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.Black
		Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.PanelBotones.Appearance.Options.UseBackColor = True
		Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelBotones.Controls.Add(Me.ImgBorrar)
		Me.PanelBotones.Controls.Add(Me.BtnCambiaNombreMesa)
		Me.PanelBotones.Controls.Add(Me.PanelControl1)
		Me.PanelBotones.Controls.Add(Me.BtnCambiaPiso)
		Me.PanelBotones.Controls.Add(Me.PBPiso)
		Me.PanelBotones.Controls.Add(Me.BtnCambiaBarra)
		Me.PanelBotones.Controls.Add(Me.PBBarra)
		Me.PanelBotones.Controls.Add(Me.BtnCambiaMesaP)
		Me.PanelBotones.Controls.Add(Me.PBmesaP)
		Me.PanelBotones.Controls.Add(Me.CmdSalir)
		Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
		Me.PanelBotones.Location = New System.Drawing.Point(0, 0)
		Me.PanelBotones.Name = "PanelBotones"
		Me.PanelBotones.Size = New System.Drawing.Size(1036, 62)
		Me.PanelBotones.TabIndex = 1
		'
		'ImgBorrar
		'
		Me.ImgBorrar.BackColor = System.Drawing.Color.Transparent
		Me.ImgBorrar.Dock = System.Windows.Forms.DockStyle.Right
		Me.ImgBorrar.Image = CType(resources.GetObject("ImgBorrar.Image"), System.Drawing.Image)
		Me.ImgBorrar.Location = New System.Drawing.Point(765, 0)
		Me.ImgBorrar.Margin = New System.Windows.Forms.Padding(2)
		Me.ImgBorrar.Name = "ImgBorrar"
		Me.ImgBorrar.Size = New System.Drawing.Size(71, 62)
		Me.ImgBorrar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.ImgBorrar.TabIndex = 37
		Me.ImgBorrar.TabStop = False
		'
		'BtnCambiaNombreMesa
		'
		Me.BtnCambiaNombreMesa.Appearance.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.BtnCambiaNombreMesa.Appearance.Options.UseFont = True
		Me.BtnCambiaNombreMesa.Appearance.Options.UseImage = True
		Me.BtnCambiaNombreMesa.Appearance.Options.UseTextOptions = True
		Me.BtnCambiaNombreMesa.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.BtnCambiaNombreMesa.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.BtnCambiaNombreMesa.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.BtnCambiaNombreMesa.DeshabilitaM = True
		Me.BtnCambiaNombreMesa.Dock = System.Windows.Forms.DockStyle.Left
		Me.BtnCambiaNombreMesa.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.BtnCambiaNombreMesa.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnCambiaNombreMesa.Location = New System.Drawing.Point(558, 0)
		Me.BtnCambiaNombreMesa.Name = "BtnCambiaNombreMesa"
		Me.BtnCambiaNombreMesa.Oculta = False
		Me.BtnCambiaNombreMesa.P_Edicion = 1
		Me.BtnCambiaNombreMesa.Size = New System.Drawing.Size(82, 62)
		Me.BtnCambiaNombreMesa.TabIndex = 36
		Me.BtnCambiaNombreMesa.Text = "&Cambiar Nombre Mesa"
		'
		'PanelControl1
		'
		Me.PanelControl1.Appearance.BackColor = System.Drawing.Color.Black
		Me.PanelControl1.Appearance.BackColor2 = System.Drawing.Color.Black
		Me.PanelControl1.Appearance.Options.UseBackColor = True
		Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
		Me.PanelControl1.Controls.Add(Me.btnActualizarPropiedades)
		Me.PanelControl1.Controls.Add(Me.Label2)
		Me.PanelControl1.Controls.Add(Me.TxtAlto)
		Me.PanelControl1.Controls.Add(Me.TxtAncho)
		Me.PanelControl1.Controls.Add(Me.Label1)
		Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Right
		Me.PanelControl1.Location = New System.Drawing.Point(836, 0)
		Me.PanelControl1.Name = "PanelControl1"
		Me.PanelControl1.Size = New System.Drawing.Size(200, 62)
		Me.PanelControl1.TabIndex = 35
		'
		'btnActualizarPropiedades
		'
		Me.btnActualizarPropiedades.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.btnActualizarPropiedades.Appearance.Options.UseFont = True
		Me.btnActualizarPropiedades.Appearance.Options.UseImage = True
		Me.btnActualizarPropiedades.Appearance.Options.UseTextOptions = True
		Me.btnActualizarPropiedades.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.btnActualizarPropiedades.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.btnActualizarPropiedades.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.btnActualizarPropiedades.DeshabilitaM = True
		Me.btnActualizarPropiedades.Dock = System.Windows.Forms.DockStyle.Left
		Me.btnActualizarPropiedades.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.btnActualizarPropiedades.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.btnActualizarPropiedades.Location = New System.Drawing.Point(0, 0)
		Me.btnActualizarPropiedades.Name = "btnActualizarPropiedades"
		Me.btnActualizarPropiedades.Oculta = False
		Me.btnActualizarPropiedades.P_Edicion = 1
		Me.btnActualizarPropiedades.Size = New System.Drawing.Size(82, 62)
		Me.btnActualizarPropiedades.TabIndex = 39
		Me.btnActualizarPropiedades.Text = "&Cambiar Tamaño Mesa"
		'
		'Label2
		'
		Me.Label2.AutoSize = True
		Me.Label2.BackColor = System.Drawing.Color.White
		Me.Label2.Location = New System.Drawing.Point(88, 40)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(37, 13)
		Me.Label2.TabIndex = 38
		Me.Label2.Text = "Ancho"
		'
		'TxtAlto
		'
		Me.TxtAlto.Location = New System.Drawing.Point(131, 5)
		Me.TxtAlto.Name = "TxtAlto"
		Me.TxtAlto.Size = New System.Drawing.Size(49, 21)
		Me.TxtAlto.TabIndex = 35
		'
		'TxtAncho
		'
		Me.TxtAncho.Location = New System.Drawing.Point(131, 32)
		Me.TxtAncho.Name = "TxtAncho"
		Me.TxtAncho.Size = New System.Drawing.Size(49, 21)
		Me.TxtAncho.TabIndex = 36
		'
		'Label1
		'
		Me.Label1.AutoSize = True
		Me.Label1.BackColor = System.Drawing.Color.White
		Me.Label1.Location = New System.Drawing.Point(88, 9)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(26, 13)
		Me.Label1.TabIndex = 37
		Me.Label1.Text = "Alto"
		'
		'BtnCambiaPiso
		'
		Me.BtnCambiaPiso.Appearance.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.BtnCambiaPiso.Appearance.Options.UseFont = True
		Me.BtnCambiaPiso.Appearance.Options.UseImage = True
		Me.BtnCambiaPiso.Appearance.Options.UseTextOptions = True
		Me.BtnCambiaPiso.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.BtnCambiaPiso.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.BtnCambiaPiso.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.BtnCambiaPiso.DeshabilitaM = True
		Me.BtnCambiaPiso.Dock = System.Windows.Forms.DockStyle.Left
		Me.BtnCambiaPiso.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.BtnCambiaPiso.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnCambiaPiso.Location = New System.Drawing.Point(476, 0)
		Me.BtnCambiaPiso.Name = "BtnCambiaPiso"
		Me.BtnCambiaPiso.Oculta = False
		Me.BtnCambiaPiso.P_Edicion = 1
		Me.BtnCambiaPiso.Size = New System.Drawing.Size(82, 62)
		Me.BtnCambiaPiso.TabIndex = 34
		Me.BtnCambiaPiso.Text = "&Cambiar Imagen Piso"
		'
		'PBPiso
		'
		Me.PBPiso.Dock = System.Windows.Forms.DockStyle.Left
		Me.PBPiso.Image = CType(resources.GetObject("PBPiso.Image"), System.Drawing.Image)
		Me.PBPiso.Location = New System.Drawing.Point(401, 0)
		Me.PBPiso.Margin = New System.Windows.Forms.Padding(2)
		Me.PBPiso.Name = "PBPiso"
		Me.PBPiso.Size = New System.Drawing.Size(75, 62)
		Me.PBPiso.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.PBPiso.TabIndex = 33
		Me.PBPiso.TabStop = False
		'
		'BtnCambiaBarra
		'
		Me.BtnCambiaBarra.Dock = System.Windows.Forms.DockStyle.Left
		Me.BtnCambiaBarra.Location = New System.Drawing.Point(314, 0)
		Me.BtnCambiaBarra.Name = "BtnCambiaBarra"
		Me.BtnCambiaBarra.Size = New System.Drawing.Size(87, 62)
		Me.BtnCambiaBarra.TabIndex = 32
		Me.BtnCambiaBarra.Text = "Cambiar Imagen Barra"
		Me.BtnCambiaBarra.UseVisualStyleBackColor = True
		Me.BtnCambiaBarra.Visible = False
		'
		'PBBarra
		'
		Me.PBBarra.BackColor = System.Drawing.Color.White
		Me.PBBarra.Dock = System.Windows.Forms.DockStyle.Left
		Me.PBBarra.Image = CType(resources.GetObject("PBBarra.Image"), System.Drawing.Image)
		Me.PBBarra.Location = New System.Drawing.Point(239, 0)
		Me.PBBarra.Margin = New System.Windows.Forms.Padding(2)
		Me.PBBarra.Name = "PBBarra"
		Me.PBBarra.Size = New System.Drawing.Size(75, 62)
		Me.PBBarra.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.PBBarra.TabIndex = 31
		Me.PBBarra.TabStop = False
		Me.PBBarra.Visible = False
		'
		'BtnCambiaMesaP
		'
		Me.BtnCambiaMesaP.Appearance.Font = New System.Drawing.Font("Candara", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.BtnCambiaMesaP.Appearance.Options.UseFont = True
		Me.BtnCambiaMesaP.Appearance.Options.UseImage = True
		Me.BtnCambiaMesaP.Appearance.Options.UseTextOptions = True
		Me.BtnCambiaMesaP.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
		Me.BtnCambiaMesaP.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
		Me.BtnCambiaMesaP.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.BtnCambiaMesaP.DeshabilitaM = True
		Me.BtnCambiaMesaP.Dock = System.Windows.Forms.DockStyle.Left
		Me.BtnCambiaMesaP.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.BtnCambiaMesaP.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.BtnCambiaMesaP.Location = New System.Drawing.Point(157, 0)
		Me.BtnCambiaMesaP.Name = "BtnCambiaMesaP"
		Me.BtnCambiaMesaP.Oculta = False
		Me.BtnCambiaMesaP.P_Edicion = 1
		Me.BtnCambiaMesaP.Size = New System.Drawing.Size(82, 62)
		Me.BtnCambiaMesaP.TabIndex = 30
		Me.BtnCambiaMesaP.Text = "&Cambiar Imagen Mesa"
		'
		'PBmesaP
		'
		Me.PBmesaP.BackColor = System.Drawing.Color.White
		Me.PBmesaP.Dock = System.Windows.Forms.DockStyle.Left
		Me.PBmesaP.Image = CType(resources.GetObject("PBmesaP.Image"), System.Drawing.Image)
		Me.PBmesaP.Location = New System.Drawing.Point(86, 0)
		Me.PBmesaP.Margin = New System.Windows.Forms.Padding(2)
		Me.PBmesaP.Name = "PBmesaP"
		Me.PBmesaP.Size = New System.Drawing.Size(71, 62)
		Me.PBmesaP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.PBmesaP.TabIndex = 17
		Me.PBmesaP.TabStop = False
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
		Me.CmdSalir.ImageOptions.ImageIndex = 4
		Me.CmdSalir.ImageOptions.ImageList = Me.ColeccionImagenes
		Me.CmdSalir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
		Me.CmdSalir.Location = New System.Drawing.Point(0, 0)
		Me.CmdSalir.Name = "CmdSalir"
		Me.CmdSalir.Oculta = False
		Me.CmdSalir.P_Edicion = 1
		Me.CmdSalir.Size = New System.Drawing.Size(86, 62)
		Me.CmdSalir.TabIndex = 12
		Me.CmdSalir.Text = "&Salir"
		'
		'PanelSalon
		'
		Me.PanelSalon.BackgroundImage = CType(resources.GetObject("PanelSalon.BackgroundImage"), System.Drawing.Image)
		Me.PanelSalon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.PanelSalon.Dock = System.Windows.Forms.DockStyle.Fill
		Me.PanelSalon.Location = New System.Drawing.Point(0, 62)
		Me.PanelSalon.Name = "PanelSalon"
		Me.PanelSalon.Size = New System.Drawing.Size(1036, 585)
		Me.PanelSalon.TabIndex = 7
		'
		'OpenFileDialog1
		'
		Me.OpenFileDialog1.FileName = "OpenFileDialog1"
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
		Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel5.Appearance.Options.UseBackColor = True
		Me.HgiLabel5.Appearance.Options.UseFont = True
		Me.HgiLabel5.Location = New System.Drawing.Point(28, 56)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = 1
		Me.HgiLabel5.Size = New System.Drawing.Size(64, 20)
		Me.HgiLabel5.TabIndex = 222
		Me.HgiLabel5.Text = "SUBTOTAL"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'FrmDisenoLocal1
		'
		Me.Appearance.BackColor = System.Drawing.Color.White
		Me.Appearance.Options.UseBackColor = True
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(1036, 647)
		Me.Controls.Add(Me.PanelSalon)
		Me.Controls.Add(Me.PanelBotones)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmDisenoLocal1"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "+"
		Me.TopMost = True
		Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
		CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelBotones.ResumeLayout(False)
		CType(Me.ImgBorrar, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.PanelControl1.ResumeLayout(False)
		Me.PanelControl1.PerformLayout()
		CType(Me.PBPiso, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PBBarra, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.PBmesaP, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
	Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent2 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Public WithEvents ColeccionImagenes As DevExpress.Utils.ImageCollection
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Public WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents PanelSalon As Panel
    Friend WithEvents CmdSalir As FworkHgi.HgiBoton
    Friend WithEvents PBmesaP As PictureBox
    Friend WithEvents BtnCambiaMesaP As FworkHgi.HgiBoton
    Friend WithEvents PBBarra As PictureBox
    Friend WithEvents BtnCambiaBarra As Button
    Friend WithEvents PBPiso As PictureBox
    Friend WithEvents BtnCambiaPiso As FworkHgi.HgiBoton
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtAlto As TextBox
    Friend WithEvents TxtAncho As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnActualizarPropiedades As FworkHgi.HgiBoton
	Friend WithEvents BtnCambiaNombreMesa As FworkHgi.HgiBoton
	Friend WithEvents ImgBorrar As PictureBox
End Class
