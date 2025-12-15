Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmUnirEmpresas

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUnirEmpresas))
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnEliminar = New FworkHgi.HgiBoton()
        Me.DgrDestino = New FworkHgi.HgiGrid()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.BtnCargarBD = New FworkHgi.HgiBoton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.HgiRadioAut = New FworkHgi.HgiRadioGrupo()
        Me.CboBD = New FworkHgi.HgiCombo()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.CmdEnviar = New FworkHgi.HgiBoton()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.DgrDestino, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiRadioAut.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboBD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(767, 35)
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
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnEliminar)
        Me.PanelPpal.Controls.Add(Me.DgrDestino)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.BtnCargarBD)
        Me.PanelPpal.Controls.Add(Me.Label10)
        Me.PanelPpal.Controls.Add(Me.HgiRadioAut)
        Me.PanelPpal.Controls.Add(Me.CboBD)
        Me.PanelPpal.Controls.Add(Me.Label9)
        Me.PanelPpal.Controls.Add(Me.CmdEnviar)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = Dna2.Forms.Corner.None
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 48)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(767, 296)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnEliminar
        '
        Me.BtnEliminar.DeshabilitaM = True
        Me.BtnEliminar.ImageOptions.Image = CType(resources.GetObject("BtnEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnEliminar.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter
        Me.BtnEliminar.Location = New System.Drawing.Point(548, 0)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Oculta = False
        Me.BtnEliminar.P_Edicion = 1
        Me.BtnEliminar.Size = New System.Drawing.Size(78, 54)
        Me.BtnEliminar.TabIndex = 13
        Me.BtnEliminar.Text = "Eliminar"
        '
        'DgrDestino
        '
        Me.DgrDestino.Adicionar = True
        Me.DgrDestino.AutoGuardar = False
        Me.DgrDestino.CamposAnt = True
        Me.DgrDestino.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDestino.Defecto = True
        Me.DgrDestino.DesactivarEvento = False
        Me.DgrDestino.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDestino.Location = New System.Drawing.Point(393, 54)
        Me.DgrDestino.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDestino.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDestino.MuestraGrupo = False
        Me.DgrDestino.MuestraTitulo = True
        Me.DgrDestino.Name = "DgrDestino"
        Me.DgrDestino.P_Edicion = 1
        Me.DgrDestino.Size = New System.Drawing.Size(371, 222)
        Me.DgrDestino.SoloLectura = False
        Me.DgrDestino.SoloLecturaW = False
        Me.DgrDestino.TabIndex = 12
        Me.DgrDestino.TeclaMaestro = False
        Me.DgrDestino.Titulo = "Empresas Destino"
        Me.DgrDestino.ValidaCeros = True
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.DesactivarEvento = False
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(4, 54)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = True
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(383, 222)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 11
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = "Empresas Origen"
        Me.DgrDetalle.ValidaCeros = True
        '
        'BtnCargarBD
        '
        Me.BtnCargarBD.DeshabilitaM = True
        Me.BtnCargarBD.ImageOptions.Image = CType(resources.GetObject("BtnCargarBD.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnCargarBD.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter
        Me.BtnCargarBD.Location = New System.Drawing.Point(340, 0)
        Me.BtnCargarBD.Name = "BtnCargarBD"
        Me.BtnCargarBD.Oculta = False
        Me.BtnCargarBD.P_Edicion = 1
        Me.BtnCargarBD.Size = New System.Drawing.Size(94, 58)
        Me.BtnCargarBD.TabIndex = 10
        Me.BtnCargarBD.Text = "Cargar BD"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Location = New System.Drawing.Point(653, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(72, 13)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "Autenticación"
        '
        'HgiRadioAut
        '
        Me.HgiRadioAut.DeshabilitaM = True
        Me.HgiRadioAut.EditValue = 0
        Me.HgiRadioAut.Location = New System.Drawing.Point(647, 10)
        Me.HgiRadioAut.Name = "HgiRadioAut"
        Me.HgiRadioAut.P_Edicion = 1
        Me.HgiRadioAut.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiRadioAut.Properties.Appearance.Options.UseBackColor = True
        Me.HgiRadioAut.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Aut Windows"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Aut SQL")})
        Me.HgiRadioAut.Size = New System.Drawing.Size(94, 48)
        Me.HgiRadioAut.TabIndex = 9
        '
        'CboBD
        '
        Me.CboBD.EnterMoveNextControl = True
        Me.CboBD.Location = New System.Drawing.Point(75, 7)
        Me.CboBD.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboBD.Name = "CboBD"
        Me.CboBD.P_Defecto = CType(0, Byte)
        Me.CboBD.P_Edicion = 1
        Me.CboBD.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboBD.Properties.Appearance.Options.UseFont = True
        Me.CboBD.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboBD.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboBD.Size = New System.Drawing.Size(256, 20)
        Me.CboBD.TabIndex = 1
        Me.CboBD.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Location = New System.Drawing.Point(1, 10)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(60, 13)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Nombre BD"
        '
        'CmdEnviar
        '
        Me.CmdEnviar.DeshabilitaM = True
        Me.CmdEnviar.ImageOptions.Image = CType(resources.GetObject("CmdEnviar.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdEnviar.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter
        Me.CmdEnviar.Location = New System.Drawing.Point(455, 3)
        Me.CmdEnviar.Name = "CmdEnviar"
        Me.CmdEnviar.Oculta = False
        Me.CmdEnviar.P_Edicion = 1
        Me.CmdEnviar.Size = New System.Drawing.Size(78, 54)
        Me.CmdEnviar.TabIndex = 7
        Me.CmdEnviar.Text = "Enviar"
        '
        'FrmUnirEmpresas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(791, 390)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(8, 248)
        Me.Name = "FrmUnirEmpresas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "UnirEmpresas"
        Me.Text = "Unir Empresas"
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.DgrDestino, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiRadioAut.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboBD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents CmdEnviar As HgiBoton
    Friend WithEvents CboBD As HgiCombo
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents HgiRadioAut As HgiRadioGrupo
    Friend WithEvents BtnCargarBD As HgiBoton
    Friend WithEvents DgrDetalle As HgiGrid
    Friend WithEvents DgrDestino As HgiGrid
    Friend WithEvents BtnEliminar As HgiBoton
#End Region
End Class