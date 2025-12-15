<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEnvioCartera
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEnvioCartera))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.CmdPlano = New FworkHgi.HgiBoton()
        Me.ChkEditar = New FworkHgi.HgiCheck()
        Me.Archivo = New FworkHgi.HgiArchivo()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.ChkSoloVencido = New FworkHgi.HgiCheck()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.RgrFormato = New DevExpress.XtraEditors.RadioGroup()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.Transaccion = New FworkHgi.HgiComboTabla()
        Me.DatFechaCorte = New FworkHgi.HgiFecha()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEditar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.ChkSoloVencido.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgrFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(861, 19)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 25)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(861, 408)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.CmdGrabar)
        Me.HgiGroup2.Controls.Add(Me.DgrDetalle)
        Me.HgiGroup2.Controls.Add(Me.CmdPlano)
        Me.HgiGroup2.Controls.Add(Me.ChkEditar)
        Me.HgiGroup2.Controls.Add(Me.Archivo)
        Me.HgiGroup2.Location = New System.Drawing.Point(6, 93)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(852, 309)
        Me.HgiGroup2.TabIndex = 1
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Consulta de Cartera"
        '
        'CmdGrabar
        '
        Me.CmdGrabar.DeshabilitaM = True
        Me.CmdGrabar.Location = New System.Drawing.Point(762, 230)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(83, 29)
        Me.CmdGrabar.TabIndex = 10
        Me.CmdGrabar.Text = "Grabar"
        Me.CmdGrabar.Visible = False
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(9, 19)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(507, 122)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 0
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'CmdPlano
        '
        Me.CmdPlano.DeshabilitaM = True
        Me.CmdPlano.Location = New System.Drawing.Point(650, 230)
        Me.CmdPlano.Name = "CmdPlano"
        Me.CmdPlano.Oculta = False
        Me.CmdPlano.P_Edicion = CType(1, Byte)
        Me.CmdPlano.Size = New System.Drawing.Size(83, 29)
        Me.CmdPlano.TabIndex = 9
        Me.CmdPlano.Text = "Genera Plano"
        '
        'ChkEditar
        '
        Me.ChkEditar.Location = New System.Drawing.Point(77, 280)
        Me.ChkEditar.Name = "ChkEditar"
        Me.ChkEditar.P_Edicion = CType(1, Byte)
        Me.ChkEditar.Properties.Caption = "Editar Archivo"
        Me.ChkEditar.Size = New System.Drawing.Size(109, 19)
        Me.ChkEditar.TabIndex = 7
        '
        'Archivo
        '
        Me.Archivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.Archivo.EsCopia = False
        Me.Archivo.Location = New System.Drawing.Point(6, 258)
        Me.Archivo.Name = "Archivo"
        Me.Archivo.Size = New System.Drawing.Size(344, 21)
        Me.Archivo.TabIndex = 1
        Me.Archivo.TipoDialogo = CType(1, Byte)
        Me.Archivo.Titulo = "Archivo"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.ChkSoloVencido)
        Me.HgiGroup1.Controls.Add(Me.Label26)
        Me.HgiGroup1.Controls.Add(Me.RgrFormato)
        Me.HgiGroup1.Controls.Add(Me.CmdConsulta)
        Me.HgiGroup1.Controls.Add(Me.Transaccion)
        Me.HgiGroup1.Controls.Add(Me.DatFechaCorte)
        Me.HgiGroup1.Controls.Add(Me.TblTercero)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel7)
        Me.HgiGroup1.Location = New System.Drawing.Point(6, 3)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(852, 86)
        Me.HgiGroup1.TabIndex = 0
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Pagos a Generar"
        '
        'ChkSoloVencido
        '
        Me.ChkSoloVencido.Location = New System.Drawing.Point(552, 39)
        Me.ChkSoloVencido.Name = "ChkSoloVencido"
        Me.ChkSoloVencido.P_Edicion = CType(1, Byte)
        Me.ChkSoloVencido.Properties.AutoHeight = False
        Me.ChkSoloVencido.Properties.AutoWidth = True
        Me.ChkSoloVencido.Properties.Caption = "Solo Vencido"
        Me.ChkSoloVencido.Size = New System.Drawing.Size(83, 19)
        Me.ChkSoloVencido.TabIndex = 77
        '
        'Label26
        '
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.Label26.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label26.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label26.Location = New System.Drawing.Point(434, 7)
        Me.Label26.Name = "Label26"
        Me.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label26.Size = New System.Drawing.Size(71, 12)
        Me.Label26.TabIndex = 76
        Me.Label26.Text = "Formato"
        '
        'RgrFormato
        '
        Me.RgrFormato.EditValue = 1
        Me.RgrFormato.Location = New System.Drawing.Point(434, 20)
        Me.RgrFormato.Name = "RgrFormato"
        Me.RgrFormato.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrFormato.Properties.Appearance.Options.UseBackColor = True
        Me.RgrFormato.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "ProCredito"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "DataCredito"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "CIFIN")})
        Me.RgrFormato.Size = New System.Drawing.Size(104, 58)
        Me.RgrFormato.TabIndex = 75
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.Location = New System.Drawing.Point(763, 49)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = CType(1, Byte)
        Me.CmdConsulta.Size = New System.Drawing.Size(83, 29)
        Me.CmdConsulta.TabIndex = 12
        Me.CmdConsulta.Text = "Consultar"
        '
        'Transaccion
        '
        Me.Transaccion._EsConsulta = True
        Me.Transaccion._EsGrid = False
        Me.Transaccion._EsPersonaliza = False
        Me.Transaccion.BackColor = System.Drawing.Color.Transparent
        Me.Transaccion.CampoClave1 = Nothing
        Me.Transaccion.CampoDes = Nothing
        Me.Transaccion.Location = New System.Drawing.Point(6, 18)
        Me.Transaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Transaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Transaccion.Name = "Transaccion"
        Me.Transaccion.P_Edicion = CType(1, Byte)
        Me.Transaccion.P_STT = Nothing
        Me.Transaccion.P_Tooltip = Nothing
        Me.Transaccion.PReadOnly = False
        Me.Transaccion.Size = New System.Drawing.Size(422, 20)
        Me.Transaccion.TabIndex = 0
        Me.Transaccion.Tabla = "TblTransacciones"
        Me.Transaccion.titulo = "Transaccion"
        '
        'DatFechaCorte
        '
        Me.DatFechaCorte.EditValue = Nothing
        Me.DatFechaCorte.EnterMoveNextControl = True
        Me.DatFechaCorte.Location = New System.Drawing.Point(625, 15)
        Me.DatFechaCorte.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaCorte.Name = "DatFechaCorte"
        Me.DatFechaCorte.P_Defecto = CType(0, Byte)
        Me.DatFechaCorte.P_HgiNavegar = Nothing
        Me.DatFechaCorte.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaCorte.Properties.Appearance.Options.UseFont = True
        Me.DatFechaCorte.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaCorte.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaCorte.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaCorte.Size = New System.Drawing.Size(86, 20)
        Me.DatFechaCorte.TabIndex = 3
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = True
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(6, 41)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = CType(1, Byte)
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(421, 20)
        Me.TblTercero.TabIndex = 2
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(553, 15)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = CType(1, Byte)
        Me.HgiLabel7.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel7.TabIndex = 2
        Me.HgiLabel7.Text = "Fecha Corte"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmEnvioCartera
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(885, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmEnvioCartera"
        Me.Text = "Envio de Cartera"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEditar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.ChkSoloVencido.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgrFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaCorte.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaCorte As FworkHgi.HgiFecha
    Friend WithEvents CmdPlano As FworkHgi.HgiBoton
    Friend WithEvents ChkEditar As FworkHgi.HgiCheck
    Friend WithEvents Archivo As FworkHgi.HgiArchivo
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
    Public WithEvents Transaccion As FworkHgi.HgiComboTabla
    Public WithEvents TblTercero As FworkHgi.HgiComboTabla
    Public WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents RgrFormato As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents ChkSoloVencido As FworkHgi.HgiCheck
End Class
