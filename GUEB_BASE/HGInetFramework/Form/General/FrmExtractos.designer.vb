<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmExtractos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmExtractos))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdGrabar = New FworkHgi.HgiBoton()
        Me.HgiArchivo1 = New FworkHgi.HgiArchivo()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.Decimales = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.CboFormato = New FworkHgi.HgiCombo()
        Me.Banco = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Decimales.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(190, 397)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(96, 24)
        Me.BtnAceptar.TabIndex = 15
        Me.BtnAceptar.Text = "Importar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdGrabar)
        Me.PanelPpal.Controls.Add(Me.HgiArchivo1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.Decimales)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.CboFormato)
        Me.PanelPpal.Controls.Add(Me.Banco)
        Me.PanelPpal.Controls.Add(Me.BtnAceptar)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 451)
        Me.PanelPpal.TabIndex = 29
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Location = New System.Drawing.Point(455, 367)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Oculta = False
        Me.CmdGrabar.P_Edicion = CType(1, Byte)
        Me.CmdGrabar.Size = New System.Drawing.Size(84, 28)
        Me.CmdGrabar.TabIndex = 45
        Me.CmdGrabar.Text = "Guardar"
        Me.CmdGrabar.Visible = False
        '
        'HgiArchivo1
        '
        Me.HgiArchivo1.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.HgiArchivo1.EsCopia = False
        Me.HgiArchivo1.Location = New System.Drawing.Point(6, 375)
        Me.HgiArchivo1.Name = "HgiArchivo1"
        Me.HgiArchivo1.Size = New System.Drawing.Size(280, 20)
        Me.HgiArchivo1.TabIndex = 38
        Me.HgiArchivo1.TipoDialogo = CType(0, Byte)
        Me.HgiArchivo1.Titulo = "Archivo"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 419)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(47, 20)
        Me.HgiLabel3.TabIndex = 37
        Me.HgiLabel3.Text = "Decimales"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Decimales
        '
        Me.Decimales.EditValue = "0"
        Me.Decimales.EnterMoveNextControl = True
        Me.Decimales.Location = New System.Drawing.Point(79, 419)
        Me.Decimales.Name = "Decimales"
        Me.Decimales.P_Defecto = CType(0, Byte)
        Me.Decimales.P_Edicion = CType(1, Byte)
        Me.Decimales.P_HgiNavegar = Nothing
        Me.Decimales.P_Muestra = False
        Me.Decimales.P_Tabla = ""
        Me.Decimales.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Decimales.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Decimales.Properties.Appearance.Options.UseBackColor = True
        Me.Decimales.Properties.Appearance.Options.UseForeColor = True
        Me.Decimales.Properties.Appearance.Options.UseTextOptions = True
        Me.Decimales.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.Decimales.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Decimales.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Decimales.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Decimales.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Decimales.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Decimales.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Decimales.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Decimales.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Decimales.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Decimales.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.Decimales.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Decimales.Properties.Mask.EditMask = "n"
        Me.Decimales.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.Decimales.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.Decimales.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Decimales.Size = New System.Drawing.Size(16, 20)
        Me.Decimales.TabIndex = 36
        Me.Decimales.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 397)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(32, 20)
        Me.HgiLabel1.TabIndex = 34
        Me.HgiLabel1.Text = "Origen"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 277)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'CboFormato
        '
        Me.CboFormato.EnterMoveNextControl = True
        Me.CboFormato.Location = New System.Drawing.Point(79, 397)
        Me.CboFormato.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboFormato.Name = "CboFormato"
        Me.CboFormato.P_Defecto = CType(0, Byte)
        Me.CboFormato.P_Edicion = CType(1, Byte)
        Me.CboFormato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboFormato.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboFormato.Properties.Appearance.Options.UseFont = True
        Me.CboFormato.Properties.Appearance.Options.UseForeColor = True
        Me.CboFormato.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboFormato.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboFormato.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboFormato.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboFormato.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboFormato.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboFormato.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboFormato.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboFormato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboFormato.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboFormato.Size = New System.Drawing.Size(101, 20)
        Me.CboFormato.TabIndex = 31
        Me.CboFormato.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Banco
        '
        Me.Banco._EsConsulta = False
        Me.Banco._EsGrid = False
        Me.Banco._EsPersonaliza = False
        Me.Banco.BackColor = System.Drawing.Color.Transparent
        Me.Banco.CampoClave1 = Nothing
        Me.Banco.CampoDes = Nothing
        Me.Banco.Location = New System.Drawing.Point(3, 3)
        Me.Banco.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Banco.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Banco.Name = "Banco"
        Me.Banco.P_Edicion = CType(1, Byte)
        Me.Banco.P_STT = Nothing
        Me.Banco.P_Tooltip = Nothing
        Me.Banco.PReadOnly = False
        Me.Banco.Size = New System.Drawing.Size(432, 20)
        Me.Banco.TabIndex = 0
        Me.Banco.Tabla = "TblBancos"
        Me.Banco.titulo = "Banco"
        '
        'FrmExtractos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(576, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmExtractos"
        Me.Text = "Extractos bancarios"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.Decimales.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Banco As FworkHgi.HgiComboTabla
    Friend WithEvents CboFormato As FworkHgi.HgiCombo
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents Decimales As FworkHgi.HgiText
    Friend WithEvents HgiArchivo1 As FworkHgi.HgiArchivo
    Friend WithEvents CmdGrabar As FworkHgi.HgiBoton
End Class
