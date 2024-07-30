Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLiquidacion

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLiquidacion))
        Me.TblPpal = New FworkHgi.HgiComboTabla()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.DgrLiquidacion1 = New FworkHgi.HgiGrid()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblConcepto = New FworkHgi.HgiComboTabla()
        Me.DgrNetos = New FworkHgi.HgiGrid()
        CType(Me.DgrLiquidacion1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPPal.SuspendLayout()
        CType(Me.DgrNetos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TblPpal
        '
        Me.TblPpal._EsConsulta = False
        Me.TblPpal._EsGrid = False
        Me.TblPpal._EsPersonaliza = False
        Me.TblPpal.BackColor = System.Drawing.Color.Transparent
        Me.TblPpal.CampoClave1 = Nothing
        Me.TblPpal.CampoDes = Nothing
        Me.TblPpal.Location = New System.Drawing.Point(3, 3)
        Me.TblPpal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblPpal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblPpal.Name = "TblPpal"
        Me.TblPpal.P_Edicion = CType(1, Byte)
        Me.TblPpal.P_STT = Nothing
        Me.TblPpal.P_Tooltip = Nothing
        Me.TblPpal.PReadOnly = False
        Me.TblPpal.Size = New System.Drawing.Size(409, 22)
        Me.TblPpal.TabIndex = 0
        Me.TblPpal.Tabla = "TblEmpleados"
        Me.TblPpal.titulo = "&Empleado"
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
        'DgrLiquidacion1
        '
        Me.DgrLiquidacion1.Adicionar = True
        Me.DgrLiquidacion1.CamposAnt = True
        Me.DgrLiquidacion1.Defecto = True
        Me.DgrLiquidacion1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrLiquidacion1.Location = New System.Drawing.Point(3, 31)
        Me.DgrLiquidacion1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrLiquidacion1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrLiquidacion1.MuestraGrupo = False
        Me.DgrLiquidacion1.MuestraTitulo = False
        Me.DgrLiquidacion1.Name = "DgrLiquidacion1"
        Me.DgrLiquidacion1.P_Edicion = CType(1, Byte)
        Me.DgrLiquidacion1.Size = New System.Drawing.Size(163, 99)
        Me.DgrLiquidacion1.SoloLectura = False
        Me.DgrLiquidacion1.SoloLecturaW = False
        Me.DgrLiquidacion1.TabIndex = 1
        Me.DgrLiquidacion1.TeclaMaestro = False
        Me.DgrLiquidacion1.Titulo = Nothing
        Me.DgrLiquidacion1.ValidaCeros = True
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(678, 35)
        Me.PanelTitulo.TabIndex = 24
        '
        'LblTitulo
        '
        Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(205, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'PanelPPal
        '
        Me.PanelPPal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal.Border = True
        Me.PanelPPal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal.Controls.Add(Me.TblConcepto)
        Me.PanelPPal.Controls.Add(Me.DgrNetos)
        Me.PanelPPal.Controls.Add(Me.DgrLiquidacion1)
        Me.PanelPPal.Controls.Add(Me.TblPpal)
        Me.PanelPPal.CornerRadius = 20
        Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal.Gradient = True
        Me.PanelPPal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal.GradientOffset = 1.0!
        Me.PanelPPal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal.Grayscale = False
        Me.PanelPPal.Image = Nothing
        Me.PanelPPal.ImageAlpha = 75
        Me.PanelPPal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal.Location = New System.Drawing.Point(2, 38)
        Me.PanelPPal.Name = "PanelPPal"
        Me.PanelPPal.Rounded = True
        Me.PanelPPal.Size = New System.Drawing.Size(678, 376)
        Me.PanelPPal.TabIndex = 25
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = False
        Me.TblConcepto._EsGrid = True
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(3, 239)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = CType(1, Byte)
        Me.TblConcepto.P_STT = Nothing
        Me.TblConcepto.P_Tooltip = Nothing
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(295, 20)
        Me.TblConcepto.TabIndex = 4
        Me.TblConcepto.Tabla = "TblConceptosNom"
        Me.TblConcepto.titulo = "Concepto"
        '
        'DgrNetos
        '
        Me.DgrNetos.Adicionar = True
        Me.DgrNetos.CamposAnt = True
        Me.DgrNetos.Defecto = True
        Me.DgrNetos.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrNetos.Location = New System.Drawing.Point(0, 280)
        Me.DgrNetos.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrNetos.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrNetos.MuestraGrupo = False
        Me.DgrNetos.MuestraTitulo = False
        Me.DgrNetos.Name = "DgrNetos"
        Me.DgrNetos.P_Edicion = CType(1, Byte)
        Me.DgrNetos.Size = New System.Drawing.Size(163, 55)
        Me.DgrNetos.SoloLectura = False
        Me.DgrNetos.SoloLecturaW = False
        Me.DgrNetos.TabIndex = 2
        Me.DgrNetos.TeclaMaestro = False
        Me.DgrNetos.Titulo = Nothing
        Me.DgrNetos.ValidaCeros = True
        '
        'FrmLiquidacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(920, 475)
        Me.Controls.Add(Me.PanelPPal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLiquidacion"
        Me.Opacity = 0.0R
        Me.Text = "Liquidacion por Empleado"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DgrLiquidacion1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPPal.ResumeLayout(False)
        CType(Me.DgrNetos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TblPpal As HgiComboTabla
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents DgrLiquidacion1 As FworkHgi.HgiGrid
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrNetos As FworkHgi.HgiGrid
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
End Class
