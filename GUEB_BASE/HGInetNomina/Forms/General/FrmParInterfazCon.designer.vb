<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmParInterfazCon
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmParInterfazCon))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.RgDestino = New FworkHgi.HgiRadioGrupo
        Me.TblCuenta = New FworkHgi.HgiComboTabla
        Me.TblConcepto = New FworkHgi.HgiComboTabla
        Me.RgTipoInterfaz1 = New FworkHgi.HgiRadioGrupo
        Me.DgrParInterfaz = New FworkHgi.HgiGrid
        Me.ReposCartera = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.RgDestino.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgTipoInterfaz1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrParInterfaz, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ReposCartera, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 4)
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
        Me.PanelPpal.Controls.Add(Me.RgDestino)
        Me.PanelPpal.Controls.Add(Me.TblCuenta)
        Me.PanelPpal.Controls.Add(Me.TblConcepto)
        Me.PanelPpal.Controls.Add(Me.RgTipoInterfaz1)
        Me.PanelPpal.Controls.Add(Me.DgrParInterfaz)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 39)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(826, 425)
        Me.PanelPpal.TabIndex = 0
        '
        'RgDestino
        '
        Me.RgDestino.EditValue = 1
        Me.RgDestino.Location = New System.Drawing.Point(13, 7)
        Me.RgDestino.Name = "RgDestino"
        Me.RgDestino.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgDestino.Properties.Appearance.Options.UseBackColor = True
        Me.RgDestino.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
        Me.RgDestino.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Contabilidad"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Tesoreria")})
        Me.RgDestino.Size = New System.Drawing.Size(108, 42)
        Me.RgDestino.TabIndex = 90
        '
        'TblCuenta
        '
        Me.TblCuenta._EsConsulta = True
        Me.TblCuenta._EsGrid = True
        Me.TblCuenta._EsPersonaliza = False
        Me.TblCuenta.BackColor = System.Drawing.Color.Transparent
        Me.TblCuenta.CampoClave1 = Nothing
        Me.TblCuenta.CampoDes = Nothing
        Me.TblCuenta.Location = New System.Drawing.Point(13, 373)
        Me.TblCuenta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuenta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuenta.Name = "TblCuenta"
        Me.TblCuenta.P_Edicion = CType(1, Byte)
        Me.TblCuenta.PReadOnly = False
        Me.TblCuenta.Size = New System.Drawing.Size(333, 20)
        Me.TblCuenta.TabIndex = 89
        Me.TblCuenta.Tabla = "TblPlanContable"
        Me.TblCuenta.titulo = "Cuenta"
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = True
        Me.TblConcepto._EsGrid = True
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(13, 351)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = CType(1, Byte)
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(333, 20)
        Me.TblConcepto.TabIndex = 88
        Me.TblConcepto.Tabla = "TblConceptosNom"
        Me.TblConcepto.titulo = "Concepto"
        '
        'RgTipoInterfaz1
        '
        Me.RgTipoInterfaz1.EditValue = 1
        Me.RgTipoInterfaz1.Location = New System.Drawing.Point(127, 7)
        Me.RgTipoInterfaz1.Name = "RgTipoInterfaz1"
        Me.RgTipoInterfaz1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgTipoInterfaz1.Properties.Appearance.Options.UseBackColor = True
        Me.RgTipoInterfaz1.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Conceptos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Pagos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Seguridad Social")})
        Me.RgTipoInterfaz1.Size = New System.Drawing.Size(108, 56)
        Me.RgTipoInterfaz1.TabIndex = 87
        '
        'DgrParInterfaz
        '
        Me.DgrParInterfaz.CamposAnt = True
        Me.DgrParInterfaz.Defecto = True
        Me.DgrParInterfaz.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrParInterfaz.Location = New System.Drawing.Point(13, 69)
        Me.DgrParInterfaz.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrParInterfaz.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrParInterfaz.MuestraGrupo = False
        Me.DgrParInterfaz.MuestraTitulo = False
        Me.DgrParInterfaz.Name = "DgrParInterfaz"
        Me.DgrParInterfaz.P_Edicion = CType(1, Byte)
        Me.DgrParInterfaz.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.ReposCartera})
        Me.DgrParInterfaz.Size = New System.Drawing.Size(179, 71)
        Me.DgrParInterfaz.SoloLectura = False
        Me.DgrParInterfaz.SoloLecturaW = False
        Me.DgrParInterfaz.TabIndex = 86
        Me.DgrParInterfaz.TeclaMaestro = False
        Me.DgrParInterfaz.Titulo = Nothing
        Me.DgrParInterfaz.ValidaCeros = True
        '
        'ReposCartera
        '
        Me.ReposCartera.AutoHeight = False
        Me.ReposCartera.Name = "ReposCartera"
        Me.ReposCartera.ValueChecked = "1"
        Me.ReposCartera.ValueGrayed = "*"
        Me.ReposCartera.ValueUnchecked = "0"
        '
        'FrmParInterfazCon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(840, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmParInterfazCon"
        Me.Text = "Parametros de la Interfaz Contable"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.RgDestino.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgTipoInterfaz1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrParInterfaz, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ReposCartera, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents RgTipoInterfaz1 As FworkHgi.HgiRadioGrupo
    Friend WithEvents DgrParInterfaz As FworkHgi.HgiGrid
    Friend WithEvents ReposCartera As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuenta As FworkHgi.HgiComboTabla
    Friend WithEvents RgDestino As FworkHgi.HgiRadioGrupo
End Class
