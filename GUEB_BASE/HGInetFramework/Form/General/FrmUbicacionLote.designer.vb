<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmUbicacionLote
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
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUbicacionLote))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Panel = New FworkHgi.HgiTab()
        Me.Lote = New DevExpress.XtraTab.XtraTabPage()
        Me.BtnPausar = New FworkHgi.HgiBoton()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.TblUbicaciones = New FworkHgi.HgiComboTabla()
        Me.TblLotes = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblProductos = New FworkHgi.HgiComboTabla()
        Me.Dato = New DevExpress.XtraTab.XtraTabPage()
        Me.CboDato = New FworkHgi.HgiCombo()
        Me.HgiLabel16 = New FworkHgi.HgiLabel()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.LblDato1 = New FworkHgi.HgiLabel()
        Me.Dato1 = New FworkHgi.HgiText()
        Me.CboProductos = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel.SuspendLayout()
        Me.Lote.SuspendLayout()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Dato.SuspendLayout()
        CType(Me.CboDato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Dato1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(521, 36)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Panel)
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
        Me.PanelPpal.Size = New System.Drawing.Size(524, 401)
        Me.PanelPpal.TabIndex = 29
        '
        'Panel
        '
        Me.Panel.Location = New System.Drawing.Point(8, 7)
        Me.Panel.LookAndFeel.SkinName = "Black"
        Me.Panel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Panel.Name = "Panel"
        Me.Panel.SelectedTabPage = Me.Lote
        Me.Panel.Size = New System.Drawing.Size(501, 380)
        Me.Panel.TabIndex = 0
        Me.Panel.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Lote, Me.Dato})
        Me.Panel.TabStop = False
        '
        'Lote
        '
        Me.Lote.Controls.Add(Me.BtnPausar)
        Me.Lote.Controls.Add(Me.TblBodega)
        Me.Lote.Controls.Add(Me.TblUbicaciones)
        Me.Lote.Controls.Add(Me.TblLotes)
        Me.Lote.Controls.Add(Me.DgrDetalle)
        Me.Lote.Controls.Add(Me.TblProductos)
        Me.Lote.Name = "Lote"
        Me.Lote.Size = New System.Drawing.Size(495, 352)
        Me.Lote.Tag = -1
        Me.Lote.Text = "Lote"
        '
        'BtnPausar
        '
        Me.BtnPausar.DeshabilitaM = True
        Me.BtnPausar.Location = New System.Drawing.Point(386, 8)
        Me.BtnPausar.Name = "BtnPausar"
        Me.BtnPausar.Oculta = False
        Me.BtnPausar.P_Edicion = 1
        Me.BtnPausar.Size = New System.Drawing.Size(92, 22)
        ToolTipTitleItem1.Text = "Producto"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Actualiza el Dato1 del producto"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.BtnPausar.SuperTip = SuperToolTip1
        Me.BtnPausar.TabIndex = 88
        Me.BtnPausar.Text = "Pausar"
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega._EsTactil = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(24, 8)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = 1
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(356, 22)
        Me.TblBodega.TabIndex = 0
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "&Bodega"
        '
        'TblUbicaciones
        '
        Me.TblUbicaciones._EsConsulta = False
        Me.TblUbicaciones._EsGrid = False
        Me.TblUbicaciones._EsPersonaliza = False
        Me.TblUbicaciones._EsTactil = False
        Me.TblUbicaciones.BackColor = System.Drawing.Color.Transparent
        Me.TblUbicaciones.CampoClave1 = Nothing
        Me.TblUbicaciones.CampoDes = Nothing
        Me.TblUbicaciones.Location = New System.Drawing.Point(24, 33)
        Me.TblUbicaciones.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUbicaciones.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUbicaciones.Name = "TblUbicaciones"
        Me.TblUbicaciones.P_Edicion = 1
        Me.TblUbicaciones.P_STT = Nothing
        Me.TblUbicaciones.P_Tooltip = Nothing
        Me.TblUbicaciones.PReadOnly = False
        Me.TblUbicaciones.Size = New System.Drawing.Size(356, 20)
        Me.TblUbicaciones.TabIndex = 1
        Me.TblUbicaciones.Tabla = "TblUbicaciones"
        Me.TblUbicaciones.titulo = "Ubicacion"
        '
        'TblLotes
        '
        Me.TblLotes._EsConsulta = False
        Me.TblLotes._EsGrid = False
        Me.TblLotes._EsPersonaliza = False
        Me.TblLotes._EsTactil = False
        Me.TblLotes.BackColor = System.Drawing.Color.Transparent
        Me.TblLotes.CampoClave1 = Nothing
        Me.TblLotes.CampoDes = Nothing
        Me.TblLotes.Location = New System.Drawing.Point(24, 80)
        Me.TblLotes.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblLotes.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblLotes.Name = "TblLotes"
        Me.TblLotes.P_Edicion = 1
        Me.TblLotes.P_STT = Nothing
        Me.TblLotes.P_Tooltip = Nothing
        Me.TblLotes.PReadOnly = False
        Me.TblLotes.Size = New System.Drawing.Size(356, 20)
        Me.TblLotes.TabIndex = 3
        Me.TblLotes.Tabla = "QryLotes"
        Me.TblLotes.titulo = "Lote"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(24, 111)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(356, 222)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 4
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TblProductos
        '
        Me.TblProductos._EsConsulta = False
        Me.TblProductos._EsGrid = False
        Me.TblProductos._EsPersonaliza = False
        Me.TblProductos._EsTactil = False
        Me.TblProductos.BackColor = System.Drawing.Color.Transparent
        Me.TblProductos.CampoClave1 = Nothing
        Me.TblProductos.CampoDes = Nothing
        Me.TblProductos.Location = New System.Drawing.Point(24, 56)
        Me.TblProductos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProductos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProductos.Name = "TblProductos"
        Me.TblProductos.P_Edicion = 1
        Me.TblProductos.P_STT = Nothing
        Me.TblProductos.P_Tooltip = Nothing
        Me.TblProductos.PReadOnly = False
        Me.TblProductos.Size = New System.Drawing.Size(356, 20)
        Me.TblProductos.TabIndex = 2
        Me.TblProductos.Tabla = "TblProductos"
        Me.TblProductos.titulo = "Producto"
        '
        'Dato
        '
        Me.Dato.Controls.Add(Me.CboDato)
        Me.Dato.Controls.Add(Me.HgiLabel16)
        Me.Dato.Controls.Add(Me.CmdCargar)
        Me.Dato.Controls.Add(Me.LblDato1)
        Me.Dato.Controls.Add(Me.Dato1)
        Me.Dato.Controls.Add(Me.CboProductos)
        Me.Dato.Name = "Dato"
        Me.Dato.PageEnabled = False
        Me.Dato.Size = New System.Drawing.Size(495, 352)
        Me.Dato.Tag = "2"
        Me.Dato.Text = "Dato"
        '
        'CboDato
        '
        Me.CboDato.EnterMoveNextControl = True
        Me.CboDato.Location = New System.Drawing.Point(88, 14)
        Me.CboDato.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboDato.Name = "CboDato"
        Me.CboDato.P_Defecto = CType(0, Byte)
        Me.CboDato.P_Edicion = 1
        Me.CboDato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboDato.Properties.Appearance.Options.UseFont = True
        Me.CboDato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboDato.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboDato.Properties.Items.AddRange(New Object() {"Parametro1", "Costo", "Ninguno"})
        Me.CboDato.Size = New System.Drawing.Size(123, 20)
        Me.CboDato.TabIndex = 89
        Me.CboDato.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'HgiLabel16
        '
        Me.HgiLabel16.Location = New System.Drawing.Point(15, 17)
        Me.HgiLabel16.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel16.Name = "HgiLabel16"
        Me.HgiLabel16.P_Defecto = CType(0, Byte)
        Me.HgiLabel16.P_Edicion = 1
        Me.HgiLabel16.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel16.TabIndex = 88
        Me.HgiLabel16.Text = "Dato"
        Me.HgiLabel16.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(320, 86)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = 1
        Me.CmdCargar.Size = New System.Drawing.Size(66, 20)
        ToolTipTitleItem2.Text = "Producto"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Actualiza el Dato1 del producto"
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdCargar.SuperTip = SuperToolTip2
        Me.CmdCargar.TabIndex = 87
        Me.CmdCargar.Text = "Actualizar"
        '
        'LblDato1
        '
        Me.LblDato1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDato1.Appearance.Options.UseFont = True
        Me.LblDato1.Location = New System.Drawing.Point(15, 62)
        Me.LblDato1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblDato1.Name = "LblDato1"
        Me.LblDato1.P_Defecto = CType(0, Byte)
        Me.LblDato1.P_Edicion = 1
        Me.LblDato1.Size = New System.Drawing.Size(32, 20)
        Me.LblDato1.TabIndex = 44
        Me.LblDato1.Text = "Dato 1"
        Me.LblDato1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Dato1
        '
        Me.Dato1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Dato1.EnterMoveNextControl = True
        Me.Dato1.Location = New System.Drawing.Point(88, 62)
        Me.Dato1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Dato1.Name = "Dato1"
        Me.Dato1.P_Defecto = CType(0, Byte)
        Me.Dato1.P_Edicion = 1
        Me.Dato1.P_HgiNavegar = Nothing
        Me.Dato1.P_Muestra = False
        Me.Dato1.P_Tabla = ""
        Me.Dato1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Dato1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Dato1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Dato1.Properties.Appearance.Options.UseBackColor = True
        Me.Dato1.Properties.Appearance.Options.UseFont = True
        Me.Dato1.Properties.Appearance.Options.UseForeColor = True
        Me.Dato1.Properties.Appearance.Options.UseTextOptions = True
        Me.Dato1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Dato1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Dato1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Dato1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Dato1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Dato1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Dato1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Dato1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Dato1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Dato1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Dato1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Dato1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Dato1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Dato1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Dato1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Dato1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Dato1.Size = New System.Drawing.Size(226, 20)
        Me.Dato1.TabIndex = 45
        Me.Dato1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CboProductos
        '
        Me.CboProductos._EsConsulta = False
        Me.CboProductos._EsGrid = False
        Me.CboProductos._EsPersonaliza = False
        Me.CboProductos._EsTactil = False
        Me.CboProductos.BackColor = System.Drawing.Color.Transparent
        Me.CboProductos.CampoClave1 = Nothing
        Me.CboProductos.CampoDes = Nothing
        Me.CboProductos.Location = New System.Drawing.Point(15, 38)
        Me.CboProductos.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboProductos.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboProductos.Name = "CboProductos"
        Me.CboProductos.P_Edicion = 1
        Me.CboProductos.P_STT = Nothing
        Me.CboProductos.P_Tooltip = Nothing
        Me.CboProductos.PReadOnly = False
        Me.CboProductos.Size = New System.Drawing.Size(356, 20)
        Me.CboProductos.TabIndex = 2
        Me.CboProductos.Tabla = "TblProductos"
        Me.CboProductos.titulo = "Producto"
        '
        'FrmUbicacionLote
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(538, 476)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmUbicacionLote"
        Me.Text = "Cambio de Dato"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel.ResumeLayout(False)
        Me.Lote.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Dato.ResumeLayout(False)
        Me.Dato.PerformLayout()
        CType(Me.CboDato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Dato1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents TblUbicaciones As FworkHgi.HgiComboTabla
	Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
	Friend WithEvents TblLotes As FworkHgi.HgiComboTabla
	Friend WithEvents TblProductos As FworkHgi.HgiComboTabla
	Friend WithEvents Panel As FworkHgi.HgiTab
	Friend WithEvents Lote As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents Dato As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents CboProductos As FworkHgi.HgiComboTabla
	Friend WithEvents LblDato1 As FworkHgi.HgiLabel
	Friend WithEvents Dato1 As FworkHgi.HgiText
	Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents TblBodega As HgiComboTabla
    Friend WithEvents BtnPausar As HgiBoton
    Friend WithEvents HgiLabel16 As HgiLabel
    Friend WithEvents CboDato As HgiCombo
End Class
