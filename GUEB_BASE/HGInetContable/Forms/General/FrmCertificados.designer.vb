<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCertificados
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCertificados))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblCuentas = New FworkHgi.HgiComboTabla()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.TblTerceros1 = New FworkHgi.HgiComboTabla()
        Me.CmdCargar = New FworkHgi.HgiBoton()
        Me.TblCuenta = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 4)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(830, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblCuentas)
        Me.PanelPpal.Controls.Add(Me.TblTercero)
        Me.PanelPpal.Controls.Add(Me.TblTerceros1)
        Me.PanelPpal.Controls.Add(Me.CmdCargar)
        Me.PanelPpal.Controls.Add(Me.TblCuenta)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 42)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(830, 425)
        Me.PanelPpal.TabIndex = 29
        '
        'TblCuentas
        '
        Me.TblCuentas._EsConsulta = True
        Me.TblCuentas._EsGrid = True
        Me.TblCuentas._EsPersonaliza = False
        Me.TblCuentas.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentas.CampoClave1 = Nothing
        Me.TblCuentas.CampoDes = Nothing
        Me.TblCuentas.Location = New System.Drawing.Point(10, 377)
        Me.TblCuentas.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentas.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentas.Name = "TblCuentas"
        Me.TblCuentas.P_Edicion = CType(1, Byte)
        Me.TblCuentas.P_STT = Nothing
        Me.TblCuentas.P_Tooltip = Nothing
        Me.TblCuentas.PReadOnly = False
        Me.TblCuentas.Size = New System.Drawing.Size(453, 20)
        Me.TblCuentas.TabIndex = 30
        Me.TblCuentas.Tabla = "TblPlanContablePCGA"
        Me.TblCuentas.titulo = "Cuenta"
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = True
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(10, 25)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = CType(1, Byte)
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(422, 20)
        Me.TblTercero.TabIndex = 29
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'TblTerceros1
        '
        Me.TblTerceros1._EsConsulta = True
        Me.TblTerceros1._EsGrid = True
        Me.TblTerceros1._EsPersonaliza = False
        Me.TblTerceros1.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceros1.CampoClave1 = Nothing
        Me.TblTerceros1.CampoDes = Nothing
        Me.TblTerceros1.Location = New System.Drawing.Point(10, 399)
        Me.TblTerceros1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerceros1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerceros1.Name = "TblTerceros1"
        Me.TblTerceros1.P_Edicion = CType(1, Byte)
        Me.TblTerceros1.P_STT = Nothing
        Me.TblTerceros1.P_Tooltip = Nothing
        Me.TblTerceros1.PReadOnly = False
        Me.TblTerceros1.Size = New System.Drawing.Size(453, 20)
        Me.TblTerceros1.TabIndex = 28
        Me.TblTerceros1.Tabla = "TblTerceros"
        Me.TblTerceros1.titulo = "Tercero"
        '
        'CmdCargar
        '
        Me.CmdCargar.DeshabilitaM = True
        Me.CmdCargar.Location = New System.Drawing.Point(364, 2)
        Me.CmdCargar.Name = "CmdCargar"
        Me.CmdCargar.Oculta = False
        Me.CmdCargar.P_Edicion = CType(1, Byte)
        Me.CmdCargar.Size = New System.Drawing.Size(68, 20)
        Me.CmdCargar.TabIndex = 27
        Me.CmdCargar.TabStop = False
        Me.CmdCargar.Text = "Cargar"
        '
        'TblCuenta
        '
        Me.TblCuenta._EsConsulta = True
        Me.TblCuenta._EsGrid = False
        Me.TblCuenta._EsPersonaliza = False
        Me.TblCuenta.BackColor = System.Drawing.Color.Transparent
        Me.TblCuenta.CampoClave1 = Nothing
        Me.TblCuenta.CampoDes = Nothing
        Me.TblCuenta.Location = New System.Drawing.Point(10, 3)
        Me.TblCuenta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuenta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuenta.Name = "TblCuenta"
        Me.TblCuenta.P_Edicion = CType(1, Byte)
        Me.TblCuenta.P_STT = Nothing
        Me.TblCuenta.P_Tooltip = Nothing
        Me.TblCuenta.PReadOnly = False
        Me.TblCuenta.Size = New System.Drawing.Size(348, 20)
        Me.TblCuenta.TabIndex = 0
        Me.TblCuenta.Tabla = "TblPlanContable"
        Me.TblCuenta.titulo = "Cuenta"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 51)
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
        'FrmCertificados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(854, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "FrmCertificados"
        Me.Text = "Certificados"
        Me.PanelTitulo.ResumeLayout(false)
        Me.PanelTitulo.PerformLayout
        Me.PanelPpal.ResumeLayout(false)
        CType(Me.DgrDetalle,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblCuenta As FworkHgi.HgiComboTabla
    Friend WithEvents CmdCargar As FworkHgi.HgiBoton
    Friend WithEvents TblTerceros1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuentas As FworkHgi.HgiComboTabla
End Class
