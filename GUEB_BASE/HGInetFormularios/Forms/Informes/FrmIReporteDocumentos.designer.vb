<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmIReporteDocumentos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIReporteDocumentos))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnExportar = New FworkHgi.HgiBoton()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.TblProductos = New FworkHgi.HgiComboTabla()
        Me.TblBodegas = New FworkHgi.HgiComboTabla()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.TblCiudades = New FworkHgi.HgiComboTabla()
        Me.TblTerceros = New FworkHgi.HgiComboTabla()
        Me.TblGrupos = New FworkHgi.HgiComboTabla()
        Me.TblLineas = New FworkHgi.HgiComboTabla()
        Me.TblVendedores = New FworkHgi.HgiComboTabla()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(972, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnExportar)
        Me.PanelPpal.Controls.Add(Me.CmdConsulta)
        Me.PanelPpal.Controls.Add(Me.TblProductos)
        Me.PanelPpal.Controls.Add(Me.TblBodegas)
        Me.PanelPpal.Controls.Add(Me.TblTransaccion)
        Me.PanelPpal.Controls.Add(Me.TblCiudades)
        Me.PanelPpal.Controls.Add(Me.TblTerceros)
        Me.PanelPpal.Controls.Add(Me.TblGrupos)
        Me.PanelPpal.Controls.Add(Me.TblLineas)
        Me.PanelPpal.Controls.Add(Me.TblVendedores)
        Me.PanelPpal.Controls.Add(Me.Intervalo)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 43)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(972, 436)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnExportar
        '
        Me.BtnExportar.DeshabilitaM = True
        Me.BtnExportar.Enabled = False
        Me.BtnExportar.ImageOptions.Image = CType(resources.GetObject("BtnExportar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnExportar.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter
        Me.BtnExportar.Location = New System.Drawing.Point(865, 61)
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Oculta = False
        Me.BtnExportar.P_Edicion = 1
        Me.BtnExportar.Size = New System.Drawing.Size(83, 51)
        Me.BtnExportar.TabIndex = 10
        Me.BtnExportar.Text = "Exportar"
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.ImageOptions.Image = CType(resources.GetObject("CmdConsulta.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdConsulta.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter
        Me.CmdConsulta.Location = New System.Drawing.Point(865, 3)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = 1
        Me.CmdConsulta.Size = New System.Drawing.Size(83, 65)
        Me.CmdConsulta.TabIndex = 9
        Me.CmdConsulta.Text = "Cargar"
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
        Me.TblProductos.Location = New System.Drawing.Point(341, 70)
        Me.TblProductos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProductos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProductos.Name = "TblProductos"
        Me.TblProductos.P_Edicion = 1
        Me.TblProductos.P_STT = Nothing
        Me.TblProductos.P_Tooltip = Nothing
        Me.TblProductos.PReadOnly = False
        Me.TblProductos.Size = New System.Drawing.Size(334, 20)
        Me.TblProductos.TabIndex = 7
        Me.TblProductos.Tabla = "TblProductos"
        Me.TblProductos.titulo = "Producto"
        '
        'TblBodegas
        '
        Me.TblBodegas._EsConsulta = True
        Me.TblBodegas._EsGrid = False
        Me.TblBodegas._EsPersonaliza = False
        Me.TblBodegas._EsTactil = False
        Me.TblBodegas.BackColor = System.Drawing.Color.Transparent
        Me.TblBodegas.CampoClave1 = Nothing
        Me.TblBodegas.CampoDes = Nothing
        Me.TblBodegas.Location = New System.Drawing.Point(341, 3)
        Me.TblBodegas.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodegas.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodegas.Name = "TblBodegas"
        Me.TblBodegas.P_Edicion = 1
        Me.TblBodegas.P_STT = Nothing
        Me.TblBodegas.P_Tooltip = Nothing
        Me.TblBodegas.PReadOnly = False
        Me.TblBodegas.Size = New System.Drawing.Size(334, 20)
        Me.TblBodegas.TabIndex = 4
        Me.TblBodegas.Tabla = "TblBodegas"
        Me.TblBodegas.titulo = "Bodega"
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = True
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(3, 3)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(332, 20)
        Me.TblTransaccion.TabIndex = 0
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'TblCiudades
        '
        Me.TblCiudades._EsConsulta = True
        Me.TblCiudades._EsGrid = False
        Me.TblCiudades._EsPersonaliza = False
        Me.TblCiudades._EsTactil = False
        Me.TblCiudades.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudades.CampoClave1 = Nothing
        Me.TblCiudades.CampoDes = Nothing
        Me.TblCiudades.Location = New System.Drawing.Point(3, 72)
        Me.TblCiudades.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudades.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudades.Name = "TblCiudades"
        Me.TblCiudades.P_Edicion = 1
        Me.TblCiudades.P_STT = Nothing
        Me.TblCiudades.P_Tooltip = Nothing
        Me.TblCiudades.PReadOnly = False
        Me.TblCiudades.Size = New System.Drawing.Size(332, 20)
        Me.TblCiudades.TabIndex = 3
        Me.TblCiudades.Tabla = "TblCiudades"
        Me.TblCiudades.titulo = "Ciudad"
        '
        'TblTerceros
        '
        Me.TblTerceros._EsConsulta = True
        Me.TblTerceros._EsGrid = False
        Me.TblTerceros._EsPersonaliza = False
        Me.TblTerceros._EsTactil = False
        Me.TblTerceros.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceros.CampoClave1 = Nothing
        Me.TblTerceros.CampoDes = Nothing
        Me.TblTerceros.Location = New System.Drawing.Point(3, 26)
        Me.TblTerceros.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerceros.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerceros.Name = "TblTerceros"
        Me.TblTerceros.P_Edicion = 1
        Me.TblTerceros.P_STT = Nothing
        Me.TblTerceros.P_Tooltip = Nothing
        Me.TblTerceros.PReadOnly = False
        Me.TblTerceros.Size = New System.Drawing.Size(332, 20)
        Me.TblTerceros.TabIndex = 1
        Me.TblTerceros.Tabla = "TblTerceros"
        Me.TblTerceros.titulo = "Terceros"
        '
        'TblGrupos
        '
        Me.TblGrupos._EsConsulta = True
        Me.TblGrupos._EsGrid = False
        Me.TblGrupos._EsPersonaliza = False
        Me.TblGrupos._EsTactil = False
        Me.TblGrupos.BackColor = System.Drawing.Color.Transparent
        Me.TblGrupos.CampoClave1 = Nothing
        Me.TblGrupos.CampoDes = Nothing
        Me.TblGrupos.Location = New System.Drawing.Point(341, 26)
        Me.TblGrupos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblGrupos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblGrupos.Name = "TblGrupos"
        Me.TblGrupos.P_Edicion = 1
        Me.TblGrupos.P_STT = Nothing
        Me.TblGrupos.P_Tooltip = Nothing
        Me.TblGrupos.PReadOnly = False
        Me.TblGrupos.Size = New System.Drawing.Size(334, 20)
        Me.TblGrupos.TabIndex = 5
        Me.TblGrupos.Tabla = "TblGrupos"
        Me.TblGrupos.titulo = "Grupos"
        '
        'TblLineas
        '
        Me.TblLineas._EsConsulta = True
        Me.TblLineas._EsGrid = False
        Me.TblLineas._EsPersonaliza = False
        Me.TblLineas._EsTactil = False
        Me.TblLineas.BackColor = System.Drawing.Color.Transparent
        Me.TblLineas.CampoClave1 = Nothing
        Me.TblLineas.CampoDes = Nothing
        Me.TblLineas.Location = New System.Drawing.Point(341, 48)
        Me.TblLineas.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLineas.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLineas.Name = "TblLineas"
        Me.TblLineas.P_Edicion = 1
        Me.TblLineas.P_STT = Nothing
        Me.TblLineas.P_Tooltip = Nothing
        Me.TblLineas.PReadOnly = False
        Me.TblLineas.Size = New System.Drawing.Size(334, 20)
        Me.TblLineas.TabIndex = 6
        Me.TblLineas.Tabla = "TblLineas"
        Me.TblLineas.titulo = "Lineas"
        '
        'TblVendedores
        '
        Me.TblVendedores._EsConsulta = True
        Me.TblVendedores._EsGrid = False
        Me.TblVendedores._EsPersonaliza = False
        Me.TblVendedores._EsTactil = False
        Me.TblVendedores.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedores.CampoClave1 = Nothing
        Me.TblVendedores.CampoDes = Nothing
        Me.TblVendedores.Location = New System.Drawing.Point(3, 48)
        Me.TblVendedores.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVendedores.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVendedores.Name = "TblVendedores"
        Me.TblVendedores.P_Edicion = 1
        Me.TblVendedores.P_STT = Nothing
        Me.TblVendedores.P_Tooltip = Nothing
        Me.TblVendedores.PReadOnly = False
        Me.TblVendedores.Size = New System.Drawing.Size(332, 20)
        Me.TblVendedores.TabIndex = 2
        Me.TblVendedores.Tabla = "TblVendedores"
        Me.TblVendedores.titulo = "Vendedor"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(681, 3)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 8
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.DesactivarEvento = False
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(0, 116)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(959, 285)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 11
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmIReporteDocumentos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1000, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmIReporteDocumentos"
        Me.Text = "Reporte Documentos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents CmdValidar As FworkHgi.HgiBoton
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents CmdParticipacion As FworkHgi.HgiBoton
    Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Friend WithEvents TblProductos As FworkHgi.HgiComboTabla
    Friend WithEvents TblBodegas As FworkHgi.HgiComboTabla
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents TblCiudades As FworkHgi.HgiComboTabla
    Friend WithEvents TblTerceros As FworkHgi.HgiComboTabla
    Friend WithEvents TblGrupos As FworkHgi.HgiComboTabla
    Friend WithEvents TblLineas As FworkHgi.HgiComboTabla
    Friend WithEvents TblVendedores As FworkHgi.HgiComboTabla
    Friend WithEvents BtnExportar As FworkHgi.HgiBoton
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
End Class
