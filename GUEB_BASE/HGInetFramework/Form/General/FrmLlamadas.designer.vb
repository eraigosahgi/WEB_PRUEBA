<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLlamadas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLlamadas))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.Dgr = New FworkHgi.HgiGrid()
        Me.Escuchar = New FworkHgi.HgiBoton()
        Me.PanelTitulo.SuspendLayout
        Me.PanelPpal.SuspendLayout
        CType(Me.DatFechaF.Properties.VistaTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DatFechaF.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DatFechaI.Properties.VistaTimeProperties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.DatFechaI.Properties,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.Dgr,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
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
        Me.PanelTitulo.Border = true
        Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelTitulo.Controls.Add(Me.LblTitulo)
        Me.PanelTitulo.CornerRadius = 20
        Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
        Me.PanelTitulo.Gradient = true
        Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelTitulo.GradientOffset = 1!
        Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelTitulo.Grayscale = false
        Me.PanelTitulo.Image = Nothing
        Me.PanelTitulo.ImageAlpha = 75
        Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = true
        Me.PanelTitulo.Size = New System.Drawing.Size(832, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = true
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Escuchar)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.DatFechaF)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.DatFechaI)
        Me.PanelPpal.Controls.Add(Me.Dgr)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
        Me.PanelPpal.Gradient = true
        Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal.GradientOffset = 1!
        Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal.Grayscale = false
        Me.PanelPpal.Image = Nothing
        Me.PanelPpal.ImageAlpha = 75
        Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = true
        Me.PanelPpal.Size = New System.Drawing.Size(646, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(195, 3)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0,Byte)
        Me.HgiLabel2.P_Edicion = CType(1,Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 6
        Me.HgiLabel2.Text = "Fecha Final"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = true
        Me.DatFechaF.Location = New System.Drawing.Point(255, 3)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0,Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.DatFechaF.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFechaF.Properties.Appearance.Options.UseBackColor = true
        Me.DatFechaF.Properties.Appearance.Options.UseFont = true
        Me.DatFechaF.Properties.Appearance.Options.UseForeColor = true
        Me.DatFechaF.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFechaF.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFechaF.Properties.AppearanceFocused.Options.UseBackColor = true
        Me.DatFechaF.Properties.AppearanceFocused.Options.UseForeColor = true
        Me.DatFechaF.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFechaF.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFechaF.Properties.AppearanceReadOnly.Options.UseBackColor = true
        Me.DatFechaF.Properties.AppearanceReadOnly.Options.UseForeColor = true
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaF.TabIndex = 5
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(9, 3)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0,Byte)
        Me.HgiLabel1.P_Edicion = CType(1,Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel1.TabIndex = 3
        Me.HgiLabel1.Text = "Fecha Inicial"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = true
        Me.DatFechaI.Location = New System.Drawing.Point(74, 3)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0,Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.DatFechaI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFechaI.Properties.Appearance.Options.UseBackColor = true
        Me.DatFechaI.Properties.Appearance.Options.UseFont = true
        Me.DatFechaI.Properties.Appearance.Options.UseForeColor = true
        Me.DatFechaI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFechaI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFechaI.Properties.AppearanceFocused.Options.UseBackColor = true
        Me.DatFechaI.Properties.AppearanceFocused.Options.UseForeColor = true
        Me.DatFechaI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFechaI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFechaI.Properties.AppearanceReadOnly.Options.UseBackColor = true
        Me.DatFechaI.Properties.AppearanceReadOnly.Options.UseForeColor = true
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaI.TabIndex = 4
        '
        'Dgr
        '
        Me.Dgr.Adicionar = true
        Me.Dgr.CamposAnt = true
        Me.Dgr.Defecto = true
        Me.Dgr.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.Dgr.Location = New System.Drawing.Point(9, 30)
        Me.Dgr.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.Dgr.LookAndFeel.UseDefaultLookAndFeel = false
        Me.Dgr.MuestraGrupo = false
        Me.Dgr.MuestraTitulo = false
        Me.Dgr.Name = "Dgr"
        Me.Dgr.P_Edicion = CType(1,Byte)
        Me.Dgr.Size = New System.Drawing.Size(550, 186)
        Me.Dgr.SoloLectura = false
        Me.Dgr.SoloLecturaW = false
        Me.Dgr.TabIndex = 1
        Me.Dgr.TeclaMaestro = false
        Me.Dgr.Titulo = Nothing
        Me.Dgr.ValidaCeros = true
        '
        'Escuchar
        '
        Me.Escuchar.DeshabilitaM = true
        Me.Escuchar.Location = New System.Drawing.Point(386, 3)
        Me.Escuchar.Name = "Escuchar"
        Me.Escuchar.Oculta = false
        Me.Escuchar.P_Edicion = CType(1,Byte)
        Me.Escuchar.Size = New System.Drawing.Size(84, 28)
        Me.Escuchar.TabIndex = 46
        Me.Escuchar.Text = "Guardar"
        Me.Escuchar.Visible = false
        '
        'FrmLlamadas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(847, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "FrmLlamadas"
        Me.Text = "Llamadas"
        Me.PanelTitulo.ResumeLayout(false)
        Me.PanelTitulo.PerformLayout
        Me.PanelPpal.ResumeLayout(false)
        Me.PanelPpal.PerformLayout
        CType(Me.DatFechaF.Properties.VistaTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DatFechaF.Properties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DatFechaI.Properties.VistaTimeProperties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.DatFechaI.Properties,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.Dgr,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Public WithEvents Dgr As FworkHgi.HgiGrid
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents Escuchar As FworkHgi.HgiBoton
End Class
