Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmCambioEmpleadoCia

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioEmpleadoCia))
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnCargarBD = New FworkHgi.HgiBoton()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.HgiRadioAut = New FworkHgi.HgiRadioGrupo()
        Me.CboBD = New FworkHgi.HgiCombo()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ChkEnviarMaestros = New DevExpress.XtraEditors.CheckEdit()
        Me.TblEmpleados = New FworkHgi.HgiComboTabla()
        Me.CmdEnviar = New FworkHgi.HgiBoton()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiRadioAut.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboBD.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEnviarMaestros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnCargarBD)
        Me.PanelPpal.Controls.Add(Me.Label10)
        Me.PanelPpal.Controls.Add(Me.HgiRadioAut)
        Me.PanelPpal.Controls.Add(Me.CboBD)
        Me.PanelPpal.Controls.Add(Me.Label9)
        Me.PanelPpal.Controls.Add(Me.ChkEnviarMaestros)
        Me.PanelPpal.Controls.Add(Me.TblEmpleados)
        Me.PanelPpal.Controls.Add(Me.CmdEnviar)
        Me.PanelPpal.Controls.Add(Me.TblSubCCosto)
        Me.PanelPpal.Controls.Add(Me.TblCCosto)
        Me.PanelPpal.Controls.Add(Me.TblSucursal)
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
        Me.PanelPpal.Size = New System.Drawing.Size(551, 262)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnCargarBD
        '
        Me.BtnCargarBD.DeshabilitaM = True
        Me.BtnCargarBD.Location = New System.Drawing.Point(340, 5)
        Me.BtnCargarBD.Name = "BtnCargarBD"
        Me.BtnCargarBD.Oculta = False
        Me.BtnCargarBD.P_Edicion = 1
        Me.BtnCargarBD.Size = New System.Drawing.Size(108, 25)
        Me.BtnCargarBD.TabIndex = 10
        Me.BtnCargarBD.Text = "Cargar BD"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Location = New System.Drawing.Point(337, 37)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(72, 13)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "Autenticación"
        '
        'HgiRadioAut
        '
        Me.HgiRadioAut.DeshabilitaM = True
        Me.HgiRadioAut.EditValue = 0
        Me.HgiRadioAut.Location = New System.Drawing.Point(419, 29)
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
        'ChkEnviarMaestros
        '
        Me.ChkEnviarMaestros.Location = New System.Drawing.Point(3, 124)
        Me.ChkEnviarMaestros.Name = "ChkEnviarMaestros"
        Me.ChkEnviarMaestros.Properties.Caption = "Enviar Maestros"
        Me.ChkEnviarMaestros.Size = New System.Drawing.Size(195, 19)
        Me.ChkEnviarMaestros.TabIndex = 6
        Me.ChkEnviarMaestros.ToolTip = "Crea los maestros asociados  al empleado en la compañia de destino."
        '
        'TblEmpleados
        '
        Me.TblEmpleados._EsConsulta = True
        Me.TblEmpleados._EsGrid = False
        Me.TblEmpleados._EsPersonaliza = False
        Me.TblEmpleados._EsTactil = False
        Me.TblEmpleados.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleados.CampoClave1 = Nothing
        Me.TblEmpleados.CampoDes = Nothing
        Me.TblEmpleados.Location = New System.Drawing.Point(3, 94)
        Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados.Name = "TblEmpleados"
        Me.TblEmpleados.P_Edicion = 1
        Me.TblEmpleados.P_STT = Nothing
        Me.TblEmpleados.P_Tooltip = Nothing
        Me.TblEmpleados.PReadOnly = False
        Me.TblEmpleados.Size = New System.Drawing.Size(328, 20)
        Me.TblEmpleados.TabIndex = 5
        Me.TblEmpleados.Tabla = "TblEmpleados"
        Me.TblEmpleados.titulo = "Empleado"
        '
        'CmdEnviar
        '
        Me.CmdEnviar.DeshabilitaM = True
        Me.CmdEnviar.Location = New System.Drawing.Point(204, 121)
        Me.CmdEnviar.Name = "CmdEnviar"
        Me.CmdEnviar.Oculta = False
        Me.CmdEnviar.P_Edicion = 1
        Me.CmdEnviar.Size = New System.Drawing.Size(108, 25)
        Me.CmdEnviar.TabIndex = 7
        Me.CmdEnviar.Text = "Enviar"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(3, 72)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = 1
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(328, 20)
        Me.TblSubCCosto.TabIndex = 4
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub CCosto"
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = True
        Me.TblCCosto._EsGrid = False
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto._EsTactil = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(3, 51)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = 1
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(328, 20)
        Me.TblCCosto.TabIndex = 3
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "CCosto"
        '
        'TblSucursal
        '
        Me.TblSucursal._EsConsulta = True
        Me.TblSucursal._EsGrid = False
        Me.TblSucursal._EsPersonaliza = False
        Me.TblSucursal._EsTactil = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(3, 30)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = 1
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(328, 20)
        Me.TblSucursal.TabIndex = 2
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'FrmCambioEmpleadoCia
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(575, 396)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(8, 248)
        Me.Name = "FrmCambioEmpleadoCia"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "UCambioDeCompania"
        Me.Text = "Cambio Compañia"
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.HgiRadioAut.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboBD.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEnviarMaestros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents ChkEnviarMaestros As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents TblEmpleados As HgiComboTabla
    Friend WithEvents CmdEnviar As HgiBoton
    Friend WithEvents TblSubCCosto As HgiComboTabla
    Friend WithEvents TblCCosto As HgiComboTabla
    Friend WithEvents TblSucursal As HgiComboTabla
    Friend WithEvents CboBD As HgiCombo
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents HgiRadioAut As HgiRadioGrupo
    Friend WithEvents BtnCargarBD As HgiBoton
#End Region
End Class