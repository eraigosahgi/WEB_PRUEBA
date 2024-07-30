<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmMostrarMesas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMostrarMesas))
        Me.ColeccionImagenes = New DevExpress.Utils.ImageCollection(Me.components)
        Me.DigitalBackgroundLayerComponent2 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPrueba = New DevExpress.XtraEditors.PanelControl()
        Me.LblFecha = New FworkHgi.HgiLabel()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
        Me.CmdSalir = New FworkHgi.HgiBoton()
        Me.CmdUnir = New FworkHgi.HgiBoton()
        Me.CmdDesUnir = New FworkHgi.HgiBoton()
        Me.PanelSalon = New System.Windows.Forms.Panel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelPrueba, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPrueba.SuspendLayout()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones.SuspendLayout()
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
        'PanelPrueba
        '
        Me.PanelPrueba.Appearance.BackColor = System.Drawing.Color.LightSlateGray
        Me.PanelPrueba.Appearance.BackColor2 = System.Drawing.Color.Black
        Me.PanelPrueba.Appearance.Options.UseBackColor = True
        Me.PanelPrueba.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelPrueba.Controls.Add(Me.LblFecha)
        Me.PanelPrueba.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelPrueba.Location = New System.Drawing.Point(0, 626)
        Me.PanelPrueba.Name = "PanelPrueba"
        Me.PanelPrueba.Size = New System.Drawing.Size(639, 21)
        Me.PanelPrueba.TabIndex = 6
        '
        'LblFecha
        '
        Me.LblFecha.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblFecha.Appearance.ForeColor = System.Drawing.Color.White
        Me.LblFecha.Appearance.Options.UseBackColor = True
        Me.LblFecha.Appearance.Options.UseFont = True
        Me.LblFecha.Appearance.Options.UseForeColor = True
        Me.LblFecha.Dock = System.Windows.Forms.DockStyle.Right
        Me.LblFecha.Location = New System.Drawing.Point(493, 0)
        Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha.Name = "LblFecha"
        Me.LblFecha.P_Defecto = CType(0, Byte)
        Me.LblFecha.P_Edicion = 1
        Me.LblFecha.Size = New System.Drawing.Size(146, 20)
        Me.LblFecha.TabIndex = 2
        Me.LblFecha.Text = "Fecha: 2010-10-01 14:00"
        Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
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
        Me.PanelBotones.Controls.Add(Me.CmdSalir)
        Me.PanelBotones.Controls.Add(Me.CmdUnir)
        Me.PanelBotones.Controls.Add(Me.CmdDesUnir)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelBotones.Location = New System.Drawing.Point(0, 0)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(639, 62)
        Me.PanelBotones.TabIndex = 1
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
        Me.CmdSalir.Location = New System.Drawing.Point(172, 0)
        Me.CmdSalir.Name = "CmdSalir"
        Me.CmdSalir.Oculta = False
        Me.CmdSalir.P_Edicion = 1
        Me.CmdSalir.Size = New System.Drawing.Size(86, 62)
        Me.CmdSalir.TabIndex = 12
        Me.CmdSalir.Text = "&Salir"
        '
        'CmdUnir
        '
        Me.CmdUnir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdUnir.Appearance.Options.UseFont = True
        Me.CmdUnir.Appearance.Options.UseImage = True
        Me.CmdUnir.Appearance.Options.UseTextOptions = True
        Me.CmdUnir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CmdUnir.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.CmdUnir.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.CmdUnir.DeshabilitaM = True
        Me.CmdUnir.Dock = System.Windows.Forms.DockStyle.Left
        Me.CmdUnir.ImageOptions.ImageIndex = 11
        Me.CmdUnir.ImageOptions.ImageList = Me.ColeccionImagenes
        Me.CmdUnir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdUnir.Location = New System.Drawing.Point(86, 0)
        Me.CmdUnir.Name = "CmdUnir"
        Me.CmdUnir.Oculta = False
        Me.CmdUnir.P_Edicion = 1
        Me.CmdUnir.Size = New System.Drawing.Size(86, 62)
        Me.CmdUnir.TabIndex = 11
        Me.CmdUnir.Text = "&Unir"
        '
        'CmdDesUnir
        '
        Me.CmdDesUnir.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdDesUnir.Appearance.Options.UseFont = True
        Me.CmdDesUnir.Appearance.Options.UseImage = True
        Me.CmdDesUnir.Appearance.Options.UseTextOptions = True
        Me.CmdDesUnir.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CmdDesUnir.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.CmdDesUnir.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.CmdDesUnir.DeshabilitaM = True
        Me.CmdDesUnir.Dock = System.Windows.Forms.DockStyle.Left
        Me.CmdDesUnir.ImageOptions.ImageIndex = 10
        Me.CmdDesUnir.ImageOptions.ImageList = Me.ColeccionImagenes
        Me.CmdDesUnir.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdDesUnir.Location = New System.Drawing.Point(0, 0)
        Me.CmdDesUnir.Name = "CmdDesUnir"
        Me.CmdDesUnir.Oculta = False
        Me.CmdDesUnir.P_Edicion = 1
        Me.CmdDesUnir.Size = New System.Drawing.Size(86, 62)
        Me.CmdDesUnir.TabIndex = 10
        Me.CmdDesUnir.Text = "&DesUnir"
        '
        'PanelSalon
        '
        Me.PanelSalon.BackgroundImage = CType(resources.GetObject("PanelSalon.BackgroundImage"), System.Drawing.Image)
        Me.PanelSalon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PanelSalon.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelSalon.Location = New System.Drawing.Point(0, 62)
        Me.PanelSalon.Name = "PanelSalon"
        Me.PanelSalon.Size = New System.Drawing.Size(639, 564)
        Me.PanelSalon.TabIndex = 7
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
        'FrmMostrarMesas
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(639, 647)
        Me.Controls.Add(Me.PanelSalon)
        Me.Controls.Add(Me.PanelBotones)
        Me.Controls.Add(Me.PanelPrueba)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMostrarMesas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "+"
        Me.TopMost = True
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.ColeccionImagenes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelPrueba, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPrueba.ResumeLayout(False)
        Me.PanelPrueba.PerformLayout()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent2 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Public WithEvents ColeccionImagenes As DevExpress.Utils.ImageCollection
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel

    Friend WithEvents PanelPrueba As DevExpress.XtraEditors.PanelControl
    Public WithEvents LblFecha As FworkHgi.HgiLabel
    Public WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents CmdDesUnir As FworkHgi.HgiBoton
    Friend WithEvents PanelSalon As Panel
    Friend WithEvents CmdUnir As FworkHgi.HgiBoton
    Friend WithEvents CmdSalir As FworkHgi.HgiBoton
End Class
