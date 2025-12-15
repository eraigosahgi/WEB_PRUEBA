<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGestionDocumental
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
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGestionDocumental))
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelBotones = New DevExpress.XtraEditors.PanelControl()
        Me.CmdVisualizar = New FworkHgi.HgiBoton()
        Me.TblTablas = New FworkHgi.HgiComboTabla()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.RepBoton = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelBotones.SuspendLayout()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(826, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.PanelBotones)
        Me.PanelPpal.Controls.Add(Me.TblTablas)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 41)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(826, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'PanelBotones
        '
        Me.PanelBotones.Appearance.BackColor = System.Drawing.Color.SlateGray
        Me.PanelBotones.Appearance.BackColor2 = System.Drawing.Color.WhiteSmoke
        Me.PanelBotones.Appearance.Options.UseBackColor = True
        Me.PanelBotones.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelBotones.Controls.Add(Me.CmdVisualizar)
        Me.PanelBotones.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelBotones.Location = New System.Drawing.Point(778, 0)
        Me.PanelBotones.Name = "PanelBotones"
        Me.PanelBotones.Size = New System.Drawing.Size(48, 425)
        Me.PanelBotones.TabIndex = 32
        Me.PanelBotones.TabStop = True
        '
        'CmdVisualizar
        '
        Me.CmdVisualizar.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.CmdVisualizar.Appearance.Options.UseFont = True
        Me.CmdVisualizar.DeshabilitaM = True
        Me.CmdVisualizar.Dock = System.Windows.Forms.DockStyle.Top
        Me.CmdVisualizar.Enabled = False
        Me.CmdVisualizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdVisualizar.Location = New System.Drawing.Point(0, 0)
        Me.CmdVisualizar.Name = "CmdVisualizar"
        Me.CmdVisualizar.Oculta = False
        Me.CmdVisualizar.P_Edicion = 1
        Me.CmdVisualizar.Size = New System.Drawing.Size(48, 54)
        Me.CmdVisualizar.TabIndex = 175
        Me.CmdVisualizar.Text = "&Visualizar"
        Me.CmdVisualizar.ToolTip = "Presione para visualizar el archivo seleccionado en la tabla"
        '
        'TblTablas
        '
        Me.TblTablas._EsConsulta = True
        Me.TblTablas._EsGrid = False
        Me.TblTablas._EsPersonaliza = False
        Me.TblTablas._EsTactil = False
        Me.TblTablas.BackColor = System.Drawing.Color.Transparent
        Me.TblTablas.CampoClave1 = Nothing
        Me.TblTablas.CampoDes = Nothing
        Me.TblTablas.Location = New System.Drawing.Point(8, 3)
        Me.TblTablas.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTablas.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTablas.Name = "TblTablas"
        Me.TblTablas.P_Edicion = 1
        Me.TblTablas.P_STT = Nothing
        Me.TblTablas.P_Tooltip = Nothing
        Me.TblTablas.PReadOnly = False
        Me.TblTablas.Size = New System.Drawing.Size(470, 20)
        Me.TblTablas.TabIndex = 0
        Me.TblTablas.Tabla = "TblTerceros"
        Me.TblTablas.titulo = "Tercero"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'RepBoton
        '
        Me.RepBoton.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        Me.RepBoton.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, True, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.RepBoton.Name = "RepBoton"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(4, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepBoton})
        Me.DgrDetalle.Size = New System.Drawing.Size(652, 320)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmGestionDocumental
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(842, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGestionDocumental"
        Me.Text = "Gestion Documental"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.PanelBotones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelBotones.ResumeLayout(False)
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Friend WithEvents TblTablas As FworkHgi.HgiComboTabla
    Friend WithEvents PanelBotones As DevExpress.XtraEditors.PanelControl
    Friend WithEvents CmdVisualizar As FworkHgi.HgiBoton
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents RepBoton As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
End Class
