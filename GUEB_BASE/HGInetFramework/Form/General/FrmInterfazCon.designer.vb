<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmInterfazCon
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInterfazCon))
        Me.Generar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.TxtGrupo = New FworkHgi.HgiText()
        Me.ArcArchivo = New FworkHgi.HgiArchivo()
        Me.RgrTipo = New FworkHgi.HgiRadioGrupo()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtGrupo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Generar
        '
        Me.Generar.Location = New System.Drawing.Point(354, 61)
        Me.Generar.Name = "Generar"
        Me.Generar.Size = New System.Drawing.Size(96, 24)
        Me.Generar.TabIndex = 3
        Me.Generar.Text = "Generar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 8)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Intervalo)
        Me.PanelPpal.Controls.Add(Me.HgiLabel5)
        Me.PanelPpal.Controls.Add(Me.TxtGrupo)
        Me.PanelPpal.Controls.Add(Me.ArcArchivo)
        Me.PanelPpal.Controls.Add(Me.RgrTipo)
        Me.PanelPpal.Controls.Add(Me.TblTransaccion)
        Me.PanelPpal.Controls.Add(Me.Generar)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 46)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(8, 99)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(350, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 36
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(82, 54)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = -1
        Me.HgiLabel5.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel5.TabIndex = 13
        Me.HgiLabel5.Text = "Grupo"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtGrupo
        '
        Me.TxtGrupo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtGrupo.EditValue = 1
        Me.TxtGrupo.EnterMoveNextControl = True
        Me.TxtGrupo.Location = New System.Drawing.Point(154, 57)
        Me.TxtGrupo.Name = "TxtGrupo"
        Me.TxtGrupo.P_Defecto = CType(0, Byte)
        Me.TxtGrupo.P_Edicion = -1
        Me.TxtGrupo.P_HgiNavegar = Nothing
        Me.TxtGrupo.P_Muestra = False
        Me.TxtGrupo.P_Tabla = ""
        Me.TxtGrupo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtGrupo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtGrupo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtGrupo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtGrupo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtGrupo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtGrupo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtGrupo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtGrupo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtGrupo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtGrupo.Size = New System.Drawing.Size(25, 20)
        Me.TxtGrupo.TabIndex = 14
        Me.TxtGrupo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'ArcArchivo
        '
        Me.ArcArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" &
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.ArcArchivo.Enabled = False
        Me.ArcArchivo.EsCopia = False
        Me.ArcArchivo.Location = New System.Drawing.Point(80, 35)
        Me.ArcArchivo.Name = "ArcArchivo"
        Me.ArcArchivo.Size = New System.Drawing.Size(370, 20)
        Me.ArcArchivo.TabIndex = 2
        Me.ArcArchivo.TipoDialogo = CType(1, Byte)
        Me.ArcArchivo.Titulo = "Archivo"
        '
        'RgrTipo
        '
        Me.RgrTipo.DeshabilitaM = True
        Me.RgrTipo.EditValue = CType(1, Short)
        Me.RgrTipo.Location = New System.Drawing.Point(8, 11)
        Me.RgrTipo.Name = "RgrTipo"
        Me.RgrTipo.P_Edicion = -1
        Me.RgrTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipo.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Plano"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Hgi")})
        Me.RgrTipo.Size = New System.Drawing.Size(66, 42)
        Me.RgrTipo.TabIndex = 0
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
        Me.TblTransaccion.Location = New System.Drawing.Point(80, 11)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = -1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(366, 20)
        Me.TblTransaccion.TabIndex = 1
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'FrmInterfazCon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmInterfazCon"
        Me.Text = "Interfaz Contable"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtGrupo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Generar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents RgrTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents ArcArchivo As FworkHgi.HgiArchivo
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents TxtGrupo As FworkHgi.HgiText
    Friend WithEvents Intervalo As IntervaloReporte
End Class
