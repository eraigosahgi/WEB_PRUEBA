Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmTipos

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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTipos))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha
        Me.XtraTabControl1 = New FworkHgi.HgiTab
        Me.Registro = New DevExpress.XtraTab.XtraTabPage
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.TblConceptoAux = New FworkHgi.HgiComboTabla
        Me.TblConcepto = New FworkHgi.HgiComboTabla
        Me.HgiTextDescripcion = New FworkHgi.HgiText
        Me.HgiText1 = New FworkHgi.HgiText
        Me._LAbel1_1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage
        Me.HgiGrid1 = New FworkHgi.HgiGrid
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(5, 273)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 60)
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(2, 40)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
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
        Me.Registro.Size = New System.Drawing.Size(503, 224)
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblConceptoAux)
        Me.PanelPpal.Controls.Add(Me.TblConcepto)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.Label2)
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
        Me.PanelPpal.Size = New System.Drawing.Size(503, 224)
        Me.PanelPpal.TabIndex = 0
        '
        'TblConceptoAux
        '
        Me.TblConceptoAux._EsConsulta = False
        Me.TblConceptoAux._EsGrid = False
        Me.TblConceptoAux._EsPersonaliza = False
        Me.TblConceptoAux.BackColor = System.Drawing.Color.Transparent
        Me.TblConceptoAux.CampoClave1 = Nothing
        Me.TblConceptoAux.CampoDes = Nothing
        Me.TblConceptoAux.Location = New System.Drawing.Point(5, 67)
        Me.TblConceptoAux.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConceptoAux.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConceptoAux.Name = "TblConceptoAux"
        Me.TblConceptoAux.P_Edicion = CType(1, Byte)
        Me.TblConceptoAux.PReadOnly = False
        Me.TblConceptoAux.Size = New System.Drawing.Size(303, 20)
        Me.TblConceptoAux.TabIndex = 5
        Me.TblConceptoAux.Tabla = "TblConceptosPago"
        Me.TblConceptoAux.titulo = "Concepto Aux"
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = False
        Me.TblConcepto._EsGrid = False
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(5, 46)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = CType(1, Byte)
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(303, 20)
        Me.TblConcepto.TabIndex = 4
        Me.TblConcepto.Tabla = "TblConceptosPago"
        Me.TblConcepto.titulo = "Concepto"
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(77, 25)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = CType(1, Byte)
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = False
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextDescripcion.Properties.ValidateOnEnterKey = True
        Me.HgiTextDescripcion.Size = New System.Drawing.Size(387, 20)
        Me.HgiTextDescripcion.TabIndex = 3
        Me.HgiTextDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(77, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblTipos"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 9)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 0
        Me._LAbel1_1.Text = "&Código "
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 34)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Descripción"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(503, 224)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(503, 224)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemTimeEdit1
        '
        Me.RepositoryItemTimeEdit1.AutoHeight = False
        Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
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
        'FrmTipos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(531, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmTipos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ATipos"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTextDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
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
    Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents TblConceptoAux As FworkHgi.HgiComboTabla
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
#End Region
End Class