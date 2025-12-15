<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCaso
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCaso))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CboEnvio = New FworkHgi.HgiComboMultiple()
        Me.CboTipo = New FworkHgi.HgiComboMultiple()
        Me.LblDP = New FworkHgi.HgiLabel()
        Me.LblTelefono = New DevExpress.XtraEditors.LabelControl()
        Me.MemObservacion = New FworkHgi.HgiMemoText()
        Me.TipoEvento = New FworkHgi.HgiComboTabla()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtSolicito1 = New FworkHgi.HgiText()
        Me.LblUsuario = New FworkHgi.HgiLabel()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.Referencia = New FworkHgi.HgiComboTabla()
        Me.Tercero = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MemObservacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSolicito1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(284, 135)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(52, 24)
        Me.BtnAceptar.TabIndex = 7
        Me.BtnAceptar.Text = "Grabar"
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
        Me.PanelTitulo.Size = New System.Drawing.Size(615, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.CboEnvio)
        Me.PanelPpal.Controls.Add(Me.CboTipo)
        Me.PanelPpal.Controls.Add(Me.LblDP)
        Me.PanelPpal.Controls.Add(Me.LblTelefono)
        Me.PanelPpal.Controls.Add(Me.MemObservacion)
        Me.PanelPpal.Controls.Add(Me.TipoEvento)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtSolicito1)
        Me.PanelPpal.Controls.Add(Me.LblUsuario)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.Referencia)
        Me.PanelPpal.Controls.Add(Me.BtnAceptar)
        Me.PanelPpal.Controls.Add(Me.Tercero)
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
        Me.PanelPpal.Location = New System.Drawing.Point(4, 44)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(615, 400)
        Me.PanelPpal.TabIndex = 29
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(11, 137)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel2.TabIndex = 13
        Me.HgiLabel2.Text = "Envió Email"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboEnvio
        '
        Me.CboEnvio.EnterMoveNextControl = True
        Me.CboEnvio.Location = New System.Drawing.Point(86, 134)
        Me.CboEnvio.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboEnvio.Name = "CboEnvio"
        Me.CboEnvio.P_Defecto = CType(0, Byte)
        Me.CboEnvio.P_Edicion = CType(1, Byte)
        Me.CboEnvio.P_HgiNavegar = Nothing
        Me.CboEnvio.P_OcultarColumna0 = False
        Me.CboEnvio.P_OcultarColumna2 = True
        Me.CboEnvio.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboEnvio.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboEnvio.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboEnvio.Properties.Appearance.Options.UseBackColor = True
        Me.CboEnvio.Properties.Appearance.Options.UseFont = True
        Me.CboEnvio.Properties.Appearance.Options.UseForeColor = True
        Me.CboEnvio.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboEnvio.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboEnvio.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboEnvio.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboEnvio.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboEnvio.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboEnvio.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboEnvio.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboEnvio.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboEnvio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboEnvio.Properties.DropDownRows = 3
        Me.CboEnvio.Size = New System.Drawing.Size(192, 20)
        Me.CboEnvio.TabIndex = 12
        Me.CboEnvio.TabStop = False
        '
        'CboTipo
        '
        Me.CboTipo.EnterMoveNextControl = True
        Me.CboTipo.Location = New System.Drawing.Point(229, 68)
        Me.CboTipo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipo.Name = "CboTipo"
        Me.CboTipo.P_Defecto = CType(0, Byte)
        Me.CboTipo.P_Edicion = CType(1, Byte)
        Me.CboTipo.P_HgiNavegar = Nothing
        Me.CboTipo.P_OcultarColumna0 = False
        Me.CboTipo.P_OcultarColumna2 = True
        Me.CboTipo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipo.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipo.Properties.Appearance.Options.UseFont = True
        Me.CboTipo.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipo.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboTipo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipo.Properties.DropDownRows = 3
        Me.CboTipo.Size = New System.Drawing.Size(192, 20)
        Me.CboTipo.TabIndex = 5
        Me.CboTipo.TabStop = False
        '
        'LblDP
        '
        Me.LblDP.Location = New System.Drawing.Point(428, 138)
        Me.LblDP.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblDP.Name = "LblDP"
        Me.LblDP.P_Defecto = CType(0, Byte)
        Me.LblDP.P_Edicion = CType(1, Byte)
        Me.LblDP.Size = New System.Drawing.Size(13, 20)
        Me.LblDP.TabIndex = 11
        Me.LblDP.Text = "DP"
        Me.LblDP.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblDP.Visible = False
        '
        'LblTelefono
        '
        Me.LblTelefono.AllowDrop = True
        Me.LblTelefono.Location = New System.Drawing.Point(428, 9)
        Me.LblTelefono.Name = "LblTelefono"
        Me.LblTelefono.Size = New System.Drawing.Size(42, 13)
        Me.LblTelefono.TabIndex = 10
        Me.LblTelefono.Text = "Telefono"
        '
        'MemObservacion
        '
        Me.MemObservacion.Location = New System.Drawing.Point(86, 90)
        Me.MemObservacion.Name = "MemObservacion"
        Me.MemObservacion.P_Defecto = CType(0, Byte)
        Me.MemObservacion.P_HgiNavegar = Nothing
        Me.MemObservacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.MemObservacion.Properties.LinesCount = 6
        Me.MemObservacion.Size = New System.Drawing.Size(335, 42)
        Me.MemObservacion.TabIndex = 6
        '
        'TipoEvento
        '
        Me.TipoEvento._EsConsulta = False
        Me.TipoEvento._EsGrid = False
        Me.TipoEvento._EsPersonaliza = False
        Me.TipoEvento.BackColor = System.Drawing.Color.Transparent
        Me.TipoEvento.CampoClave1 = Nothing
        Me.TipoEvento.CampoDes = Nothing
        Me.TipoEvento.Location = New System.Drawing.Point(14, 46)
        Me.TipoEvento.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TipoEvento.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TipoEvento.Name = "TipoEvento"
        Me.TipoEvento.P_Edicion = CType(1, Byte)
        Me.TipoEvento.P_STT = Nothing
        Me.TipoEvento.P_Tooltip = Nothing
        Me.TipoEvento.PReadOnly = False
        Me.TipoEvento.Size = New System.Drawing.Size(408, 20)
        Me.TipoEvento.TabIndex = 2
        Me.TipoEvento.Tabla = "TblTiposEvento"
        Me.TipoEvento.titulo = "Tipo"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(11, 90)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(60, 20)
        Me.HgiLabel1.TabIndex = 5
        Me.HgiLabel1.Text = "Observacion"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtSolicito1
        '
        Me.TxtSolicito1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSolicito1.EnterMoveNextControl = True
        Me.TxtSolicito1.Location = New System.Drawing.Point(86, 68)
        Me.TxtSolicito1.Name = "TxtSolicito1"
        Me.TxtSolicito1.P_Defecto = CType(0, Byte)
        Me.TxtSolicito1.P_Edicion = CType(1, Byte)
        Me.TxtSolicito1.P_HgiNavegar = Nothing
        Me.TxtSolicito1.P_Muestra = True
        Me.TxtSolicito1.P_Tabla = ""
        Me.TxtSolicito1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtSolicito1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtSolicito1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSolicito1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSolicito1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSolicito1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSolicito1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSolicito1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSolicito1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSolicito1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSolicito1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtSolicito1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtSolicito1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSolicito1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSolicito1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSolicito1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSolicito1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSolicito1.Size = New System.Drawing.Size(137, 20)
        Me.TxtSolicito1.TabIndex = 4
        Me.TxtSolicito1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblUsuario
        '
        Me.LblUsuario.Location = New System.Drawing.Point(11, 68)
        Me.LblUsuario.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblUsuario.Name = "LblUsuario"
        Me.LblUsuario.P_Defecto = CType(0, Byte)
        Me.LblUsuario.P_Edicion = CType(1, Byte)
        Me.LblUsuario.Size = New System.Drawing.Size(33, 20)
        Me.LblUsuario.TabIndex = 3
        Me.LblUsuario.Text = "Solicito"
        Me.LblUsuario.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(17, 168)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(405, 63)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 8
        Me.DgrDetalle.TeclaMaestro = True
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'Referencia
        '
        Me.Referencia._EsConsulta = False
        Me.Referencia._EsGrid = False
        Me.Referencia._EsPersonaliza = False
        Me.Referencia.BackColor = System.Drawing.Color.Transparent
        Me.Referencia.CampoClave1 = Nothing
        Me.Referencia.CampoDes = Nothing
        Me.Referencia.Location = New System.Drawing.Point(14, 24)
        Me.Referencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Referencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Referencia.Name = "Referencia"
        Me.Referencia.P_Edicion = CType(1, Byte)
        Me.Referencia.P_STT = Nothing
        Me.Referencia.P_Tooltip = Nothing
        Me.Referencia.PReadOnly = False
        Me.Referencia.Size = New System.Drawing.Size(408, 20)
        Me.Referencia.TabIndex = 1
        Me.Referencia.Tabla = "TblReferencias"
        Me.Referencia.titulo = "Referencia"
        '
        'Tercero
        '
        Me.Tercero._EsConsulta = True
        Me.Tercero._EsGrid = False
        Me.Tercero._EsPersonaliza = False
        Me.Tercero.BackColor = System.Drawing.Color.Transparent
        Me.Tercero.CampoClave1 = Nothing
        Me.Tercero.CampoDes = Nothing
        Me.Tercero.Location = New System.Drawing.Point(14, 2)
        Me.Tercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Tercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.P_Edicion = CType(1, Byte)
        Me.Tercero.P_STT = Nothing
        Me.Tercero.P_Tooltip = Nothing
        Me.Tercero.PReadOnly = False
        Me.Tercero.Size = New System.Drawing.Size(408, 20)
        Me.Tercero.TabIndex = 0
        Me.Tercero.Tabla = "TblTerceros"
        Me.Tercero.titulo = "Tercero"
        '
        'FrmCaso
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(626, 465)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCaso"
        Me.Text = "Casos de Servicio"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.CboEnvio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MemObservacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSolicito1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Referencia As FworkHgi.HgiComboTabla
    Friend WithEvents Tercero As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtSolicito1 As FworkHgi.HgiText
    Friend WithEvents LblUsuario As FworkHgi.HgiLabel
    Friend WithEvents TipoEvento As FworkHgi.HgiComboTabla
    Friend WithEvents MemObservacion As FworkHgi.HgiMemoText
    Friend WithEvents LblTelefono As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LblDP As FworkHgi.HgiLabel
    Friend WithEvents CboTipo As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboEnvio As FworkHgi.HgiComboMultiple
End Class
