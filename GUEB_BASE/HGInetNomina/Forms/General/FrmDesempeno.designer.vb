Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDesempeno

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmDesempeno))
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.CmdGenerar = New FworkHgi.HgiBoton
        Me.HgiLabel4 = New FworkHgi.HgiLabel
        Me.TxtPeriodo = New FworkHgi.HgiText
        Me.TblEmpleados1 = New FworkHgi.HgiComboTabla
        Me.DgrDetalle = New FworkHgi.HgiGrid
        Me.XmSucursal = New FworkHgi.HgiComboTabla
        Me.HgiComboTabla2 = New FworkHgi.HgiComboTabla
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtPeriodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.Controls.Add(Me.HgiLabel4)
        Me.PanelPpal.Controls.Add(Me.TxtPeriodo)
        Me.PanelPpal.Controls.Add(Me.TblEmpleados1)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 53)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 317)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdGenerar
        '
        Me.CmdGenerar.Location = New System.Drawing.Point(7, 285)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.Size = New System.Drawing.Size(83, 29)
        Me.CmdGenerar.TabIndex = 4
        Me.CmdGenerar.Text = "Generar"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.AutoSize = True
        Me.HgiLabel4.Location = New System.Drawing.Point(4, 30)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(43, 13)
        Me.HgiLabel4.TabIndex = 1
        Me.HgiLabel4.Text = "Periodo"

        '
        'TxtPeriodo
        '
        Me.TxtPeriodo.EditValue = "1"
        Me.TxtPeriodo.EnterMoveNextControl = True
        Me.TxtPeriodo.Location = New System.Drawing.Point(79, 25)
        Me.TxtPeriodo.Name = "TxtPeriodo"
        Me.TxtPeriodo.P_Defecto = CType(0, Byte)
        Me.TxtPeriodo.P_HgiNavegar = Nothing
        Me.TxtPeriodo.P_Tabla = ""
        Me.TxtPeriodo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPeriodo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPeriodo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPeriodo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPeriodo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPeriodo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPeriodo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPeriodo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPeriodo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPeriodo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPeriodo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPeriodo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPeriodo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPeriodo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPeriodo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPeriodo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPeriodo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPeriodo.Properties.Mask.EditMask = "n"
        Me.TxtPeriodo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPeriodo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPeriodo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPeriodo.Size = New System.Drawing.Size(25, 20)
        Me.TxtPeriodo.TabIndex = 2
        Me.TxtPeriodo.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TblEmpleados1
        '
        Me.TblEmpleados1._EsConsulta = True
        Me.TblEmpleados1._EsGrid = False
        Me.TblEmpleados1.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleados1.CampoClave1 = Nothing
        Me.TblEmpleados1.CampoDes = Nothing
        Me.TblEmpleados1.Location = New System.Drawing.Point(7, 3)
        Me.TblEmpleados1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados1.Name = "TblEmpleados1"
        Me.TblEmpleados1.PReadOnly = False
        Me.TblEmpleados1.Size = New System.Drawing.Size(393, 20)
        Me.TblEmpleados1.TabIndex = 0
        Me.TblEmpleados1.Tabla = "TblEmpleados"
        Me.TblEmpleados1.titulo = "Empleado"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(7, 54)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.Size = New System.Drawing.Size(151, 135)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 3
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'XmSucursal
        '
        Me.XmSucursal._EsConsulta = False
        Me.XmSucursal._EsGrid = True
        Me.XmSucursal.BackColor = System.Drawing.Color.Transparent
        Me.XmSucursal.CampoClave1 = Nothing
        Me.XmSucursal.CampoDes = Nothing
        Me.XmSucursal.Location = New System.Drawing.Point(22, 408)
        Me.XmSucursal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XmSucursal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XmSucursal.Name = "XmSucursal"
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
        Me.HgiComboTabla2.BackColor = System.Drawing.Color.Transparent
        Me.HgiComboTabla2.CampoClave1 = Nothing
        Me.HgiComboTabla2.CampoDes = Nothing
        Me.HgiComboTabla2.Location = New System.Drawing.Point(22, 380)
        Me.HgiComboTabla2.MaximumSize = New System.Drawing.Size(500, 24)
        Me.HgiComboTabla2.MinimumSize = New System.Drawing.Size(334, 20)
        Me.HgiComboTabla2.Name = "HgiComboTabla2"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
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
        'FrmDesempeno
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(612, 397)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmDesempeno"
        Me.Opacity = 0
        Me.Text = "Evaluacion de Desempeño"
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtPeriodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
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
    Friend WithEvents TblEmpleados1 As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtPeriodo As FworkHgi.HgiText
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton


End Class
