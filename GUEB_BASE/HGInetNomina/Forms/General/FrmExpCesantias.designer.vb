<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmExpCesantias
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmExpCesantias))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblFondo = New FworkHgi.HgiComboTabla()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.RgFormato = New FworkHgi.HgiRadioGrupo()
        Me.ArcArchivo = New FworkHgi.HgiArchivo()
        Me.BtnGenerar = New System.Windows.Forms.Button()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.RgFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(677, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblFondo)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
        Me.PanelPpal.Controls.Add(Me.ArcArchivo)
        Me.PanelPpal.Controls.Add(Me.BtnGenerar)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(676, 413)
        Me.PanelPpal.TabIndex = 1
        '
        'TblFondo
        '
        Me.TblFondo._EsConsulta = True
        Me.TblFondo._EsGrid = False
        Me.TblFondo._EsPersonaliza = False
        Me.TblFondo._EsTactil = False
        Me.TblFondo.BackColor = System.Drawing.Color.Transparent
        Me.TblFondo.CampoClave1 = Nothing
        Me.TblFondo.CampoDes = Nothing
        Me.TblFondo.Location = New System.Drawing.Point(9, 4)
        Me.TblFondo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFondo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFondo.Name = "TblFondo"
        Me.TblFondo.P_Edicion = CType(1, Byte)
        Me.TblFondo.P_STT = Nothing
        Me.TblFondo.P_Tooltip = Nothing
        Me.TblFondo.PReadOnly = False
        Me.TblFondo.Size = New System.Drawing.Size(500, 20)
        Me.TblFondo.TabIndex = 18
        Me.TblFondo.Tabla = "TblFondosCesantias"
        Me.TblFondo.titulo = "Fondo"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.RgFormato)
        Me.HgiGroup1.Location = New System.Drawing.Point(15, 343)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(206, 60)
        Me.HgiGroup1.TabIndex = 17
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Formato"
        '
        'RgFormato
        '
        Me.RgFormato.DeshabilitaM = True
        Me.RgFormato.EditValue = 0
        Me.RgFormato.Location = New System.Drawing.Point(6, 15)
        Me.RgFormato.Name = "RgFormato"
        Me.RgFormato.P_Edicion = CType(1, Byte)
        Me.RgFormato.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgFormato.Properties.Appearance.Options.UseBackColor = True
        Me.RgFormato.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "ARUS"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Aportes En Linea")})
        Me.RgFormato.Size = New System.Drawing.Size(194, 40)
        Me.RgFormato.TabIndex = 0
        '
        'ArcArchivo
        '
        Me.ArcArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" &
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.ArcArchivo.EsCopia = False
        Me.ArcArchivo.Location = New System.Drawing.Point(15, 321)
        Me.ArcArchivo.Name = "ArcArchivo"
        Me.ArcArchivo.Size = New System.Drawing.Size(234, 21)
        Me.ArcArchivo.TabIndex = 16
        Me.ArcArchivo.TipoDialogo = CType(1, Byte)
        Me.ArcArchivo.Titulo = "Archivo"
        '
        'BtnGenerar
        '
        Me.BtnGenerar.Location = New System.Drawing.Point(447, 371)
        Me.BtnGenerar.Name = "BtnGenerar"
        Me.BtnGenerar.Size = New System.Drawing.Size(106, 32)
        Me.BtnGenerar.TabIndex = 13
        Me.BtnGenerar.Text = "Generar"
        Me.BtnGenerar.UseVisualStyleBackColor = True
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 29)
        Me.DgrDetalle.LookAndFeel.SkinName = "Black"
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 186)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmExpCesantias
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(686, 463)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmExpCesantias"
        Me.Text = "Generacion de Archivo de Cesantias"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.HgiGroup1.ResumeLayout(False)
        CType(Me.RgFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents BtnGenerar As System.Windows.Forms.Button
    Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents RgFormato As FworkHgi.HgiRadioGrupo
    Friend WithEvents TblFondo As FworkHgi.HgiComboTabla
End Class
