Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmAbrirCaja

#Region "Código generado por el Diseñador de Windows Forms "

    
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmAbrirCaja))
        Me.HgiGridMovCaja = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.RectangleShape6 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape5 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape4 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape3 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape1 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape2 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape10 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape9 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape8 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.RectangleShape7 = New Microsoft.VisualBasic.PowerPacks.RectangleShape()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.HgiLblTitulo = New FworkHgi.HgiLabel()
        Me.TblCaja = New FworkHgi.HgiComboTabla()
        Me.TblUsuario = New FworkHgi.HgiComboTabla()
        Me.HgiBtnOperacionCaja = New FworkHgi.HgiBoton()
        Me.HgiBtnCancelar = New FworkHgi.HgiBoton()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.HgiMTextObs = New FworkHgi.HgiMemoText()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.HgiTextDocRef = New FworkHgi.HgiText()
        Me.PanelEstadoCaja = New System.Windows.Forms.Panel()
        Me.LblBase = New FworkHgi.HgiLabel()
        Me.HgiTextBase = New FworkHgi.HgiText()
        Me.LblVentas = New FworkHgi.HgiLabel()
        Me.TxtVentas1 = New FworkHgi.HgiText()
        Me.LblRecaudos = New FworkHgi.HgiLabel()
        Me.TxtRecaudos1 = New FworkHgi.HgiText()
        Me.LblCredito = New FworkHgi.HgiLabel()
        Me.TextCreditos = New FworkHgi.HgiText()
        Me.LblRetiros = New FworkHgi.HgiLabel()
        Me.TxtRetiros = New FworkHgi.HgiText()
        Me.LblSaldo = New FworkHgi.HgiLabel()
        Me.TxtSaldo = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        CType(Me.HgiGridMovCaja, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.HgiMTextObs.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextDocRef.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEstadoCaja.SuspendLayout()
        CType(Me.HgiTextBase.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVentas1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRecaudos1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TextCreditos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRetiros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSaldo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HgiGridMovCaja
        '
        Me.HgiGridMovCaja.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiGridMovCaja.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.HgiGridMovCaja.Location = New System.Drawing.Point(0, 295)
        Me.HgiGridMovCaja.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGridMovCaja.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGridMovCaja.MainView = Me.GridView1
        Me.HgiGridMovCaja.Name = "HgiGridMovCaja"
        Me.HgiGridMovCaja.Size = New System.Drawing.Size(856, 239)
        Me.HgiGridMovCaja.TabIndex = 2
        Me.HgiGridMovCaja.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.Appearance.FooterPanel.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridView1.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.FooterPanel.Options.UseBackColor = True
        Me.GridView1.Appearance.FooterPanel.Options.UseFont = True
        Me.GridView1.Appearance.FooterPanel.Options.UseTextOptions = True
        Me.GridView1.Appearance.FooterPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.GridView1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView1.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.Row.Options.UseFont = True
        Me.GridView1.Appearance.SelectedRow.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridView1.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black
        Me.GridView1.Appearance.SelectedRow.Options.UseBackColor = True
        Me.GridView1.Appearance.SelectedRow.Options.UseForeColor = True
        Me.GridView1.GridControl = Me.HgiGridMovCaja
        Me.GridView1.IndicatorWidth = 30
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsNavigation.EnterMoveNextColumn = True
        Me.GridView1.OptionsSelection.MultiSelect = True
        Me.GridView1.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom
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
        'RectangleShape6
        '
        Me.RectangleShape6.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape6.Location = New System.Drawing.Point(494, 119)
        Me.RectangleShape6.Name = "RectangleShape6"
        Me.RectangleShape6.Size = New System.Drawing.Size(114, 42)
        '
        'RectangleShape5
        '
        Me.RectangleShape5.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape5.Location = New System.Drawing.Point(371, 119)
        Me.RectangleShape5.Name = "RectangleShape5"
        Me.RectangleShape5.Size = New System.Drawing.Size(114, 43)
        '
        'RectangleShape4
        '
        Me.RectangleShape4.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape4.Location = New System.Drawing.Point(248, 119)
        Me.RectangleShape4.Name = "RectangleShape4"
        Me.RectangleShape4.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape3
        '
        Me.RectangleShape3.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape3.Location = New System.Drawing.Point(372, 15)
        Me.RectangleShape3.Name = "RectangleShape3"
        Me.RectangleShape3.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape1
        '
        Me.RectangleShape1.BorderColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.CornerRadius = 5
        Me.RectangleShape1.FillColor = System.Drawing.SystemColors.ButtonHighlight
        Me.RectangleShape1.Location = New System.Drawing.Point(137, 14)
        Me.RectangleShape1.Name = "RectangleShape1"
        Me.RectangleShape1.Size = New System.Drawing.Size(208, 86)
        '
        'RectangleShape2
        '
        Me.RectangleShape2.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape2.Location = New System.Drawing.Point(125, 119)
        Me.RectangleShape2.Name = "RectangleShape2"
        Me.RectangleShape2.Size = New System.Drawing.Size(114, 44)
        '
        'RectangleShape10
        '
        Me.RectangleShape10.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape10.Location = New System.Drawing.Point(188, 105)
        Me.RectangleShape10.Name = "RectangleShape10"
        Me.RectangleShape10.Size = New System.Drawing.Size(147, 65)
        '
        'RectangleShape9
        '
        Me.RectangleShape9.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape9.Location = New System.Drawing.Point(11, 105)
        Me.RectangleShape9.Name = "RectangleShape9"
        Me.RectangleShape9.Size = New System.Drawing.Size(168, 71)
        '
        'RectangleShape8
        '
        Me.RectangleShape8.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape8.Location = New System.Drawing.Point(461, 26)
        Me.RectangleShape8.Name = "RectangleShape8"
        Me.RectangleShape8.Size = New System.Drawing.Size(147, 169)
        '
        'RectangleShape7
        '
        Me.RectangleShape7.BorderColor = System.Drawing.SystemColors.ControlLightLight
        Me.RectangleShape7.Location = New System.Drawing.Point(10, 26)
        Me.RectangleShape7.Name = "RectangleShape7"
        Me.RectangleShape7.Size = New System.Drawing.Size(147, 58)
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.HgiLblTitulo)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(856, 25)
        Me.Panel1.TabIndex = 22
        '
        'HgiLblTitulo
        '
        Me.HgiLblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiLblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLblTitulo.Appearance.Options.UseBackColor = True
        Me.HgiLblTitulo.Appearance.Options.UseFont = True
        Me.HgiLblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.HgiLblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.HgiLblTitulo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLblTitulo.Name = "HgiLblTitulo"
        Me.HgiLblTitulo.P_Defecto = CType(0, Byte)
        Me.HgiLblTitulo.P_Edicion = 1
        Me.HgiLblTitulo.Size = New System.Drawing.Size(102, 20)
        Me.HgiLblTitulo.TabIndex = 22
        Me.HgiLblTitulo.Text = "ABRIR CAJA"
        Me.HgiLblTitulo.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'TblCaja
        '
        Me.TblCaja._EsConsulta = False
        Me.TblCaja._EsGrid = False
        Me.TblCaja._EsPersonaliza = False
        Me.TblCaja._EsTactil = False
        Me.TblCaja.BackColor = System.Drawing.Color.Transparent
        Me.TblCaja.CampoClave1 = Nothing
        Me.TblCaja.CampoDes = Nothing
        Me.TblCaja.Enabled = False
        Me.TblCaja.Location = New System.Drawing.Point(16, 31)
        Me.TblCaja.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCaja.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCaja.Name = "TblCaja"
        Me.TblCaja.P_Edicion = 1
        Me.TblCaja.P_STT = Nothing
        Me.TblCaja.P_Tooltip = Nothing
        Me.TblCaja.PReadOnly = False
        Me.TblCaja.Size = New System.Drawing.Size(409, 20)
        Me.TblCaja.TabIndex = 0
        Me.TblCaja.Tabla = "TblCajas"
        Me.TblCaja.titulo = "Caja"
        '
        'TblUsuario
        '
        Me.TblUsuario._EsConsulta = False
        Me.TblUsuario._EsGrid = False
        Me.TblUsuario._EsPersonaliza = False
        Me.TblUsuario._EsTactil = False
        Me.TblUsuario.BackColor = System.Drawing.Color.Transparent
        Me.TblUsuario.CampoClave1 = Nothing
        Me.TblUsuario.CampoDes = Nothing
        Me.TblUsuario.Enabled = False
        Me.TblUsuario.Location = New System.Drawing.Point(16, 57)
        Me.TblUsuario.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUsuario.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUsuario.Name = "TblUsuario"
        Me.TblUsuario.P_Edicion = 1
        Me.TblUsuario.P_STT = Nothing
        Me.TblUsuario.P_Tooltip = Nothing
        Me.TblUsuario.PReadOnly = False
        Me.TblUsuario.Size = New System.Drawing.Size(407, 20)
        Me.TblUsuario.TabIndex = 1
        Me.TblUsuario.Tabla = "TblUsuarios"
        Me.TblUsuario.titulo = "Usuario"
        '
        'HgiBtnOperacionCaja
        '
        Me.HgiBtnOperacionCaja.Cursor = System.Windows.Forms.Cursors.Hand
        Me.HgiBtnOperacionCaja.DeshabilitaM = True
        Me.HgiBtnOperacionCaja.ImageOptions.Image = CType(resources.GetObject("HgiBtnOperacionCaja.ImageOptions.Image"), System.Drawing.Image)
        Me.HgiBtnOperacionCaja.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.HgiBtnOperacionCaja.Location = New System.Drawing.Point(279, 211)
        Me.HgiBtnOperacionCaja.Name = "HgiBtnOperacionCaja"
        Me.HgiBtnOperacionCaja.Oculta = False
        Me.HgiBtnOperacionCaja.P_Edicion = 1
        Me.HgiBtnOperacionCaja.Size = New System.Drawing.Size(123, 73)
        Me.HgiBtnOperacionCaja.TabIndex = 40
        Me.HgiBtnOperacionCaja.Text = "Abrir Caja"
        '
        'HgiBtnCancelar
        '
        Me.HgiBtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.HgiBtnCancelar.DeshabilitaM = True
        Me.HgiBtnCancelar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.HgiBtnCancelar.ImageOptions.SvgImage = CType(resources.GetObject("HgiBtnCancelar.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.HgiBtnCancelar.ImageOptions.SvgImageSize = New System.Drawing.Size(50, 50)
        Me.HgiBtnCancelar.Location = New System.Drawing.Point(408, 211)
        Me.HgiBtnCancelar.Name = "HgiBtnCancelar"
        Me.HgiBtnCancelar.Oculta = False
        Me.HgiBtnCancelar.P_Edicion = 1
        Me.HgiBtnCancelar.Size = New System.Drawing.Size(122, 73)
        Me.HgiBtnCancelar.TabIndex = 41
        Me.HgiBtnCancelar.Text = "Cancelar"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(1, 291)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(97, 20)
        Me.HgiLabel1.TabIndex = 42
        Me.HgiLabel1.Text = "Detalle  Apertura"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel13.Appearance.Options.UseFont = True
        Me.HgiLabel13.Location = New System.Drawing.Point(12, 93)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = 1
        Me.HgiLabel13.Size = New System.Drawing.Size(102, 20)
        Me.HgiLabel13.TabIndex = 47
        Me.HgiLabel13.Text = "Observaciones"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiMTextObs
        '
        Me.HgiMTextObs.Location = New System.Drawing.Point(16, 116)
        Me.HgiMTextObs.Name = "HgiMTextObs"
        Me.HgiMTextObs.P_Defecto = CType(0, Byte)
        Me.HgiMTextObs.P_HgiNavegar = Nothing
        Me.HgiMTextObs.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiMTextObs.Properties.Appearance.Options.UseFont = True
        Me.HgiMTextObs.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiMTextObs.Properties.LinesCount = 6
        Me.HgiMTextObs.Size = New System.Drawing.Size(618, 73)
        Me.HgiMTextObs.TabIndex = 46
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel9.Appearance.Options.UseFont = True
        Me.HgiLabel9.Location = New System.Drawing.Point(516, 28)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = 1
        Me.HgiLabel9.Size = New System.Drawing.Size(110, 20)
        Me.HgiLabel9.TabIndex = 45
        Me.HgiLabel9.Text = "Documento Ref"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextDocRef
        '
        Me.HgiTextDocRef.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDocRef.EnterMoveNextControl = True
        Me.HgiTextDocRef.Location = New System.Drawing.Point(519, 51)
        Me.HgiTextDocRef.Name = "HgiTextDocRef"
        Me.HgiTextDocRef.P_Defecto = CType(0, Byte)
        Me.HgiTextDocRef.P_Edicion = 1
        Me.HgiTextDocRef.P_HgiNavegar = Nothing
        Me.HgiTextDocRef.P_Muestra = False
        Me.HgiTextDocRef.P_Tabla = ""
        Me.HgiTextDocRef.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextDocRef.Properties.Appearance.Options.UseFont = True
        Me.HgiTextDocRef.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDocRef.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDocRef.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDocRef.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDocRef.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextDocRef.Size = New System.Drawing.Size(115, 24)
        Me.HgiTextDocRef.TabIndex = 44
        Me.HgiTextDocRef.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'PanelEstadoCaja
        '
        Me.PanelEstadoCaja.BackColor = System.Drawing.Color.White
        Me.PanelEstadoCaja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelEstadoCaja.Controls.Add(Me.LblBase)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiTextBase)
        Me.PanelEstadoCaja.Controls.Add(Me.LblVentas)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtVentas1)
        Me.PanelEstadoCaja.Controls.Add(Me.LblRecaudos)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtRecaudos1)
        Me.PanelEstadoCaja.Controls.Add(Me.LblCredito)
        Me.PanelEstadoCaja.Controls.Add(Me.TextCreditos)
        Me.PanelEstadoCaja.Controls.Add(Me.LblRetiros)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtRetiros)
        Me.PanelEstadoCaja.Controls.Add(Me.LblSaldo)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtSaldo)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiLabel3)
        Me.PanelEstadoCaja.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelEstadoCaja.Location = New System.Drawing.Point(664, 25)
        Me.PanelEstadoCaja.Name = "PanelEstadoCaja"
        Me.PanelEstadoCaja.Size = New System.Drawing.Size(192, 270)
        Me.PanelEstadoCaja.TabIndex = 48
        '
        'LblBase
        '
        Me.LblBase.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblBase.Appearance.Options.UseFont = True
        Me.LblBase.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblBase.Location = New System.Drawing.Point(0, -15)
        Me.LblBase.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblBase.Name = "LblBase"
        Me.LblBase.P_Defecto = CType(0, Byte)
        Me.LblBase.P_Edicion = 1
        Me.LblBase.Size = New System.Drawing.Size(56, 20)
        Me.LblBase.TabIndex = 49
        Me.LblBase.Text = "Base(+)"
        Me.LblBase.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextBase
        '
        Me.HgiTextBase.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextBase.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiTextBase.EditValue = "0"
        Me.HgiTextBase.EnterMoveNextControl = True
        Me.HgiTextBase.Location = New System.Drawing.Point(0, 5)
        Me.HgiTextBase.Name = "HgiTextBase"
        Me.HgiTextBase.P_Defecto = CType(0, Byte)
        Me.HgiTextBase.P_Edicion = 1
        Me.HgiTextBase.P_HgiNavegar = Nothing
        Me.HgiTextBase.P_Muestra = False
        Me.HgiTextBase.P_Tabla = ""
        Me.HgiTextBase.Properties.Appearance.BackColor = System.Drawing.Color.Silver
        Me.HgiTextBase.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextBase.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextBase.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextBase.Properties.Appearance.Options.UseFont = True
        Me.HgiTextBase.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextBase.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextBase.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextBase.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextBase.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.HgiTextBase.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextBase.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextBase.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextBase.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextBase.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextBase.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.HgiTextBase.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextBase.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiTextBase.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextBase.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextBase.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextBase.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextBase.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.HgiTextBase.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.HgiTextBase.Properties.Mask.EditMask = "n"
        Me.HgiTextBase.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.HgiTextBase.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.HgiTextBase.Properties.ReadOnly = True
        Me.HgiTextBase.Properties.ValidateOnEnterKey = True
        Me.HgiTextBase.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.HgiTextBase.Size = New System.Drawing.Size(190, 26)
        Me.HgiTextBase.TabIndex = 48
        Me.HgiTextBase.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblVentas
        '
        Me.LblVentas.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVentas.Appearance.Options.UseFont = True
        Me.LblVentas.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblVentas.Location = New System.Drawing.Point(0, 31)
        Me.LblVentas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblVentas.Name = "LblVentas"
        Me.LblVentas.P_Defecto = CType(0, Byte)
        Me.LblVentas.P_Edicion = 1
        Me.LblVentas.Size = New System.Drawing.Size(71, 20)
        Me.LblVentas.TabIndex = 43
        Me.LblVentas.Text = "Ventas(+)"
        Me.LblVentas.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVentas1
        '
        Me.TxtVentas1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVentas1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtVentas1.EditValue = "0"
        Me.TxtVentas1.EnterMoveNextControl = True
        Me.TxtVentas1.Location = New System.Drawing.Point(0, 51)
        Me.TxtVentas1.Name = "TxtVentas1"
        Me.TxtVentas1.P_Defecto = CType(0, Byte)
        Me.TxtVentas1.P_Edicion = 1
        Me.TxtVentas1.P_HgiNavegar = Nothing
        Me.TxtVentas1.P_Muestra = False
        Me.TxtVentas1.P_Tabla = ""
        Me.TxtVentas1.Properties.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TxtVentas1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVentas1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtVentas1.Properties.Appearance.Options.UseFont = True
        Me.TxtVentas1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtVentas1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVentas1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtVentas1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtVentas1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtVentas1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtVentas1.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtVentas1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtVentas1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtVentas1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtVentas1.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtVentas1.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtVentas1.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVentas1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtVentas1.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtVentas1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtVentas1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVentas1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVentas1.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TxtVentas1.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.TxtVentas1.Properties.Mask.EditMask = "n"
        Me.TxtVentas1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVentas1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVentas1.Properties.ReadOnly = True
        Me.TxtVentas1.Properties.ValidateOnEnterKey = True
        Me.TxtVentas1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVentas1.Size = New System.Drawing.Size(190, 26)
        Me.TxtVentas1.TabIndex = 42
        Me.TxtVentas1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblRecaudos
        '
        Me.LblRecaudos.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecaudos.Appearance.Options.UseFont = True
        Me.LblRecaudos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblRecaudos.Location = New System.Drawing.Point(0, 77)
        Me.LblRecaudos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRecaudos.Name = "LblRecaudos"
        Me.LblRecaudos.P_Defecto = CType(0, Byte)
        Me.LblRecaudos.P_Edicion = 1
        Me.LblRecaudos.Size = New System.Drawing.Size(91, 20)
        Me.LblRecaudos.TabIndex = 41
        Me.LblRecaudos.Text = "Recaudos(+)"
        Me.LblRecaudos.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtRecaudos1
        '
        Me.TxtRecaudos1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRecaudos1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtRecaudos1.EditValue = "0"
        Me.TxtRecaudos1.EnterMoveNextControl = True
        Me.TxtRecaudos1.Location = New System.Drawing.Point(0, 97)
        Me.TxtRecaudos1.Name = "TxtRecaudos1"
        Me.TxtRecaudos1.P_Defecto = CType(0, Byte)
        Me.TxtRecaudos1.P_Edicion = 1
        Me.TxtRecaudos1.P_HgiNavegar = Nothing
        Me.TxtRecaudos1.P_Muestra = False
        Me.TxtRecaudos1.P_Tabla = ""
        Me.TxtRecaudos1.Properties.Appearance.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtRecaudos1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRecaudos1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos1.Properties.Appearance.Options.UseBackColor = True
        Me.TxtRecaudos1.Properties.Appearance.Options.UseFont = True
        Me.TxtRecaudos1.Properties.Appearance.Options.UseForeColor = True
        Me.TxtRecaudos1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRecaudos1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos1.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtRecaudos1.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtRecaudos1.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtRecaudos1.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtRecaudos1.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtRecaudos1.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtRecaudos1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtRecaudos1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtRecaudos1.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtRecaudos1.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRecaudos1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtRecaudos1.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TxtRecaudos1.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.TxtRecaudos1.Properties.Mask.EditMask = "n"
        Me.TxtRecaudos1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtRecaudos1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtRecaudos1.Properties.ReadOnly = True
        Me.TxtRecaudos1.Properties.ValidateOnEnterKey = True
        Me.TxtRecaudos1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtRecaudos1.Size = New System.Drawing.Size(190, 26)
        Me.TxtRecaudos1.TabIndex = 40
        Me.TxtRecaudos1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblCredito
        '
        Me.LblCredito.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCredito.Appearance.Options.UseFont = True
        Me.LblCredito.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblCredito.Location = New System.Drawing.Point(0, 123)
        Me.LblCredito.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCredito.Name = "LblCredito"
        Me.LblCredito.P_Defecto = CType(0, Byte)
        Me.LblCredito.P_Edicion = 1
        Me.LblCredito.Size = New System.Drawing.Size(121, 20)
        Me.LblCredito.TabIndex = 45
        Me.LblCredito.Text = "Ventas Crédito(-)"
        Me.LblCredito.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TextCreditos
        '
        Me.TextCreditos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TextCreditos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TextCreditos.EditValue = "0"
        Me.TextCreditos.EnterMoveNextControl = True
        Me.TextCreditos.Location = New System.Drawing.Point(0, 143)
        Me.TextCreditos.Name = "TextCreditos"
        Me.TextCreditos.P_Defecto = CType(0, Byte)
        Me.TextCreditos.P_Edicion = 1
        Me.TextCreditos.P_HgiNavegar = Nothing
        Me.TextCreditos.P_Muestra = False
        Me.TextCreditos.P_Tabla = ""
        Me.TextCreditos.Properties.Appearance.BackColor = System.Drawing.Color.Red
        Me.TextCreditos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextCreditos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TextCreditos.Properties.Appearance.Options.UseBackColor = True
        Me.TextCreditos.Properties.Appearance.Options.UseFont = True
        Me.TextCreditos.Properties.Appearance.Options.UseForeColor = True
        Me.TextCreditos.Properties.Appearance.Options.UseTextOptions = True
        Me.TextCreditos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TextCreditos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TextCreditos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TextCreditos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TextCreditos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TextCreditos.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TextCreditos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TextCreditos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TextCreditos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TextCreditos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TextCreditos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TextCreditos.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TextCreditos.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TextCreditos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
        Me.TextCreditos.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextCreditos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TextCreditos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TextCreditos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TextCreditos.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TextCreditos.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.TextCreditos.Properties.Mask.EditMask = "n"
        Me.TextCreditos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TextCreditos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TextCreditos.Properties.ReadOnly = True
        Me.TextCreditos.Properties.ValidateOnEnterKey = True
        Me.TextCreditos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TextCreditos.Size = New System.Drawing.Size(190, 26)
        Me.TextCreditos.TabIndex = 44
        Me.TextCreditos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblRetiros
        '
        Me.LblRetiros.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRetiros.Appearance.Options.UseFont = True
        Me.LblRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblRetiros.Location = New System.Drawing.Point(0, 169)
        Me.LblRetiros.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRetiros.Name = "LblRetiros"
        Me.LblRetiros.P_Defecto = CType(0, Byte)
        Me.LblRetiros.P_Edicion = 1
        Me.LblRetiros.Size = New System.Drawing.Size(67, 20)
        Me.LblRetiros.TabIndex = 39
        Me.LblRetiros.Text = "Retiros(-)"
        Me.LblRetiros.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtRetiros
        '
        Me.TxtRetiros.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtRetiros.EditValue = "0"
        Me.TxtRetiros.EnterMoveNextControl = True
        Me.TxtRetiros.Location = New System.Drawing.Point(0, 189)
        Me.TxtRetiros.Name = "TxtRetiros"
        Me.TxtRetiros.P_Defecto = CType(0, Byte)
        Me.TxtRetiros.P_Edicion = 1
        Me.TxtRetiros.P_HgiNavegar = Nothing
        Me.TxtRetiros.P_Muestra = False
        Me.TxtRetiros.P_Tabla = ""
        Me.TxtRetiros.Properties.Appearance.BackColor = System.Drawing.Color.Red
        Me.TxtRetiros.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRetiros.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtRetiros.Properties.Appearance.Options.UseBackColor = True
        Me.TxtRetiros.Properties.Appearance.Options.UseFont = True
        Me.TxtRetiros.Properties.Appearance.Options.UseForeColor = True
        Me.TxtRetiros.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRetiros.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRetiros.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtRetiros.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtRetiros.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRetiros.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtRetiros.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtRetiros.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtRetiros.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtRetiros.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtRetiros.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRetiros.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
        Me.TxtRetiros.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRetiros.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRetiros.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRetiros.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtRetiros.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TxtRetiros.Properties.Mask.EditMask = "n"
        Me.TxtRetiros.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtRetiros.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtRetiros.Properties.ReadOnly = True
        Me.TxtRetiros.Properties.ValidateOnEnterKey = True
        Me.TxtRetiros.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtRetiros.Size = New System.Drawing.Size(190, 26)
        Me.TxtRetiros.TabIndex = 38
        Me.TxtRetiros.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblSaldo
        '
        Me.LblSaldo.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSaldo.Appearance.Options.UseFont = True
        Me.LblSaldo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblSaldo.Location = New System.Drawing.Point(0, 215)
        Me.LblSaldo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblSaldo.Name = "LblSaldo"
        Me.LblSaldo.P_Defecto = CType(0, Byte)
        Me.LblSaldo.P_Edicion = 1
        Me.LblSaldo.Size = New System.Drawing.Size(46, 23)
        Me.LblSaldo.TabIndex = 37
        Me.LblSaldo.Text = "Saldo"
        Me.LblSaldo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtSaldo
        '
        Me.TxtSaldo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSaldo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtSaldo.EditValue = "0"
        Me.TxtSaldo.EnterMoveNextControl = True
        Me.TxtSaldo.Location = New System.Drawing.Point(0, 238)
        Me.TxtSaldo.Name = "TxtSaldo"
        Me.TxtSaldo.P_Defecto = CType(0, Byte)
        Me.TxtSaldo.P_Edicion = 1
        Me.TxtSaldo.P_HgiNavegar = Nothing
        Me.TxtSaldo.P_Muestra = False
        Me.TxtSaldo.P_Tabla = ""
        Me.TxtSaldo.Properties.Appearance.BackColor = System.Drawing.Color.Black
        Me.TxtSaldo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSaldo.Properties.Appearance.ForeColor = System.Drawing.Color.White
        Me.TxtSaldo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSaldo.Properties.Appearance.Options.UseFont = True
        Me.TxtSaldo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSaldo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSaldo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSaldo.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtSaldo.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtSaldo.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtSaldo.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtSaldo.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtSaldo.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSaldo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSaldo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSaldo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSaldo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSaldo.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtSaldo.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSaldo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Black
        Me.TxtSaldo.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSaldo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.White
        Me.TxtSaldo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSaldo.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtSaldo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSaldo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSaldo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtSaldo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSaldo.Properties.DisplayFormat.FormatString = "n0"
        Me.TxtSaldo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.TxtSaldo.Properties.EditFormat.FormatString = "n0"
        Me.TxtSaldo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.TxtSaldo.Properties.Mask.EditMask = "n"
        Me.TxtSaldo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtSaldo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtSaldo.Properties.ReadOnly = True
        Me.TxtSaldo.Properties.ValidateOnEnterKey = True
        Me.TxtSaldo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtSaldo.Size = New System.Drawing.Size(190, 30)
        Me.TxtSaldo.TabIndex = 36
        Me.TxtSaldo.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseBackColor = True
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.HgiLabel3.Location = New System.Drawing.Point(0, 0)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(103, 20)
        Me.HgiLabel3.TabIndex = 0
        Me.HgiLabel3.Text = "Valores Caja"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'FrmAbrirCaja
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(856, 534)
        Me.ControlBox = False
        Me.Controls.Add(Me.PanelEstadoCaja)
        Me.Controls.Add(Me.HgiLabel13)
        Me.Controls.Add(Me.HgiMTextObs)
        Me.Controls.Add(Me.HgiLabel9)
        Me.Controls.Add(Me.HgiTextDocRef)
        Me.Controls.Add(Me.HgiLabel1)
        Me.Controls.Add(Me.HgiBtnCancelar)
        Me.Controls.Add(Me.HgiBtnOperacionCaja)
        Me.Controls.Add(Me.TblUsuario)
        Me.Controls.Add(Me.TblCaja)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.HgiGridMovCaja)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Location = New System.Drawing.Point(4, 23)
        Me.LookAndFeel.SkinName = "Black"
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmAbrirCaja"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Abrir Caja"
        CType(Me.HgiGridMovCaja, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.HgiMTextObs.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextDocRef.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEstadoCaja.ResumeLayout(False)
        Me.PanelEstadoCaja.PerformLayout()
        CType(Me.HgiTextBase.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVentas1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRecaudos1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TextCreditos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRetiros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSaldo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TblUsuario As FworkHgi.HgiComboTabla
    Friend WithEvents TblCaja As FworkHgi.HgiComboTabla
    Public WithEvents HgiGridMovCaja As DevExpress.XtraGrid.GridControl
    Public WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents HgiLblTitulo As FworkHgi.HgiLabel
    Friend WithEvents HgiBtnOperacionCaja As FworkHgi.HgiBoton
    Friend WithEvents HgiBtnCancelar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
    Friend WithEvents HgiMTextObs As FworkHgi.HgiMemoText
    Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
    Friend WithEvents HgiTextDocRef As FworkHgi.HgiText
    Private WithEvents RectangleShape6 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape5 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape4 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape3 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape1 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape2 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape10 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape9 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape8 As PowerPacks.RectangleShape
    Private WithEvents RectangleShape7 As PowerPacks.RectangleShape
	Friend WithEvents PanelEstadoCaja As Panel
	Friend WithEvents LblBase As HgiLabel
	Friend WithEvents HgiTextBase As HgiText
	Friend WithEvents LblVentas As HgiLabel
	Friend WithEvents TxtVentas1 As HgiText
	Friend WithEvents LblRecaudos As HgiLabel
	Friend WithEvents TxtRecaudos1 As HgiText
	Friend WithEvents LblCredito As HgiLabel
	Friend WithEvents TextCreditos As HgiText
	Friend WithEvents LblRetiros As HgiLabel
	Friend WithEvents TxtRetiros As HgiText
	Friend WithEvents LblSaldo As HgiLabel
	Friend WithEvents TxtSaldo As HgiText
	Friend WithEvents HgiLabel3 As HgiLabel

#End Region
End Class