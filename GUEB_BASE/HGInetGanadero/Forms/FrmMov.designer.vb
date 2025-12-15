Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMov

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMov))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.XmConcepto = New FworkHgi.HgiComboTabla()
        Me.XmEmpleado = New FworkHgi.HgiComboTabla()
        Me.XmSucursal = New FworkHgi.HgiComboTabla()
        Me.HgiComboTabla2 = New FworkHgi.HgiComboTabla()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiGrid1)
        Me.PanelPpal.Controls.Add(Me.XmConcepto)
        Me.PanelPpal.Controls.Add(Me.XmEmpleado)
        Me.PanelPpal.Controls.Add(Me.XmSucursal)
        Me.PanelPpal.Controls.Add(Me.HgiComboTabla2)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(522, 252)
        Me.PanelPpal.TabIndex = 17
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(7, 31)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.Size = New System.Drawing.Size(151, 135)
        Me.HgiGrid1.SoloLectura = False
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 1
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'XmConcepto
        '
        Me.XmConcepto._EsConsulta = False
        Me.XmConcepto._EsGrid = True
        Me.XmConcepto._EsPersonaliza = False
        Me.XmConcepto.BackColor = System.Drawing.Color.Transparent
        Me.XmConcepto.CampoClave1 = Nothing
        Me.XmConcepto.CampoDes = Nothing
        Me.XmConcepto.Location = New System.Drawing.Point(7, 227)
        Me.XmConcepto.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XmConcepto.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XmConcepto.Name = "XmConcepto"
        Me.XmConcepto.P_Edicion = CType(1, Byte)
        Me.XmConcepto.P_STT = Nothing
        Me.XmConcepto.P_Tooltip = Nothing
        Me.XmConcepto.PReadOnly = False
        Me.XmConcepto.Size = New System.Drawing.Size(427, 22)
        Me.XmConcepto.TabIndex = 2
        Me.XmConcepto.Tabla = "TblConceptosNom"
        Me.XmConcepto.titulo = "&Concepto"
        '
        'XmEmpleado
        '
        Me.XmEmpleado._EsConsulta = False
        Me.XmEmpleado._EsGrid = False
        Me.XmEmpleado._EsPersonaliza = False
        Me.XmEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.XmEmpleado.CampoClave1 = Nothing
        Me.XmEmpleado.CampoDes = Nothing
        Me.XmEmpleado.Location = New System.Drawing.Point(7, 3)
        Me.XmEmpleado.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XmEmpleado.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XmEmpleado.Name = "XmEmpleado"
        Me.XmEmpleado.P_Edicion = CType(1, Byte)
        Me.XmEmpleado.P_STT = Nothing
        Me.XmEmpleado.P_Tooltip = Nothing
        Me.XmEmpleado.PReadOnly = False
        Me.XmEmpleado.Size = New System.Drawing.Size(409, 22)
        Me.XmEmpleado.TabIndex = 0
        Me.XmEmpleado.Tabla = "TblEmpleados"
        Me.XmEmpleado.titulo = "&Empleado"
        '
        'XmSucursal
        '
        Me.XmSucursal._EsConsulta = False
        Me.XmSucursal._EsGrid = True
        Me.XmSucursal._EsPersonaliza = False
        Me.XmSucursal.BackColor = System.Drawing.Color.Transparent
        Me.XmSucursal.CampoClave1 = Nothing
        Me.XmSucursal.CampoDes = Nothing
        Me.XmSucursal.Location = New System.Drawing.Point(22, 408)
        Me.XmSucursal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XmSucursal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XmSucursal.Name = "XmSucursal"
        Me.XmSucursal.P_Edicion = CType(1, Byte)
        Me.XmSucursal.P_STT = Nothing
        Me.XmSucursal.P_Tooltip = Nothing
        Me.XmSucursal.PReadOnly = False
        Me.XmSucursal.Size = New System.Drawing.Size(429, 22)
        Me.XmSucursal.TabIndex = 5
        Me.XmSucursal.Tabla = "TblSucursales"
        Me.XmSucursal.titulo = "&Sucursal"
        '
        'HgiComboTabla2
        '
        Me.HgiComboTabla2._EsConsulta = False
        Me.HgiComboTabla2._EsGrid = True
        Me.HgiComboTabla2._EsPersonaliza = False
        Me.HgiComboTabla2.BackColor = System.Drawing.Color.Transparent
        Me.HgiComboTabla2.CampoClave1 = Nothing
        Me.HgiComboTabla2.CampoDes = Nothing
        Me.HgiComboTabla2.Location = New System.Drawing.Point(22, 380)
        Me.HgiComboTabla2.MaximumSize = New System.Drawing.Size(500, 24)
        Me.HgiComboTabla2.MinimumSize = New System.Drawing.Size(334, 20)
        Me.HgiComboTabla2.Name = "HgiComboTabla2"
        Me.HgiComboTabla2.P_Edicion = CType(1, Byte)
        Me.HgiComboTabla2.P_STT = Nothing
        Me.HgiComboTabla2.P_Tooltip = Nothing
        Me.HgiComboTabla2.PReadOnly = False
        Me.HgiComboTabla2.Size = New System.Drawing.Size(427, 22)
        Me.HgiComboTabla2.TabIndex = 4
        Me.HgiComboTabla2.Tabla = "TblConceptosNom"
        Me.HgiComboTabla2.titulo = "&Concepto"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmMov
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(740, 397)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMov"
        Me.Opacity = 0.0R
        Me.Text = "Saldos de Prestamos"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents XmConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents XmEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents XmSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents HgiComboTabla2 As FworkHgi.HgiComboTabla
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel


End Class
