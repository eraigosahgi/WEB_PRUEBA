<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCambioTurno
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioTurno))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.CmdCrearDocumento = New FworkHgi.HgiBoton()
        Me.CmdEstadoCaja = New FworkHgi.HgiBoton()
        Me.CmdRecaudo = New FworkHgi.HgiBoton()
        Me.CmdCerrarCaja = New FworkHgi.HgiBoton()
        Me.CmdAbrir = New FworkHgi.HgiBoton()
        Me.CmdActualizaVendedor = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.TblVendedor = New FworkHgi.HgiComboTabla()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TblTurno = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(658, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtDocumento)
        Me.PanelPpal.Controls.Add(Me.TblTransaccion)
        Me.PanelPpal.Controls.Add(Me.CmdCrearDocumento)
        Me.PanelPpal.Controls.Add(Me.CmdEstadoCaja)
        Me.PanelPpal.Controls.Add(Me.CmdRecaudo)
        Me.PanelPpal.Controls.Add(Me.CmdCerrarCaja)
        Me.PanelPpal.Controls.Add(Me.CmdAbrir)
        Me.PanelPpal.Controls.Add(Me.CmdActualizaVendedor)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.TblVendedor)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.DatFecha)
        Me.PanelPpal.Controls.Add(Me.TblTurno)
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
        Me.PanelPpal.Size = New System.Drawing.Size(658, 450)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(347, 73)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel1.TabIndex = 13
        Me.HgiLabel1.Text = "Documento"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumento
        '
        Me.TxtDocumento.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(407, 73)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = CType(1, Byte)
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = True
        Me.TxtDocumento.P_Tabla = ""
        Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Size = New System.Drawing.Size(65, 20)
        Me.TxtDocumento.TabIndex = 14
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(7, 70)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = CType(1, Byte)
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(334, 22)
        Me.TblTransaccion.TabIndex = 12
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "&Transacción"
        '
        'CmdCrearDocumento
        '
        Me.CmdCrearDocumento.DeshabilitaM = True
        Me.CmdCrearDocumento.Location = New System.Drawing.Point(545, 34)
        Me.CmdCrearDocumento.Name = "CmdCrearDocumento"
        Me.CmdCrearDocumento.Oculta = False
        Me.CmdCrearDocumento.P_Edicion = CType(1, Byte)
        Me.CmdCrearDocumento.Size = New System.Drawing.Size(95, 25)
        Me.CmdCrearDocumento.TabIndex = 11
        Me.CmdCrearDocumento.Text = "Crear Documento"
        '
        'CmdEstadoCaja
        '
        Me.CmdEstadoCaja.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CmdEstadoCaja.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdEstadoCaja.Appearance.Options.UseFont = True
        Me.CmdEstadoCaja.Appearance.Options.UseImage = True
        Me.CmdEstadoCaja.Appearance.Options.UseTextOptions = True
        Me.CmdEstadoCaja.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CmdEstadoCaja.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.CmdEstadoCaja.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.CmdEstadoCaja.DeshabilitaM = True
        Me.CmdEstadoCaja.ImageIndex = 8
        Me.CmdEstadoCaja.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEstadoCaja.Location = New System.Drawing.Point(124, 388)
        Me.CmdEstadoCaja.Name = "CmdEstadoCaja"
        Me.CmdEstadoCaja.Oculta = False
        Me.CmdEstadoCaja.P_Edicion = CType(1, Byte)
        Me.CmdEstadoCaja.Size = New System.Drawing.Size(117, 49)
        Me.CmdEstadoCaja.TabIndex = 9
        Me.CmdEstadoCaja.Text = "&EstadoCaja"
        '
        'CmdRecaudo
        '
        Me.CmdRecaudo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CmdRecaudo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdRecaudo.Appearance.Options.UseFont = True
        Me.CmdRecaudo.Appearance.Options.UseImage = True
        Me.CmdRecaudo.Appearance.Options.UseTextOptions = True
        Me.CmdRecaudo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CmdRecaudo.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.CmdRecaudo.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.CmdRecaudo.DeshabilitaM = True
        Me.CmdRecaudo.ImageIndex = 8
        Me.CmdRecaudo.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdRecaudo.Location = New System.Drawing.Point(7, 388)
        Me.CmdRecaudo.Name = "CmdRecaudo"
        Me.CmdRecaudo.Oculta = False
        Me.CmdRecaudo.P_Edicion = CType(1, Byte)
        Me.CmdRecaudo.Size = New System.Drawing.Size(117, 49)
        Me.CmdRecaudo.TabIndex = 8
        Me.CmdRecaudo.Text = "&Recaudo"
        '
        'CmdCerrarCaja
        '
        Me.CmdCerrarCaja.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.CmdCerrarCaja.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmdCerrarCaja.Appearance.Options.UseFont = True
        Me.CmdCerrarCaja.Appearance.Options.UseImage = True
        Me.CmdCerrarCaja.Appearance.Options.UseTextOptions = True
        Me.CmdCerrarCaja.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.CmdCerrarCaja.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.CmdCerrarCaja.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.CmdCerrarCaja.DeshabilitaM = True
        Me.CmdCerrarCaja.ImageIndex = 7
        Me.CmdCerrarCaja.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCerrarCaja.Location = New System.Drawing.Point(241, 388)
        Me.CmdCerrarCaja.Name = "CmdCerrarCaja"
        Me.CmdCerrarCaja.Oculta = False
        Me.CmdCerrarCaja.P_Edicion = CType(1, Byte)
        Me.CmdCerrarCaja.Size = New System.Drawing.Size(117, 49)
        Me.CmdCerrarCaja.TabIndex = 10
        Me.CmdCerrarCaja.Text = "&Cerrar Caja"
        '
        'CmdAbrir
        '
        Me.CmdAbrir.DeshabilitaM = True
        Me.CmdAbrir.Location = New System.Drawing.Point(563, 70)
        Me.CmdAbrir.Name = "CmdAbrir"
        Me.CmdAbrir.Oculta = False
        Me.CmdAbrir.P_Edicion = CType(1, Byte)
        Me.CmdAbrir.Size = New System.Drawing.Size(62, 25)
        Me.CmdAbrir.TabIndex = 6
        Me.CmdAbrir.Text = "Abrir"
        Me.CmdAbrir.Visible = False
        '
        'CmdActualizaVendedor
        '
        Me.CmdActualizaVendedor.DeshabilitaM = True
        Me.CmdActualizaVendedor.Location = New System.Drawing.Point(340, 49)
        Me.CmdActualizaVendedor.Name = "CmdActualizaVendedor"
        Me.CmdActualizaVendedor.Oculta = False
        Me.CmdActualizaVendedor.P_Edicion = CType(1, Byte)
        Me.CmdActualizaVendedor.Size = New System.Drawing.Size(71, 20)
        Me.CmdActualizaVendedor.TabIndex = 4
        Me.CmdActualizaVendedor.Text = "Actualizar"
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(545, 3)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(95, 25)
        Me.CmdCargar.TabIndex = 5
        Me.CmdCargar.Text = "Cargar"
        '
        'TblVendedor
        '
        Me.TblVendedor._EsConsulta = False
        Me.TblVendedor._EsGrid = False
        Me.TblVendedor._EsPersonaliza = False
        Me.TblVendedor._EsTactil = False
        Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedor.CampoClave1 = Nothing
        Me.TblVendedor.CampoDes = Nothing
        Me.TblVendedor.Location = New System.Drawing.Point(8, 48)
        Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblVendedor.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblVendedor.Name = "TblVendedor"
        Me.TblVendedor.P_Edicion = CType(1, Byte)
        Me.TblVendedor.P_STT = Nothing
        Me.TblVendedor.P_Tooltip = Nothing
        Me.TblVendedor.PReadOnly = False
        Me.TblVendedor.Size = New System.Drawing.Size(334, 22)
        Me.TblVendedor.TabIndex = 3
        Me.TblVendedor.Tabla = "TblVendedores"
        Me.TblVendedor.titulo = "&Vendedor"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Location = New System.Drawing.Point(8, 4)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 0
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(80, 6)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(75, 20)
        Me.DatFecha.TabIndex = 1
        '
        'TblTurno
        '
        Me.TblTurno._EsConsulta = False
        Me.TblTurno._EsGrid = False
        Me.TblTurno._EsPersonaliza = True
        Me.TblTurno._EsTactil = False
        Me.TblTurno.BackColor = System.Drawing.Color.Transparent
        Me.TblTurno.CampoClave1 = Nothing
        Me.TblTurno.CampoDes = Nothing
        Me.TblTurno.Location = New System.Drawing.Point(8, 27)
        Me.TblTurno.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTurno.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTurno.Name = "TblTurno"
        Me.TblTurno.P_Edicion = CType(1, Byte)
        Me.TblTurno.P_STT = Nothing
        Me.TblTurno.P_Tooltip = Nothing
        Me.TblTurno.PReadOnly = False
        Me.TblTurno.Size = New System.Drawing.Size(409, 22)
        Me.TblTurno.TabIndex = 2
        Me.TblTurno.Tabla = "TblTurnos"
        Me.TblTurno.titulo = "&Turno"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(4, 101)
        Me.DgrDetalle.LookAndFeel.SkinName = "Black"
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(652, 277)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 7
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmCambioTurno
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(663, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCambioTurno"
        Me.Text = "Admon Turno"
        Me.TopMost = True
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblTurno As FworkHgi.HgiComboTabla
    Friend WithEvents TblVendedor As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdActualizaVendedor As FworkHgi.HgiBoton
    Friend WithEvents CmdAbrir As FworkHgi.HgiBoton
    Friend WithEvents CmdCerrarCaja As FworkHgi.HgiBoton
    Friend WithEvents CmdRecaudo As FworkHgi.HgiBoton
    Friend WithEvents CmdEstadoCaja As FworkHgi.HgiBoton
    Friend WithEvents CmdCrearDocumento As FworkHgi.HgiBoton
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
End Class
