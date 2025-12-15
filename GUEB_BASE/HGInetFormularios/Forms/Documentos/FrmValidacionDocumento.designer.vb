<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmValidacionDocumento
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmValidacionDocumento))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.DgrValidacion = New FworkHgi.HgiGrid()
        Me.BtnValidar = New FworkHgi.HgiBoton()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblProductos = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrValidacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(521, 36)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnValidar)
        Me.PanelPpal.Controls.Add(Me.TblProducto)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.TblProductos)
        Me.PanelPpal.Controls.Add(Me.DgrValidacion)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 37)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(524, 446)
        Me.PanelPpal.TabIndex = 29
        '
        'DgrValidacion
        '
        Me.DgrValidacion.Adicionar = True
        Me.DgrValidacion.AutoGuardar = False
        Me.DgrValidacion.CamposAnt = True
        Me.DgrValidacion.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrValidacion.Defecto = True
        Me.DgrValidacion.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrValidacion.Location = New System.Drawing.Point(10, 40)
        Me.DgrValidacion.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrValidacion.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrValidacion.MuestraGrupo = False
        Me.DgrValidacion.MuestraTitulo = False
        Me.DgrValidacion.Name = "DgrValidacion"
        Me.DgrValidacion.P_Edicion = 1
        Me.DgrValidacion.Size = New System.Drawing.Size(499, 347)
        Me.DgrValidacion.SoloLectura = True
        Me.DgrValidacion.SoloLecturaW = False
        Me.DgrValidacion.TabIndex = 95
        Me.DgrValidacion.TeclaMaestro = False
        Me.DgrValidacion.Titulo = Nothing
        Me.DgrValidacion.ValidaCeros = True
        Me.DgrValidacion.Visible = False
        '
        'BtnValidar
        '
        Me.BtnValidar.DeshabilitaM = True
        Me.BtnValidar.Location = New System.Drawing.Point(331, 7)
        Me.BtnValidar.Name = "BtnValidar"
        Me.BtnValidar.Oculta = False
        Me.BtnValidar.P_Edicion = 1
        Me.BtnValidar.Size = New System.Drawing.Size(82, 23)
        Me.BtnValidar.TabIndex = 94
        Me.BtnValidar.Text = "Validar"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = True
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto._EsTactil = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(10, 401)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(700, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(417, 20)
        Me.TblProducto.TabIndex = 93
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(10, 40)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(499, 347)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 92
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        Me.DgrDetalle.Visible = False
        '
        'TblProductos
        '
        Me.TblProductos._EsConsulta = True
        Me.TblProductos._EsGrid = False
        Me.TblProductos._EsPersonaliza = False
        Me.TblProductos._EsTactil = False
        Me.TblProductos.BackColor = System.Drawing.Color.Transparent
        Me.TblProductos.CampoClave1 = Nothing
        Me.TblProductos.CampoDes = Nothing
        Me.TblProductos.Location = New System.Drawing.Point(10, 7)
        Me.TblProductos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProductos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProductos.Name = "TblProductos"
        Me.TblProductos.P_Edicion = 1
        Me.TblProductos.P_STT = Nothing
        Me.TblProductos.P_Tooltip = Nothing
        Me.TblProductos.PReadOnly = False
        Me.TblProductos.Size = New System.Drawing.Size(315, 20)
        Me.TblProductos.TabIndex = 91
        Me.TblProductos.Tabla = "TblProductos"
        Me.TblProductos.titulo = "Producto"
        '
        'FrmValidacionDocumento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(538, 495)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmValidacionDocumento"
        Me.Text = "Validación Documento"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrValidacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblProductos As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents BtnValidar As FworkHgi.HgiBoton
    Friend WithEvents DgrValidacion As FworkHgi.HgiGrid
End Class
