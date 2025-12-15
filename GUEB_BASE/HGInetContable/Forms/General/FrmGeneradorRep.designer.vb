<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGeneradorRep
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGeneradorRep))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.RgrTipo = New DevExpress.XtraEditors.RadioGroup()
        Me.DgrNotas = New FworkHgi.HgiGrid()
        Me.TblInformeDup = New FworkHgi.HgiComboTabla()
        Me.CmdRenombrar = New FworkHgi.HgiBoton()
        Me.BtnEliminar = New FworkHgi.HgiBoton()
        Me.HgiArchivosInterfaz = New FworkHgi.HgiArchivosInterfaz()
        Me.DgrInforne = New FworkHgi.HgiGrid()
        Me.TblInforme = New FworkHgi.HgiComboTabla()
        Me.RepositoryItemMemoExEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrNotas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrInforne, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemMemoExEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(1051, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.RgrTipo)
        Me.PanelPpal.Controls.Add(Me.DgrNotas)
        Me.PanelPpal.Controls.Add(Me.TblInformeDup)
        Me.PanelPpal.Controls.Add(Me.CmdRenombrar)
        Me.PanelPpal.Controls.Add(Me.BtnEliminar)
        Me.PanelPpal.Controls.Add(Me.HgiArchivosInterfaz)
        Me.PanelPpal.Controls.Add(Me.DgrInforne)
        Me.PanelPpal.Controls.Add(Me.TblInforme)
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(1051, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'RgrTipo
        '
        Me.RgrTipo.EditValue = 0
        Me.RgrTipo.Location = New System.Drawing.Point(441, 4)
        Me.RgrTipo.Name = "RgrTipo"
        Me.RgrTipo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipo.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Informe"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Notas")})
        Me.RgrTipo.Size = New System.Drawing.Size(154, 23)
        Me.RgrTipo.TabIndex = 75
        '
        'DgrNotas
        '
        Me.DgrNotas.Adicionar = True
        Me.DgrNotas.AutoGuardar = False
        Me.DgrNotas.CamposAnt = True
        Me.DgrNotas.Defecto = True
        Me.DgrNotas.DesactivarEvento = False
        Me.DgrNotas.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrNotas.Location = New System.Drawing.Point(3, 31)
        Me.DgrNotas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrNotas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrNotas.MuestraGrupo = False
        Me.DgrNotas.MuestraTitulo = False
        Me.DgrNotas.Name = "DgrNotas"
        Me.DgrNotas.P_Edicion = 1
        Me.DgrNotas.Size = New System.Drawing.Size(550, 186)
        Me.DgrNotas.SoloLectura = False
        Me.DgrNotas.SoloLecturaW = False
        Me.DgrNotas.TabIndex = 7
        Me.DgrNotas.TeclaMaestro = False
        Me.DgrNotas.Titulo = Nothing
        Me.DgrNotas.ValidaCeros = True
        '
        'TblInformeDup
        '
        Me.TblInformeDup._EsConsulta = False
        Me.TblInformeDup._EsGrid = False
        Me.TblInformeDup._EsPersonaliza = False
        Me.TblInformeDup._EsTactil = False
        Me.TblInformeDup.BackColor = System.Drawing.Color.Transparent
        Me.TblInformeDup.CampoClave1 = Nothing
        Me.TblInformeDup.CampoDes = Nothing
        Me.TblInformeDup.Location = New System.Drawing.Point(394, 346)
        Me.TblInformeDup.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblInformeDup.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblInformeDup.Name = "TblInformeDup"
        Me.TblInformeDup.P_Edicion = 1
        Me.TblInformeDup.P_STT = Nothing
        Me.TblInformeDup.P_Tooltip = Nothing
        Me.TblInformeDup.PReadOnly = False
        Me.TblInformeDup.Size = New System.Drawing.Size(331, 20)
        Me.TblInformeDup.TabIndex = 5
        Me.TblInformeDup.Tabla = "TblInformes"
        Me.TblInformeDup.titulo = "Informe"
        '
        'CmdRenombrar
        '
        Me.CmdRenombrar.DeshabilitaM = True
        Me.CmdRenombrar.Location = New System.Drawing.Point(394, 312)
        Me.CmdRenombrar.Name = "CmdRenombrar"
        Me.CmdRenombrar.Oculta = False
        Me.CmdRenombrar.P_Edicion = 1
        Me.CmdRenombrar.Size = New System.Drawing.Size(66, 28)
        Me.CmdRenombrar.TabIndex = 4
        Me.CmdRenombrar.Text = "&Renombrar"
        '
        'BtnEliminar
        '
        Me.BtnEliminar.DeshabilitaM = True
        Me.BtnEliminar.Location = New System.Drawing.Point(485, 312)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Oculta = False
        Me.BtnEliminar.P_Edicion = 1
        Me.BtnEliminar.Size = New System.Drawing.Size(50, 28)
        Me.BtnEliminar.TabIndex = 3
        Me.BtnEliminar.Text = "&Eliminar"
        '
        'HgiArchivosInterfaz
        '
        Me.HgiArchivosInterfaz.BackColor = System.Drawing.Color.WhiteSmoke
        Me.HgiArchivosInterfaz.Location = New System.Drawing.Point(3, 303)
        Me.HgiArchivosInterfaz.Name = "HgiArchivosInterfaz"
        Me.HgiArchivosInterfaz.Size = New System.Drawing.Size(363, 110)
        Me.HgiArchivosInterfaz.TabIndex = 2
        Me.HgiArchivosInterfaz.tabla = "TblDetalleInformes"
        Me.HgiArchivosInterfaz.titulo = "Transferir Datos Reporte"
        '
        'DgrInforne
        '
        Me.DgrInforne.Adicionar = True
        Me.DgrInforne.AutoGuardar = False
        Me.DgrInforne.CamposAnt = True
        Me.DgrInforne.Defecto = True
        Me.DgrInforne.DesactivarEvento = False
        Me.DgrInforne.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrInforne.Location = New System.Drawing.Point(3, 29)
        Me.DgrInforne.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrInforne.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrInforne.MuestraGrupo = False
        Me.DgrInforne.MuestraTitulo = False
        Me.DgrInforne.Name = "DgrInforne"
        Me.DgrInforne.P_Edicion = 1
        Me.DgrInforne.Size = New System.Drawing.Size(550, 186)
        Me.DgrInforne.SoloLectura = False
        Me.DgrInforne.SoloLecturaW = False
        Me.DgrInforne.TabIndex = 1
        Me.DgrInforne.TeclaMaestro = False
        Me.DgrInforne.Titulo = Nothing
        Me.DgrInforne.ValidaCeros = True
        '
        'TblInforme
        '
        Me.TblInforme._EsConsulta = False
        Me.TblInforme._EsGrid = False
        Me.TblInforme._EsPersonaliza = False
        Me.TblInforme._EsTactil = False
        Me.TblInforme.BackColor = System.Drawing.Color.Transparent
        Me.TblInforme.CampoClave1 = Nothing
        Me.TblInforme.CampoDes = Nothing
        Me.TblInforme.Location = New System.Drawing.Point(3, 3)
        Me.TblInforme.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblInforme.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblInforme.Name = "TblInforme"
        Me.TblInforme.P_Edicion = 1
        Me.TblInforme.P_STT = Nothing
        Me.TblInforme.P_Tooltip = Nothing
        Me.TblInforme.PReadOnly = False
        Me.TblInforme.Size = New System.Drawing.Size(432, 20)
        Me.TblInforme.TabIndex = 0
        Me.TblInforme.Tabla = "TblInformes"
        Me.TblInforme.titulo = "&Informe"
        '
        'RepositoryItemMemoExEdit1
        '
        Me.RepositoryItemMemoExEdit1.AutoHeight = False
        Me.RepositoryItemMemoExEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemMemoExEdit1.Name = "RepositoryItemMemoExEdit1"
        '
        'FrmGeneradorRep
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1052, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGeneradorRep"
        Me.Text = "Generador de Reportes"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.RgrTipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrNotas, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrInforne, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemMemoExEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblInforme As FworkHgi.HgiComboTabla
    Friend WithEvents DgrInforne As FworkHgi.HgiGrid
    Friend WithEvents HgiArchivosInterfaz As FworkHgi.HgiArchivosInterfaz
    Friend WithEvents BtnEliminar As FworkHgi.HgiBoton
    Friend WithEvents TblInformeDup As FworkHgi.HgiComboTabla
    Friend WithEvents CmdRenombrar As FworkHgi.HgiBoton
    Friend WithEvents DgrNotas As FworkHgi.HgiGrid
    Friend WithEvents RgrTipo As DevExpress.XtraEditors.RadioGroup
    Friend WithEvents RepositoryItemMemoExEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit

End Class
