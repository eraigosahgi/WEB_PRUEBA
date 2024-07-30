<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUsuariosXPerfil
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUsuariosXPerfil))
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.TblPerfil = New FworkHgi.HgiComboTabla()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.Panel2 = New Dna2.Forms.AlphaGradientPanel()
        Me.RGTipo = New FworkHgi.HgiRadioGrupo()
        Me.BtnGuardar = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.RGTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ImageList1
        '
        Me.ImageList1.ImageStream = CType(resources.GetObject("ImageList1.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        Me.ImageList1.Images.SetKeyName(0, "arrow_right.ico")
        Me.ImageList1.Images.SetKeyName(1, "bullet_blue.ico")
        Me.ImageList1.Images.SetKeyName(2, "arrow_right.ico")
        '
        'TblPerfil
        '
        Me.TblPerfil._EsConsulta = False
        Me.TblPerfil._EsGrid = False
        Me.TblPerfil._EsPersonaliza = False
        Me.TblPerfil.BackColor = System.Drawing.Color.Transparent
        Me.TblPerfil.CampoClave1 = Nothing
        Me.TblPerfil.CampoDes = Nothing
        Me.TblPerfil.Location = New System.Drawing.Point(3, 31)
        Me.TblPerfil.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblPerfil.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblPerfil.Name = "TblPerfil"
        Me.TblPerfil.P_Edicion = CType(1, Byte)
        Me.TblPerfil.P_STT = Nothing
        Me.TblPerfil.P_Tooltip = Nothing
        Me.TblPerfil.PReadOnly = False
        Me.TblPerfil.Size = New System.Drawing.Size(366, 20)
        Me.TblPerfil.TabIndex = 0
        Me.TblPerfil.Tabla = "TblPerfiles"
        Me.TblPerfil.titulo = "Perfil"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Border = True
        Me.Panel2.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.Panel2.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.Panel2.Controls.Add(Me.RGTipo)
        Me.Panel2.Controls.Add(Me.BtnGuardar)
        Me.Panel2.Controls.Add(Me.HgiGrid1)
        Me.Panel2.Controls.Add(Me.TblPerfil)
        Me.Panel2.CornerRadius = 20
        Me.Panel2.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.Panel2.Gradient = True
        Me.Panel2.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.Panel2.GradientOffset = 1.0!
        Me.Panel2.GradientSize = New System.Drawing.Size(0, 0)
        Me.Panel2.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.Panel2.Grayscale = False
        Me.Panel2.Image = Nothing
        Me.Panel2.ImageAlpha = 75
        Me.Panel2.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.Panel2.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.Panel2.ImageSize = New System.Drawing.Size(48, 48)
        Me.Panel2.Location = New System.Drawing.Point(4, 39)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Rounded = True
        Me.Panel2.Size = New System.Drawing.Size(523, 419)
        Me.Panel2.TabIndex = 1
        '
        'RGTipo
        '
        Me.RGTipo.EditValue = 1
        Me.RGTipo.Location = New System.Drawing.Point(4, 5)
        Me.RGTipo.Name = "RGTipo"
        Me.RGTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RGTipo.Properties.Appearance.Options.UseBackColor = True
        Me.RGTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Perfil"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Usuario")})
        Me.RGTipo.Size = New System.Drawing.Size(202, 22)
        Me.RGTipo.TabIndex = 3
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Location = New System.Drawing.Point(444, 379)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(76, 22)
        Me.BtnGuardar.TabIndex = 2
        Me.BtnGuardar.Text = "Guardar"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(3, 57)
        Me.HgiGrid1.LookAndFeel.SkinName = "Black"
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.Size = New System.Drawing.Size(517, 315)
        Me.HgiGrid1.SoloLectura = False
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 1
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'FrmUsuariosXPerfil
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(527, 454)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.LookAndFeel.SkinName = "Black"
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUsuariosXPerfil"
        Me.Tag = "HUsuariosXPerfil"
        Me.Text = "Usuarios X Perfil"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        CType(Me.RGTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ImageList1 As System.Windows.Forms.ImageList
    Friend WithEvents TblPerfil As FworkHgi.HgiComboTabla
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents Panel2 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents BtnGuardar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents RGTipo As FworkHgi.HgiRadioGrupo
End Class
