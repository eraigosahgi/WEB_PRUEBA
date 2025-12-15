<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmGrafico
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
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGrafico))
        Dim PivotGridGroup1 As DevExpress.XtraPivotGrid.PivotGridGroup = New DevExpress.XtraPivotGrid.PivotGridGroup()
        Dim SideBySideBarSeriesLabel1 As DevExpress.XtraCharts.SideBySideBarSeriesLabel = New DevExpress.XtraCharts.SideBySideBarSeriesLabel()
        Dim ChartTitle1 As DevExpress.XtraCharts.ChartTitle = New DevExpress.XtraCharts.ChartTitle()
        Me.HgiPivotMes = New DevExpress.XtraPivotGrid.PivotGridField()
        Me.HgiCampoPivotTotal1 = New DevExpress.XtraPivotGrid.PivotGridField()
        Me.HgiCampoPivotTotalVariacion1 = New DevExpress.XtraPivotGrid.PivotGridField()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.RgPanel1 = New FworkHgi.HgiRadioGrupo()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.XtraTabPage1 = New DevExpress.XtraTab.XtraTabPage()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.LblFechaF1 = New FworkHgi.HgiLabel()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.ChkSubTotalFila = New FworkHgi.HgiCheck()
        Me.ChkTotalColumna = New FworkHgi.HgiCheck()
        Me.SpnTopN1 = New DevExpress.XtraEditors.SpinEdit()
        Me.ChkTopN = New FworkHgi.HgiCheck()
        Me.CboPlantilla = New FworkHgi.HgiCombo()
        Me.CboConsulta = New FworkHgi.HgiComboMultiple()
        Me.ChkAcumulaCol = New FworkHgi.HgiCheck()
        Me.ChkSubTotalColumna1 = New FworkHgi.HgiCheck()
        Me.TblInforme = New FworkHgi.HgiComboTabla()
        Me.ChkTotalFila = New FworkHgi.HgiCheck()
        Me.CboVariacion = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.CboCampos = New FworkHgi.HgiCombo()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.CmdEliminar = New System.Windows.Forms.Button()
        Me.CmdConsulta = New FworkHgi.HgiBoton()
        Me.CmdCargaCampo = New FworkHgi.HgiBoton()
        Me.CmdGrabar = New System.Windows.Forms.Button()
        Me.CboCampoVar = New FworkHgi.HgiCombo()
        Me.CboTotales = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.XtraTabPage2 = New DevExpress.XtraTab.XtraTabPage()
        Me.ChkSerieXColumna = New FworkHgi.HgiCheck()
        Me.ChkLeyenda = New FworkHgi.HgiCheck()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.LblPosicionEtiqueta = New FworkHgi.HgiLabel()
        Me.ChkMarcador = New FworkHgi.HgiCheck()
        Me.TxtTitulo = New FworkHgi.HgiText()
        Me.ChkBarra = New FworkHgi.HgiCheck()
        Me.ChkEtiquetas1 = New FworkHgi.HgiCheck()
        Me.CboComboApariencia = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.LblModoExpansion = New FworkHgi.HgiLabel()
        Me.CboColorSerie = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ChkValorComoPorcentaje1 = New FworkHgi.HgiCheck()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.CboModoExpansion = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.CboPosicionEtiqueta = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.txtDistancia1 = New DevExpress.XtraEditors.SpinEdit()
        Me.HgiComboColores = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.HgiCheckGraficarSeleccion = New DevExpress.XtraEditors.CheckEdit()
        Me.ToolTipController1 = New DevExpress.Utils.ToolTipController(Me.components)
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.HgiPanelSplit = New DevExpress.XtraEditors.SplitContainerControl()
        Me.HgiPivote1 = New DevExpress.XtraPivotGrid.PivotGridControl()
        Me.RepositoryItemComboBox1 = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.HgiGrafico = New DevExpress.XtraCharts.ChartControl()
        Me.BarraTipoGrafico1 = New DevExpress.XtraNavBar.NavBarControl()
        Me.NavGrupoExportarGrafico = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarGraficoPDF = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarGraficoHTML = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarGraficoEXCEL = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarGraficoJPEG = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarGraficoVISTA = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavGrupoBarras = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarBarras = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarras3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarrasApiladas = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarrasApiladas3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarrasApiladas100 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarrasApiladas1003D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBarras3DM = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavGrupoLineas = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarLineas = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarLineas3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarLineasPaso = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarLineasPaso3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarLineasSuavizadas = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarLineasSuavizadas3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarBurbuja = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarPuntos = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarILineasSwift = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavGrupoCircular = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarCircular = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarCircular3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAnillo = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAnillo3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarEmbudo = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarEmbudo3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavGrupoAreas = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarArea = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarArea3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaApilada = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaApilada3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaApilada100 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaApilada1003D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaSuave = New DevExpress.XtraNavBar.NavBarItem()
        Me.AreaSuave3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaSuaveApilada = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaSuaveApilada3D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaSuaveApilada100 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarAreaSuaveApilada1003D = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavGrupoDatos = New DevExpress.XtraNavBar.NavBarGroup()
        Me.NavBarDatosPDF = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarDatosHTML = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarDatosEXCEL = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarDatosRTF = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarDatosVISTA = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarItem1 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarItem2 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarItem3 = New DevExpress.XtraNavBar.NavBarItem()
        Me.NavBarItem4 = New DevExpress.XtraNavBar.NavBarItem()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.LkklñklñToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KjhjkhjkhjkhjkToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.KñllñlñToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.RgPanel1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.XtraTabPage1.SuspendLayout()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSubTotalFila.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkTotalColumna.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SpnTopN1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkTopN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPlantilla.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkAcumulaCol.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSubTotalColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkTotalFila.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboVariacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboCampos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboCampoVar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboTotales.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabPage2.SuspendLayout()
        CType(Me.ChkSerieXColumna.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkLeyenda.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkMarcador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTitulo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkBarra.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEtiquetas1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboComboApariencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColorSerie.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkValorComoPorcentaje1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboModoExpansion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPosicionEtiqueta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDistancia1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiComboColores.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiCheckGraficarSeleccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiPanelSplit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiPanelSplit.SuspendLayout()
        CType(Me.HgiPivote1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemComboBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiGrafico, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(SideBySideBarSeriesLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BarraTipoGrafico1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ContextMenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiPivotMes
        '
        Me.HgiPivotMes.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea
        Me.HgiPivotMes.AreaIndex = 0
        Me.HgiPivotMes.Caption = "Mes"
        Me.HgiPivotMes.GrandTotalText = "Total"
        Me.HgiPivotMes.GroupInterval = DevExpress.XtraPivotGrid.PivotGroupInterval.DateMonth
        Me.HgiPivotMes.ImageOptions.ImageIndex = 1
        Me.HgiPivotMes.Name = "HgiPivotMes"
        Me.HgiPivotMes.TotalsVisibility = DevExpress.XtraPivotGrid.PivotTotalsVisibility.CustomTotals
        Me.HgiPivotMes.UnboundFieldName = "PivotField1"
        '
        'HgiCampoPivotTotal1
        '
        Me.HgiCampoPivotTotal1.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea
        Me.HgiCampoPivotTotal1.AreaIndex = 1
        Me.HgiCampoPivotTotal1.Caption = "Total"
        Me.HgiCampoPivotTotal1.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.HgiCampoPivotTotal1.ExpandedInFieldsGroup = False
        Me.HgiCampoPivotTotal1.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.HgiCampoPivotTotal1.ImageOptions.ImageIndex = 2
        Me.HgiCampoPivotTotal1.Name = "HgiCampoPivotTotal1"
        Me.HgiCampoPivotTotal1.TotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.HgiCampoPivotTotal1.TotalValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.HgiCampoPivotTotal1.UnboundFieldName = "HgiCampoPivotTotal"
        Me.HgiCampoPivotTotal1.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        '
        'HgiCampoPivotTotalVariacion1
        '
        Me.HgiCampoPivotTotalVariacion1.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea
        Me.HgiCampoPivotTotalVariacion1.AreaIndex = 2
        Me.HgiCampoPivotTotalVariacion1.Caption = "Total Variación"
        Me.HgiCampoPivotTotalVariacion1.Name = "HgiCampoPivotTotalVariacion1"
        Me.HgiCampoPivotTotalVariacion1.Visible = False
        '
        'GroupControl2
        '
        Me.GroupControl2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.GroupControl2.Controls.Add(Me.RgPanel1)
        Me.GroupControl2.Controls.Add(Me.HgiTab1)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(1020, 120)
        Me.GroupControl2.TabIndex = 0
        Me.GroupControl2.Text = "Datos y filtros del cubo"
        '
        'RgPanel1
        '
        Me.RgPanel1.DeshabilitaM = True
        Me.RgPanel1.EditValue = 1
        Me.RgPanel1.Location = New System.Drawing.Point(140, 1)
        Me.RgPanel1.Name = "RgPanel1"
        Me.RgPanel1.P_Edicion = 1
        Me.RgPanel1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgPanel1.Properties.Appearance.Options.UseBackColor = True
        Me.RgPanel1.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Datos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Grafico"), New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Ambos")})
        Me.RgPanel1.Size = New System.Drawing.Size(166, 19)
        Me.RgPanel1.TabIndex = 1
        '
        'HgiTab1
        '
        Me.HgiTab1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.HgiTab1.Location = New System.Drawing.Point(2, 0)
        Me.HgiTab1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Style3D
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.XtraTabPage1
        Me.HgiTab1.Size = New System.Drawing.Size(1016, 118)
        Me.HgiTab1.TabIndex = 0
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.XtraTabPage1, Me.XtraTabPage2})
        Me.HgiTab1.TabStop = False
        '
        'XtraTabPage1
        '
        Me.XtraTabPage1.Controls.Add(Me.DatFechaI)
        Me.XtraTabPage1.Controls.Add(Me.LblFechaF1)
        Me.XtraTabPage1.Controls.Add(Me.DatFechaF)
        Me.XtraTabPage1.Controls.Add(Me.ChkSubTotalFila)
        Me.XtraTabPage1.Controls.Add(Me.ChkTotalColumna)
        Me.XtraTabPage1.Controls.Add(Me.SpnTopN1)
        Me.XtraTabPage1.Controls.Add(Me.ChkTopN)
        Me.XtraTabPage1.Controls.Add(Me.CboPlantilla)
        Me.XtraTabPage1.Controls.Add(Me.CboConsulta)
        Me.XtraTabPage1.Controls.Add(Me.ChkAcumulaCol)
        Me.XtraTabPage1.Controls.Add(Me.ChkSubTotalColumna1)
        Me.XtraTabPage1.Controls.Add(Me.TblInforme)
        Me.XtraTabPage1.Controls.Add(Me.ChkTotalFila)
        Me.XtraTabPage1.Controls.Add(Me.CboVariacion)
        Me.XtraTabPage1.Controls.Add(Me.HgiLabel1)
        Me.XtraTabPage1.Controls.Add(Me.CboCampos)
        Me.XtraTabPage1.Controls.Add(Me.HgiLabel7)
        Me.XtraTabPage1.Controls.Add(Me.HgiLabel3)
        Me.XtraTabPage1.Controls.Add(Me.HgiLabel8)
        Me.XtraTabPage1.Controls.Add(Me.CmdEliminar)
        Me.XtraTabPage1.Controls.Add(Me.CmdConsulta)
        Me.XtraTabPage1.Controls.Add(Me.CmdCargaCampo)
        Me.XtraTabPage1.Controls.Add(Me.CmdGrabar)
        Me.XtraTabPage1.Controls.Add(Me.CboCampoVar)
        Me.XtraTabPage1.Controls.Add(Me.CboTotales)
        Me.XtraTabPage1.Name = "XtraTabPage1"
        Me.XtraTabPage1.Size = New System.Drawing.Size(1012, 94)
        Me.XtraTabPage1.Tag = -1
        Me.XtraTabPage1.Text = "Datos"
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(291, 27)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaI.TabIndex = 11
        '
        'LblFechaF1
        '
        Me.LblFechaF1.Location = New System.Drawing.Point(373, 32)
        Me.LblFechaF1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFechaF1.Name = "LblFechaF1"
        Me.LblFechaF1.P_Defecto = CType(0, Byte)
        Me.LblFechaF1.P_Edicion = 1
        Me.LblFechaF1.Size = New System.Drawing.Size(6, 20)
        Me.LblFechaF1.TabIndex = 13
        Me.LblFechaF1.Text = "Y"
        Me.LblFechaF1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(382, 27)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0, Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(78, 20)
        Me.DatFechaF.TabIndex = 14
        '
        'ChkSubTotalFila
        '
        Me.ChkSubTotalFila.DeshabilitaM = True
        Me.ChkSubTotalFila.EditValue = True
        Me.ChkSubTotalFila.Location = New System.Drawing.Point(462, 31)
        Me.ChkSubTotalFila.Name = "ChkSubTotalFila"
        Me.ChkSubTotalFila.P_Edicion = 1
        Me.ChkSubTotalFila.Properties.AutoHeight = False
        Me.ChkSubTotalFila.Properties.AutoWidth = True
        Me.ChkSubTotalFila.Properties.Caption = "SubTotales Fila"
        Me.ChkSubTotalFila.Size = New System.Drawing.Size(94, 19)
        Me.ChkSubTotalFila.TabIndex = 25
        '
        'ChkTotalColumna
        '
        Me.ChkTotalColumna.DeshabilitaM = True
        Me.ChkTotalColumna.EditValue = True
        Me.ChkTotalColumna.Location = New System.Drawing.Point(462, 16)
        Me.ChkTotalColumna.Name = "ChkTotalColumna"
        Me.ChkTotalColumna.P_Edicion = 1
        Me.ChkTotalColumna.Properties.AutoHeight = False
        Me.ChkTotalColumna.Properties.AutoWidth = True
        Me.ChkTotalColumna.Properties.Caption = "Totales Columna"
        Me.ChkTotalColumna.Size = New System.Drawing.Size(101, 19)
        Me.ChkTotalColumna.TabIndex = 24
        '
        'SpnTopN1
        '
        Me.SpnTopN1.EditValue = New Decimal(New Integer() {5, 0, 0, 0})
        Me.SpnTopN1.Location = New System.Drawing.Point(747, 17)
        Me.SpnTopN1.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.SpnTopN1.Name = "SpnTopN1"
        Me.SpnTopN1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnTopN1.Properties.IsFloatValue = False
        Me.SpnTopN1.Properties.Mask.EditMask = "N00"
        Me.SpnTopN1.Properties.MaxValue = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.SpnTopN1.Properties.MinValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.SpnTopN1.Size = New System.Drawing.Size(39, 20)
        Me.SpnTopN1.TabIndex = 23
        '
        'ChkTopN
        '
        Me.ChkTopN.DeshabilitaM = True
        Me.ChkTopN.Location = New System.Drawing.Point(693, 18)
        Me.ChkTopN.Name = "ChkTopN"
        Me.ChkTopN.P_Edicion = 1
        Me.ChkTopN.Properties.AutoHeight = False
        Me.ChkTopN.Properties.AutoWidth = True
        Me.ChkTopN.Properties.Caption = "Top N"
        Me.ChkTopN.Size = New System.Drawing.Size(50, 19)
        Me.ChkTopN.TabIndex = 22
        '
        'CboPlantilla
        '
        Me.CboPlantilla.EnterMoveNextControl = True
        Me.CboPlantilla.Location = New System.Drawing.Point(77, 26)
        Me.CboPlantilla.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPlantilla.Name = "CboPlantilla"
        Me.CboPlantilla.P_Defecto = CType(0, Byte)
        Me.CboPlantilla.P_Edicion = 1
        Me.CboPlantilla.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPlantilla.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPlantilla.Properties.Appearance.Options.UseFont = True
        Me.CboPlantilla.Properties.Appearance.Options.UseForeColor = True
        Me.CboPlantilla.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPlantilla.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPlantilla.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPlantilla.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPlantilla.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPlantilla.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPlantilla.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPlantilla.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPlantilla.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPlantilla.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPlantilla.Properties.Sorted = True
        Me.CboPlantilla.Size = New System.Drawing.Size(139, 20)
        Me.CboPlantilla.TabIndex = 3
        Me.CboPlantilla.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboConsulta
        '
        Me.CboConsulta.EnterMoveNextControl = True
        Me.CboConsulta.Location = New System.Drawing.Point(77, 5)
        Me.CboConsulta.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboConsulta.Name = "CboConsulta"
        Me.CboConsulta.P_Defecto = CType(0, Byte)
        Me.CboConsulta.P_Edicion = 1
        Me.CboConsulta.P_HgiNavegar = Nothing
        Me.CboConsulta.P_OcultarColumna0 = True
        Me.CboConsulta.P_OcultarColumna2 = True
        Me.CboConsulta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboConsulta.Properties.Appearance.Options.UseFont = True
        Me.CboConsulta.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboConsulta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboConsulta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboConsulta.Size = New System.Drawing.Size(139, 20)
        Me.CboConsulta.TabIndex = 1
        '
        'ChkAcumulaCol
        '
        Me.ChkAcumulaCol.DeshabilitaM = True
        Me.ChkAcumulaCol.Location = New System.Drawing.Point(693, 1)
        Me.ChkAcumulaCol.Name = "ChkAcumulaCol"
        Me.ChkAcumulaCol.P_Edicion = 1
        Me.ChkAcumulaCol.Properties.AutoHeight = False
        Me.ChkAcumulaCol.Properties.AutoWidth = True
        Me.ChkAcumulaCol.Properties.Caption = "Acumula Columna"
        Me.ChkAcumulaCol.Size = New System.Drawing.Size(106, 19)
        ToolTipItem1.Text = "El Valor de la columna esta afectado por la columna anterior"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkAcumulaCol.SuperTip = SuperToolTip1
        Me.ChkAcumulaCol.TabIndex = 19
        '
        'ChkSubTotalColumna1
        '
        Me.ChkSubTotalColumna1.DeshabilitaM = True
        Me.ChkSubTotalColumna1.EditValue = True
        Me.ChkSubTotalColumna1.Location = New System.Drawing.Point(462, 0)
        Me.ChkSubTotalColumna1.Name = "ChkSubTotalColumna1"
        Me.ChkSubTotalColumna1.P_Edicion = 1
        Me.ChkSubTotalColumna1.Properties.AutoHeight = False
        Me.ChkSubTotalColumna1.Properties.AutoWidth = True
        Me.ChkSubTotalColumna1.Properties.Caption = "SubTotales Columna"
        Me.ChkSubTotalColumna1.Size = New System.Drawing.Size(119, 19)
        Me.ChkSubTotalColumna1.TabIndex = 20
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
        Me.TblInforme.Location = New System.Drawing.Point(216, 5)
        Me.TblInforme.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblInforme.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblInforme.Name = "TblInforme"
        Me.TblInforme.P_Edicion = 1
        Me.TblInforme.P_STT = Nothing
        Me.TblInforme.P_Tooltip = Nothing
        Me.TblInforme.PReadOnly = False
        Me.TblInforme.Size = New System.Drawing.Size(247, 20)
        Me.TblInforme.TabIndex = 6
        Me.TblInforme.Tabla = "TblInformes"
        Me.TblInforme.titulo = "Informe"
        '
        'ChkTotalFila
        '
        Me.ChkTotalFila.DeshabilitaM = True
        Me.ChkTotalFila.EditValue = True
        Me.ChkTotalFila.Location = New System.Drawing.Point(462, 49)
        Me.ChkTotalFila.Name = "ChkTotalFila"
        Me.ChkTotalFila.P_Edicion = 1
        Me.ChkTotalFila.Properties.AutoHeight = False
        Me.ChkTotalFila.Properties.AutoWidth = True
        Me.ChkTotalFila.Properties.Caption = "Totales Fila"
        Me.ChkTotalFila.Size = New System.Drawing.Size(76, 19)
        Me.ChkTotalFila.TabIndex = 21
        '
        'CboVariacion
        '
        Me.CboVariacion.EditValue = 2
        Me.CboVariacion.Location = New System.Drawing.Point(591, 22)
        Me.CboVariacion.Name = "CboVariacion"
        Me.CboVariacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboVariacion.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Valor", 1, -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Porcentaje", 2, -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("% Part Fila", 4, -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("% Part Columna", 3, -1)})
        Me.CboVariacion.Size = New System.Drawing.Size(96, 20)
        Me.CboVariacion.TabIndex = 17
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 3)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(42, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Consulta"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboCampos
        '
        Me.CboCampos.EnterMoveNextControl = True
        Me.CboCampos.Location = New System.Drawing.Point(77, 47)
        Me.CboCampos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboCampos.Name = "CboCampos"
        Me.CboCampos.P_Defecto = CType(0, Byte)
        Me.CboCampos.P_Edicion = 1
        Me.CboCampos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboCampos.Properties.Appearance.Options.UseFont = True
        Me.CboCampos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboCampos.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboCampos.Properties.Sorted = True
        Me.CboCampos.Size = New System.Drawing.Size(103, 20)
        Me.CboCampos.TabIndex = 5
        Me.CboCampos.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(6, 46)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel7.TabIndex = 4
        Me.HgiLabel7.Text = "Campos"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(588, 2)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(43, 20)
        Me.HgiLabel3.TabIndex = 16
        Me.HgiLabel3.Text = "Variacion"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Location = New System.Drawing.Point(7, 25)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(36, 20)
        Me.HgiLabel8.TabIndex = 2
        Me.HgiLabel8.Text = "Plantilla"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Image = Global.FworkHgi.My.Resources.Resources.delete
        Me.CmdEliminar.Location = New System.Drawing.Point(254, 26)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Size = New System.Drawing.Size(31, 20)
        Me.CmdEliminar.TabIndex = 12
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.UseVisualStyleBackColor = True
        '
        'CmdConsulta
        '
        Me.CmdConsulta.DeshabilitaM = True
        Me.CmdConsulta.Location = New System.Drawing.Point(218, 51)
        Me.CmdConsulta.Name = "CmdConsulta"
        Me.CmdConsulta.Oculta = False
        Me.CmdConsulta.P_Edicion = 1
        Me.CmdConsulta.Size = New System.Drawing.Size(27, 17)
        Me.CmdConsulta.TabIndex = 10
        Me.CmdConsulta.Text = "..."
        Me.CmdConsulta.Visible = False
        '
        'CmdCargaCampo
        '
        Me.CmdCargaCampo.DeshabilitaM = True
        Me.CmdCargaCampo.Location = New System.Drawing.Point(185, 51)
        Me.CmdCargaCampo.Name = "CmdCargaCampo"
        Me.CmdCargaCampo.Oculta = False
        Me.CmdCargaCampo.P_Edicion = 1
        Me.CmdCargaCampo.Size = New System.Drawing.Size(27, 17)
        ToolTipTitleItem1.Text = "Cargar Campo"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Carga el campo Como filtro del Cubo de Datos"
        SuperToolTip2.Items.Add(ToolTipTitleItem1)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.CmdCargaCampo.SuperTip = SuperToolTip2
        Me.CmdCargaCampo.TabIndex = 9
        Me.CmdCargaCampo.Text = "..."
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Image = Global.FworkHgi.My.Resources.Resources.save
        Me.CmdGrabar.Location = New System.Drawing.Point(220, 26)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Size = New System.Drawing.Size(31, 21)
        Me.CmdGrabar.TabIndex = 8
        Me.CmdGrabar.TabStop = False
        Me.CmdGrabar.UseVisualStyleBackColor = True
        '
        'CboCampoVar
        '
        Me.CboCampoVar.EnterMoveNextControl = True
        Me.CboCampoVar.Location = New System.Drawing.Point(591, 44)
        Me.CboCampoVar.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboCampoVar.Name = "CboCampoVar"
        Me.CboCampoVar.P_Defecto = CType(0, Byte)
        Me.CboCampoVar.P_Edicion = 1
        Me.CboCampoVar.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboCampoVar.Properties.Appearance.Options.UseFont = True
        Me.CboCampoVar.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboCampoVar.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboCampoVar.Size = New System.Drawing.Size(96, 20)
        Me.CboCampoVar.TabIndex = 18
        Me.CboCampoVar.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboTotales
        '
        Me.CboTotales.EditValue = CType(1, Short)
        Me.CboTotales.Location = New System.Drawing.Point(695, 43)
        Me.CboTotales.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTotales.Name = "CboTotales"
        Me.CboTotales.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTotales.Properties.Appearance.Options.UseFont = True
        Me.CboTotales.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTotales.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTotales.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Suma", CType(1, Short), -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Promedio", CType(4, Short), -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Máximo", CType(3, Short), -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Mínimo", CType(2, Short), -1)})
        Me.CboTotales.Size = New System.Drawing.Size(96, 20)
        Me.CboTotales.TabIndex = 26
        '
        'XtraTabPage2
        '
        Me.XtraTabPage2.Controls.Add(Me.ChkSerieXColumna)
        Me.XtraTabPage2.Controls.Add(Me.ChkLeyenda)
        Me.XtraTabPage2.Controls.Add(Me.HgiLabel10)
        Me.XtraTabPage2.Controls.Add(Me.LblPosicionEtiqueta)
        Me.XtraTabPage2.Controls.Add(Me.ChkMarcador)
        Me.XtraTabPage2.Controls.Add(Me.TxtTitulo)
        Me.XtraTabPage2.Controls.Add(Me.ChkBarra)
        Me.XtraTabPage2.Controls.Add(Me.ChkEtiquetas1)
        Me.XtraTabPage2.Controls.Add(Me.CboComboApariencia)
        Me.XtraTabPage2.Controls.Add(Me.LblModoExpansion)
        Me.XtraTabPage2.Controls.Add(Me.CboColorSerie)
        Me.XtraTabPage2.Controls.Add(Me.ChkValorComoPorcentaje1)
        Me.XtraTabPage2.Controls.Add(Me.HgiLabel6)
        Me.XtraTabPage2.Controls.Add(Me.CboModoExpansion)
        Me.XtraTabPage2.Controls.Add(Me.HgiLabel5)
        Me.XtraTabPage2.Controls.Add(Me.CboPosicionEtiqueta)
        Me.XtraTabPage2.Controls.Add(Me.HgiLabel4)
        Me.XtraTabPage2.Controls.Add(Me.txtDistancia1)
        Me.XtraTabPage2.Controls.Add(Me.HgiComboColores)
        Me.XtraTabPage2.Controls.Add(Me.HgiCheckGraficarSeleccion)
        Me.XtraTabPage2.Name = "XtraTabPage2"
        Me.XtraTabPage2.Size = New System.Drawing.Size(1012, 94)
        Me.XtraTabPage2.Tag = -1
        Me.XtraTabPage2.Text = "Grafico"
        '
        'ChkSerieXColumna
        '
        Me.ChkSerieXColumna.DeshabilitaM = True
        Me.ChkSerieXColumna.Location = New System.Drawing.Point(3, 49)
        Me.ChkSerieXColumna.Name = "ChkSerieXColumna"
        Me.ChkSerieXColumna.P_Edicion = 1
        Me.ChkSerieXColumna.Properties.AutoHeight = False
        Me.ChkSerieXColumna.Properties.AutoWidth = True
        Me.ChkSerieXColumna.Properties.Caption = "Serie x Columnas"
        Me.ChkSerieXColumna.Size = New System.Drawing.Size(104, 15)
        Me.ChkSerieXColumna.TabIndex = 51
        '
        'ChkLeyenda
        '
        Me.ChkLeyenda.DeshabilitaM = True
        Me.ChkLeyenda.Location = New System.Drawing.Point(3, 5)
        Me.ChkLeyenda.Name = "ChkLeyenda"
        Me.ChkLeyenda.P_Edicion = 1
        Me.ChkLeyenda.Properties.AutoHeight = False
        Me.ChkLeyenda.Properties.AutoWidth = True
        Me.ChkLeyenda.Properties.Caption = "Leyenda"
        Me.ChkLeyenda.Size = New System.Drawing.Size(63, 15)
        Me.ChkLeyenda.TabIndex = 23
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel10.Appearance.Options.UseBackColor = True
        Me.HgiLabel10.Location = New System.Drawing.Point(190, 0)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = 1
        Me.HgiLabel10.Size = New System.Drawing.Size(26, 20)
        Me.HgiLabel10.TabIndex = 2
        Me.HgiLabel10.Text = "Titulo"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblPosicionEtiqueta
        '
        Me.LblPosicionEtiqueta.Location = New System.Drawing.Point(191, 39)
        Me.LblPosicionEtiqueta.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblPosicionEtiqueta.Name = "LblPosicionEtiqueta"
        Me.LblPosicionEtiqueta.P_Defecto = CType(0, Byte)
        Me.LblPosicionEtiqueta.P_Edicion = 1
        Me.LblPosicionEtiqueta.Size = New System.Drawing.Size(38, 20)
        Me.LblPosicionEtiqueta.TabIndex = 49
        Me.LblPosicionEtiqueta.Text = "Posicion"
        Me.LblPosicionEtiqueta.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkMarcador
        '
        Me.ChkMarcador.DeshabilitaM = True
        Me.ChkMarcador.Location = New System.Drawing.Point(3, 34)
        Me.ChkMarcador.Name = "ChkMarcador"
        Me.ChkMarcador.P_Edicion = 1
        Me.ChkMarcador.Properties.AutoHeight = False
        Me.ChkMarcador.Properties.AutoWidth = True
        Me.ChkMarcador.Properties.Caption = "Marcador"
        Me.ChkMarcador.Size = New System.Drawing.Size(67, 15)
        Me.ChkMarcador.TabIndex = 50
        '
        'TxtTitulo
        '
        Me.TxtTitulo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTitulo.EnterMoveNextControl = True
        Me.TxtTitulo.Location = New System.Drawing.Point(254, 1)
        Me.TxtTitulo.Name = "TxtTitulo"
        Me.TxtTitulo.P_Defecto = CType(0, Byte)
        Me.TxtTitulo.P_Edicion = 1
        Me.TxtTitulo.P_HgiNavegar = Nothing
        Me.TxtTitulo.P_Muestra = True
        Me.TxtTitulo.P_Tabla = Nothing
        Me.TxtTitulo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTitulo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTitulo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTitulo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTitulo.Size = New System.Drawing.Size(316, 20)
        Me.TxtTitulo.TabIndex = 3
        Me.TxtTitulo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'ChkBarra
        '
        Me.ChkBarra.DeshabilitaM = True
        Me.ChkBarra.EditValue = True
        Me.ChkBarra.Location = New System.Drawing.Point(644, 55)
        Me.ChkBarra.Name = "ChkBarra"
        Me.ChkBarra.P_Edicion = 1
        Me.ChkBarra.Properties.AutoHeight = False
        Me.ChkBarra.Properties.AutoWidth = True
        Me.ChkBarra.Properties.Caption = "Mostrar Barra"
        Me.ChkBarra.Size = New System.Drawing.Size(88, 19)
        Me.ChkBarra.TabIndex = 29
        '
        'ChkEtiquetas1
        '
        Me.ChkEtiquetas1.DeshabilitaM = True
        Me.ChkEtiquetas1.Location = New System.Drawing.Point(3, 19)
        Me.ChkEtiquetas1.Name = "ChkEtiquetas1"
        Me.ChkEtiquetas1.P_Edicion = 1
        Me.ChkEtiquetas1.Properties.AutoHeight = False
        Me.ChkEtiquetas1.Properties.AutoWidth = True
        Me.ChkEtiquetas1.Properties.Caption = "Etiquetas"
        Me.ChkEtiquetas1.Size = New System.Drawing.Size(67, 15)
        Me.ChkEtiquetas1.TabIndex = 22
        '
        'CboComboApariencia
        '
        Me.CboComboApariencia.EditValue = "Light"
        Me.CboComboApariencia.EnterMoveNextControl = True
        Me.CboComboApariencia.Location = New System.Drawing.Point(501, 48)
        Me.CboComboApariencia.Name = "CboComboApariencia"
        Me.CboComboApariencia.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboComboApariencia.Properties.DropDownRows = 18
        Me.CboComboApariencia.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.CboComboApariencia.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Arboles", "The Trees", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Aurora Boreal", "Northern Lights", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Camaleón", "Chameleon", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Colores Naturales", "Nature Colors", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Colores Pastel", "Pastel Kit", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Día", "Light", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Escala de Grises", "Gray", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Niebla", "In A Fog", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Noche", "Dark", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Noche Clara", "Dark Flat", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Terracotta", "Terracotta Pie", 31)})
        Me.CboComboApariencia.Properties.LargeImages = Me.ImageCollection2
        Me.CboComboApariencia.Properties.SmallImages = Me.ImageCollection2
        Me.CboComboApariencia.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.CboComboApariencia.Size = New System.Drawing.Size(137, 26)
        Me.CboComboApariencia.TabIndex = 34
        '
        'ImageCollection2
        '
        Me.ImageCollection2.ImageSize = New System.Drawing.Size(24, 24)
        Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection2.Images.SetKeyName(0, "Barras.png")
        Me.ImageCollection2.Images.SetKeyName(1, "Barras3D.png")
        Me.ImageCollection2.Images.SetKeyName(2, "BarrasApiladas.png")
        Me.ImageCollection2.Images.SetKeyName(3, "BarrasApiladas3D.png")
        Me.ImageCollection2.Images.SetKeyName(4, "BarrasApiladas100.png")
        Me.ImageCollection2.Images.SetKeyName(5, "BarrasApiladas1003D.png")
        Me.ImageCollection2.Images.SetKeyName(6, "Barras3Dm.png")
        Me.ImageCollection2.Images.SetKeyName(7, "Lineas.png")
        Me.ImageCollection2.Images.SetKeyName(8, "Lineas3D.png")
        Me.ImageCollection2.Images.SetKeyName(9, "LineaPaso.png")
        Me.ImageCollection2.Images.SetKeyName(10, "LineaPaso3D.png")
        Me.ImageCollection2.Images.SetKeyName(11, "LineaSuavizada.png")
        Me.ImageCollection2.Images.SetKeyName(12, "LineaSuavizada3D.png")
        Me.ImageCollection2.Images.SetKeyName(13, "Puntos.png")
        Me.ImageCollection2.Images.SetKeyName(14, "Burbuja.png")
        Me.ImageCollection2.Images.SetKeyName(15, "Circular.png")
        Me.ImageCollection2.Images.SetKeyName(16, "Circular3D.png")
        Me.ImageCollection2.Images.SetKeyName(17, "Anillo.png")
        Me.ImageCollection2.Images.SetKeyName(18, "Anillo3D.png")
        Me.ImageCollection2.Images.SetKeyName(19, "Area.png")
        Me.ImageCollection2.Images.SetKeyName(20, "Area3D.png")
        Me.ImageCollection2.Images.SetKeyName(21, "AreaApilada.png")
        Me.ImageCollection2.Images.SetKeyName(22, "AreaApilada3D.png")
        Me.ImageCollection2.Images.SetKeyName(23, "AreaApilada100.png")
        Me.ImageCollection2.Images.SetKeyName(24, "AreaApilada1003D.png")
        Me.ImageCollection2.Images.SetKeyName(25, "AreaSuave.png")
        Me.ImageCollection2.Images.SetKeyName(26, "AreaSuave3D.png")
        Me.ImageCollection2.Images.SetKeyName(27, "AreaApiladaSuave.png")
        Me.ImageCollection2.Images.SetKeyName(28, "AreaApiladaSuave3D.png")
        Me.ImageCollection2.Images.SetKeyName(29, "AreaApiladaSuave100.png")
        Me.ImageCollection2.Images.SetKeyName(30, "AreaApiladaSuave1003D.png")
        Me.ImageCollection2.Images.SetKeyName(31, "Aspect.png")
        Me.ImageCollection2.Images.SetKeyName(32, "Camaleon.png")
        Me.ImageCollection2.Images.SetKeyName(33, "TodosColores.png")
        Me.ImageCollection2.Images.SetKeyName(34, "Rojos.png")
        Me.ImageCollection2.Images.SetKeyName(35, "Amarillos.png")
        Me.ImageCollection2.Images.SetKeyName(36, "Grises.png")
        Me.ImageCollection2.Images.SetKeyName(37, "Claros.png")
        Me.ImageCollection2.Images.SetKeyName(38, "Verdes.png")
        Me.ImageCollection2.Images.SetKeyName(39, "Naranjas.png")
        Me.ImageCollection2.Images.SetKeyName(40, "ark.png")
        '
        'LblModoExpansion
        '
        Me.LblModoExpansion.Location = New System.Drawing.Point(191, 20)
        Me.LblModoExpansion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblModoExpansion.Name = "LblModoExpansion"
        Me.LblModoExpansion.P_Defecto = CType(0, Byte)
        Me.LblModoExpansion.P_Edicion = 1
        Me.LblModoExpansion.Size = New System.Drawing.Size(50, 20)
        Me.LblModoExpansion.TabIndex = 46
        Me.LblModoExpansion.Text = "Modelo 3D"
        Me.LblModoExpansion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColorSerie
        '
        Me.CboColorSerie.EditValue = 0
        Me.CboColorSerie.EnterMoveNextControl = True
        Me.CboColorSerie.Location = New System.Drawing.Point(814, 3)
        Me.CboColorSerie.Name = "CboColorSerie"
        Me.CboColorSerie.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColorSerie.Properties.DropDownRows = 18
        Me.CboColorSerie.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.CboColorSerie.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Todos Colores", 0, 33), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Rojos", 6, 34), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Amarillos", 4, 35), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Claros", 8, 37), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Grises", 9, 36), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Verdes", 2, 38), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Naranjas", 3, 39)})
        Me.CboColorSerie.Properties.LargeImages = Me.ImageCollection2
        Me.CboColorSerie.Properties.SmallImages = Me.ImageCollection2
        Me.CboColorSerie.Size = New System.Drawing.Size(102, 26)
        Me.CboColorSerie.TabIndex = 35
        Me.CboColorSerie.Visible = False
        '
        'ChkValorComoPorcentaje1
        '
        Me.ChkValorComoPorcentaje1.DeshabilitaM = True
        Me.ChkValorComoPorcentaje1.Location = New System.Drawing.Point(73, 17)
        Me.ChkValorComoPorcentaje1.Name = "ChkValorComoPorcentaje1"
        Me.ChkValorComoPorcentaje1.P_Edicion = 1
        Me.ChkValorComoPorcentaje1.Properties.AutoHeight = False
        Me.ChkValorComoPorcentaje1.Properties.AutoWidth = True
        Me.ChkValorComoPorcentaje1.Properties.Caption = "VrComo %"
        Me.ChkValorComoPorcentaje1.Size = New System.Drawing.Size(73, 15)
        Me.ChkValorComoPorcentaje1.TabIndex = 24
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(751, 6)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(57, 20)
        Me.HgiLabel6.TabIndex = 32
        Me.HgiLabel6.Text = "Color Series"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel6.Visible = False
        '
        'CboModoExpansion
        '
        Me.CboModoExpansion.Location = New System.Drawing.Point(254, 21)
        Me.CboModoExpansion.Margin = New System.Windows.Forms.Padding(0, 10, 10, 0)
        Me.CboModoExpansion.Name = "CboModoExpansion"
        Me.CboModoExpansion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboModoExpansion.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.CboModoExpansion.Size = New System.Drawing.Size(115, 20)
        Me.CboModoExpansion.TabIndex = 44
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Location = New System.Drawing.Point(415, 49)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(50, 20)
        Me.HgiLabel5.TabIndex = 31
        Me.HgiLabel5.Text = "Apariencia"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboPosicionEtiqueta
        '
        Me.CboPosicionEtiqueta.Location = New System.Drawing.Point(254, 41)
        Me.CboPosicionEtiqueta.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.CboPosicionEtiqueta.Name = "CboPosicionEtiqueta"
        Me.CboPosicionEtiqueta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPosicionEtiqueta.Properties.Items.AddRange(New Object() {"Inside", "Outside", "Two Columns", "Radial"})
        Me.CboPosicionEtiqueta.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.CboPosicionEtiqueta.Size = New System.Drawing.Size(115, 20)
        Me.CboPosicionEtiqueta.TabIndex = 20
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(415, 24)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(73, 20)
        Me.HgiLabel4.TabIndex = 30
        Me.HgiLabel4.Text = "Colores Gráfico"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtDistancia1
        '
        Me.txtDistancia1.EditValue = New Decimal(New Integer() {5, 0, 0, 0})
        Me.txtDistancia1.Location = New System.Drawing.Point(371, 21)
        Me.txtDistancia1.Margin = New System.Windows.Forms.Padding(0, 0, 10, 10)
        Me.txtDistancia1.Name = "txtDistancia1"
        Me.txtDistancia1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.txtDistancia1.Properties.IsFloatValue = False
        Me.txtDistancia1.Properties.Mask.EditMask = "N00"
        Me.txtDistancia1.Properties.MaxValue = New Decimal(New Integer() {1000, 0, 0, 0})
        Me.txtDistancia1.Properties.MinValue = New Decimal(New Integer() {1, 0, 0, 0})
        Me.txtDistancia1.Size = New System.Drawing.Size(39, 20)
        Me.txtDistancia1.TabIndex = 21
        '
        'HgiComboColores
        '
        Me.HgiComboColores.EditValue = "The Trees"
        Me.HgiComboColores.EnterMoveNextControl = True
        Me.HgiComboColores.Location = New System.Drawing.Point(501, 22)
        Me.HgiComboColores.Name = "HgiComboColores"
        Me.HgiComboColores.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiComboColores.Properties.DropDownRows = 18
        Me.HgiComboColores.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.HgiComboColores.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Actualidad", "Equity", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Arboles", "The Trees", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Aurora Boreal", "Northern Lights", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Blanco y Negro", "Black and White", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Brío", "Verve", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Camaleón", "Chameleon", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Cívico", "Civic", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Colores Naturales", "Nature Colors", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Concurso", "Concourse", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Colores Pastel", "Pastel Kit", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Escala de Grises", "Grayscale", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Excursión", "Trek", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Exposición", "Aspect", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Flujo", "Flow", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Hgi2", "Hgi2", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Hgi2", "Hgi2", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Ingenio", "Foundry", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Mediano", "Median", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Metro", "Metro", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Mirador", "Oriel", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Mixto", "Mixed", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Modular", "Module", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Niebla", "In A Fog", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Oficina", "Office", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Opulento", "Opulent", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Papel", "Paper", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Solsticio", "Solstice", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Técnica", "Technic", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Terracotta", "Terracotta Pie", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Urbano", "Urban", 31), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Vertice", "Apex", 31)})
        Me.HgiComboColores.Properties.LargeImages = Me.ImageCollection2
        Me.HgiComboColores.Properties.SmallImages = Me.ImageCollection2
        Me.HgiComboColores.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HgiComboColores.Size = New System.Drawing.Size(137, 26)
        Me.HgiComboColores.TabIndex = 33
        '
        'HgiCheckGraficarSeleccion
        '
        Me.HgiCheckGraficarSeleccion.EditValue = True
        Me.HgiCheckGraficarSeleccion.Location = New System.Drawing.Point(644, 40)
        Me.HgiCheckGraficarSeleccion.Name = "HgiCheckGraficarSeleccion"
        Me.HgiCheckGraficarSeleccion.Properties.Caption = "Sólo Graficar seleccion"
        Me.HgiCheckGraficarSeleccion.Size = New System.Drawing.Size(135, 19)
        Me.HgiCheckGraficarSeleccion.TabIndex = 28
        '
        'ToolTipController1
        '
        Me.ToolTipController1.ImageIndex = 1
        Me.ToolTipController1.ImageList = Me.ImageCollection1
        Me.ToolTipController1.ToolTipType = DevExpress.Utils.ToolTipType.SuperTip
        '
        'ImageCollection1
        '
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "zoom_in.png")
        Me.ImageCollection1.Images.SetKeyName(1, "clock.png")
        Me.ImageCollection1.Images.SetKeyName(2, "add.png")
        '
        'HgiPanelSplit
        '
        Me.HgiPanelSplit.CollapsePanel = DevExpress.XtraEditors.SplitCollapsePanel.Panel2
        Me.HgiPanelSplit.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiPanelSplit.FixedPanel = DevExpress.XtraEditors.SplitFixedPanel.None
        Me.HgiPanelSplit.Horizontal = False
        Me.HgiPanelSplit.Location = New System.Drawing.Point(0, 120)
        Me.HgiPanelSplit.Name = "HgiPanelSplit"
        Me.HgiPanelSplit.Panel1.Controls.Add(Me.HgiPivote1)
        Me.HgiPanelSplit.Panel1.Text = "Panel Datos"
        Me.HgiPanelSplit.Panel2.Controls.Add(Me.HgiGrafico)
        Me.HgiPanelSplit.Panel2.Text = "Panel2"
        Me.HgiPanelSplit.Size = New System.Drawing.Size(982, 511)
        Me.HgiPanelSplit.SplitterPosition = 192
        Me.HgiPanelSplit.TabIndex = 3
        Me.HgiPanelSplit.Text = "SplitContainerControl1"
        '
        'HgiPivote1
        '
        Me.HgiPivote1.Cursor = System.Windows.Forms.Cursors.Default
        Me.HgiPivote1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiPivote1.Fields.AddRange(New DevExpress.XtraPivotGrid.PivotGridField() {Me.HgiPivotMes, Me.HgiCampoPivotTotal1, Me.HgiCampoPivotTotalVariacion1})
        PivotGridGroup1.Fields.Add(Me.HgiPivotMes)
        PivotGridGroup1.Fields.Add(Me.HgiCampoPivotTotal1)
        PivotGridGroup1.Fields.Add(Me.HgiCampoPivotTotalVariacion1)
        Me.HgiPivote1.Groups.AddRange(New DevExpress.XtraPivotGrid.PivotGridGroup() {PivotGridGroup1})
        Me.HgiPivote1.HeaderImages = Me.ImageCollection1
        Me.HgiPivote1.Location = New System.Drawing.Point(0, 0)
        Me.HgiPivote1.Name = "HgiPivote1"
        Me.HgiPivote1.OptionsData.DataFieldUnboundExpressionMode = DevExpress.XtraPivotGrid.DataFieldUnboundExpressionMode.UseSummaryValues
        Me.HgiPivote1.OptionsLayout.AddNewGroups = True
        Me.HgiPivote1.OptionsOLAP.UseAggregateForSingleFilterValue = True
        Me.HgiPivote1.OptionsPrint.PrintColumnAreaOnEveryPage = True
        Me.HgiPivote1.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.[False]
        Me.HgiPivote1.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.[False]
        Me.HgiPivote1.OptionsSelection.EnableAppearanceFocusedCell = True
        Me.HgiPivote1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemComboBox1})
        Me.HgiPivote1.Size = New System.Drawing.Size(982, 192)
        Me.HgiPivote1.TabIndex = 0
        '
        'RepositoryItemComboBox1
        '
        Me.RepositoryItemComboBox1.AutoHeight = False
        Me.RepositoryItemComboBox1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.RepositoryItemComboBox1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemComboBox1.Name = "RepositoryItemComboBox1"
        '
        'HgiGrafico
        '
        Me.HgiGrafico.AppearanceNameSerializable = "Light"
        Me.HgiGrafico.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrafico.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.Center
        Me.HgiGrafico.Legend.EquallySpacedItems = False
        Me.HgiGrafico.Legend.Name = "Default Legend"
        Me.HgiGrafico.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrafico.Name = "HgiGrafico"
        Me.HgiGrafico.PaletteName = "Nature Colors"
        Me.HgiGrafico.SeriesSerializable = New DevExpress.XtraCharts.Series(-1) {}
        SideBySideBarSeriesLabel1.TextPattern = "{V}"
        Me.HgiGrafico.SeriesTemplate.Label = SideBySideBarSeriesLabel1
        Me.HgiGrafico.SeriesTemplate.LegendTextPattern = "{V}"
        Me.HgiGrafico.Size = New System.Drawing.Size(982, 314)
        Me.HgiGrafico.TabIndex = 0
        ChartTitle1.Text = ""
        Me.HgiGrafico.Titles.AddRange(New DevExpress.XtraCharts.ChartTitle() {ChartTitle1})
        '
        'BarraTipoGrafico1
        '
        Me.BarraTipoGrafico1.ActiveGroup = Me.NavGrupoExportarGrafico
        Me.BarraTipoGrafico1.BackColor = System.Drawing.Color.Transparent
        Me.BarraTipoGrafico1.ContentButtonHint = Nothing
        Me.BarraTipoGrafico1.Dock = System.Windows.Forms.DockStyle.Right
        Me.BarraTipoGrafico1.Groups.AddRange(New DevExpress.XtraNavBar.NavBarGroup() {Me.NavGrupoBarras, Me.NavGrupoLineas, Me.NavGrupoCircular, Me.NavGrupoAreas, Me.NavGrupoDatos, Me.NavGrupoExportarGrafico})
        Me.BarraTipoGrafico1.Items.AddRange(New DevExpress.XtraNavBar.NavBarItem() {Me.NavBarBarras, Me.NavBarBarras3D, Me.NavBarBarrasApiladas, Me.NavBarBarrasApiladas3D, Me.NavBarBarrasApiladas100, Me.NavBarBarrasApiladas1003D, Me.NavBarBarras3DM, Me.NavBarLineas, Me.NavBarLineas3D, Me.NavBarLineasPaso, Me.NavBarLineasPaso3D, Me.NavBarLineasSuavizadas, Me.NavBarLineasSuavizadas3D, Me.NavBarBurbuja, Me.NavBarPuntos, Me.NavBarCircular, Me.NavBarCircular3D, Me.NavBarAnillo, Me.NavBarAnillo3D, Me.NavBarArea, Me.NavBarArea3D, Me.NavBarAreaApilada, Me.NavBarAreaApilada3D, Me.NavBarAreaApilada100, Me.NavBarAreaApilada1003D, Me.NavBarAreaSuave, Me.AreaSuave3D, Me.NavBarAreaSuaveApilada, Me.NavBarAreaSuaveApilada3D, Me.NavBarAreaSuaveApilada100, Me.NavBarAreaSuaveApilada1003D, Me.NavBarItem1, Me.NavBarItem2, Me.NavBarItem3, Me.NavBarItem4, Me.NavBarDatosPDF, Me.NavBarDatosHTML, Me.NavBarGraficoPDF, Me.NavBarGraficoHTML, Me.NavBarGraficoEXCEL, Me.NavBarGraficoJPEG, Me.NavBarGraficoVISTA, Me.NavBarDatosEXCEL, Me.NavBarDatosRTF, Me.NavBarDatosVISTA, Me.NavBarEmbudo, Me.NavBarEmbudo3D, Me.NavBarILineasSwift})
        Me.BarraTipoGrafico1.LargeImages = Me.ImageCollection2
        Me.BarraTipoGrafico1.LinkSelectionMode = DevExpress.XtraNavBar.LinkSelectionModeType.OneInGroupAndAllowAutoSelect
        Me.BarraTipoGrafico1.Location = New System.Drawing.Point(982, 120)
        Me.BarraTipoGrafico1.Name = "BarraTipoGrafico1"
        Me.BarraTipoGrafico1.NavigationPaneGroupClientHeight = 50
        Me.BarraTipoGrafico1.NavigationPaneOverflowPanelUseSmallImages = False
        Me.BarraTipoGrafico1.OptionsNavPane.ExpandedWidth = 113
        Me.BarraTipoGrafico1.OptionsNavPane.NavPaneState = DevExpress.XtraNavBar.NavPaneState.Collapsed
        Me.BarraTipoGrafico1.ShowGroupHint = False
        Me.BarraTipoGrafico1.Size = New System.Drawing.Size(38, 511)
        Me.BarraTipoGrafico1.SmallImages = Me.ImageCollection2
        Me.BarraTipoGrafico1.TabIndex = 1
        Me.BarraTipoGrafico1.Text = "Tipos Gráfico"
        Me.BarraTipoGrafico1.ToolTipController = Me.ToolTipController1
        Me.BarraTipoGrafico1.View = New DevExpress.XtraNavBar.ViewInfo.StandardSkinNavigationPaneViewInfoRegistrator("Seven Classic")
        '
        'NavGrupoExportarGrafico
        '
        Me.NavGrupoExportarGrafico.Caption = "Exportar Grafico"
        Me.NavGrupoExportarGrafico.Expanded = True
        Me.NavGrupoExportarGrafico.ImageOptions.SmallImageIndex = 40
        Me.NavGrupoExportarGrafico.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarGraficoPDF), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarGraficoHTML), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarGraficoEXCEL), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarGraficoJPEG), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarGraficoVISTA)})
        Me.NavGrupoExportarGrafico.Name = "NavGrupoExportarGrafico"
        Me.NavGrupoExportarGrafico.SelectedLinkIndex = 0
        Me.NavGrupoExportarGrafico.Tag = "102"
        '
        'NavBarGraficoPDF
        '
        Me.NavBarGraficoPDF.Caption = "PDF"
        Me.NavBarGraficoPDF.ImageOptions.LargeImageIndex = 46
        Me.NavBarGraficoPDF.ImageOptions.SmallImageIndex = 46
        Me.NavBarGraficoPDF.Name = "NavBarGraficoPDF"
        Me.NavBarGraficoPDF.Tag = "100"
        '
        'NavBarGraficoHTML
        '
        Me.NavBarGraficoHTML.Caption = "HTML"
        Me.NavBarGraficoHTML.ImageOptions.LargeImageIndex = 44
        Me.NavBarGraficoHTML.ImageOptions.SmallImageIndex = 44
        Me.NavBarGraficoHTML.Name = "NavBarGraficoHTML"
        Me.NavBarGraficoHTML.Tag = "101"
        '
        'NavBarGraficoEXCEL
        '
        Me.NavBarGraficoEXCEL.Caption = "EXCEL"
        Me.NavBarGraficoEXCEL.ImageOptions.LargeImageIndex = 43
        Me.NavBarGraficoEXCEL.ImageOptions.SmallImageIndex = 43
        Me.NavBarGraficoEXCEL.Name = "NavBarGraficoEXCEL"
        Me.NavBarGraficoEXCEL.Tag = "102"
        '
        'NavBarGraficoJPEG
        '
        Me.NavBarGraficoJPEG.Caption = "Imagen(JPG)"
        Me.NavBarGraficoJPEG.ImageOptions.LargeImageIndex = 45
        Me.NavBarGraficoJPEG.ImageOptions.SmallImageIndex = 45
        Me.NavBarGraficoJPEG.Name = "NavBarGraficoJPEG"
        Me.NavBarGraficoJPEG.Tag = "103"
        '
        'NavBarGraficoVISTA
        '
        Me.NavBarGraficoVISTA.Caption = "Vista Previa"
        Me.NavBarGraficoVISTA.ImageOptions.LargeImageIndex = 47
        Me.NavBarGraficoVISTA.ImageOptions.SmallImageIndex = 47
        Me.NavBarGraficoVISTA.Name = "NavBarGraficoVISTA"
        Me.NavBarGraficoVISTA.Tag = "104"
        '
        'NavGrupoBarras
        '
        Me.NavGrupoBarras.Caption = "Barras"
        Me.NavGrupoBarras.GroupStyle = DevExpress.XtraNavBar.NavBarGroupStyle.LargeIconsText
        Me.NavGrupoBarras.ImageOptions.LargeImageIndex = 0
        Me.NavGrupoBarras.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarras), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarras3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarrasApiladas), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarrasApiladas3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarrasApiladas100), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarrasApiladas1003D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBarras3DM)})
        Me.NavGrupoBarras.Name = "NavGrupoBarras"
        Me.NavGrupoBarras.SelectedLinkIndex = 0
        '
        'NavBarBarras
        '
        Me.NavBarBarras.AppearancePressed.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.NavBarBarras.AppearancePressed.Options.UseBackColor = True
        Me.NavBarBarras.Caption = "Barras"
        Me.NavBarBarras.ImageOptions.LargeImageIndex = 0
        Me.NavBarBarras.ImageOptions.SmallImageIndex = 0
        Me.NavBarBarras.Name = "NavBarBarras"
        Me.NavBarBarras.Tag = 0
        '
        'NavBarBarras3D
        '
        Me.NavBarBarras3D.Caption = "Barras 3D"
        Me.NavBarBarras3D.ImageOptions.LargeImageIndex = 1
        Me.NavBarBarras3D.Name = "NavBarBarras3D"
        Me.NavBarBarras3D.Tag = 33
        '
        'NavBarBarrasApiladas
        '
        Me.NavBarBarrasApiladas.Caption = "Barras Apiladas"
        Me.NavBarBarrasApiladas.ImageOptions.LargeImageIndex = 2
        Me.NavBarBarrasApiladas.ImageOptions.SmallImageIndex = 2
        Me.NavBarBarrasApiladas.Name = "NavBarBarrasApiladas"
        Me.NavBarBarrasApiladas.Tag = 1
        '
        'NavBarBarrasApiladas3D
        '
        Me.NavBarBarrasApiladas3D.Caption = "Barras Apiladas 3D"
        Me.NavBarBarrasApiladas3D.ImageOptions.LargeImageIndex = 3
        Me.NavBarBarrasApiladas3D.ImageOptions.SmallImageIndex = 3
        Me.NavBarBarrasApiladas3D.Name = "NavBarBarrasApiladas3D"
        Me.NavBarBarrasApiladas3D.Tag = 34
        '
        'NavBarBarrasApiladas100
        '
        Me.NavBarBarrasApiladas100.Caption = "Barras Apliladas al 100%"
        Me.NavBarBarrasApiladas100.ImageOptions.LargeImageIndex = 4
        Me.NavBarBarrasApiladas100.ImageOptions.SmallImageIndex = 4
        Me.NavBarBarrasApiladas100.Name = "NavBarBarrasApiladas100"
        Me.NavBarBarrasApiladas100.Tag = 2
        '
        'NavBarBarrasApiladas1003D
        '
        Me.NavBarBarrasApiladas1003D.Caption = "Barras Apiladas al 100% 3D"
        Me.NavBarBarrasApiladas1003D.ImageOptions.LargeImageIndex = 5
        Me.NavBarBarrasApiladas1003D.ImageOptions.SmallImageIndex = 5
        Me.NavBarBarrasApiladas1003D.Name = "NavBarBarrasApiladas1003D"
        Me.NavBarBarrasApiladas1003D.Tag = 35
        '
        'NavBarBarras3DM
        '
        Me.NavBarBarras3DM.Caption = "Barras 3D Ma"
        Me.NavBarBarras3DM.ImageOptions.LargeImageIndex = 6
        Me.NavBarBarras3DM.ImageOptions.SmallImageIndex = 6
        Me.NavBarBarras3DM.Name = "NavBarBarras3DM"
        Me.NavBarBarras3DM.Tag = 36
        '
        'NavGrupoLineas
        '
        Me.NavGrupoLineas.Caption = "Lineas y Puntos"
        Me.NavGrupoLineas.GroupStyle = DevExpress.XtraNavBar.NavBarGroupStyle.LargeIconsText
        Me.NavGrupoLineas.ImageOptions.LargeImageIndex = 7
        Me.NavGrupoLineas.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineas), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineas3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineasPaso), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineasPaso3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineasSuavizadas), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarLineasSuavizadas3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarBurbuja), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarPuntos), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarILineasSwift)})
        Me.NavGrupoLineas.Name = "NavGrupoLineas"
        Me.NavGrupoLineas.SelectedLinkIndex = 0
        Me.NavGrupoLineas.TopVisibleLinkIndex = 2
        '
        'NavBarLineas
        '
        Me.NavBarLineas.Caption = "Lineas"
        Me.NavBarLineas.ImageOptions.LargeImageIndex = 7
        Me.NavBarLineas.ImageOptions.SmallImageIndex = 7
        Me.NavBarLineas.Name = "NavBarLineas"
        Me.NavBarLineas.Tag = "10"
        '
        'NavBarLineas3D
        '
        Me.NavBarLineas3D.Caption = "Lineas 3D"
        Me.NavBarLineas3D.ImageOptions.LargeImageIndex = 8
        Me.NavBarLineas3D.ImageOptions.SmallImageIndex = 8
        Me.NavBarLineas3D.Name = "NavBarLineas3D"
        Me.NavBarLineas3D.Tag = "42"
        '
        'NavBarLineasPaso
        '
        Me.NavBarLineasPaso.Caption = "Lineas Paso"
        Me.NavBarLineasPaso.ImageOptions.LargeImageIndex = 9
        Me.NavBarLineasPaso.ImageOptions.SmallImageIndex = 9
        Me.NavBarLineasPaso.Name = "NavBarLineasPaso"
        Me.NavBarLineasPaso.Tag = "11"
        '
        'NavBarLineasPaso3D
        '
        Me.NavBarLineasPaso3D.Caption = "Lineas Paso 3D"
        Me.NavBarLineasPaso3D.ImageOptions.LargeImageIndex = 10
        Me.NavBarLineasPaso3D.ImageOptions.SmallImageIndex = 10
        Me.NavBarLineasPaso3D.Name = "NavBarLineasPaso3D"
        Me.NavBarLineasPaso3D.Tag = "43"
        '
        'NavBarLineasSuavizadas
        '
        Me.NavBarLineasSuavizadas.Caption = "Lineas Suavizadas"
        Me.NavBarLineasSuavizadas.ImageOptions.LargeImageIndex = 11
        Me.NavBarLineasSuavizadas.ImageOptions.SmallImageIndex = 11
        Me.NavBarLineasSuavizadas.Name = "NavBarLineasSuavizadas"
        Me.NavBarLineasSuavizadas.Tag = "12"
        '
        'NavBarLineasSuavizadas3D
        '
        Me.NavBarLineasSuavizadas3D.Caption = "Lineas Suavizadas 3D"
        Me.NavBarLineasSuavizadas3D.ImageOptions.LargeImageIndex = 12
        Me.NavBarLineasSuavizadas3D.ImageOptions.SmallImageIndex = 12
        Me.NavBarLineasSuavizadas3D.Name = "NavBarLineasSuavizadas3D"
        Me.NavBarLineasSuavizadas3D.Tag = "47"
        '
        'NavBarBurbuja
        '
        Me.NavBarBurbuja.Caption = "Burbuja"
        Me.NavBarBurbuja.ImageOptions.LargeImageIndex = 14
        Me.NavBarBurbuja.ImageOptions.SmallImageIndex = 14
        Me.NavBarBurbuja.Name = "NavBarBurbuja"
        Me.NavBarBurbuja.Tag = "9"
        '
        'NavBarPuntos
        '
        Me.NavBarPuntos.Caption = "Puntos"
        Me.NavBarPuntos.ImageOptions.LargeImageIndex = 13
        Me.NavBarPuntos.ImageOptions.SmallImageIndex = 13
        Me.NavBarPuntos.Name = "NavBarPuntos"
        Me.NavBarPuntos.Tag = "8"
        '
        'NavBarILineasSwift
        '
        Me.NavBarILineasSwift.Caption = "NavBarILineasSwift"
        Me.NavBarILineasSwift.Name = "NavBarILineasSwift"
        Me.NavBarILineasSwift.Tag = "16"
        '
        'NavGrupoCircular
        '
        Me.NavGrupoCircular.Caption = "Circular y Anillon"
        Me.NavGrupoCircular.GroupStyle = DevExpress.XtraNavBar.NavBarGroupStyle.LargeIconsText
        Me.NavGrupoCircular.ImageOptions.LargeImageIndex = 15
        Me.NavGrupoCircular.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarCircular), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarCircular3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAnillo), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAnillo3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarEmbudo), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarEmbudo3D)})
        Me.NavGrupoCircular.Name = "NavGrupoCircular"
        Me.NavGrupoCircular.SelectedLinkIndex = 0
        '
        'NavBarCircular
        '
        Me.NavBarCircular.Caption = "Circular"
        Me.NavBarCircular.ImageOptions.LargeImageIndex = 15
        Me.NavBarCircular.ImageOptions.SmallImageIndex = 15
        Me.NavBarCircular.Name = "NavBarCircular"
        Me.NavBarCircular.Tag = "5"
        '
        'NavBarCircular3D
        '
        Me.NavBarCircular3D.Caption = "Circular 3D"
        Me.NavBarCircular3D.ImageOptions.LargeImageIndex = 16
        Me.NavBarCircular3D.ImageOptions.SmallImageIndex = 16
        Me.NavBarCircular3D.Name = "NavBarCircular3D"
        Me.NavBarCircular3D.Tag = "39"
        '
        'NavBarAnillo
        '
        Me.NavBarAnillo.Caption = "Anillo"
        Me.NavBarAnillo.ImageOptions.LargeImageIndex = 17
        Me.NavBarAnillo.ImageOptions.SmallImageIndex = 17
        Me.NavBarAnillo.Name = "NavBarAnillo"
        Me.NavBarAnillo.Tag = "6"
        '
        'NavBarAnillo3D
        '
        Me.NavBarAnillo3D.Caption = "Anillo3D"
        Me.NavBarAnillo3D.ImageOptions.LargeImageIndex = 18
        Me.NavBarAnillo3D.ImageOptions.SmallImageIndex = 18
        Me.NavBarAnillo3D.Name = "NavBarAnillo3D"
        Me.NavBarAnillo3D.Tag = "40"
        '
        'NavBarEmbudo
        '
        Me.NavBarEmbudo.Caption = "Embudo"
        Me.NavBarEmbudo.ImageOptions.LargeImageIndex = 41
        Me.NavBarEmbudo.ImageOptions.SmallImageIndex = 41
        Me.NavBarEmbudo.Name = "NavBarEmbudo"
        Me.NavBarEmbudo.Tag = "7"
        '
        'NavBarEmbudo3D
        '
        Me.NavBarEmbudo3D.Caption = "Embudo 3D"
        Me.NavBarEmbudo3D.ImageOptions.LargeImageIndex = 42
        Me.NavBarEmbudo3D.ImageOptions.SmallImageIndex = 42
        Me.NavBarEmbudo3D.Name = "NavBarEmbudo3D"
        Me.NavBarEmbudo3D.Tag = "41"
        '
        'NavGrupoAreas
        '
        Me.NavGrupoAreas.Caption = "Areas"
        Me.NavGrupoAreas.GroupStyle = DevExpress.XtraNavBar.NavBarGroupStyle.LargeIconsText
        Me.NavGrupoAreas.ImageOptions.SmallImageIndex = 19
        Me.NavGrupoAreas.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarArea), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarArea3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaApilada), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaApilada3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaApilada100), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaApilada1003D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaSuave), New DevExpress.XtraNavBar.NavBarItemLink(Me.AreaSuave3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaSuaveApilada), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaSuaveApilada3D), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaSuaveApilada100), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarAreaSuaveApilada1003D)})
        Me.NavGrupoAreas.Name = "NavGrupoAreas"
        Me.NavGrupoAreas.SelectedLinkIndex = 0
        '
        'NavBarArea
        '
        Me.NavBarArea.Caption = "Area"
        Me.NavBarArea.ImageOptions.LargeImageIndex = 19
        Me.NavBarArea.ImageOptions.SmallImageIndex = 19
        Me.NavBarArea.Name = "NavBarArea"
        Me.NavBarArea.Tag = "15"
        '
        'NavBarArea3D
        '
        Me.NavBarArea3D.Caption = "Area 3D"
        Me.NavBarArea3D.ImageOptions.LargeImageIndex = 20
        Me.NavBarArea3D.ImageOptions.SmallImageIndex = 20
        Me.NavBarArea3D.Name = "NavBarArea3D"
        Me.NavBarArea3D.Tag = "44"
        '
        'NavBarAreaApilada
        '
        Me.NavBarAreaApilada.Caption = "Area Apilada"
        Me.NavBarAreaApilada.ImageOptions.LargeImageIndex = 21
        Me.NavBarAreaApilada.ImageOptions.SmallImageIndex = 21
        Me.NavBarAreaApilada.Name = "NavBarAreaApilada"
        Me.NavBarAreaApilada.Tag = "17"
        '
        'NavBarAreaApilada3D
        '
        Me.NavBarAreaApilada3D.Caption = "Area Apilada 3D"
        Me.NavBarAreaApilada3D.ImageOptions.LargeImageIndex = 22
        Me.NavBarAreaApilada3D.ImageOptions.SmallImageIndex = 22
        Me.NavBarAreaApilada3D.Name = "NavBarAreaApilada3D"
        Me.NavBarAreaApilada3D.Tag = "45"
        '
        'NavBarAreaApilada100
        '
        Me.NavBarAreaApilada100.Caption = "Area Apilada 100%"
        Me.NavBarAreaApilada100.ImageOptions.LargeImageIndex = 23
        Me.NavBarAreaApilada100.ImageOptions.SmallImageIndex = 23
        Me.NavBarAreaApilada100.Name = "NavBarAreaApilada100"
        Me.NavBarAreaApilada100.Tag = "19"
        '
        'NavBarAreaApilada1003D
        '
        Me.NavBarAreaApilada1003D.Caption = "Area Apilada 100% 3D"
        Me.NavBarAreaApilada1003D.ImageOptions.LargeImageIndex = 24
        Me.NavBarAreaApilada1003D.ImageOptions.SmallImageIndex = 24
        Me.NavBarAreaApilada1003D.Name = "NavBarAreaApilada1003D"
        Me.NavBarAreaApilada1003D.Tag = "46"
        '
        'NavBarAreaSuave
        '
        Me.NavBarAreaSuave.Caption = "Area Suave"
        Me.NavBarAreaSuave.ImageOptions.LargeImageIndex = 25
        Me.NavBarAreaSuave.ImageOptions.SmallImageIndex = 25
        Me.NavBarAreaSuave.Name = "NavBarAreaSuave"
        Me.NavBarAreaSuave.Tag = "16"
        '
        'AreaSuave3D
        '
        Me.AreaSuave3D.Caption = "Area Suave 3D"
        Me.AreaSuave3D.ImageOptions.LargeImageIndex = 26
        Me.AreaSuave3D.ImageOptions.SmallImageIndex = 26
        Me.AreaSuave3D.Name = "AreaSuave3D"
        Me.AreaSuave3D.Tag = "48"
        '
        'NavBarAreaSuaveApilada
        '
        Me.NavBarAreaSuaveApilada.Caption = "Area Suave Apilada"
        Me.NavBarAreaSuaveApilada.ImageOptions.LargeImageIndex = 27
        Me.NavBarAreaSuaveApilada.ImageOptions.SmallImageIndex = 27
        Me.NavBarAreaSuaveApilada.Name = "NavBarAreaSuaveApilada"
        Me.NavBarAreaSuaveApilada.Tag = "18"
        '
        'NavBarAreaSuaveApilada3D
        '
        Me.NavBarAreaSuaveApilada3D.Caption = "Area Suave Apilada 3D"
        Me.NavBarAreaSuaveApilada3D.ImageOptions.LargeImageIndex = 28
        Me.NavBarAreaSuaveApilada3D.ImageOptions.SmallImageIndex = 28
        Me.NavBarAreaSuaveApilada3D.Name = "NavBarAreaSuaveApilada3D"
        Me.NavBarAreaSuaveApilada3D.Tag = "49"
        '
        'NavBarAreaSuaveApilada100
        '
        Me.NavBarAreaSuaveApilada100.Caption = "Area Suave Apilada 100%"
        Me.NavBarAreaSuaveApilada100.ImageOptions.LargeImageIndex = 29
        Me.NavBarAreaSuaveApilada100.ImageOptions.SmallImageIndex = 29
        Me.NavBarAreaSuaveApilada100.Name = "NavBarAreaSuaveApilada100"
        Me.NavBarAreaSuaveApilada100.Tag = "20"
        '
        'NavBarAreaSuaveApilada1003D
        '
        Me.NavBarAreaSuaveApilada1003D.Caption = "Area Suave Apilada 100% 3D"
        Me.NavBarAreaSuaveApilada1003D.ImageOptions.LargeImageIndex = 30
        Me.NavBarAreaSuaveApilada1003D.ImageOptions.SmallImageIndex = 30
        Me.NavBarAreaSuaveApilada1003D.Name = "NavBarAreaSuaveApilada1003D"
        Me.NavBarAreaSuaveApilada1003D.Tag = "50"
        '
        'NavGrupoDatos
        '
        Me.NavGrupoDatos.Caption = "Exportar Datos"
        Me.NavGrupoDatos.ImageOptions.SmallImageIndex = 40
        Me.NavGrupoDatos.ItemLinks.AddRange(New DevExpress.XtraNavBar.NavBarItemLink() {New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarDatosPDF), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarDatosHTML), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarDatosEXCEL), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarDatosRTF), New DevExpress.XtraNavBar.NavBarItemLink(Me.NavBarDatosVISTA)})
        Me.NavGrupoDatos.Name = "NavGrupoDatos"
        Me.NavGrupoDatos.SelectedLinkIndex = 0
        '
        'NavBarDatosPDF
        '
        Me.NavBarDatosPDF.Caption = "PDF"
        Me.NavBarDatosPDF.ImageOptions.LargeImageIndex = 46
        Me.NavBarDatosPDF.ImageOptions.SmallImageIndex = 46
        Me.NavBarDatosPDF.Name = "NavBarDatosPDF"
        Me.NavBarDatosPDF.Tag = "110"
        '
        'NavBarDatosHTML
        '
        Me.NavBarDatosHTML.Caption = "HTML"
        Me.NavBarDatosHTML.ImageOptions.LargeImageIndex = 44
        Me.NavBarDatosHTML.ImageOptions.SmallImageIndex = 44
        Me.NavBarDatosHTML.Name = "NavBarDatosHTML"
        Me.NavBarDatosHTML.Tag = "111"
        '
        'NavBarDatosEXCEL
        '
        Me.NavBarDatosEXCEL.Caption = "EXCEL"
        Me.NavBarDatosEXCEL.ImageOptions.LargeImageIndex = 43
        Me.NavBarDatosEXCEL.ImageOptions.SmallImageIndex = 43
        Me.NavBarDatosEXCEL.Name = "NavBarDatosEXCEL"
        Me.NavBarDatosEXCEL.Tag = "112"
        '
        'NavBarDatosRTF
        '
        Me.NavBarDatosRTF.Caption = "WORD"
        Me.NavBarDatosRTF.ImageOptions.LargeImageIndex = 48
        Me.NavBarDatosRTF.ImageOptions.SmallImageIndex = 48
        Me.NavBarDatosRTF.Name = "NavBarDatosRTF"
        Me.NavBarDatosRTF.Tag = "113"
        '
        'NavBarDatosVISTA
        '
        Me.NavBarDatosVISTA.Caption = "Vista Previa"
        Me.NavBarDatosVISTA.ImageOptions.LargeImageIndex = 47
        Me.NavBarDatosVISTA.ImageOptions.SmallImageIndex = 47
        Me.NavBarDatosVISTA.Name = "NavBarDatosVISTA"
        Me.NavBarDatosVISTA.Tag = "114"
        '
        'NavBarItem1
        '
        Me.NavBarItem1.Caption = "Excel"
        Me.NavBarItem1.Name = "NavBarItem1"
        '
        'NavBarItem2
        '
        Me.NavBarItem2.Caption = "Html"
        Me.NavBarItem2.Name = "NavBarItem2"
        '
        'NavBarItem3
        '
        Me.NavBarItem3.Caption = "Word"
        Me.NavBarItem3.Name = "NavBarItem3"
        '
        'NavBarItem4
        '
        Me.NavBarItem4.Caption = "Exportar Excel"
        Me.NavBarItem4.Name = "NavBarItem4"
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.LkklñklñToolStripMenuItem, Me.KjhjkhjkhjkhjkToolStripMenuItem, Me.KñllñlñToolStripMenuItem})
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(148, 70)
        '
        'LkklñklñToolStripMenuItem
        '
        Me.LkklñklñToolStripMenuItem.Name = "LkklñklñToolStripMenuItem"
        Me.LkklñklñToolStripMenuItem.Size = New System.Drawing.Size(147, 22)
        Me.LkklñklñToolStripMenuItem.Text = "lkklñklñ"
        '
        'KjhjkhjkhjkhjkToolStripMenuItem
        '
        Me.KjhjkhjkhjkhjkToolStripMenuItem.Name = "KjhjkhjkhjkhjkToolStripMenuItem"
        Me.KjhjkhjkhjkhjkToolStripMenuItem.Size = New System.Drawing.Size(147, 22)
        Me.KjhjkhjkhjkhjkToolStripMenuItem.Text = "kjhjkhjkhjkhjk"
        '
        'KñllñlñToolStripMenuItem
        '
        Me.KñllñlñToolStripMenuItem.Name = "KñllñlñToolStripMenuItem"
        Me.KñllñlñToolStripMenuItem.Size = New System.Drawing.Size(147, 22)
        Me.KñllñlñToolStripMenuItem.Text = "kñllñ{lñ{"
        '
        'FrmGrafico
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1020, 631)
        Me.Controls.Add(Me.HgiPanelSplit)
        Me.Controls.Add(Me.BarraTipoGrafico1)
        Me.Controls.Add(Me.GroupControl2)
        Me.Name = "FrmGrafico"
        Me.Text = "Visor de Datos"
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.RgPanel1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.XtraTabPage1.ResumeLayout(False)
        Me.XtraTabPage1.PerformLayout()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSubTotalFila.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkTotalColumna.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SpnTopN1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkTopN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPlantilla.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkAcumulaCol.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSubTotalColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkTotalFila.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboVariacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboCampos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboCampoVar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboTotales.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabPage2.ResumeLayout(False)
        Me.XtraTabPage2.PerformLayout()
        CType(Me.ChkSerieXColumna.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkLeyenda.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkMarcador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTitulo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkBarra.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEtiquetas1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboComboApariencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColorSerie.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkValorComoPorcentaje1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboModoExpansion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPosicionEtiqueta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDistancia1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiComboColores.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiCheckGraficarSeleccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiPanelSplit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiPanelSplit.ResumeLayout(False)
        CType(Me.HgiPivote1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemComboBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(SideBySideBarSeriesLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiGrafico, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BarraTipoGrafico1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ContextMenuStrip1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents BarraTipoGrafico1 As DevExpress.XtraNavBar.NavBarControl
    Friend WithEvents HgiPanelSplit As DevExpress.XtraEditors.SplitContainerControl
    Private WithEvents HgiCheckGraficarSeleccion As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Friend WithEvents LblFechaF1 As FworkHgi.HgiLabel
    Friend WithEvents HgiGrafico As DevExpress.XtraCharts.ChartControl
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Friend WithEvents ToolTipController1 As DevExpress.Utils.ToolTipController
    Private WithEvents CboVariacion As DevExpress.XtraEditors.ImageComboBoxEdit
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Private WithEvents HgiComboColores As DevExpress.XtraEditors.ImageComboBoxEdit
    Private WithEvents CboColorSerie As DevExpress.XtraEditors.ImageComboBoxEdit
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Private WithEvents CboComboApariencia As DevExpress.XtraEditors.ImageComboBoxEdit
    Friend WithEvents ContextMenuStrip1 As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents LkklñklñToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents KjhjkhjkhjkhjkToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents KñllñlñToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents TblInforme As FworkHgi.HgiComboTabla
    Public WithEvents NavGrupoLineas As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents NavBarLineas As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarLineas3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarLineasPaso As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarLineasPaso3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarLineasSuavizadas As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarLineasSuavizadas3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBurbuja As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarPuntos As DevExpress.XtraNavBar.NavBarItem
    Public WithEvents NavGrupoBarras As DevExpress.XtraNavBar.NavBarGroup
    Public WithEvents NavBarBarras As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarras3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarrasApiladas As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarrasApiladas3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarrasApiladas100 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarrasApiladas1003D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarBarras3DM As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavGrupoCircular As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents NavBarCircular As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarCircular3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAnillo As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAnillo3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarEmbudo As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarEmbudo3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavGrupoAreas As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents NavBarArea As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarArea3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaApilada As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaApilada3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaApilada100 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaApilada1003D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaSuave As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents AreaSuave3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaSuaveApilada As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaSuaveApilada3D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaSuaveApilada100 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarAreaSuaveApilada1003D As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavGrupoDatos As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents NavBarDatosPDF As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarDatosHTML As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarDatosEXCEL As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarDatosRTF As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarDatosVISTA As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavGrupoExportarGrafico As DevExpress.XtraNavBar.NavBarGroup
    Friend WithEvents NavBarGraficoPDF As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarGraficoHTML As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarGraficoEXCEL As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarGraficoJPEG As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarGraficoVISTA As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarItem1 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarItem2 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarItem3 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents NavBarItem4 As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents ChkBarra As FworkHgi.HgiCheck
    Friend WithEvents CboConsulta As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents ChkSubTotalColumna1 As FworkHgi.HgiCheck
    Friend WithEvents ChkTotalFila As FworkHgi.HgiCheck
    Friend WithEvents ChkEtiquetas1 As FworkHgi.HgiCheck
    Friend WithEvents HgiPivote1 As DevExpress.XtraPivotGrid.PivotGridControl
    Public WithEvents HgiPivotMes As DevExpress.XtraPivotGrid.PivotGridField
    Public WithEvents HgiCampoPivotTotal1 As DevExpress.XtraPivotGrid.PivotGridField
    Friend WithEvents HgiCampoPivotTotalVariacion1 As DevExpress.XtraPivotGrid.PivotGridField
    Friend WithEvents RepositoryItemComboBox1 As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Private WithEvents CboPosicionEtiqueta As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents ChkValorComoPorcentaje1 As FworkHgi.HgiCheck
    Friend WithEvents ChkLeyenda As FworkHgi.HgiCheck
    Private WithEvents CboModoExpansion As DevExpress.XtraEditors.ComboBoxEdit
    Private WithEvents txtDistancia1 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents CboCampoVar As FworkHgi.HgiCombo
    Friend WithEvents ChkAcumulaCol As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents CboCampos As FworkHgi.HgiCombo
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents CmdConsulta As FworkHgi.HgiBoton
    Friend WithEvents CmdCargaCampo As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Public WithEvents CmdEliminar As System.Windows.Forms.Button
    Public WithEvents CmdGrabar As System.Windows.Forms.Button
    Public WithEvents CboPlantilla As FworkHgi.HgiCombo
    Friend WithEvents LblModoExpansion As FworkHgi.HgiLabel
    Friend WithEvents TxtTitulo As FworkHgi.HgiText
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents LblPosicionEtiqueta As FworkHgi.HgiLabel
    Friend WithEvents ChkMarcador As FworkHgi.HgiCheck
    Friend WithEvents RgPanel1 As FworkHgi.HgiRadioGrupo
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents XtraTabPage1 As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents XtraTabPage2 As DevExpress.XtraTab.XtraTabPage
    Private WithEvents SpnTopN1 As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents ChkTopN As FworkHgi.HgiCheck
    Friend WithEvents ChkTotalColumna As FworkHgi.HgiCheck
    Friend WithEvents ChkSubTotalFila As FworkHgi.HgiCheck
    Friend WithEvents ChkSerieXColumna As FworkHgi.HgiCheck
    Friend WithEvents NavBarILineasSwift As DevExpress.XtraNavBar.NavBarItem
    Friend WithEvents CboTotales As DevExpress.XtraEditors.ImageComboBoxEdit
End Class
