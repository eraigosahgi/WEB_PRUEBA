Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmMovCajas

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
        Dim GridLevelNode1 As DevExpress.XtraGrid.GridLevelNode = New DevExpress.XtraGrid.GridLevelNode()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMovCajas))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.GridViewLevel1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.DgrMovCaja1 = New DevExpress.XtraGrid.GridControl()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiChkEstado = New FworkHgi.HgiCheck()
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
        Me.HgiBtnCerrarCaja = New FworkHgi.HgiBoton()
        Me.HgiBtnRetiroParcial = New FworkHgi.HgiBoton()
        Me.HgiBtnAbrirCaja = New FworkHgi.HgiBoton()
        Me.HgiCTCaja = New FworkHgi.HgiComboTabla()
        Me.HgiCTUsuario = New FworkHgi.HgiComboTabla()
        Me.HgiFechaI = New FworkHgi.HgiFecha()
        Me.HgiFechaF = New FworkHgi.HgiFecha()
        Me.PanelEstadoCaja = New System.Windows.Forms.Panel()
        Me.LblBase = New FworkHgi.HgiLabel()
        Me.HgiTextBase = New FworkHgi.HgiText()
        Me.LblVentas = New FworkHgi.HgiLabel()
        Me.TxtVentas = New FworkHgi.HgiText()
        Me.LblRecaudos = New FworkHgi.HgiLabel()
        Me.TxtRecaudos = New FworkHgi.HgiText()
        Me.LblCredito = New FworkHgi.HgiLabel()
        Me.HgiTextCreditos = New FworkHgi.HgiText()
        Me.LblRetiros = New FworkHgi.HgiLabel()
        Me.HgiTextRetiros = New FworkHgi.HgiText()
        Me.LblSaldo = New FworkHgi.HgiLabel()
        Me.TxtSaldo = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.HgiFechaApertura = New FworkHgi.HgiFecha()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.HgiFechaCierre = New FworkHgi.HgiFecha()
        Me.HgiTextUsuarioA = New FworkHgi.HgiText()
        Me.HgiTextUsuarioC = New FworkHgi.HgiText()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.HoraC = New DevExpress.XtraEditors.TimeEdit()
        Me.HoraA = New DevExpress.XtraEditors.TimeEdit()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.GridViewLevel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrMovCaja1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiChkEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.HgiFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEstadoCaja.SuspendLayout()
        CType(Me.HgiTextBase.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVentas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtRecaudos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextCreditos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextRetiros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSaldo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        CType(Me.HgiFechaApertura.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaApertura.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaCierre.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiFechaCierre.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextUsuarioA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextUsuarioC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HoraC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HoraA.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GridViewLevel1
        '
        Me.GridViewLevel1.Appearance.GroupPanel.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridViewLevel1.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White
        Me.GridViewLevel1.Appearance.GroupPanel.Options.UseBackColor = True
        Me.GridViewLevel1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridViewLevel1.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.White
        Me.GridViewLevel1.Appearance.HeaderPanel.Options.UseBackColor = True
        Me.GridViewLevel1.Appearance.Row.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridViewLevel1.Appearance.Row.BackColor2 = System.Drawing.Color.White
        Me.GridViewLevel1.Appearance.Row.Options.UseBackColor = True
        Me.GridViewLevel1.GridControl = Me.DgrMovCaja1
        Me.GridViewLevel1.IndicatorWidth = 30
        Me.GridViewLevel1.Name = "GridViewLevel1"
        Me.GridViewLevel1.OptionsBehavior.Editable = False
        '
        'DgrMovCaja1
        '
        Me.DgrMovCaja1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DgrMovCaja1.EmbeddedNavigator.Text = "barra de despalzamiento"
        GridLevelNode1.LevelTemplate = Me.GridViewLevel1
        GridLevelNode1.RelationName = "Level1"
        Me.DgrMovCaja1.LevelTree.Nodes.AddRange(New DevExpress.XtraGrid.GridLevelNode() {GridLevelNode1})
        Me.DgrMovCaja1.Location = New System.Drawing.Point(0, 375)
        Me.DgrMovCaja1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrMovCaja1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrMovCaja1.MainView = Me.GridView1
        Me.DgrMovCaja1.Name = "DgrMovCaja1"
        Me.DgrMovCaja1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemLookUpEdit1})
        Me.DgrMovCaja1.Size = New System.Drawing.Size(1020, 209)
        Me.DgrMovCaja1.TabIndex = 2
        Me.DgrMovCaja1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1, Me.GridViewLevel1})
        '
        'GridView1
        '
        Me.GridView1.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.HeaderPanel.Options.UseFont = True
        Me.GridView1.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GridView1.Appearance.Row.Options.UseFont = True
        Me.GridView1.Appearance.SelectedRow.BackColor = System.Drawing.Color.LightSteelBlue
        Me.GridView1.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black
        Me.GridView1.Appearance.SelectedRow.Options.UseBackColor = True
        Me.GridView1.Appearance.SelectedRow.Options.UseForeColor = True
        Me.GridView1.GridControl = Me.DgrMovCaja1
        Me.GridView1.IndicatorWidth = 30
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsDetail.EnableMasterViewMode = False
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.UserDefined
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        Me.RepositoryItemCheckEdit1.PictureChecked = CType(resources.GetObject("RepositoryItemCheckEdit1.PictureChecked"), System.Drawing.Image)
        Me.RepositoryItemCheckEdit1.PictureUnchecked = CType(resources.GetObject("RepositoryItemCheckEdit1.PictureUnchecked"), System.Drawing.Image)
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name1", "Name1", 56, DevExpress.Utils.FormatType.None, "", True, DevExpress.Utils.HorzAlignment.Near), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name8", "Name8"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Name9", "Name9")})
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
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
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.HgiLabel3.Location = New System.Drawing.Point(0, 0)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(97, 20)
        Me.HgiLabel3.TabIndex = 0
        Me.HgiLabel3.Text = "Estado Caja"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'HgiChkEstado
        '
        Me.HgiChkEstado.DeshabilitaM = True
        Me.HgiChkEstado.Location = New System.Drawing.Point(71, 23)
        Me.HgiChkEstado.Name = "HgiChkEstado"
        Me.HgiChkEstado.P_Edicion = CType(1, Byte)
        Me.HgiChkEstado.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiChkEstado.Properties.Appearance.Options.UseFont = True
        Me.HgiChkEstado.Properties.AutoHeight = False
        Me.HgiChkEstado.Properties.AutoWidth = True
        Me.HgiChkEstado.Properties.Caption = ""
        Me.HgiChkEstado.Properties.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.UserDefined
        Me.HgiChkEstado.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiChkEstado.Properties.PictureChecked = CType(resources.GetObject("HgiChkEstado.Properties.PictureChecked"), System.Drawing.Image)
        Me.HgiChkEstado.Properties.PictureUnchecked = CType(resources.GetObject("HgiChkEstado.Properties.PictureUnchecked"), System.Drawing.Image)
        Me.HgiChkEstado.Properties.ReadOnly = True
        Me.HgiChkEstado.Size = New System.Drawing.Size(52, 52)
        ToolTipTitleItem1.Text = "HGINET POS"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Activa alarma por tope de venta en la caja, para indicar recogida de dinero."
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.HgiChkEstado.SuperTip = SuperToolTip1
        Me.HgiChkEstado.TabIndex = 20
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
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Panel1.Controls.Add(Me.HgiBtnCerrarCaja)
        Me.Panel1.Controls.Add(Me.HgiBtnRetiroParcial)
        Me.Panel1.Controls.Add(Me.HgiBtnAbrirCaja)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 243)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(828, 79)
        Me.Panel1.TabIndex = 1
        '
        'HgiBtnCerrarCaja
        '
        Me.HgiBtnCerrarCaja.DeshabilitaM = True
        Me.HgiBtnCerrarCaja.Image = CType(resources.GetObject("HgiBtnCerrarCaja.Image"), System.Drawing.Image)
        Me.HgiBtnCerrarCaja.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.HgiBtnCerrarCaja.Location = New System.Drawing.Point(518, 0)
        Me.HgiBtnCerrarCaja.Name = "HgiBtnCerrarCaja"
        Me.HgiBtnCerrarCaja.Oculta = False
        Me.HgiBtnCerrarCaja.P_Edicion = CType(1, Byte)
        Me.HgiBtnCerrarCaja.Size = New System.Drawing.Size(138, 79)
        Me.HgiBtnCerrarCaja.TabIndex = 4
        Me.HgiBtnCerrarCaja.Text = "Cerrar Caja"
        '
        'HgiBtnRetiroParcial
        '
        Me.HgiBtnRetiroParcial.DeshabilitaM = True
        Me.HgiBtnRetiroParcial.Image = CType(resources.GetObject("HgiBtnRetiroParcial.Image"), System.Drawing.Image)
        Me.HgiBtnRetiroParcial.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.HgiBtnRetiroParcial.Location = New System.Drawing.Point(387, 0)
        Me.HgiBtnRetiroParcial.Name = "HgiBtnRetiroParcial"
        Me.HgiBtnRetiroParcial.Oculta = False
        Me.HgiBtnRetiroParcial.P_Edicion = CType(1, Byte)
        Me.HgiBtnRetiroParcial.Size = New System.Drawing.Size(131, 79)
        Me.HgiBtnRetiroParcial.TabIndex = 3
        Me.HgiBtnRetiroParcial.Text = "Retiro Parcial"
        '
        'HgiBtnAbrirCaja
        '
        Me.HgiBtnAbrirCaja.Appearance.Options.UseTextOptions = True
        Me.HgiBtnAbrirCaja.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.HgiBtnAbrirCaja.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center
        Me.HgiBtnAbrirCaja.DeshabilitaM = True
        Me.HgiBtnAbrirCaja.Image = CType(resources.GetObject("HgiBtnAbrirCaja.Image"), System.Drawing.Image)
        Me.HgiBtnAbrirCaja.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.HgiBtnAbrirCaja.Location = New System.Drawing.Point(250, 0)
        Me.HgiBtnAbrirCaja.Name = "HgiBtnAbrirCaja"
        Me.HgiBtnAbrirCaja.Oculta = False
        Me.HgiBtnAbrirCaja.P_Edicion = CType(1, Byte)
        Me.HgiBtnAbrirCaja.Size = New System.Drawing.Size(137, 79)
        Me.HgiBtnAbrirCaja.TabIndex = 2
        Me.HgiBtnAbrirCaja.Text = "Abrir Caja"
        '
        'HgiCTCaja
        '
        Me.HgiCTCaja._EsConsulta = False
        Me.HgiCTCaja._EsGrid = False
        Me.HgiCTCaja._EsPersonaliza = False
        Me.HgiCTCaja._EsTactil = False
        Me.HgiCTCaja.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTCaja.CampoClave1 = Nothing
        Me.HgiCTCaja.CampoDes = Nothing
        Me.HgiCTCaja.Location = New System.Drawing.Point(243, 20)
        Me.HgiCTCaja.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTCaja.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTCaja.Name = "HgiCTCaja"
        Me.HgiCTCaja.P_Edicion = CType(1, Byte)
        Me.HgiCTCaja.P_STT = Nothing
        Me.HgiCTCaja.P_Tooltip = Nothing
        Me.HgiCTCaja.PReadOnly = False
        Me.HgiCTCaja.Size = New System.Drawing.Size(409, 20)
        Me.HgiCTCaja.TabIndex = 0
        Me.HgiCTCaja.Tabla = "TblCajas"
        Me.HgiCTCaja.titulo = "Caja"
        '
        'HgiCTUsuario
        '
        Me.HgiCTUsuario._EsConsulta = False
        Me.HgiCTUsuario._EsGrid = False
        Me.HgiCTUsuario._EsPersonaliza = False
        Me.HgiCTUsuario._EsTactil = False
        Me.HgiCTUsuario.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTUsuario.CampoClave1 = Nothing
        Me.HgiCTUsuario.CampoDes = Nothing
        Me.HgiCTUsuario.Location = New System.Drawing.Point(243, 46)
        Me.HgiCTUsuario.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTUsuario.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTUsuario.Name = "HgiCTUsuario"
        Me.HgiCTUsuario.P_Edicion = CType(1, Byte)
        Me.HgiCTUsuario.P_STT = Nothing
        Me.HgiCTUsuario.P_Tooltip = Nothing
        Me.HgiCTUsuario.PReadOnly = False
        Me.HgiCTUsuario.Size = New System.Drawing.Size(407, 20)
        Me.HgiCTUsuario.TabIndex = 1
        Me.HgiCTUsuario.Tabla = "TblUsuarios"
        Me.HgiCTUsuario.titulo = "Usuario"
        '
        'HgiFechaI
        '
        Me.HgiFechaI.EditValue = Nothing
        Me.HgiFechaI.EnterMoveNextControl = True
        Me.HgiFechaI.Location = New System.Drawing.Point(46, 18)
        Me.HgiFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaI.Name = "HgiFechaI"
        Me.HgiFechaI.P_Defecto = CType(0, Byte)
        Me.HgiFechaI.P_HgiNavegar = Nothing
        Me.HgiFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaI.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaI.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiFechaI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.HgiFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaI.Size = New System.Drawing.Size(115, 20)
        Me.HgiFechaI.TabIndex = 2
        '
        'HgiFechaF
        '
        Me.HgiFechaF.EditValue = Nothing
        Me.HgiFechaF.EnterMoveNextControl = True
        Me.HgiFechaF.Location = New System.Drawing.Point(217, 18)
        Me.HgiFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaF.Name = "HgiFechaF"
        Me.HgiFechaF.P_Defecto = CType(0, Byte)
        Me.HgiFechaF.P_HgiNavegar = Nothing
        Me.HgiFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaF.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaF.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiFechaF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.HgiFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaF.Size = New System.Drawing.Size(115, 20)
        Me.HgiFechaF.TabIndex = 3
        '
        'PanelEstadoCaja
        '
        Me.PanelEstadoCaja.BackColor = System.Drawing.Color.White
        Me.PanelEstadoCaja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelEstadoCaja.Controls.Add(Me.LblBase)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiTextBase)
        Me.PanelEstadoCaja.Controls.Add(Me.LblVentas)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtVentas)
        Me.PanelEstadoCaja.Controls.Add(Me.LblRecaudos)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtRecaudos)
        Me.PanelEstadoCaja.Controls.Add(Me.LblCredito)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiTextCreditos)
        Me.PanelEstadoCaja.Controls.Add(Me.LblRetiros)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiTextRetiros)
        Me.PanelEstadoCaja.Controls.Add(Me.LblSaldo)
        Me.PanelEstadoCaja.Controls.Add(Me.TxtSaldo)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiLabel3)
        Me.PanelEstadoCaja.Controls.Add(Me.HgiChkEstado)
        Me.PanelEstadoCaja.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelEstadoCaja.Location = New System.Drawing.Point(828, 0)
        Me.PanelEstadoCaja.Name = "PanelEstadoCaja"
        Me.PanelEstadoCaja.Size = New System.Drawing.Size(192, 375)
        Me.PanelEstadoCaja.TabIndex = 27
        '
        'LblBase
        '
        Me.LblBase.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblBase.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblBase.Location = New System.Drawing.Point(0, 90)
        Me.LblBase.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblBase.Name = "LblBase"
        Me.LblBase.P_Defecto = CType(0, Byte)
        Me.LblBase.P_Edicion = CType(1, Byte)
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
        Me.HgiTextBase.Location = New System.Drawing.Point(0, 110)
        Me.HgiTextBase.Name = "HgiTextBase"
        Me.HgiTextBase.P_Defecto = CType(0, Byte)
        Me.HgiTextBase.P_Edicion = CType(1, Byte)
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
        Me.LblVentas.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblVentas.Location = New System.Drawing.Point(0, 136)
        Me.LblVentas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblVentas.Name = "LblVentas"
        Me.LblVentas.P_Defecto = CType(0, Byte)
        Me.LblVentas.P_Edicion = CType(1, Byte)
        Me.LblVentas.Size = New System.Drawing.Size(71, 20)
        Me.LblVentas.TabIndex = 43
        Me.LblVentas.Text = "Ventas(+)"
        Me.LblVentas.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVentas
        '
        Me.TxtVentas.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVentas.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtVentas.EditValue = "0"
        Me.TxtVentas.EnterMoveNextControl = True
        Me.TxtVentas.Location = New System.Drawing.Point(0, 156)
        Me.TxtVentas.Name = "TxtVentas"
        Me.TxtVentas.P_Defecto = CType(0, Byte)
        Me.TxtVentas.P_Edicion = CType(1, Byte)
        Me.TxtVentas.P_HgiNavegar = Nothing
        Me.TxtVentas.P_Muestra = False
        Me.TxtVentas.P_Tabla = ""
        Me.TxtVentas.Properties.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.TxtVentas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVentas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas.Properties.Appearance.Options.UseBackColor = True
        Me.TxtVentas.Properties.Appearance.Options.UseFont = True
        Me.TxtVentas.Properties.Appearance.Options.UseForeColor = True
        Me.TxtVentas.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVentas.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtVentas.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtVentas.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtVentas.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtVentas.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtVentas.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtVentas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtVentas.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtVentas.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtVentas.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtVentas.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVentas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtVentas.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtVentas.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtVentas.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtVentas.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVentas.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVentas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVentas.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TxtVentas.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.TxtVentas.Properties.Mask.EditMask = "n"
        Me.TxtVentas.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVentas.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVentas.Properties.ReadOnly = True
        Me.TxtVentas.Properties.ValidateOnEnterKey = True
        Me.TxtVentas.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVentas.Size = New System.Drawing.Size(190, 26)
        Me.TxtVentas.TabIndex = 42
        Me.TxtVentas.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblRecaudos
        '
        Me.LblRecaudos.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecaudos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblRecaudos.Location = New System.Drawing.Point(0, 182)
        Me.LblRecaudos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRecaudos.Name = "LblRecaudos"
        Me.LblRecaudos.P_Defecto = CType(0, Byte)
        Me.LblRecaudos.P_Edicion = CType(1, Byte)
        Me.LblRecaudos.Size = New System.Drawing.Size(91, 20)
        Me.LblRecaudos.TabIndex = 41
        Me.LblRecaudos.Text = "Recaudos(+)"
        Me.LblRecaudos.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtRecaudos
        '
        Me.TxtRecaudos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtRecaudos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TxtRecaudos.EditValue = "0"
        Me.TxtRecaudos.EnterMoveNextControl = True
        Me.TxtRecaudos.Location = New System.Drawing.Point(0, 202)
        Me.TxtRecaudos.Name = "TxtRecaudos"
        Me.TxtRecaudos.P_Defecto = CType(0, Byte)
        Me.TxtRecaudos.P_Edicion = CType(1, Byte)
        Me.TxtRecaudos.P_HgiNavegar = Nothing
        Me.TxtRecaudos.P_Muestra = False
        Me.TxtRecaudos.P_Tabla = ""
        Me.TxtRecaudos.Properties.Appearance.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtRecaudos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRecaudos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos.Properties.Appearance.Options.UseBackColor = True
        Me.TxtRecaudos.Properties.Appearance.Options.UseFont = True
        Me.TxtRecaudos.Properties.Appearance.Options.UseForeColor = True
        Me.TxtRecaudos.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtRecaudos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtRecaudos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.TxtRecaudos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtRecaudos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.TxtRecaudos.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.TxtRecaudos.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtRecaudos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtRecaudos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtRecaudos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtRecaudos.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.TxtRecaudos.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.TxtRecaudos.Properties.Mask.EditMask = "n"
        Me.TxtRecaudos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtRecaudos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtRecaudos.Properties.ReadOnly = True
        Me.TxtRecaudos.Properties.ValidateOnEnterKey = True
        Me.TxtRecaudos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtRecaudos.Size = New System.Drawing.Size(190, 26)
        Me.TxtRecaudos.TabIndex = 40
        Me.TxtRecaudos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblCredito
        '
        Me.LblCredito.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCredito.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblCredito.Location = New System.Drawing.Point(0, 228)
        Me.LblCredito.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCredito.Name = "LblCredito"
        Me.LblCredito.P_Defecto = CType(0, Byte)
        Me.LblCredito.P_Edicion = CType(1, Byte)
        Me.LblCredito.Size = New System.Drawing.Size(121, 20)
        Me.LblCredito.TabIndex = 45
        Me.LblCredito.Text = "Ventas Crédito(-)"
        Me.LblCredito.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextCreditos
        '
        Me.HgiTextCreditos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextCreditos.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiTextCreditos.EditValue = "0"
        Me.HgiTextCreditos.EnterMoveNextControl = True
        Me.HgiTextCreditos.Location = New System.Drawing.Point(0, 248)
        Me.HgiTextCreditos.Name = "HgiTextCreditos"
        Me.HgiTextCreditos.P_Defecto = CType(0, Byte)
        Me.HgiTextCreditos.P_Edicion = CType(1, Byte)
        Me.HgiTextCreditos.P_HgiNavegar = Nothing
        Me.HgiTextCreditos.P_Muestra = False
        Me.HgiTextCreditos.P_Tabla = ""
        Me.HgiTextCreditos.Properties.Appearance.BackColor = System.Drawing.Color.Red
        Me.HgiTextCreditos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextCreditos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextCreditos.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextCreditos.Properties.Appearance.Options.UseFont = True
        Me.HgiTextCreditos.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextCreditos.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextCreditos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextCreditos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextCreditos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextCreditos.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiTextCreditos.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.HgiTextCreditos.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.HgiTextCreditos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextCreditos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextCreditos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextCreditos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextCreditos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextCreditos.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.HgiTextCreditos.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextCreditos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextCreditos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextCreditos.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.HgiTextCreditos.Properties.EditFormat.FormatString = "{0:#,#}"
        Me.HgiTextCreditos.Properties.Mask.EditMask = "n"
        Me.HgiTextCreditos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.HgiTextCreditos.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.HgiTextCreditos.Properties.ReadOnly = True
        Me.HgiTextCreditos.Properties.ValidateOnEnterKey = True
        Me.HgiTextCreditos.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.HgiTextCreditos.Size = New System.Drawing.Size(190, 26)
        Me.HgiTextCreditos.TabIndex = 44
        Me.HgiTextCreditos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblRetiros
        '
        Me.LblRetiros.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblRetiros.Location = New System.Drawing.Point(0, 274)
        Me.LblRetiros.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblRetiros.Name = "LblRetiros"
        Me.LblRetiros.P_Defecto = CType(0, Byte)
        Me.LblRetiros.P_Edicion = CType(1, Byte)
        Me.LblRetiros.Size = New System.Drawing.Size(67, 20)
        Me.LblRetiros.TabIndex = 39
        Me.LblRetiros.Text = "Retiros(-)"
        Me.LblRetiros.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextRetiros
        '
        Me.HgiTextRetiros.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiTextRetiros.EditValue = "0"
        Me.HgiTextRetiros.EnterMoveNextControl = True
        Me.HgiTextRetiros.Location = New System.Drawing.Point(0, 294)
        Me.HgiTextRetiros.Name = "HgiTextRetiros"
        Me.HgiTextRetiros.P_Defecto = CType(0, Byte)
        Me.HgiTextRetiros.P_Edicion = CType(1, Byte)
        Me.HgiTextRetiros.P_HgiNavegar = Nothing
        Me.HgiTextRetiros.P_Muestra = False
        Me.HgiTextRetiros.P_Tabla = ""
        Me.HgiTextRetiros.Properties.Appearance.BackColor = System.Drawing.Color.Red
        Me.HgiTextRetiros.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextRetiros.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextRetiros.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextRetiros.Properties.Appearance.Options.UseFont = True
        Me.HgiTextRetiros.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextRetiros.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextRetiros.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextRetiros.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.HgiTextRetiros.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextRetiros.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.HgiTextRetiros.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.HgiTextRetiros.Properties.AppearanceDisabled.Options.UseTextOptions = True
        Me.HgiTextRetiros.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextRetiros.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextRetiros.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextRetiros.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextRetiros.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextRetiros.Properties.AppearanceFocused.Options.UseTextOptions = True
        Me.HgiTextRetiros.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.Options.UseFont = True
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextRetiros.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiTextRetiros.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextRetiros.Properties.DisplayFormat.FormatString = "{0:#,#}"
        Me.HgiTextRetiros.Properties.Mask.EditMask = "n"
        Me.HgiTextRetiros.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.HgiTextRetiros.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.HgiTextRetiros.Properties.ReadOnly = True
        Me.HgiTextRetiros.Properties.ValidateOnEnterKey = True
        Me.HgiTextRetiros.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.HgiTextRetiros.Size = New System.Drawing.Size(190, 26)
        Me.HgiTextRetiros.TabIndex = 38
        Me.HgiTextRetiros.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblSaldo
        '
        Me.LblSaldo.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSaldo.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblSaldo.Location = New System.Drawing.Point(0, 320)
        Me.LblSaldo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblSaldo.Name = "LblSaldo"
        Me.LblSaldo.P_Defecto = CType(0, Byte)
        Me.LblSaldo.P_Edicion = CType(1, Byte)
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
        Me.TxtSaldo.Location = New System.Drawing.Point(0, 343)
        Me.TxtSaldo.Name = "TxtSaldo"
        Me.TxtSaldo.P_Defecto = CType(0, Byte)
        Me.TxtSaldo.P_Edicion = CType(1, Byte)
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
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(3, 18)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel1.TabIndex = 28
        Me.HgiLabel1.Text = "Desde"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Location = New System.Drawing.Point(174, 18)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = CType(1, Byte)
        Me.HgiLabel9.Size = New System.Drawing.Size(28, 20)
        Me.HgiLabel9.TabIndex = 29
        Me.HgiLabel9.Text = "Hasta"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.Silver
        Me.Panel3.Controls.Add(Me.LabelControl1)
        Me.Panel3.Controls.Add(Me.HgiFechaI)
        Me.Panel3.Controls.Add(Me.HgiLabel9)
        Me.Panel3.Controls.Add(Me.HgiFechaF)
        Me.Panel3.Controls.Add(Me.HgiLabel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel3.Location = New System.Drawing.Point(0, 322)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(828, 53)
        Me.Panel3.TabIndex = 30
        '
        'LabelControl1
        '
        Me.LabelControl1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelControl1.Location = New System.Drawing.Point(0, 0)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(153, 13)
        Me.LabelControl1.TabIndex = 0
        Me.LabelControl1.Text = "Consulta Movimientos Caja"
        '
        'HgiFechaApertura
        '
        Me.HgiFechaApertura.EditValue = Nothing
        Me.HgiFechaApertura.EnterMoveNextControl = True
        Me.HgiFechaApertura.Location = New System.Drawing.Point(193, 112)
        Me.HgiFechaApertura.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaApertura.Name = "HgiFechaApertura"
        Me.HgiFechaApertura.P_Defecto = CType(0, Byte)
        Me.HgiFechaApertura.P_HgiNavegar = Nothing
        Me.HgiFechaApertura.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaApertura.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaApertura.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiFechaApertura.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.HgiFechaApertura.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaApertura.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaApertura.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaApertura.Properties.ReadOnly = True
        Me.HgiFechaApertura.Size = New System.Drawing.Size(115, 20)
        Me.HgiFechaApertura.TabIndex = 31
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(90, 112)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(90, 20)
        Me.HgiLabel4.TabIndex = 32
        Me.HgiLabel4.Text = "Fecha de Apertura"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiFechaCierre
        '
        Me.HgiFechaCierre.EditValue = Nothing
        Me.HgiFechaCierre.EnterMoveNextControl = True
        Me.HgiFechaCierre.Location = New System.Drawing.Point(537, 108)
        Me.HgiFechaCierre.MinimumSize = New System.Drawing.Size(75, 20)
        Me.HgiFechaCierre.Name = "HgiFechaCierre"
        Me.HgiFechaCierre.P_Defecto = CType(0, Byte)
        Me.HgiFechaCierre.P_HgiNavegar = Nothing
        Me.HgiFechaCierre.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiFechaCierre.Properties.Appearance.Options.UseFont = True
        Me.HgiFechaCierre.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiFechaCierre.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.HgiFechaCierre.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiFechaCierre.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiFechaCierre.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HgiFechaCierre.Properties.ReadOnly = True
        Me.HgiFechaCierre.Size = New System.Drawing.Size(115, 20)
        Me.HgiFechaCierre.TabIndex = 33
        '
        'HgiTextUsuarioA
        '
        Me.HgiTextUsuarioA.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextUsuarioA.EnterMoveNextControl = True
        Me.HgiTextUsuarioA.Location = New System.Drawing.Point(193, 137)
        Me.HgiTextUsuarioA.Name = "HgiTextUsuarioA"
        Me.HgiTextUsuarioA.P_Defecto = CType(0, Byte)
        Me.HgiTextUsuarioA.P_Edicion = CType(1, Byte)
        Me.HgiTextUsuarioA.P_HgiNavegar = Nothing
        Me.HgiTextUsuarioA.P_Muestra = False
        Me.HgiTextUsuarioA.P_Tabla = ""
        Me.HgiTextUsuarioA.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextUsuarioA.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextUsuarioA.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextUsuarioA.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextUsuarioA.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextUsuarioA.Properties.ReadOnly = True
        Me.HgiTextUsuarioA.Size = New System.Drawing.Size(208, 18)
        Me.HgiTextUsuarioA.TabIndex = 35
        Me.HgiTextUsuarioA.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiTextUsuarioC
        '
        Me.HgiTextUsuarioC.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextUsuarioC.EnterMoveNextControl = True
        Me.HgiTextUsuarioC.Location = New System.Drawing.Point(537, 133)
        Me.HgiTextUsuarioC.Name = "HgiTextUsuarioC"
        Me.HgiTextUsuarioC.P_Defecto = CType(0, Byte)
        Me.HgiTextUsuarioC.P_Edicion = CType(1, Byte)
        Me.HgiTextUsuarioC.P_HgiNavegar = Nothing
        Me.HgiTextUsuarioC.P_Muestra = False
        Me.HgiTextUsuarioC.P_Tabla = ""
        Me.HgiTextUsuarioC.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextUsuarioC.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextUsuarioC.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextUsuarioC.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextUsuarioC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiTextUsuarioC.Properties.ReadOnly = True
        Me.HgiTextUsuarioC.Size = New System.Drawing.Size(210, 18)
        Me.HgiTextUsuarioC.TabIndex = 36
        Me.HgiTextUsuarioC.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Location = New System.Drawing.Point(90, 133)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = CType(1, Byte)
        Me.HgiLabel10.Size = New System.Drawing.Size(82, 20)
        Me.HgiLabel10.TabIndex = 37
        Me.HgiLabel10.Text = "Usuario Apertura"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Location = New System.Drawing.Point(436, 108)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = CType(1, Byte)
        Me.HgiLabel11.Size = New System.Drawing.Size(76, 20)
        Me.HgiLabel11.TabIndex = 38
        Me.HgiLabel11.Text = "Fecha de Cierre"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Location = New System.Drawing.Point(436, 133)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = CType(1, Byte)
        Me.HgiLabel8.Size = New System.Drawing.Size(68, 20)
        Me.HgiLabel8.TabIndex = 39
        Me.HgiLabel8.Text = "Usuario Cierre"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HoraC
        '
        Me.HoraC.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
        Me.HoraC.EnterMoveNextControl = True
        Me.HoraC.Location = New System.Drawing.Point(658, 108)
        Me.HoraC.Name = "HoraC"
        Me.HoraC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HoraC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HoraC.Properties.ReadOnly = True
        Me.HoraC.Size = New System.Drawing.Size(89, 18)
        Me.HoraC.TabIndex = 41
        '
        'HoraA
        '
        Me.HoraA.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
        Me.HoraA.EnterMoveNextControl = True
        Me.HoraA.Location = New System.Drawing.Point(314, 112)
        Me.HoraA.Name = "HoraA"
        Me.HoraA.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HoraA.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HoraA.Properties.ReadOnly = True
        Me.HoraA.Size = New System.Drawing.Size(87, 18)
        Me.HoraA.TabIndex = 40
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.HgiFechaApertura)
        Me.GroupBox1.Controls.Add(Me.HoraC)
        Me.GroupBox1.Controls.Add(Me.HgiLabel4)
        Me.GroupBox1.Controls.Add(Me.HgiLabel8)
        Me.GroupBox1.Controls.Add(Me.HgiCTCaja)
        Me.GroupBox1.Controls.Add(Me.HgiCTUsuario)
        Me.GroupBox1.Controls.Add(Me.HoraA)
        Me.GroupBox1.Controls.Add(Me.HgiLabel10)
        Me.GroupBox1.Controls.Add(Me.HgiFechaCierre)
        Me.GroupBox1.Controls.Add(Me.HgiTextUsuarioC)
        Me.GroupBox1.Controls.Add(Me.HgiTextUsuarioA)
        Me.GroupBox1.Controls.Add(Me.HgiLabel11)
        Me.GroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(828, 176)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Último Movimiento de Caja"
        '
        'FrmMovCajas
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1020, 584)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.PanelEstadoCaja)
        Me.Controls.Add(Me.DgrMovCaja1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Location = New System.Drawing.Point(4, 23)
        Me.LookAndFeel.SkinName = "Black"
        Me.LookAndFeel.UseDefaultLookAndFeel = False
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmMovCajas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Movimientos de Caja"
        CType(Me.GridViewLevel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrMovCaja1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiChkEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.HgiFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEstadoCaja.ResumeLayout(False)
        Me.PanelEstadoCaja.PerformLayout()
        CType(Me.HgiTextBase.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVentas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtRecaudos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextCreditos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextRetiros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSaldo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        CType(Me.HgiFechaApertura.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaApertura.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaCierre.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiFechaCierre.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextUsuarioA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextUsuarioC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HoraC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HoraA.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
	Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiChkEstado As FworkHgi.HgiCheck
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents PanelEstadoCaja As System.Windows.Forms.Panel
    Friend WithEvents HgiFechaF As FworkHgi.HgiFecha
    Friend WithEvents HgiFechaI As FworkHgi.HgiFecha
    Friend WithEvents HgiCTUsuario As FworkHgi.HgiComboTabla
    Friend WithEvents HgiCTCaja As FworkHgi.HgiComboTabla
    Friend WithEvents HgiBtnCerrarCaja As FworkHgi.HgiBoton
    Friend WithEvents HgiBtnRetiroParcial As FworkHgi.HgiBoton
    Friend WithEvents HgiBtnAbrirCaja As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
    Friend WithEvents LblVentas As FworkHgi.HgiLabel
    Friend WithEvents TxtVentas As FworkHgi.HgiText
    Friend WithEvents LblRecaudos As FworkHgi.HgiLabel
    Friend WithEvents TxtRecaudos As FworkHgi.HgiText
    Friend WithEvents LblCredito As FworkHgi.HgiLabel
    Friend WithEvents HgiTextCreditos As FworkHgi.HgiText
    Friend WithEvents LblRetiros As FworkHgi.HgiLabel
    Friend WithEvents HgiTextRetiros As FworkHgi.HgiText
    Friend WithEvents LblSaldo As FworkHgi.HgiLabel
    Friend WithEvents TxtSaldo As FworkHgi.HgiText
    Friend WithEvents Panel3 As System.Windows.Forms.Panel
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents HgiTextUsuarioC As FworkHgi.HgiText
    Friend WithEvents HgiTextUsuarioA As FworkHgi.HgiText
    Friend WithEvents HgiFechaCierre As FworkHgi.HgiFecha
    Friend WithEvents HgiFechaApertura As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Public WithEvents GridViewLevel1 As DevExpress.XtraGrid.Views.Grid.GridView
    Public WithEvents DgrMovCaja1 As DevExpress.XtraGrid.GridControl
    Public WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Private WithEvents HoraC As DevExpress.XtraEditors.TimeEdit
    Private WithEvents HoraA As DevExpress.XtraEditors.TimeEdit
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents LblBase As FworkHgi.HgiLabel
    Friend WithEvents HgiTextBase As FworkHgi.HgiText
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

#End Region
End Class