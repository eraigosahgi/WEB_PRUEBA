<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmActivar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActivar))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.Panel = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.TxtDocumentoF = New FworkHgi.HgiText()
        Me.TblComprobantes = New FworkHgi.HgiComboTabla()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDocumentoI = New FworkHgi.HgiText()
        Me.Formatos = New DevExpress.XtraTab.XtraTabPage()
        Me.TblFormato = New FworkHgi.HgiComboTabla()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel.SuspendLayout()
        Me.General.SuspendLayout()
        CType(Me.TxtDocumentoF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Formatos.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(505, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'Panel
        '
        Me.Panel.Location = New System.Drawing.Point(3, 14)
        Me.Panel.LookAndFeel.SkinName = "Black"
        Me.Panel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Panel.Name = "Panel"
        Me.Panel.SelectedTabPage = Me.General
        Me.Panel.Size = New System.Drawing.Size(498, 157)
        Me.Panel.TabIndex = 8
        Me.Panel.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.Formatos})
        Me.Panel.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.TxtDocumentoF)
        Me.General.Controls.Add(Me.TblComprobantes)
        Me.General.Controls.Add(Me.HgiLabel2)
        Me.General.Controls.Add(Me.HgiLabel1)
        Me.General.Controls.Add(Me.TxtDocumentoI)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(493, 131)
        Me.General.Text = "Documentos"
        '
        'TxtDocumentoF
        '
        Me.TxtDocumentoF.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumentoF.EnterMoveNextControl = True
        Me.TxtDocumentoF.Location = New System.Drawing.Point(78, 55)
        Me.TxtDocumentoF.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocumentoF.Name = "TxtDocumentoF"
        Me.TxtDocumentoF.P_Defecto = CType(1, Byte)
        Me.TxtDocumentoF.P_Edicion = CType(1, Byte)
        Me.TxtDocumentoF.P_HgiNavegar = Nothing
        Me.TxtDocumentoF.P_Muestra = True
        Me.TxtDocumentoF.P_Tabla = ""
        Me.TxtDocumentoF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocumentoF.Properties.Appearance.Options.UseFont = True
        Me.TxtDocumentoF.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumentoF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoF.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumentoF.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumentoF.Size = New System.Drawing.Size(69, 20)
        Me.TxtDocumentoF.TabIndex = 5
        Me.TxtDocumentoF.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblComprobantes
        '
        Me.TblComprobantes._EsConsulta = False
        Me.TblComprobantes._EsGrid = False
        Me.TblComprobantes._EsPersonaliza = False
        Me.TblComprobantes._EsTactil = False
        Me.TblComprobantes.BackColor = System.Drawing.Color.Transparent
        Me.TblComprobantes.CampoClave1 = Nothing
        Me.TblComprobantes.CampoDes = Nothing
        Me.TblComprobantes.Location = New System.Drawing.Point(6, 11)
        Me.TblComprobantes.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblComprobantes.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblComprobantes.Name = "TblComprobantes"
        Me.TblComprobantes.P_Edicion = CType(1, Byte)
        Me.TblComprobantes.P_STT = Nothing
        Me.TblComprobantes.P_Tooltip = Nothing
        Me.TblComprobantes.PReadOnly = False
        Me.TblComprobantes.Size = New System.Drawing.Size(479, 20)
        Me.TblComprobantes.TabIndex = 1
        Me.TblComprobantes.Tabla = "TblComprobantes"
        Me.TblComprobantes.titulo = "Comprobante"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 61)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(67, 13)
        Me.HgiLabel2.TabIndex = 4
        Me.HgiLabel2.Text = "Documento F."
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 39)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(65, 13)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Documento I."
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumentoI
        '
        Me.TxtDocumentoI.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumentoI.EnterMoveNextControl = True
        Me.TxtDocumentoI.Location = New System.Drawing.Point(78, 33)
        Me.TxtDocumentoI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocumentoI.Name = "TxtDocumentoI"
        Me.TxtDocumentoI.P_Defecto = CType(1, Byte)
        Me.TxtDocumentoI.P_Edicion = CType(1, Byte)
        Me.TxtDocumentoI.P_HgiNavegar = Nothing
        Me.TxtDocumentoI.P_Muestra = True
        Me.TxtDocumentoI.P_Tabla = ""
        Me.TxtDocumentoI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocumentoI.Properties.Appearance.Options.UseFont = True
        Me.TxtDocumentoI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumentoI.Size = New System.Drawing.Size(69, 20)
        Me.TxtDocumentoI.TabIndex = 3
        Me.TxtDocumentoI.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Formatos
        '
        Me.Formatos.Controls.Add(Me.TblFormato)
        Me.Formatos.Name = "Formatos"
        Me.Formatos.PageEnabled = False
        Me.Formatos.Size = New System.Drawing.Size(493, 131)
        Me.Formatos.Tag = "2"
        Me.Formatos.Text = "Formatos"
        '
        'TblFormato
        '
        Me.TblFormato._EsConsulta = False
        Me.TblFormato._EsGrid = False
        Me.TblFormato._EsPersonaliza = False
        Me.TblFormato._EsTactil = False
        Me.TblFormato.BackColor = System.Drawing.Color.Transparent
        Me.TblFormato.CampoClave1 = Nothing
        Me.TblFormato.CampoDes = Nothing
        Me.TblFormato.Location = New System.Drawing.Point(12, 16)
        Me.TblFormato.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblFormato.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblFormato.Name = "TblFormato"
        Me.TblFormato.P_Edicion = CType(1, Byte)
        Me.TblFormato.P_STT = Nothing
        Me.TblFormato.P_Tooltip = Nothing
        Me.TblFormato.PReadOnly = False
        Me.TblFormato.Size = New System.Drawing.Size(432, 20)
        Me.TblFormato.TabIndex = 9
        Me.TblFormato.Tabla = "TblMMFormatos"
        Me.TblFormato.titulo = "Formato"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(394, 173)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
        Me.BtnAceptar.TabIndex = 8
        Me.BtnAceptar.Text = "Aceptar"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Panel)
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 44)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(517, 211)
        Me.PanelPpal.TabIndex = 9
        '
        'FrmActivar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(527, 270)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmActivar"
        Me.Text = "Activar"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        CType(Me.TxtDocumentoF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Formatos.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Panel As HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TxtDocumentoF As HgiText
    Friend WithEvents TblComprobantes As HgiComboTabla
    Friend WithEvents HgiLabel2 As HgiLabel
    Friend WithEvents HgiLabel1 As HgiLabel
    Friend WithEvents TxtDocumentoI As HgiText
    Friend WithEvents Formatos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TblFormato As HgiComboTabla
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
End Class
