Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmConvertirFE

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConvertirFE))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DigitalBackgroundLayerComponent3 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent1 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent5 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent6 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent7 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent8 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.DigitalBackgroundLayerComponent2 = New DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent()
        Me.RectangleShape6 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape5 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape4 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape3 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape10 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape9 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape8 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape7 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.HgiBtnCancelar = New FworkHgi.HgiBoton()
        Me.BtnAceptar = New FworkHgi.HgiBoton()
        Me.TblTransaccionFE = New FworkHgi.HgiComboTabla()
        Me.HgiLblTitulo = New FworkHgi.HgiLabel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.HgiLblTitulo)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(395, 32)
        Me.Panel1.TabIndex = 4
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.HgiBtnCancelar)
        Me.Panel2.Controls.Add(Me.BtnAceptar)
        Me.Panel2.Controls.Add(Me.TblTransaccionFE)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 32)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(395, 193)
        Me.Panel2.TabIndex = 1
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(8, 9)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(41, 40)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 7
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Arial", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label1.Location = New System.Drawing.Point(57, 8)
        Me.Label1.Margin = New System.Windows.Forms.Padding(3, 5, 3, 15)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(322, 46)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Si desea convertir este documento en una Factura Electrónica, seleccione la trans" &
    "acción y haga clic en ""Aceptar""." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'DigitalBackgroundLayerComponent3
        '
        Me.DigitalBackgroundLayerComponent3.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent3.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent3.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent3.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent3.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent1
        '
        Me.DigitalBackgroundLayerComponent1.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent1.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent1.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent1.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent1.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent5
        '
        Me.DigitalBackgroundLayerComponent5.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent5.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent5.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent5.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent5.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent6
        '
        Me.DigitalBackgroundLayerComponent6.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent6.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent6.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent6.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent6.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent7
        '
        Me.DigitalBackgroundLayerComponent7.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent7.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent7.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent7.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent7.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent8
        '
        Me.DigitalBackgroundLayerComponent8.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent8.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent8.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style6
        Me.DigitalBackgroundLayerComponent8.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent8.ZOrder = 1000
        '
        'DigitalBackgroundLayerComponent2
        '
        Me.DigitalBackgroundLayerComponent2.BottomRight = New DevExpress.XtraGauges.Core.Base.PointF2D(548.0!, 124.0!)
        Me.DigitalBackgroundLayerComponent2.Name = "digitalBackgroundLayerComponent6"
        Me.DigitalBackgroundLayerComponent2.ShapeType = DevExpress.XtraGauges.Core.Model.DigitalBackgroundShapeSetType.Style7
        Me.DigitalBackgroundLayerComponent2.TopLeft = New DevExpress.XtraGauges.Core.Base.PointF2D(20.0!, 0!)
        Me.DigitalBackgroundLayerComponent2.ZOrder = 1000
        '
        'RectangleShape6
        '
        Me.RectangleShape6.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape6.Location = New System.Drawing.Point(494, 119)
        Me.RectangleShape6.Name = "RectangleShape6"
        Me.RectangleShape6.Size = New System.Drawing.Size(114, 42)
        '
        'RectangleShape5
        '
        Me.RectangleShape5.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape5.Location = New System.Drawing.Point(371, 119)
        Me.RectangleShape5.Name = "RectangleShape5"
        Me.RectangleShape5.Size = New System.Drawing.Size(114, 43)
        '
        'RectangleShape4
        '
        Me.RectangleShape4.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape4.Location = New System.Drawing.Point(248, 119)
        Me.RectangleShape4.Name = "RectangleShape4"
        Me.RectangleShape4.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape3
        '
        Me.RectangleShape3.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape3.Location = New System.Drawing.Point(372, 15)
        Me.RectangleShape3.Name = "RectangleShape3"
        Me.RectangleShape3.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BorderColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.CornerRadius = 5
        Me.RectangleShape1.FillColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.Location = New System.Drawing.Point(137, 14)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape2
        '
        Me.RectangleShape2.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape2.Location = New System.Drawing.Point(125, 119)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape10
        '
        Me.RectangleShape10.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape10.Location = New System.Drawing.Point(188, 105)
        Me.RectangleShape10.Name = "RectangleShape10"
        Me.RectangleShape10.Size = New System.Drawing.Size(147, 65)
        '
        'RectangleShape9
        '
        Me.RectangleShape9.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape9.Location = New System.Drawing.Point(11, 105)
        Me.RectangleShape9.Name = "RectangleShape9"
        Me.RectangleShape9.Size = New System.Drawing.Size(168, 71)
        '
        'RectangleShape8
        '
        Me.RectangleShape8.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape8.Location = New System.Drawing.Point(461, 26)
        Me.RectangleShape8.Name = "RectangleShape8"
        Me.RectangleShape8.Size = New System.Drawing.Size(147, 169)
        '
        'RectangleShape7
        '
        Me.RectangleShape7.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape7.Location = New System.Drawing.Point(10, 26)
        Me.RectangleShape7.Name = "RectangleShape7"
        Me.RectangleShape7.Size = New System.Drawing.Size(147, 58)
        '
        'HgiBtnCancelar
        '
        Me.HgiBtnCancelar.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiBtnCancelar.Appearance.Options.UseFont = True
        Me.HgiBtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.HgiBtnCancelar.DeshabilitaM = True
        Me.HgiBtnCancelar.ImageOptions.Image = CType(resources.GetObject("HgiBtnCancelar.ImageOptions.Image"), System.Drawing.Image)
        Me.HgiBtnCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.HgiBtnCancelar.Location = New System.Drawing.Point(210, 104)
        Me.HgiBtnCancelar.Name = "HgiBtnCancelar"
        Me.HgiBtnCancelar.Oculta = False
        Me.HgiBtnCancelar.P_Edicion = -1
        Me.HgiBtnCancelar.Size = New System.Drawing.Size(115, 39)
        Me.HgiBtnCancelar.TabIndex = 5
        Me.HgiBtnCancelar.Text = "CANCELAR"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnAceptar.Appearance.Options.UseFont = True
        Me.BtnAceptar.Appearance.Options.UseImage = True
        Me.BtnAceptar.AppearanceHovered.Options.UseImage = True
        Me.BtnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAceptar.DeshabilitaM = True
        Me.BtnAceptar.ImageOptions.Image = CType(resources.GetObject("BtnAceptar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnAceptar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.BtnAceptar.Location = New System.Drawing.Point(70, 104)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Oculta = False
        Me.BtnAceptar.P_Edicion = -1
        Me.BtnAceptar.Size = New System.Drawing.Size(115, 39)
        Me.BtnAceptar.TabIndex = 2
        Me.BtnAceptar.Text = "ACEPTAR"
        '
        'TblTransaccionFE
        '
        Me.TblTransaccionFE._EsConsulta = False
        Me.TblTransaccionFE._EsGrid = False
        Me.TblTransaccionFE._EsPersonaliza = False
        Me.TblTransaccionFE._EsTactil = False
        Me.TblTransaccionFE.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionFE.CampoClave1 = Nothing
        Me.TblTransaccionFE.CampoDes = Nothing
        Me.TblTransaccionFE.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TblTransaccionFE.Location = New System.Drawing.Point(19, 62)
        Me.TblTransaccionFE.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTransaccionFE.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTransaccionFE.Name = "TblTransaccionFE"
        Me.TblTransaccionFE.P_Edicion = 1
        Me.TblTransaccionFE.P_STT = Nothing
        Me.TblTransaccionFE.P_Tooltip = Nothing
        Me.TblTransaccionFE.PReadOnly = False
        Me.TblTransaccionFE.Size = New System.Drawing.Size(334, 24)
        Me.TblTransaccionFE.TabIndex = 1
        Me.TblTransaccionFE.Tabla = "TblTransacciones"
        Me.TblTransaccionFE.Tag = ""
        Me.TblTransaccionFE.titulo = "&Transacción"
        '
        'HgiLblTitulo
        '
        Me.HgiLblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiLblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLblTitulo.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiLblTitulo.Appearance.Options.UseBackColor = True
        Me.HgiLblTitulo.Appearance.Options.UseFont = True
        Me.HgiLblTitulo.Appearance.Options.UseForeColor = True
        Me.HgiLblTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiLblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.HgiLblTitulo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLblTitulo.Name = "HgiLblTitulo"
        Me.HgiLblTitulo.P_Defecto = CType(0, Byte)
        Me.HgiLblTitulo.P_Edicion = 1
        Me.HgiLblTitulo.Size = New System.Drawing.Size(336, 25)
        Me.HgiLblTitulo.TabIndex = 0
        Me.HgiLblTitulo.Text = "Convertir en Factura Electrónica"
        Me.HgiLblTitulo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmConvertirFE
        '
        Me.Appearance.BackColor = System.Drawing.Color.White
        Me.Appearance.ForeColor = System.Drawing.Color.White
        Me.Appearance.Options.UseBackColor = True
        Me.Appearance.Options.UseForeColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(395, 187)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Location = New System.Drawing.Point(4, 23)
        Me.LookAndFeel.SkinName = "Black"
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(16, 150)
        Me.Name = "FrmConvertirFE"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DigitalBackgroundLayerComponent2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents HgiLblTitulo As FworkHgi.HgiLabel
    Private WithEvents DigitalBackgroundLayerComponent3 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent1 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent5 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent6 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent7 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Private WithEvents DigitalBackgroundLayerComponent8 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents HgiBtnCancelar As FworkHgi.HgiBoton
    Friend WithEvents BtnAceptar As FworkHgi.HgiBoton
    Private WithEvents DigitalBackgroundLayerComponent2 As DevExpress.XtraGauges.Win.Gauges.Digital.DigitalBackgroundLayerComponent
    Friend WithEvents Panel5 As System.Windows.Forms.Panel
    Private WithEvents RectangleShape6 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape5 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape4 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape3 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape1 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape2 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape10 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape9 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape8 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape7 As PowerPacks.RectangleShape
    Friend WithEvents TblTransaccionFE As HgiComboTabla
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
#End Region
End Class