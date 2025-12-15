<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCambioEmpresaEmpl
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioEmpresaEmpl))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.TblEmpresa = New FworkHgi.HgiComboTabla()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCargo = New FworkHgi.HgiComboTabla()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.HgiGroup1.SuspendLayout()
        Me.HgiGroup3.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(861, 31)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiGroup1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(861, 408)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.HgiGroup3)
        Me.HgiGroup1.Controls.Add(Me.HgiGroup2)
        Me.HgiGroup1.Controls.Add(Me.CmdGenerar)
        Me.HgiGroup1.Location = New System.Drawing.Point(6, 3)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(528, 380)
        Me.HgiGroup1.TabIndex = 0
        Me.HgiGroup1.TabStop = False
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.TblEmpresa)
        Me.HgiGroup3.Location = New System.Drawing.Point(6, 139)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = CType(1, Byte)
        Me.HgiGroup3.Size = New System.Drawing.Size(478, 66)
        Me.HgiGroup3.TabIndex = 20
        Me.HgiGroup3.TabStop = False
        Me.HgiGroup3.Text = "Empresa"
        '
        'TblEmpresa
        '
        Me.TblEmpresa._EsConsulta = False
        Me.TblEmpresa._EsGrid = False
        Me.TblEmpresa._EsPersonaliza = False
        Me.TblEmpresa.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpresa.CampoClave1 = Nothing
        Me.TblEmpresa.CampoDes = Nothing
        Me.TblEmpresa.Location = New System.Drawing.Point(6, 20)
        Me.TblEmpresa.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpresa.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpresa.Name = "TblEmpresa"
        Me.TblEmpresa.P_Edicion = CType(1, Byte)
        Me.TblEmpresa.P_STT = Nothing
        Me.TblEmpresa.P_Tooltip = Nothing
        Me.TblEmpresa.PReadOnly = False
        Me.TblEmpresa.Size = New System.Drawing.Size(422, 20)
        Me.TblEmpresa.TabIndex = 12
        Me.TblEmpresa.Tabla = "TblEmpresas"
        Me.TblEmpresa.titulo = "Empresa"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.TblSucursal)
        Me.HgiGroup2.Controls.Add(Me.TblCCosto)
        Me.HgiGroup2.Controls.Add(Me.TblEmpleado)
        Me.HgiGroup2.Controls.Add(Me.TblSubCCosto)
        Me.HgiGroup2.Controls.Add(Me.TblCargo)
        Me.HgiGroup2.Location = New System.Drawing.Point(6, 8)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(478, 130)
        Me.HgiGroup2.TabIndex = 19
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Empleados a cambiar"
        '
        'TblSucursal
        '
        Me.TblSucursal._EsConsulta = True
        Me.TblSucursal._EsGrid = False
        Me.TblSucursal._EsPersonaliza = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(6, 14)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = CType(1, Byte)
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(422, 20)
        Me.TblSucursal.TabIndex = 0
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = True
        Me.TblCCosto._EsGrid = False
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(6, 35)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = CType(1, Byte)
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(422, 20)
        Me.TblCCosto.TabIndex = 1
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "C. Costo"
        '
        'TblEmpleado
        '
        Me.TblEmpleado._EsConsulta = True
        Me.TblEmpleado._EsGrid = False
        Me.TblEmpleado._EsPersonaliza = False
        Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleado.CampoClave1 = Nothing
        Me.TblEmpleado.CampoDes = Nothing
        Me.TblEmpleado.Location = New System.Drawing.Point(6, 100)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = CType(1, Byte)
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(422, 20)
        Me.TblEmpleado.TabIndex = 4
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(6, 56)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(422, 20)
        Me.TblSubCCosto.TabIndex = 2
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub C. Costo"
        '
        'TblCargo
        '
        Me.TblCargo._EsConsulta = True
        Me.TblCargo._EsGrid = False
        Me.TblCargo._EsPersonaliza = False
        Me.TblCargo.BackColor = System.Drawing.Color.Transparent
        Me.TblCargo.CampoClave1 = Nothing
        Me.TblCargo.CampoDes = Nothing
        Me.TblCargo.Location = New System.Drawing.Point(6, 78)
        Me.TblCargo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCargo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCargo.Name = "TblCargo"
        Me.TblCargo.P_Edicion = CType(1, Byte)
        Me.TblCargo.P_STT = Nothing
        Me.TblCargo.P_Tooltip = Nothing
        Me.TblCargo.PReadOnly = False
        Me.TblCargo.Size = New System.Drawing.Size(422, 20)
        Me.TblCargo.TabIndex = 3
        Me.TblCargo.Tabla = "TblCargos"
        Me.TblCargo.titulo = "Cargo"
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(401, 211)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = CType(1, Byte)
        Me.CmdGenerar.Size = New System.Drawing.Size(83, 29)
        Me.CmdGenerar.TabIndex = 11
        Me.CmdGenerar.Text = "Generar"
        '
        'FrmCambioEmpresaEmpl
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(885, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCambioEmpresaEmpl"
        Me.Text = "Cambio de Empresa Empleados"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup3.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Public WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Public WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Public WithEvents TblCargo As FworkHgi.HgiComboTabla
    Public WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Public WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpresa As FworkHgi.HgiComboTabla
    Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
End Class
