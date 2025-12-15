<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEnvioSms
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEnvioSms))
        Me.BtnEnviar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Envio = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrEnvios = New FworkHgi.HgiGrid()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.VerToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.TblCampania = New FworkHgi.HgiComboTabla()
        Me.CmdPara = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtCuerpo = New FworkHgi.HgiMemoText()
        Me.BarManager1 = New DevExpress.XtraBars.BarManager(Me.components)
        Me.barDockControlTop = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlBottom = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlLeft = New DevExpress.XtraBars.BarDockControl()
        Me.barDockControlRight = New DevExpress.XtraBars.BarDockControl()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Envio.SuspendLayout()
        CType(Me.DgrEnvios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        CType(Me.TxtCuerpo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnEnviar
        '
        Me.BtnEnviar.Location = New System.Drawing.Point(82, 37)
        Me.BtnEnviar.Name = "BtnEnviar"
        Me.BtnEnviar.Size = New System.Drawing.Size(70, 31)
        Me.BtnEnviar.TabIndex = 0
        Me.BtnEnviar.Text = "Enviar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(642, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiTab1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 40)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(642, 513)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(3, 5)
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Envio
        Me.HgiTab1.Size = New System.Drawing.Size(639, 505)
        Me.HgiTab1.TabIndex = 12
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Envio})
        Me.HgiTab1.TabStop = False
        '
        'Envio
        '
        Me.Envio.Controls.Add(Me.DgrEnvios)
        Me.Envio.Controls.Add(Me.TblCampania)
        Me.Envio.Controls.Add(Me.BtnEnviar)
        Me.Envio.Controls.Add(Me.CmdPara)
        Me.Envio.Controls.Add(Me.TxtCuerpo)
        Me.Envio.Name = "Envio"
        Me.Envio.Size = New System.Drawing.Size(633, 477)
        Me.Envio.Text = "Envio"
        '
        'DgrEnvios
        '
        Me.DgrEnvios.Adicionar = True
        Me.DgrEnvios.AutoGuardar = True
        Me.DgrEnvios.CamposAnt = True
        Me.DgrEnvios.ContextMenuStrip = Me.ContextMenuStrip1
        Me.DgrEnvios.Defecto = True
        Me.DgrEnvios.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrEnvios.Location = New System.Drawing.Point(3, 186)
        Me.DgrEnvios.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrEnvios.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrEnvios.MuestraGrupo = False
        Me.DgrEnvios.MuestraTitulo = False
        Me.DgrEnvios.Name = "DgrEnvios"
        Me.DgrEnvios.P_Edicion = CType(1, Byte)
        Me.DgrEnvios.Size = New System.Drawing.Size(627, 270)
        Me.DgrEnvios.SoloLectura = False
        Me.DgrEnvios.SoloLecturaW = False
        Me.DgrEnvios.TabIndex = 13
        Me.DgrEnvios.TeclaMaestro = False
        Me.DgrEnvios.Titulo = Nothing
        Me.DgrEnvios.ValidaCeros = True
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.VerToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(171, 26)
        '
        'VerToolStripMenuItem
        '
        Me.VerToolStripMenuItem.Name = "VerToolStripMenuItem"
        Me.VerToolStripMenuItem.Size = New System.Drawing.Size(170, 22)
        Me.VerToolStripMenuItem.Text = "Ver traza del envio"
        '
        'TblCampania
        '
        Me.TblCampania._EsConsulta = False
        Me.TblCampania._EsGrid = False
        Me.TblCampania._EsPersonaliza = False
        Me.TblCampania._EsTactil = False
        Me.TblCampania.BackColor = System.Drawing.Color.Transparent
        Me.TblCampania.CampoClave1 = Nothing
        Me.TblCampania.CampoDes = Nothing
        Me.TblCampania.Location = New System.Drawing.Point(7, 3)
        Me.TblCampania.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblCampania.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblCampania.Name = "TblCampania"
        Me.TblCampania.P_Edicion = CType(1, Byte)
        Me.TblCampania.P_STT = Nothing
        Me.TblCampania.P_Tooltip = Nothing
        Me.TblCampania.PReadOnly = False
        Me.TblCampania.Size = New System.Drawing.Size(434, 22)
        Me.TblCampania.TabIndex = 12
        Me.TblCampania.Tabla = "TblSMSCampanias"
        Me.TblCampania.titulo = "&Campaña"
        '
        'CmdPara
        '
        Me.CmdPara.Location = New System.Drawing.Point(7, 37)
        Me.CmdPara.Name = "CmdPara"
        Me.CmdPara.Size = New System.Drawing.Size(69, 31)
        Me.CmdPara.TabIndex = 1
        Me.CmdPara.Text = "Para..."
        '
        'TxtCuerpo
        '
        Me.TxtCuerpo.Location = New System.Drawing.Point(7, 74)
        Me.TxtCuerpo.Name = "TxtCuerpo"
        Me.TxtCuerpo.P_Defecto = CType(0, Byte)
        Me.TxtCuerpo.P_HgiNavegar = Nothing
        Me.TxtCuerpo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCuerpo.Properties.LinesCount = 6
        Me.TxtCuerpo.Size = New System.Drawing.Size(244, 105)
        Me.TxtCuerpo.TabIndex = 133
        '
        'BarManager1
        '
        Me.BarManager1.DockControls.Add(Me.barDockControlTop)
        Me.BarManager1.DockControls.Add(Me.barDockControlBottom)
        Me.BarManager1.DockControls.Add(Me.barDockControlLeft)
        Me.BarManager1.DockControls.Add(Me.barDockControlRight)
        Me.BarManager1.Form = Me
        Me.BarManager1.MaxItemId = 0
        '
        'barDockControlTop
        '
        Me.barDockControlTop.CausesValidation = False
        Me.barDockControlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.barDockControlTop.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlTop.Size = New System.Drawing.Size(679, 0)
        '
        'barDockControlBottom
        '
        Me.barDockControlBottom.CausesValidation = False
        Me.barDockControlBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.barDockControlBottom.Location = New System.Drawing.Point(0, 550)
        Me.barDockControlBottom.Size = New System.Drawing.Size(679, 0)
        '
        'barDockControlLeft
        '
        Me.barDockControlLeft.CausesValidation = False
        Me.barDockControlLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.barDockControlLeft.Location = New System.Drawing.Point(0, 0)
        Me.barDockControlLeft.Size = New System.Drawing.Size(0, 550)
        '
        'barDockControlRight
        '
        Me.barDockControlRight.CausesValidation = False
        Me.barDockControlRight.Dock = System.Windows.Forms.DockStyle.Right
        Me.barDockControlRight.Location = New System.Drawing.Point(679, 0)
        Me.barDockControlRight.Size = New System.Drawing.Size(0, 550)
        '
        'FrmEnvioSms
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(679, 550)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.barDockControlLeft)
        Me.Controls.Add(Me.barDockControlRight)
        Me.Controls.Add(Me.barDockControlBottom)
        Me.Controls.Add(Me.barDockControlTop)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEnvioSms"
        Me.Text = "Envio SMS"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Envio.ResumeLayout(False)
        CType(Me.DgrEnvios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        CType(Me.TxtCuerpo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarManager1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnEnviar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents CmdPara As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Envio As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents BarManager1 As DevExpress.XtraBars.BarManager
    Friend WithEvents barDockControlTop As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlBottom As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlLeft As DevExpress.XtraBars.BarDockControl
    Friend WithEvents barDockControlRight As DevExpress.XtraBars.BarDockControl
    Friend WithEvents TblCampania As FworkHgi.HgiComboTabla
    Friend WithEvents DgrEnvios As FworkHgi.HgiGrid
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents VerToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents TxtCuerpo As FworkHgi.HgiMemoText

End Class
