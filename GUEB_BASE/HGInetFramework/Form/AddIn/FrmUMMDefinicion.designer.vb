<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUMMDefinicion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUMMDefinicion))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtVersion = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.UrlResolucion = New FworkHgi.HgiUrl()
        Me.TblCuentaFinal = New FworkHgi.HgiComboTabla()
        Me.TblCuentaInicial = New FworkHgi.HgiComboTabla()
        Me.TblConcepto = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblFormato = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtVersion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(673, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TxtVersion)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.UrlResolucion)
        Me.PanelPpal.Controls.Add(Me.TblCuentaFinal)
        Me.PanelPpal.Controls.Add(Me.TblCuentaInicial)
        Me.PanelPpal.Controls.Add(Me.TblConcepto)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.TblFormato)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 37)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(673, 426)
        Me.PanelPpal.TabIndex = 1
        '
        'TxtVersion
        '
        Me.TxtVersion.EnterMoveNextControl = True
        Me.TxtVersion.Location = New System.Drawing.Point(533, 3)
        Me.TxtVersion.Name = "TxtVersion"
        Me.TxtVersion.P_Defecto = CType(0, Byte)
        Me.TxtVersion.P_Edicion = CType(1, Byte)
        Me.TxtVersion.P_HgiNavegar = Nothing
        Me.TxtVersion.P_Muestra = False
        Me.TxtVersion.P_Tabla = ""
        Me.TxtVersion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVersion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtVersion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVersion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtVersion.Size = New System.Drawing.Size(31, 20)
        Me.TxtVersion.TabIndex = 21
        Me.TxtVersion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel2
        '
        Me.HgiLabel2.AutoSize = True
        Me.HgiLabel2.Location = New System.Drawing.Point(489, 7)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(42, 13)
        Me.HgiLabel2.TabIndex = 22
        Me.HgiLabel2.Text = "Versión"

        '
        'UrlResolucion
        '
        Me.UrlResolucion.Direccion = "http://www.dian.gov.co/dian/13Normatividad.nsf/fa3eae82f6154e4a05256f88006679fd/6" & _
    "d956c3ef93d41bc05257c3e00763a8f?OpenDocument"
        Me.UrlResolucion.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UrlResolucion.ForeColor = System.Drawing.Color.Black
        Me.UrlResolucion.Location = New System.Drawing.Point(11, 400)
        Me.UrlResolucion.Name = "UrlResolucion"
        Me.UrlResolucion.Size = New System.Drawing.Size(329, 13)
        Me.UrlResolucion.TabIndex = 16
        Me.UrlResolucion.Text = "Actualizado Segun Resolucion 000273 de Diciembre 10 de 2013"
        Me.UrlResolucion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblCuentaFinal
        '
        Me.TblCuentaFinal._EsConsulta = False
        Me.TblCuentaFinal._EsGrid = False
        Me.TblCuentaFinal._EsPersonaliza = False
        Me.TblCuentaFinal.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaFinal.CampoClave1 = Nothing
        Me.TblCuentaFinal.CampoDes = Nothing
        Me.TblCuentaFinal.Location = New System.Drawing.Point(14, 364)
        Me.TblCuentaFinal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaFinal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaFinal.Name = "TblCuentaFinal"
        Me.TblCuentaFinal.P_Edicion = CType(1, Byte)
        Me.TblCuentaFinal.PReadOnly = False
        Me.TblCuentaFinal.Size = New System.Drawing.Size(432, 20)
        Me.TblCuentaFinal.TabIndex = 15
        Me.TblCuentaFinal.Tabla = "TblPlanContable"
        Me.TblCuentaFinal.titulo = "Cuenta Final"
        '
        'TblCuentaInicial
        '
        Me.TblCuentaInicial._EsConsulta = False
        Me.TblCuentaInicial._EsGrid = False
        Me.TblCuentaInicial._EsPersonaliza = False
        Me.TblCuentaInicial.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaInicial.CampoClave1 = Nothing
        Me.TblCuentaInicial.CampoDes = Nothing
        Me.TblCuentaInicial.Location = New System.Drawing.Point(14, 343)
        Me.TblCuentaInicial.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaInicial.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaInicial.Name = "TblCuentaInicial"
        Me.TblCuentaInicial.P_Edicion = CType(1, Byte)
        Me.TblCuentaInicial.PReadOnly = False
        Me.TblCuentaInicial.Size = New System.Drawing.Size(432, 20)
        Me.TblCuentaInicial.TabIndex = 14
        Me.TblCuentaInicial.Tabla = "TblPlanContable"
        Me.TblCuentaInicial.titulo = "Cuenta Inicial"
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = False
        Me.TblConcepto._EsGrid = False
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(14, 322)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = CType(1, Byte)
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(432, 20)
        Me.TblConcepto.TabIndex = 2
        Me.TblConcepto.Tabla = "TblMMConceptos"
        Me.TblConcepto.titulo = "Concepto"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(14, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 186)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TblFormato
        '
        Me.TblFormato._EsConsulta = False
        Me.TblFormato._EsGrid = False
        Me.TblFormato._EsPersonaliza = False
        Me.TblFormato.BackColor = System.Drawing.Color.Transparent
        Me.TblFormato.CampoClave1 = Nothing
        Me.TblFormato.CampoDes = Nothing
        Me.TblFormato.Location = New System.Drawing.Point(14, 3)
        Me.TblFormato.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFormato.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFormato.Name = "TblFormato"
        Me.TblFormato.P_Edicion = CType(1, Byte)
        Me.TblFormato.PReadOnly = False
        Me.TblFormato.Size = New System.Drawing.Size(432, 20)
        Me.TblFormato.TabIndex = 0
        Me.TblFormato.Tabla = "TblMMFormatos"
        Me.TblFormato.titulo = "Formato"
        '
        'FrmUMMDefinicion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUMMDefinicion"
        Me.Text = "Definición Medios Magnéticos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtVersion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblFormato As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuentaInicial As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuentaFinal As FworkHgi.HgiComboTabla
    Friend WithEvents UrlResolucion As FworkHgi.HgiUrl
    Friend WithEvents TxtVersion As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
End Class
