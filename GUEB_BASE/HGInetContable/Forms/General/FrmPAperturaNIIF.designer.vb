<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPAperturaNIIF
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem4 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPAperturaNIIF))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdCargarMvto = New FworkHgi.HgiBoton()
        Me.CmdEliminarMvto = New FworkHgi.HgiBoton()
        Me.CmdPlanContable = New FworkHgi.HgiBoton()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtDetalle = New FworkHgi.HgiText()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtDocumento = New FworkHgi.HgiText()
        Me.TblComprobante = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtDetalle.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(715, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdCargarMvto)
        Me.PanelPpal.Controls.Add(Me.CmdEliminarMvto)
        Me.PanelPpal.Controls.Add(Me.CmdPlanContable)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.TxtDetalle)
        Me.PanelPpal.Controls.Add(Me.DatFecha)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel3)
        Me.PanelPpal.Controls.Add(Me.TxtDocumento)
        Me.PanelPpal.Controls.Add(Me.TblComprobante)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(715, 393)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdCargarMvto
        '
        Me.CmdCargarMvto.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CmdCargarMvto.DeshabilitaM = True
        Me.CmdCargarMvto.Location = New System.Drawing.Point(575, 96)
        Me.CmdCargarMvto.Name = "CmdCargarMvto"
        Me.CmdCargarMvto.Oculta = False
        Me.CmdCargarMvto.P_Edicion = CType(1, Byte)
        Me.CmdCargarMvto.Size = New System.Drawing.Size(127, 26)
        ToolTipItem1.Text = "Actualiza las cuentas NIIF del Movimiento actual con ta tabla de Equivalencias pa" & _
    "ra el año de Trabajo"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CmdCargarMvto.SuperTip = SuperToolTip1
        Me.CmdCargarMvto.TabIndex = 29
        Me.CmdCargarMvto.Text = "Cargar Mvto NIIF"
        '
        'CmdEliminarMvto
        '
        Me.CmdEliminarMvto.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CmdEliminarMvto.DeshabilitaM = True
        Me.CmdEliminarMvto.Location = New System.Drawing.Point(575, 64)
        Me.CmdEliminarMvto.Name = "CmdEliminarMvto"
        Me.CmdEliminarMvto.Oculta = False
        Me.CmdEliminarMvto.P_Edicion = CType(1, Byte)
        Me.CmdEliminarMvto.Size = New System.Drawing.Size(127, 26)
        ToolTipItem2.Text = "Pone 0 a las cuentas NIIF del año de Trabajo"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdEliminarMvto.SuperTip = SuperToolTip2
        Me.CmdEliminarMvto.TabIndex = 28
        Me.CmdEliminarMvto.Text = "Eliminar Mvto NIIF"
        '
        'CmdPlanContable
        '
        Me.CmdPlanContable.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CmdPlanContable.DeshabilitaM = True
        Me.CmdPlanContable.Location = New System.Drawing.Point(575, 5)
        Me.CmdPlanContable.Name = "CmdPlanContable"
        Me.CmdPlanContable.Oculta = False
        Me.CmdPlanContable.P_Edicion = CType(1, Byte)
        Me.CmdPlanContable.Size = New System.Drawing.Size(127, 26)
        ToolTipItem3.Text = "Duplica el Plan Contable PCGA como Plan Contable NIIF"
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.CmdPlanContable.SuperTip = SuperToolTip3
        Me.CmdPlanContable.TabIndex = 27
        Me.CmdPlanContable.Text = "Generar Plan Contable"
        '
        'CmdCargar
        '
        Me.CmdCargar.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(575, 35)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(127, 26)
        ToolTipItem4.Text = "Genera tabla de Equivalencias de Cuentas"
        SuperToolTip4.Items.Add(ToolTipItem4)
        Me.CmdCargar.SuperTip = SuperToolTip4
        Me.CmdCargar.TabIndex = 26
        Me.CmdCargar.Text = "Cargar Tabla"
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(458, 334)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = CType(1, Byte)
        Me.CmdGenerar.Size = New System.Drawing.Size(68, 26)
        Me.CmdGenerar.TabIndex = 25
        Me.CmdGenerar.Text = "Generar"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Location = New System.Drawing.Point(14, 341)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel2.TabIndex = 12
        Me.HgiLabel2.Text = "&Detalle"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDetalle
        '
        Me.TxtDetalle.EnterMoveNextControl = True
        Me.TxtDetalle.Location = New System.Drawing.Point(86, 340)
        Me.TxtDetalle.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDetalle.Name = "TxtDetalle"
        Me.TxtDetalle.P_Defecto = CType(1, Byte)
        Me.TxtDetalle.P_Edicion = CType(1, Byte)
        Me.TxtDetalle.P_HgiNavegar = Nothing
        Me.TxtDetalle.P_Muestra = True
        Me.TxtDetalle.P_Tabla = ""
        Me.TxtDetalle.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDetalle.Properties.Appearance.Options.UseFont = True
        Me.TxtDetalle.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDetalle.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDetalle.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDetalle.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDetalle.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDetalle.Size = New System.Drawing.Size(360, 20)
        Me.TxtDetalle.TabIndex = 11
        Me.TxtDetalle.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(86, 319)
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
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(88, 20)
        Me.DatFecha.TabIndex = 10
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Location = New System.Drawing.Point(14, 320)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel1.TabIndex = 9
        Me.HgiLabel1.Text = "Fecha"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Location = New System.Drawing.Point(14, 299)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel3.TabIndex = 8
        Me.HgiLabel3.Text = "&Documento"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumento
        '
        Me.TxtDocumento.EnterMoveNextControl = True
        Me.TxtDocumento.Location = New System.Drawing.Point(86, 298)
        Me.TxtDocumento.Name = "TxtDocumento"
        Me.TxtDocumento.P_Defecto = CType(0, Byte)
        Me.TxtDocumento.P_Edicion = CType(1, Byte)
        Me.TxtDocumento.P_HgiNavegar = Nothing
        Me.TxtDocumento.P_Muestra = True
        Me.TxtDocumento.P_Tabla = ""
        Me.TxtDocumento.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocumento.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocumento.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocumento.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumento.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumento.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumento.Size = New System.Drawing.Size(66, 20)
        Me.TxtDocumento.TabIndex = 7
        Me.TxtDocumento.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblComprobante
        '
        Me.TblComprobante._EsConsulta = False
        Me.TblComprobante._EsGrid = False
        Me.TblComprobante._EsPersonaliza = False
        Me.TblComprobante.BackColor = System.Drawing.Color.Transparent
        Me.TblComprobante.CampoClave1 = Nothing
        Me.TblComprobante.CampoDes = Nothing
        Me.TblComprobante.Location = New System.Drawing.Point(14, 277)
        Me.TblComprobante.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblComprobante.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblComprobante.Name = "TblComprobante"
        Me.TblComprobante.P_Edicion = CType(1, Byte)
        Me.TblComprobante.P_STT = Nothing
        Me.TblComprobante.P_Tooltip = Nothing
        Me.TblComprobante.PReadOnly = False
        Me.TblComprobante.Size = New System.Drawing.Size(432, 20)
        Me.TblComprobante.TabIndex = 2
        Me.TblComprobante.Tabla = "TblComprobantes"
        Me.TblComprobante.titulo = "Comprobante"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(9, 5)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = True
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(555, 186)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = "Tabla de Traslado"
        Me.DgrDetalle.ValidaCeros = True
        '
        'FrmPAperturaNIIF
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(722, 437)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPAperturaNIIF"
        Me.Text = "Apertura NIIF"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtDetalle.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblComprobante As FworkHgi.HgiComboTabla
    Friend WithEvents TxtDocumento As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtDetalle As FworkHgi.HgiText
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdEliminarMvto As FworkHgi.HgiBoton
    Friend WithEvents CmdPlanContable As FworkHgi.HgiBoton
    Friend WithEvents CmdCargarMvto As FworkHgi.HgiBoton
End Class
