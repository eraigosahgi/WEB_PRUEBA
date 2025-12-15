Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmResultados

#Region "Código generado por el Diseñador de Windows Forms "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmResultados))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.CboTipo = New FworkHgi.HgiComboMultiple()
        Me.Label7 = New System.Windows.Forms.Label()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        CType(Me.CboTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(12, 277)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
        Me.HgiNavegar1.TabIndex = 2
        '
        'ColorFondo3
        '
        Me.ColorFondo3.Alpha = 255
        Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo3.Parent = Nothing
        '
        'ColorFondo4
        '
        Me.ColorFondo4.Alpha = 255
        Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo4.Parent = Nothing
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(12, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(496, 229)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(467, 223)
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CboTipo)
        Me.PanelPpal.Controls.Add(Me.Label7)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(467, 223)
        Me.PanelPpal.TabIndex = 0
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(10, 32)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 2
        Me.HgiLabel2.Text = "Descripcion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(10, 10)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Codigo"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(76, 32)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(0, Byte)
        Me.TxtDescripcion.P_Edicion = CType(1, Byte)
        Me.TxtDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescripcion.P_Muestra = False
        Me.TxtDescripcion.P_Tabla = ""
        Me.TxtDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDescripcion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescripcion.Properties.ValidateOnEnterKey = True
        Me.TxtDescripcion.Size = New System.Drawing.Size(362, 20)
        Me.TxtDescripcion.TabIndex = 3
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 10)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = ""
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiText1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(66, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(467, 223)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(3, 3)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.Size = New System.Drawing.Size(319, 187)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(496, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'CboTipo
        '
        Me.CboTipo.EnterMoveNextControl = True
        Me.CboTipo.Location = New System.Drawing.Point(77, 54)
        Me.CboTipo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipo.Name = "CboTipo"
        Me.CboTipo.P_Defecto = CType(0, Byte)
        Me.CboTipo.P_Edicion = CType(1, Byte)
        Me.CboTipo.P_HgiNavegar = Nothing
        Me.CboTipo.P_OcultarColumna0 = True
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
        Me.CboTipo.Size = New System.Drawing.Size(135, 20)
        ToolTipTitleItem1.Text = "Costeo"
        ToolTipItem1.LeftIndent = 6
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CboTipo.SuperTip = SuperToolTip1
        Me.CboTipo.TabIndex = 128
        '
        'Label7
        '
        Me.Label7.BackColor = System.Drawing.Color.Transparent
        Me.Label7.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label7.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label7.Location = New System.Drawing.Point(10, 56)
        Me.Label7.Name = "Label7"
        Me.Label7.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label7.Size = New System.Drawing.Size(61, 18)
        Me.Label7.TabIndex = 127
        Me.Label7.Text = "Tipo"
        '
        'FrmResultados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmResultados"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AResultados"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        CType(Me.CboTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Friend WithEvents CboTipo As FworkHgi.HgiComboMultiple
    Public WithEvents Label7 As System.Windows.Forms.Label
#End Region
End Class