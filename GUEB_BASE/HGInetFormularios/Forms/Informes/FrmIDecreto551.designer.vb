<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIDecreto551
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIDecreto551))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnExportar = New FworkHgi.HgiBoton()
        Me.TblLinea = New FworkHgi.HgiComboTabla()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.TblTransaciones = New FworkHgi.HgiComboTabla()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(4, 5)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(680, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnExportar)
        Me.PanelPpal.Controls.Add(Me.TblLinea)
        Me.PanelPpal.Controls.Add(Me.Intervalo)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.CmdConsulta)
        Me.PanelPpal.Controls.Add(Me.TblTransaciones)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 43)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(680, 436)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnExportar
        '
        Me.BtnExportar.DeshabilitaM = True
        Me.BtnExportar.Enabled = False
        Me.BtnExportar.Location = New System.Drawing.Point(452, 27)
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Oculta = False
        Me.BtnExportar.P_Edicion = 1
        Me.BtnExportar.Size = New System.Drawing.Size(68, 20)
        Me.BtnExportar.TabIndex = 43
        Me.BtnExportar.Text = "Exportar"
        '
        'TblLinea
        '
        Me.TblLinea._EsConsulta = True
        Me.TblLinea._EsGrid = False
        Me.TblLinea._EsPersonaliza = False
        Me.TblLinea._EsTactil = False
        Me.TblLinea.BackColor = System.Drawing.Color.Transparent
        Me.TblLinea.CampoClave1 = Nothing
        Me.TblLinea.CampoDes = Nothing
        Me.TblLinea.Location = New System.Drawing.Point(14, 27)
        Me.TblLinea.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLinea.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLinea.Name = "TblLinea"
        Me.TblLinea.P_Edicion = 1
        Me.TblLinea.P_STT = Nothing
        Me.TblLinea.P_Tooltip = Nothing
        Me.TblLinea.PReadOnly = False
        Me.TblLinea.Size = New System.Drawing.Size(432, 20)
        Me.TblLinea.TabIndex = 42
        Me.TblLinea.Tabla = "TblLineas"
        Me.TblLinea.titulo = "Linea"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(14, 344)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 41
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(14, 53)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 285)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 38
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.Location = New System.Drawing.Point(452, 3)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = 1
        Me.CmdConsulta.Size = New System.Drawing.Size(53, 20)
        Me.CmdConsulta.TabIndex = 33
        Me.CmdConsulta.Text = "Cargar"
        '
        'TblTransaciones
        '
        Me.TblTransaciones._EsConsulta = True
        Me.TblTransaciones._EsGrid = False
        Me.TblTransaciones._EsPersonaliza = False
        Me.TblTransaciones._EsTactil = False
        Me.TblTransaciones.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaciones.CampoClave1 = Nothing
        Me.TblTransaciones.CampoDes = Nothing
        Me.TblTransaciones.Location = New System.Drawing.Point(14, 3)
        Me.TblTransaciones.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaciones.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaciones.Name = "TblTransaciones"
        Me.TblTransaciones.P_Edicion = 1
        Me.TblTransaciones.P_STT = Nothing
        Me.TblTransaciones.P_Tooltip = Nothing
        Me.TblTransaciones.PReadOnly = False
        Me.TblTransaciones.Size = New System.Drawing.Size(432, 20)
        Me.TblTransaciones.TabIndex = 0
        Me.TblTransaciones.Tabla = "TblTransacciones"
        Me.TblTransaciones.titulo = "Transacion"
        '
        'FrmIDecreto551
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(724, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmIDecreto551"
        Me.Text = "Decreto 551"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblTransaciones As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents CmdValidar As FworkHgi.HgiBoton
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents CmdParticipacion As FworkHgi.HgiBoton
    Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Friend WithEvents TblLinea As FworkHgi.HgiComboTabla
    Friend WithEvents BtnExportar As FworkHgi.HgiBoton
End Class
