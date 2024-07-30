<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmImpMvto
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmImpMvto))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.GrExportar = New FworkHgi.HgiGroup()
        Me.TxtDocI = New FworkHgi.HgiText()
        Me.TblComprobante = New FworkHgi.HgiComboTabla()
        Me.ChkEditar = New FworkHgi.HgiCheck()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDocF = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.CmdExportar = New DevExpress.XtraEditors.SimpleButton()
        Me.RgrTipo = New FworkHgi.HgiRadioGrupo()
        Me.HgiArchivo = New FworkHgi.HgiArchivo()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GrExportar.SuspendLayout()
        CType(Me.TxtDocI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEditar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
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
        Me.PanelPpal.Controls.Add(Me.GrExportar)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 49)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 208)
        Me.PanelPpal.TabIndex = 1
        '
        'GrExportar
        '
        Me.GrExportar.Controls.Add(Me.TxtDocI)
        Me.GrExportar.Controls.Add(Me.TblComprobante)
        Me.GrExportar.Controls.Add(Me.ChkEditar)
        Me.GrExportar.Controls.Add(Me.HgiLabel1)
        Me.GrExportar.Controls.Add(Me.TxtDocF)
        Me.GrExportar.Controls.Add(Me.HgiLabel2)
        Me.GrExportar.Enabled = False
        Me.GrExportar.Location = New System.Drawing.Point(19, 47)
        Me.GrExportar.Name = "GrExportar"
        Me.GrExportar.P_Edicion = CType(1, Byte)
        Me.GrExportar.Size = New System.Drawing.Size(347, 86)
        Me.GrExportar.TabIndex = 3
        Me.GrExportar.TabStop = False
        Me.GrExportar.Text = "Datos Exportacion"
        '
        'TxtDocI
        '
        Me.TxtDocI.EditValue = "0"
        Me.TxtDocI.EnterMoveNextControl = True
        Me.TxtDocI.Location = New System.Drawing.Point(85, 39)
        Me.TxtDocI.Name = "TxtDocI"
        Me.TxtDocI.P_Defecto = CType(0, Byte)
        Me.TxtDocI.P_Edicion = CType(1, Byte)
        Me.TxtDocI.P_HgiNavegar = Nothing
        Me.TxtDocI.P_Muestra = True
        Me.TxtDocI.P_Tabla = ""
        Me.TxtDocI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDocI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDocI.Properties.Mask.EditMask = "d"
        Me.TxtDocI.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDocI.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDocI.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocI.Size = New System.Drawing.Size(67, 20)
        Me.TxtDocI.TabIndex = 2
        Me.TxtDocI.TipoDato = FworkHgi.HgiText.TipoDatos.NumSf
        '
        'TblComprobante
        '
        Me.TblComprobante._EsConsulta = True
        Me.TblComprobante._EsGrid = False
        Me.TblComprobante._EsPersonaliza = False
        Me.TblComprobante.BackColor = System.Drawing.Color.Transparent
        Me.TblComprobante.CampoClave1 = Nothing
        Me.TblComprobante.CampoDes = Nothing
        Me.TblComprobante.Location = New System.Drawing.Point(14, 16)
        Me.TblComprobante.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblComprobante.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblComprobante.Name = "TblComprobante"
        Me.TblComprobante.P_Edicion = CType(1, Byte)
        Me.TblComprobante.PReadOnly = False
        Me.TblComprobante.Size = New System.Drawing.Size(327, 20)
        Me.TblComprobante.TabIndex = 0
        Me.TblComprobante.Tabla = "TblComprobantes"
        Me.TblComprobante.titulo = "Comprobante"
        '
        'ChkEditar
        '
        Me.ChkEditar.Location = New System.Drawing.Point(159, 42)
        Me.ChkEditar.Name = "ChkEditar"
        Me.ChkEditar.P_Edicion = CType(1, Byte)
        Me.ChkEditar.Properties.AutoHeight = False
        Me.ChkEditar.Properties.AutoWidth = True
        Me.ChkEditar.Properties.Caption = "Editar"
        Me.ChkEditar.Size = New System.Drawing.Size(51, 19)
        Me.ChkEditar.TabIndex = 5
        '
        'HgiLabel1
        '
        Me.HgiLabel1.AutoSize = True
        Me.HgiLabel1.Location = New System.Drawing.Point(14, 46)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(37, 13)
        Me.HgiLabel1.TabIndex = 1
        Me.HgiLabel1.Text = "Desde"
        '
        'TxtDocF
        '
        Me.TxtDocF.EditValue = "9999999999"
        Me.TxtDocF.EnterMoveNextControl = True
        Me.TxtDocF.Location = New System.Drawing.Point(85, 61)
        Me.TxtDocF.Name = "TxtDocF"
        Me.TxtDocF.P_Defecto = CType(0, Byte)
        Me.TxtDocF.P_Edicion = CType(1, Byte)
        Me.TxtDocF.P_HgiNavegar = Nothing
        Me.TxtDocF.P_Muestra = True
        Me.TxtDocF.P_Tabla = ""
        Me.TxtDocF.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDocF.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocF.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtDocF.Properties.Mask.EditMask = "d"
        Me.TxtDocF.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtDocF.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtDocF.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtDocF.Size = New System.Drawing.Size(67, 20)
        Me.TxtDocF.TabIndex = 4
        Me.TxtDocF.TipoDato = FworkHgi.HgiText.TipoDatos.NumSf
        '
        'HgiLabel2
        '
        Me.HgiLabel2.AutoSize = True
        Me.HgiLabel2.Location = New System.Drawing.Point(14, 68)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(35, 13)
        Me.HgiLabel2.TabIndex = 3
        Me.HgiLabel2.Text = "Hasta"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.CmdExportar)
        Me.HgiGroup2.Controls.Add(Me.RgrTipo)
        Me.HgiGroup2.Controls.Add(Me.HgiArchivo)
        Me.HgiGroup2.Location = New System.Drawing.Point(10, 3)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(363, 189)
        Me.HgiGroup2.TabIndex = 2
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Importar / Exportar"
        '
        'CmdExportar
        '
        Me.CmdExportar.Location = New System.Drawing.Point(259, 158)
        Me.CmdExportar.Name = "CmdExportar"
        Me.CmdExportar.Size = New System.Drawing.Size(96, 24)
        Me.CmdExportar.TabIndex = 3
        Me.CmdExportar.Text = "Generar"
        '
        'RgrTipo
        '
        Me.RgrTipo.EditValue = 0
        Me.RgrTipo.Location = New System.Drawing.Point(9, 16)
        Me.RgrTipo.Name = "RgrTipo"
        Me.RgrTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipo.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Importar"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Exportar")})
        Me.RgrTipo.Size = New System.Drawing.Size(173, 22)
        Me.RgrTipo.TabIndex = 6
        '
        'HgiArchivo
        '
        Me.HgiArchivo.Archivos = "Archivos de texto (*.txt)|*.txt|Todos los archivos (*.*)|*.*|Separador por coma (" & _
    "*.csv)|*.csv|EDI (*.hse)|*.hse"
        Me.HgiArchivo.EsCopia = False
        Me.HgiArchivo.Location = New System.Drawing.Point(23, 136)
        Me.HgiArchivo.Name = "HgiArchivo"
        Me.HgiArchivo.Size = New System.Drawing.Size(332, 19)
        Me.HgiArchivo.TabIndex = 0
        Me.HgiArchivo.TipoDialogo = CType(0, Byte)
        Me.HgiArchivo.Titulo = "Archivo"
        '
        'FrmImpMvto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmImpMvto"
        Me.Text = "Importación / Exportacion  Contable"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.GrExportar.ResumeLayout(False)
        Me.GrExportar.PerformLayout()
        CType(Me.TxtDocI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEditar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiArchivo As FworkHgi.HgiArchivo
    Friend WithEvents CmdExportar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents TxtDocI As FworkHgi.HgiText
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TblComprobante As FworkHgi.HgiComboTabla
    Friend WithEvents TxtDocF As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents ChkEditar As FworkHgi.HgiCheck
    Friend WithEvents RgrTipo As FworkHgi.HgiRadioGrupo
    Friend WithEvents GrExportar As FworkHgi.HgiGroup
End Class
