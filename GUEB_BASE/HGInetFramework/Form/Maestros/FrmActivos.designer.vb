Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmActivos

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActivos))
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtEmpresa = New FworkHgi.HgiText()
        Me.Tab = New FworkHgi.HgiTab()
        Me.TabAdquisicion = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiImagen = New FworkHgi.CtrHgiImagen()
        Me.DatFechaRet = New FworkHgi.HgiFecha()
        Me.HgiLabel26 = New FworkHgi.HgiLabel()
        Me.TblEstado = New FworkHgi.HgiComboTabla()
        Me.TblActivo = New FworkHgi.HgiComboTabla()
        Me.HgiLabel12 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.TxtVrAdquisicion1 = New FworkHgi.HgiText()
        Me.TxtObservaciones = New FworkHgi.HgiMemoText()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtSerial = New FworkHgi.HgiText()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.DatFechaAd = New FworkHgi.HgiFecha()
        Me.CboTercero = New FworkHgi.HgiComboTabla()
        Me.TabUbicacion = New DevExpress.XtraTab.XtraTabPage()
        Me.TblUbicacion = New FworkHgi.HgiComboTabla()
        Me.TblParametro1 = New FworkHgi.HgiComboTabla()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.TxtResponsable = New FworkHgi.HgiText()
        Me.CboSubCCosto = New FworkHgi.HgiComboTabla()
        Me.CboCCosto = New FworkHgi.HgiComboTabla()
        Me.CboSucursal = New FworkHgi.HgiComboTabla()
        Me.TblGrupo = New FworkHgi.HgiComboTabla()
        Me.TabPcga = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiLabel14 = New FworkHgi.HgiLabel()
        Me.TxtVrResidual = New FworkHgi.HgiText()
        Me.TxtVrLibro = New FworkHgi.HgiText()
        Me.LblVrLibros = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.Cuentas = New System.Windows.Forms.GroupBox()
        Me.TblCuentaGasto = New FworkHgi.HgiComboTabla()
        Me.TblCuentaDepreciacion = New FworkHgi.HgiComboTabla()
        Me.TblCuentaActivo = New FworkHgi.HgiComboTabla()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.TxtVrDepreciacion = New FworkHgi.HgiText()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.TxtTiempo = New FworkHgi.HgiText()
        Me.TxtVrActivo = New FworkHgi.HgiText()
        Me.TabNIIF = New DevExpress.XtraTab.XtraTabPage()
        Me.ChkDesmantelamiento = New FworkHgi.HgiCheck()
        Me.GrDesmantelamiento = New FworkHgi.HgiGroup()
        Me.TblCuentaDesmantelamientoGastoNIIF = New FworkHgi.HgiComboTabla()
        Me.TblCuentaDesmantelamientoNIIF = New FworkHgi.HgiComboTabla()
        Me.TxtVrDesmantelamientoNiif = New FworkHgi.HgiText()
        Me.HgiLabel16 = New FworkHgi.HgiLabel()
        Me.HgiLabel17 = New FworkHgi.HgiLabel()
        Me.TxtVrResidualNiif = New FworkHgi.HgiText()
        Me.TblIndicador = New FworkHgi.HgiComboTabla()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.RgrMetodo = New DevExpress.XtraEditors.RadioGroup()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TblCuentaGastoNIIF = New FworkHgi.HgiComboTabla()
        Me.TblCuentaDepreciacionNIIF = New FworkHgi.HgiComboTabla()
        Me.TblCuentaActivoNIIF = New FworkHgi.HgiComboTabla()
        Me.LblVUNIIF = New FworkHgi.HgiLabel()
        Me.TxtVrDepreciacionNiif = New FworkHgi.HgiText()
        Me.HgiLabel15 = New FworkHgi.HgiLabel()
        Me.TxtUnidades = New FworkHgi.HgiText()
        Me.TxtVrActivoNiif = New FworkHgi.HgiText()
        Me.TabOtrosDatos = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrSeguros = New FworkHgi.HgiGrid()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.TxtPignoracion = New FworkHgi.HgiMemoText()
        Me.TxtGarantia = New FworkHgi.HgiMemoText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiTextDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtEmpresa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.TabAdquisicion.SuspendLayout()
        CType(Me.DatFechaRet.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaRet.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVrAdquisicion1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtObservaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSerial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAd.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaAd.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabUbicacion.SuspendLayout()
        CType(Me.TxtResponsable.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPcga.SuspendLayout()
        CType(Me.TxtVrResidual.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVrLibro.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Cuentas.SuspendLayout()
        CType(Me.TxtVrDepreciacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTiempo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVrActivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabNIIF.SuspendLayout()
        CType(Me.ChkDesmantelamiento.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrDesmantelamiento.SuspendLayout()
        CType(Me.TxtVrDesmantelamientoNiif.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVrResidualNiif.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgrMetodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.TxtVrDepreciacionNiif.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtUnidades.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVrActivoNiif.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabOtrosDatos.SuspendLayout()
        CType(Me.DgrSeguros, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPignoracion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtGarantia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.HgiNavegar1.Location = New System.Drawing.Point(-3, 383)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 63)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 63)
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(-3, 37)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(657, 340)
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
        Me.Registro.Size = New System.Drawing.Size(630, 335)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TxtEmpresa)
        Me.PanelPpal.Controls.Add(Me.Tab)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.HgiTextDescripcion)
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
        Me.PanelPpal.Size = New System.Drawing.Size(630, 335)
        Me.PanelPpal.TabIndex = 0
        '
        'TxtEmpresa
        '
        Me.TxtEmpresa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEmpresa.EnterMoveNextControl = True
        Me.TxtEmpresa.Location = New System.Drawing.Point(314, 4)
        Me.TxtEmpresa.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtEmpresa.Name = "TxtEmpresa"
        Me.TxtEmpresa.P_Defecto = CType(0, Byte)
        Me.TxtEmpresa.P_Edicion = 1
        Me.TxtEmpresa.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtEmpresa.P_Muestra = True
        Me.TxtEmpresa.P_Tabla = ""
        Me.TxtEmpresa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEmpresa.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtEmpresa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEmpresa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseFont = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEmpresa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmpresa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEmpresa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEmpresa.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEmpresa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEmpresa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmpresa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEmpresa.Properties.ValidateOnEnterKey = True
        Me.TxtEmpresa.Size = New System.Drawing.Size(48, 20)
        Me.TxtEmpresa.TabIndex = 8
        Me.TxtEmpresa.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtEmpresa.Visible = False
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(8, 51)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.TabAdquisicion
        Me.Tab.Size = New System.Drawing.Size(619, 280)
        Me.Tab.TabIndex = 0
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabAdquisicion, Me.TabUbicacion, Me.TabPcga, Me.TabNIIF, Me.TabOtrosDatos})
        Me.Tab.TabStop = False
        '
        'TabAdquisicion
        '
        Me.TabAdquisicion.Controls.Add(Me.HgiImagen)
        Me.TabAdquisicion.Controls.Add(Me.DatFechaRet)
        Me.TabAdquisicion.Controls.Add(Me.HgiLabel26)
        Me.TabAdquisicion.Controls.Add(Me.TblEstado)
        Me.TabAdquisicion.Controls.Add(Me.TblActivo)
        Me.TabAdquisicion.Controls.Add(Me.HgiLabel12)
        Me.TabAdquisicion.Controls.Add(Me.HgiLabel5)
        Me.TabAdquisicion.Controls.Add(Me.TxtVrAdquisicion1)
        Me.TabAdquisicion.Controls.Add(Me.TxtObservaciones)
        Me.TabAdquisicion.Controls.Add(Me.HgiLabel4)
        Me.TabAdquisicion.Controls.Add(Me.TxtSerial)
        Me.TabAdquisicion.Controls.Add(Me.HgiLabel3)
        Me.TabAdquisicion.Controls.Add(Me.DatFechaAd)
        Me.TabAdquisicion.Controls.Add(Me.CboTercero)
        Me.TabAdquisicion.Name = "TabAdquisicion"
        Me.TabAdquisicion.Size = New System.Drawing.Size(614, 254)
        Me.TabAdquisicion.Tag = -1
        Me.TabAdquisicion.Text = "Adquisicion"
        '
        'HgiImagen
        '
        Me.HgiImagen.Location = New System.Drawing.Point(409, 4)
        Me.HgiImagen.Name = "HgiImagen"
        Me.HgiImagen.Size = New System.Drawing.Size(199, 165)
        Me.HgiImagen.TabIndex = 13
        '
        'DatFechaRet
        '
        Me.DatFechaRet.EditValue = Nothing
        Me.DatFechaRet.EnterMoveNextControl = True
        Me.DatFechaRet.Location = New System.Drawing.Point(78, 186)
        Me.DatFechaRet.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaRet.Name = "DatFechaRet"
        Me.DatFechaRet.P_Defecto = CType(1, Byte)
        Me.DatFechaRet.P_HgiNavegar = Me.HgiNavegar1
        Me.DatFechaRet.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.DatFechaRet.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFechaRet.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaRet.Properties.Appearance.Options.UseBackColor = True
        Me.DatFechaRet.Properties.Appearance.Options.UseFont = True
        Me.DatFechaRet.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.DatFechaRet.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.DatFechaRet.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFechaRet.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFechaRet.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.DatFechaRet.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFechaRet.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaRet.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaRet.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaRet.Size = New System.Drawing.Size(91, 20)
        Me.DatFechaRet.TabIndex = 12
        '
        'HgiLabel26
        '
        Me.HgiLabel26.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel26.Appearance.Options.UseFont = True
        Me.HgiLabel26.Location = New System.Drawing.Point(5, 186)
        Me.HgiLabel26.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel26.Name = "HgiLabel26"
        Me.HgiLabel26.P_Defecto = CType(0, Byte)
        Me.HgiLabel26.P_Edicion = 1
        Me.HgiLabel26.Size = New System.Drawing.Size(61, 20)
        Me.HgiLabel26.TabIndex = 11
        Me.HgiLabel26.Text = "Fecha Retiro"
        Me.HgiLabel26.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblEstado
        '
        Me.TblEstado._EsConsulta = False
        Me.TblEstado._EsGrid = False
        Me.TblEstado._EsPersonaliza = False
        Me.TblEstado._EsTactil = False
        Me.TblEstado.BackColor = System.Drawing.Color.Transparent
        Me.TblEstado.CampoClave1 = Nothing
        Me.TblEstado.CampoDes = Nothing
        Me.TblEstado.Location = New System.Drawing.Point(5, 160)
        Me.TblEstado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEstado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEstado.Name = "TblEstado"
        Me.TblEstado.P_Edicion = 1
        Me.TblEstado.P_STT = Nothing
        Me.TblEstado.P_Tooltip = Nothing
        Me.TblEstado.PReadOnly = False
        Me.TblEstado.Size = New System.Drawing.Size(298, 20)
        Me.TblEstado.TabIndex = 10
        Me.TblEstado.Tabla = "TblEstados"
        Me.TblEstado.titulo = "Estado"
        '
        'TblActivo
        '
        Me.TblActivo._EsConsulta = False
        Me.TblActivo._EsGrid = False
        Me.TblActivo._EsPersonaliza = False
        Me.TblActivo._EsTactil = False
        Me.TblActivo.BackColor = System.Drawing.Color.Transparent
        Me.TblActivo.CampoClave1 = Nothing
        Me.TblActivo.CampoDes = Nothing
        Me.TblActivo.Location = New System.Drawing.Point(4, 70)
        Me.TblActivo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActivo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActivo.Name = "TblActivo"
        Me.TblActivo.P_Edicion = 1
        Me.TblActivo.P_STT = Nothing
        Me.TblActivo.P_Tooltip = Nothing
        Me.TblActivo.PReadOnly = False
        Me.TblActivo.Size = New System.Drawing.Size(399, 20)
        Me.TblActivo.TabIndex = 7
        Me.TblActivo.Tabla = "TblConActivos"
        Me.TblActivo.titulo = "Activo PPal"
        '
        'HgiLabel12
        '
        Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel12.Appearance.Options.UseFont = True
        Me.HgiLabel12.Location = New System.Drawing.Point(4, 94)
        Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel12.Name = "HgiLabel12"
        Me.HgiLabel12.P_Defecto = CType(0, Byte)
        Me.HgiLabel12.P_Edicion = 1
        Me.HgiLabel12.Size = New System.Drawing.Size(60, 20)
        Me.HgiLabel12.TabIndex = 8
        Me.HgiLabel12.Text = "&Observacion"
        Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(162, 26)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(36, 20)
        Me.HgiLabel5.TabIndex = 3
        Me.HgiLabel5.Text = "&Vr Adq."
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel5.Visible = False
        '
        'TxtVrAdquisicion1
        '
        Me.TxtVrAdquisicion1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrAdquisicion1.EnterMoveNextControl = True
        Me.TxtVrAdquisicion1.Location = New System.Drawing.Point(204, 26)
        Me.TxtVrAdquisicion1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrAdquisicion1.Name = "TxtVrAdquisicion1"
        Me.TxtVrAdquisicion1.P_Defecto = CType(0, Byte)
        Me.TxtVrAdquisicion1.P_Edicion = 1
        Me.TxtVrAdquisicion1.P_HgiNavegar = Nothing
        Me.TxtVrAdquisicion1.P_Muestra = True
        Me.TxtVrAdquisicion1.P_Tabla = ""
        Me.TxtVrAdquisicion1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrAdquisicion1.Properties.Appearance.Options.UseFont = True
        Me.TxtVrAdquisicion1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrAdquisicion1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrAdquisicion1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrAdquisicion1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrAdquisicion1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrAdquisicion1.Properties.Mask.EditMask = "n"
        Me.TxtVrAdquisicion1.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrAdquisicion1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrAdquisicion1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrAdquisicion1.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrAdquisicion1.TabIndex = 4
        Me.TxtVrAdquisicion1.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        Me.TxtVrAdquisicion1.Visible = False
        '
        'TxtObservaciones
        '
        Me.TxtObservaciones.Location = New System.Drawing.Point(75, 96)
        Me.TxtObservaciones.Name = "TxtObservaciones"
        Me.TxtObservaciones.P_Defecto = CType(0, Byte)
        Me.TxtObservaciones.P_HgiNavegar = Nothing
        Me.TxtObservaciones.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtObservaciones.Properties.LinesCount = 6
        Me.TxtObservaciones.Size = New System.Drawing.Size(323, 58)
        Me.TxtObservaciones.TabIndex = 9
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(4, 49)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(26, 20)
        Me.HgiLabel4.TabIndex = 5
        Me.HgiLabel4.Text = "&Serial"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtSerial
        '
        Me.TxtSerial.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSerial.EnterMoveNextControl = True
        Me.TxtSerial.Location = New System.Drawing.Point(75, 49)
        Me.TxtSerial.Name = "TxtSerial"
        Me.TxtSerial.P_Defecto = CType(0, Byte)
        Me.TxtSerial.P_Edicion = 1
        Me.TxtSerial.P_HgiNavegar = Nothing
        Me.TxtSerial.P_Muestra = True
        Me.TxtSerial.P_Tabla = ""
        Me.TxtSerial.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSerial.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSerial.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSerial.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSerial.Size = New System.Drawing.Size(76, 20)
        Me.TxtSerial.TabIndex = 6
        Me.TxtSerial.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(4, 26)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel3.TabIndex = 1
        Me.HgiLabel3.Text = "&Fecha Adq."
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaAd
        '
        Me.DatFechaAd.EditValue = Nothing
        Me.DatFechaAd.EnterMoveNextControl = True
        Me.DatFechaAd.Location = New System.Drawing.Point(75, 26)
        Me.DatFechaAd.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaAd.Name = "DatFechaAd"
        Me.DatFechaAd.P_Defecto = CType(0, Byte)
        Me.DatFechaAd.P_HgiNavegar = Nothing
        Me.DatFechaAd.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaAd.Properties.Appearance.Options.UseFont = True
        Me.DatFechaAd.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaAd.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaAd.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaAd.Size = New System.Drawing.Size(81, 20)
        Me.DatFechaAd.TabIndex = 2
        '
        'CboTercero
        '
        Me.CboTercero._EsConsulta = False
        Me.CboTercero._EsGrid = False
        Me.CboTercero._EsPersonaliza = False
        Me.CboTercero._EsTactil = False
        Me.CboTercero.BackColor = System.Drawing.Color.Transparent
        Me.CboTercero.CampoClave1 = Nothing
        Me.CboTercero.CampoDes = Nothing
        Me.CboTercero.Location = New System.Drawing.Point(4, 4)
        Me.CboTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboTercero.Name = "CboTercero"
        Me.CboTercero.P_Edicion = 1
        Me.CboTercero.P_STT = Nothing
        Me.CboTercero.P_Tooltip = Nothing
        Me.CboTercero.PReadOnly = False
        Me.CboTercero.Size = New System.Drawing.Size(399, 20)
        Me.CboTercero.TabIndex = 0
        Me.CboTercero.Tabla = "TblTerceros"
        Me.CboTercero.titulo = "Tercero"
        '
        'TabUbicacion
        '
        Me.TabUbicacion.Controls.Add(Me.TblUbicacion)
        Me.TabUbicacion.Controls.Add(Me.TblParametro1)
        Me.TabUbicacion.Controls.Add(Me.HgiLabel11)
        Me.TabUbicacion.Controls.Add(Me.TxtResponsable)
        Me.TabUbicacion.Controls.Add(Me.CboSubCCosto)
        Me.TabUbicacion.Controls.Add(Me.CboCCosto)
        Me.TabUbicacion.Controls.Add(Me.CboSucursal)
        Me.TabUbicacion.Controls.Add(Me.TblGrupo)
        Me.TabUbicacion.Name = "TabUbicacion"
        Me.TabUbicacion.Size = New System.Drawing.Size(614, 254)
        Me.TabUbicacion.Tag = -1
        Me.TabUbicacion.Text = "Ubicacion"
        '
        'TblUbicacion
        '
        Me.TblUbicacion._EsConsulta = False
        Me.TblUbicacion._EsGrid = False
        Me.TblUbicacion._EsPersonaliza = False
        Me.TblUbicacion._EsTactil = False
        Me.TblUbicacion.BackColor = System.Drawing.Color.Transparent
        Me.TblUbicacion.CampoClave1 = Nothing
        Me.TblUbicacion.CampoDes = Nothing
        Me.TblUbicacion.Location = New System.Drawing.Point(4, 48)
        Me.TblUbicacion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUbicacion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUbicacion.Name = "TblUbicacion"
        Me.TblUbicacion.P_Edicion = 1
        Me.TblUbicacion.P_STT = Nothing
        Me.TblUbicacion.P_Tooltip = Nothing
        Me.TblUbicacion.PReadOnly = False
        Me.TblUbicacion.Size = New System.Drawing.Size(399, 20)
        Me.TblUbicacion.TabIndex = 3
        Me.TblUbicacion.Tabla = "TblUbicaciones"
        Me.TblUbicacion.titulo = "Ubicación"
        '
        'TblParametro1
        '
        Me.TblParametro1._EsConsulta = False
        Me.TblParametro1._EsGrid = False
        Me.TblParametro1._EsPersonaliza = False
        Me.TblParametro1._EsTactil = False
        Me.TblParametro1.BackColor = System.Drawing.Color.Transparent
        Me.TblParametro1.CampoClave1 = Nothing
        Me.TblParametro1.CampoDes = Nothing
        Me.TblParametro1.Location = New System.Drawing.Point(4, 26)
        Me.TblParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblParametro1.Name = "TblParametro1"
        Me.TblParametro1.P_Edicion = 1
        Me.TblParametro1.P_STT = Nothing
        Me.TblParametro1.P_Tooltip = Nothing
        Me.TblParametro1.PReadOnly = False
        Me.TblParametro1.Size = New System.Drawing.Size(399, 20)
        Me.TblParametro1.TabIndex = 2
        Me.TblParametro1.Tabla = "TblActParametro1"
        Me.TblParametro1.titulo = "Parametro1"
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel11.Appearance.Options.UseFont = True
        Me.HgiLabel11.Location = New System.Drawing.Point(3, 137)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = 1
        Me.HgiLabel11.Size = New System.Drawing.Size(61, 20)
        Me.HgiLabel11.TabIndex = 9
        Me.HgiLabel11.Text = "&Responsable"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtResponsable
        '
        Me.TxtResponsable.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtResponsable.EnterMoveNextControl = True
        Me.TxtResponsable.Location = New System.Drawing.Point(77, 136)
        Me.TxtResponsable.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtResponsable.Name = "TxtResponsable"
        Me.TxtResponsable.P_Defecto = CType(0, Byte)
        Me.TxtResponsable.P_Edicion = 1
        Me.TxtResponsable.P_HgiNavegar = Nothing
        Me.TxtResponsable.P_Muestra = True
        Me.TxtResponsable.P_Tabla = ""
        Me.TxtResponsable.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtResponsable.Properties.Appearance.Options.UseFont = True
        Me.TxtResponsable.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtResponsable.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResponsable.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtResponsable.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResponsable.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtResponsable.Size = New System.Drawing.Size(274, 20)
        Me.TxtResponsable.TabIndex = 7
        Me.TxtResponsable.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CboSubCCosto
        '
        Me.CboSubCCosto._EsConsulta = False
        Me.CboSubCCosto._EsGrid = False
        Me.CboSubCCosto._EsPersonaliza = False
        Me.CboSubCCosto._EsTactil = False
        Me.CboSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.CboSubCCosto.CampoClave1 = Nothing
        Me.CboSubCCosto.CampoDes = Nothing
        Me.CboSubCCosto.Location = New System.Drawing.Point(4, 114)
        Me.CboSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboSubCCosto.Name = "CboSubCCosto"
        Me.CboSubCCosto.P_Edicion = 1
        Me.CboSubCCosto.P_STT = Nothing
        Me.CboSubCCosto.P_Tooltip = Nothing
        Me.CboSubCCosto.PReadOnly = False
        Me.CboSubCCosto.Size = New System.Drawing.Size(399, 20)
        Me.CboSubCCosto.TabIndex = 6
        Me.CboSubCCosto.Tabla = "TblSubCCosto"
        Me.CboSubCCosto.titulo = "Sub C.Costo"
        '
        'CboCCosto
        '
        Me.CboCCosto._EsConsulta = False
        Me.CboCCosto._EsGrid = False
        Me.CboCCosto._EsPersonaliza = False
        Me.CboCCosto._EsTactil = False
        Me.CboCCosto.BackColor = System.Drawing.Color.Transparent
        Me.CboCCosto.CampoClave1 = Nothing
        Me.CboCCosto.CampoDes = Nothing
        Me.CboCCosto.Location = New System.Drawing.Point(4, 92)
        Me.CboCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboCCosto.Name = "CboCCosto"
        Me.CboCCosto.P_Edicion = 1
        Me.CboCCosto.P_STT = Nothing
        Me.CboCCosto.P_Tooltip = Nothing
        Me.CboCCosto.PReadOnly = False
        Me.CboCCosto.Size = New System.Drawing.Size(399, 20)
        Me.CboCCosto.TabIndex = 5
        Me.CboCCosto.Tabla = "TblCCosto"
        Me.CboCCosto.titulo = "C.Costo"
        '
        'CboSucursal
        '
        Me.CboSucursal._EsConsulta = False
        Me.CboSucursal._EsGrid = False
        Me.CboSucursal._EsPersonaliza = False
        Me.CboSucursal._EsTactil = False
        Me.CboSucursal.BackColor = System.Drawing.Color.Transparent
        Me.CboSucursal.CampoClave1 = Nothing
        Me.CboSucursal.CampoDes = Nothing
        Me.CboSucursal.Location = New System.Drawing.Point(4, 70)
        Me.CboSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboSucursal.Name = "CboSucursal"
        Me.CboSucursal.P_Edicion = 1
        Me.CboSucursal.P_STT = Nothing
        Me.CboSucursal.P_Tooltip = Nothing
        Me.CboSucursal.PReadOnly = False
        Me.CboSucursal.Size = New System.Drawing.Size(399, 20)
        Me.CboSucursal.TabIndex = 4
        Me.CboSucursal.Tabla = "TblSucursales"
        Me.CboSucursal.titulo = "Sucursal"
        '
        'TblGrupo
        '
        Me.TblGrupo._EsConsulta = False
        Me.TblGrupo._EsGrid = False
        Me.TblGrupo._EsPersonaliza = False
        Me.TblGrupo._EsTactil = False
        Me.TblGrupo.BackColor = System.Drawing.Color.Transparent
        Me.TblGrupo.CampoClave1 = Nothing
        Me.TblGrupo.CampoDes = Nothing
        Me.TblGrupo.Location = New System.Drawing.Point(4, 4)
        Me.TblGrupo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblGrupo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblGrupo.Name = "TblGrupo"
        Me.TblGrupo.P_Edicion = 1
        Me.TblGrupo.P_STT = Nothing
        Me.TblGrupo.P_Tooltip = Nothing
        Me.TblGrupo.PReadOnly = False
        Me.TblGrupo.Size = New System.Drawing.Size(399, 20)
        Me.TblGrupo.TabIndex = 1
        Me.TblGrupo.Tabla = "TblGrupoActivos"
        Me.TblGrupo.titulo = "Grupo"
        '
        'TabPcga
        '
        Me.TabPcga.Controls.Add(Me.HgiLabel14)
        Me.TabPcga.Controls.Add(Me.TxtVrResidual)
        Me.TabPcga.Controls.Add(Me.TxtVrLibro)
        Me.TabPcga.Controls.Add(Me.LblVrLibros)
        Me.TabPcga.Controls.Add(Me.HgiLabel7)
        Me.TabPcga.Controls.Add(Me.Cuentas)
        Me.TabPcga.Controls.Add(Me.HgiLabel8)
        Me.TabPcga.Controls.Add(Me.TxtVrDepreciacion)
        Me.TabPcga.Controls.Add(Me.HgiLabel6)
        Me.TabPcga.Controls.Add(Me.TxtTiempo)
        Me.TabPcga.Controls.Add(Me.TxtVrActivo)
        Me.TabPcga.Name = "TabPcga"
        Me.TabPcga.Size = New System.Drawing.Size(614, 254)
        Me.TabPcga.Tag = -1
        Me.TabPcga.Text = "Dep. PCGA"
        '
        'HgiLabel14
        '
        Me.HgiLabel14.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel14.Appearance.Options.UseFont = True
        Me.HgiLabel14.Location = New System.Drawing.Point(10, 118)
        Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel14.Name = "HgiLabel14"
        Me.HgiLabel14.P_Defecto = CType(0, Byte)
        Me.HgiLabel14.P_Edicion = 1
        Me.HgiLabel14.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel14.TabIndex = 3
        Me.HgiLabel14.Text = "&Vr Residual"
        Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVrResidual
        '
        Me.TxtVrResidual.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrResidual.EnterMoveNextControl = True
        Me.TxtVrResidual.Location = New System.Drawing.Point(92, 114)
        Me.TxtVrResidual.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrResidual.Name = "TxtVrResidual"
        Me.TxtVrResidual.P_Defecto = CType(0, Byte)
        Me.TxtVrResidual.P_Edicion = 1
        Me.TxtVrResidual.P_HgiNavegar = Nothing
        Me.TxtVrResidual.P_Muestra = True
        Me.TxtVrResidual.P_Tabla = ""
        Me.TxtVrResidual.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrResidual.Properties.Appearance.Options.UseFont = True
        Me.TxtVrResidual.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrResidual.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrResidual.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrResidual.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrResidual.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrResidual.Properties.Mask.EditMask = "n"
        Me.TxtVrResidual.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrResidual.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrResidual.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrResidual.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrResidual.TabIndex = 4
        Me.TxtVrResidual.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtVrLibro
        '
        Me.TxtVrLibro.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrLibro.Enabled = False
        Me.TxtVrLibro.EnterMoveNextControl = True
        Me.TxtVrLibro.Location = New System.Drawing.Point(91, 179)
        Me.TxtVrLibro.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrLibro.Name = "TxtVrLibro"
        Me.TxtVrLibro.P_Defecto = CType(0, Byte)
        Me.TxtVrLibro.P_Edicion = 1
        Me.TxtVrLibro.P_HgiNavegar = Nothing
        Me.TxtVrLibro.P_Muestra = True
        Me.TxtVrLibro.P_Tabla = ""
        Me.TxtVrLibro.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrLibro.Properties.Appearance.Options.UseFont = True
        Me.TxtVrLibro.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrLibro.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrLibro.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrLibro.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrLibro.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrLibro.Properties.Mask.EditMask = "n"
        Me.TxtVrLibro.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrLibro.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrLibro.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrLibro.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrLibro.TabIndex = 10
        Me.TxtVrLibro.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblVrLibros
        '
        Me.LblVrLibros.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVrLibros.Appearance.Options.UseFont = True
        Me.LblVrLibros.Location = New System.Drawing.Point(9, 180)
        Me.LblVrLibros.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblVrLibros.Name = "LblVrLibros"
        Me.LblVrLibros.P_Defecto = CType(0, Byte)
        Me.LblVrLibros.P_Edicion = 1
        Me.LblVrLibros.Size = New System.Drawing.Size(41, 20)
        Me.LblVrLibros.TabIndex = 9
        Me.LblVrLibros.Text = "&Vr Libros"
        Me.LblVrLibros.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel7.Appearance.Options.UseFont = True
        Me.HgiLabel7.Location = New System.Drawing.Point(8, 157)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(74, 20)
        Me.HgiLabel7.TabIndex = 7
        Me.HgiLabel7.Text = "&Vr Depreciación"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Cuentas
        '
        Me.Cuentas.Controls.Add(Me.TblCuentaGasto)
        Me.Cuentas.Controls.Add(Me.TblCuentaDepreciacion)
        Me.Cuentas.Controls.Add(Me.TblCuentaActivo)
        Me.Cuentas.Location = New System.Drawing.Point(3, 3)
        Me.Cuentas.Name = "Cuentas"
        Me.Cuentas.Size = New System.Drawing.Size(397, 84)
        Me.Cuentas.TabIndex = 0
        Me.Cuentas.TabStop = False
        Me.Cuentas.Text = "Cuentas"
        '
        'TblCuentaGasto
        '
        Me.TblCuentaGasto._EsConsulta = False
        Me.TblCuentaGasto._EsGrid = False
        Me.TblCuentaGasto._EsPersonaliza = False
        Me.TblCuentaGasto._EsTactil = False
        Me.TblCuentaGasto.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaGasto.CampoClave1 = Nothing
        Me.TblCuentaGasto.CampoDes = Nothing
        Me.TblCuentaGasto.Location = New System.Drawing.Point(6, 58)
        Me.TblCuentaGasto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaGasto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaGasto.Name = "TblCuentaGasto"
        Me.TblCuentaGasto.P_Edicion = 1
        Me.TblCuentaGasto.P_STT = Nothing
        Me.TblCuentaGasto.P_Tooltip = Nothing
        Me.TblCuentaGasto.PReadOnly = False
        Me.TblCuentaGasto.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaGasto.TabIndex = 2
        Me.TblCuentaGasto.Tabla = "TblPlanContablePCGA"
        Me.TblCuentaGasto.titulo = "Gasto"
        '
        'TblCuentaDepreciacion
        '
        Me.TblCuentaDepreciacion._EsConsulta = False
        Me.TblCuentaDepreciacion._EsGrid = False
        Me.TblCuentaDepreciacion._EsPersonaliza = False
        Me.TblCuentaDepreciacion._EsTactil = False
        Me.TblCuentaDepreciacion.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaDepreciacion.CampoClave1 = Nothing
        Me.TblCuentaDepreciacion.CampoDes = Nothing
        Me.TblCuentaDepreciacion.Location = New System.Drawing.Point(6, 37)
        Me.TblCuentaDepreciacion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaDepreciacion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaDepreciacion.Name = "TblCuentaDepreciacion"
        Me.TblCuentaDepreciacion.P_Edicion = 1
        Me.TblCuentaDepreciacion.P_STT = Nothing
        Me.TblCuentaDepreciacion.P_Tooltip = Nothing
        Me.TblCuentaDepreciacion.PReadOnly = False
        Me.TblCuentaDepreciacion.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaDepreciacion.TabIndex = 1
        Me.TblCuentaDepreciacion.Tabla = "TblPlanContablePCGA"
        Me.TblCuentaDepreciacion.titulo = "Depreciación"
        '
        'TblCuentaActivo
        '
        Me.TblCuentaActivo._EsConsulta = False
        Me.TblCuentaActivo._EsGrid = False
        Me.TblCuentaActivo._EsPersonaliza = False
        Me.TblCuentaActivo._EsTactil = False
        Me.TblCuentaActivo.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaActivo.CampoClave1 = Nothing
        Me.TblCuentaActivo.CampoDes = Nothing
        Me.TblCuentaActivo.Location = New System.Drawing.Point(6, 16)
        Me.TblCuentaActivo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaActivo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaActivo.Name = "TblCuentaActivo"
        Me.TblCuentaActivo.P_Edicion = 1
        Me.TblCuentaActivo.P_STT = Nothing
        Me.TblCuentaActivo.P_Tooltip = Nothing
        Me.TblCuentaActivo.PReadOnly = False
        Me.TblCuentaActivo.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaActivo.TabIndex = 0
        Me.TblCuentaActivo.Tabla = "TblPlanContablePCGA"
        Me.TblCuentaActivo.titulo = "Activo"
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Appearance.Options.UseFont = True
        Me.HgiLabel8.Location = New System.Drawing.Point(9, 90)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel8.TabIndex = 1
        Me.HgiLabel8.Text = "&Vida Util"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVrDepreciacion
        '
        Me.TxtVrDepreciacion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrDepreciacion.Enabled = False
        Me.TxtVrDepreciacion.EnterMoveNextControl = True
        Me.TxtVrDepreciacion.Location = New System.Drawing.Point(91, 157)
        Me.TxtVrDepreciacion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrDepreciacion.Name = "TxtVrDepreciacion"
        Me.TxtVrDepreciacion.P_Defecto = CType(0, Byte)
        Me.TxtVrDepreciacion.P_Edicion = 1
        Me.TxtVrDepreciacion.P_HgiNavegar = Nothing
        Me.TxtVrDepreciacion.P_Muestra = True
        Me.TxtVrDepreciacion.P_Tabla = ""
        Me.TxtVrDepreciacion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrDepreciacion.Properties.Appearance.Options.UseFont = True
        Me.TxtVrDepreciacion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrDepreciacion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDepreciacion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrDepreciacion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDepreciacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrDepreciacion.Properties.Mask.EditMask = "n"
        Me.TxtVrDepreciacion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrDepreciacion.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrDepreciacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrDepreciacion.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrDepreciacion.TabIndex = 8
        Me.TxtVrDepreciacion.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(9, 136)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(43, 20)
        Me.HgiLabel6.TabIndex = 5
        Me.HgiLabel6.Text = "&Vr Activo"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTiempo
        '
        Me.TxtTiempo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTiempo.EnterMoveNextControl = True
        Me.TxtTiempo.Location = New System.Drawing.Point(92, 92)
        Me.TxtTiempo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTiempo.Name = "TxtTiempo"
        Me.TxtTiempo.P_Defecto = CType(0, Byte)
        Me.TxtTiempo.P_Edicion = 1
        Me.TxtTiempo.P_HgiNavegar = Nothing
        Me.TxtTiempo.P_Muestra = True
        Me.TxtTiempo.P_Tabla = ""
        Me.TxtTiempo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTiempo.Properties.Appearance.Options.UseFont = True
        Me.TxtTiempo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTiempo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTiempo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTiempo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTiempo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTiempo.Size = New System.Drawing.Size(77, 20)
        Me.TxtTiempo.TabIndex = 2
        Me.TxtTiempo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtVrActivo
        '
        Me.TxtVrActivo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrActivo.Enabled = False
        Me.TxtVrActivo.EnterMoveNextControl = True
        Me.TxtVrActivo.Location = New System.Drawing.Point(91, 136)
        Me.TxtVrActivo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrActivo.Name = "TxtVrActivo"
        Me.TxtVrActivo.P_Defecto = CType(0, Byte)
        Me.TxtVrActivo.P_Edicion = 1
        Me.TxtVrActivo.P_HgiNavegar = Nothing
        Me.TxtVrActivo.P_Muestra = True
        Me.TxtVrActivo.P_Tabla = ""
        Me.TxtVrActivo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrActivo.Properties.Appearance.Options.UseFont = True
        Me.TxtVrActivo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrActivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrActivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrActivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrActivo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrActivo.Properties.Mask.EditMask = "n"
        Me.TxtVrActivo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrActivo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrActivo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrActivo.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrActivo.TabIndex = 6
        Me.TxtVrActivo.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TabNIIF
        '
        Me.TabNIIF.Controls.Add(Me.ChkDesmantelamiento)
        Me.TabNIIF.Controls.Add(Me.GrDesmantelamiento)
        Me.TabNIIF.Controls.Add(Me.HgiLabel17)
        Me.TabNIIF.Controls.Add(Me.TxtVrResidualNiif)
        Me.TabNIIF.Controls.Add(Me.TblIndicador)
        Me.TabNIIF.Controls.Add(Me.Label26)
        Me.TabNIIF.Controls.Add(Me.RgrMetodo)
        Me.TabNIIF.Controls.Add(Me.HgiLabel13)
        Me.TabNIIF.Controls.Add(Me.GroupBox1)
        Me.TabNIIF.Controls.Add(Me.LblVUNIIF)
        Me.TabNIIF.Controls.Add(Me.TxtVrDepreciacionNiif)
        Me.TabNIIF.Controls.Add(Me.HgiLabel15)
        Me.TabNIIF.Controls.Add(Me.TxtUnidades)
        Me.TabNIIF.Controls.Add(Me.TxtVrActivoNiif)
        Me.TabNIIF.Name = "TabNIIF"
        Me.TabNIIF.Size = New System.Drawing.Size(614, 254)
        Me.TabNIIF.Tag = -1
        Me.TabNIIF.Text = "Dep. NIIF"
        '
        'ChkDesmantelamiento
        '
        Me.ChkDesmantelamiento.DeshabilitaM = True
        Me.ChkDesmantelamiento.Location = New System.Drawing.Point(170, 152)
        Me.ChkDesmantelamiento.Name = "ChkDesmantelamiento"
        Me.ChkDesmantelamiento.P_Edicion = 1
        Me.ChkDesmantelamiento.Properties.AutoHeight = False
        Me.ChkDesmantelamiento.Properties.AutoWidth = True
        Me.ChkDesmantelamiento.Properties.Caption = "Desmantelamiento"
        Me.ChkDesmantelamiento.Size = New System.Drawing.Size(110, 14)
        Me.ChkDesmantelamiento.TabIndex = 83
        '
        'GrDesmantelamiento
        '
        Me.GrDesmantelamiento.Controls.Add(Me.TblCuentaDesmantelamientoGastoNIIF)
        Me.GrDesmantelamiento.Controls.Add(Me.TblCuentaDesmantelamientoNIIF)
        Me.GrDesmantelamiento.Controls.Add(Me.TxtVrDesmantelamientoNiif)
        Me.GrDesmantelamiento.Controls.Add(Me.HgiLabel16)
        Me.GrDesmantelamiento.Location = New System.Drawing.Point(170, 154)
        Me.GrDesmantelamiento.Name = "GrDesmantelamiento"
        Me.GrDesmantelamiento.P_Edicion = 1
        Me.GrDesmantelamiento.Size = New System.Drawing.Size(301, 86)
        Me.GrDesmantelamiento.TabIndex = 82
        Me.GrDesmantelamiento.TabStop = False
        '
        'TblCuentaDesmantelamientoGastoNIIF
        '
        Me.TblCuentaDesmantelamientoGastoNIIF._EsConsulta = False
        Me.TblCuentaDesmantelamientoGastoNIIF._EsGrid = False
        Me.TblCuentaDesmantelamientoGastoNIIF._EsPersonaliza = False
        Me.TblCuentaDesmantelamientoGastoNIIF._EsTactil = False
        Me.TblCuentaDesmantelamientoGastoNIIF.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaDesmantelamientoGastoNIIF.CampoClave1 = Nothing
        Me.TblCuentaDesmantelamientoGastoNIIF.CampoDes = Nothing
        Me.TblCuentaDesmantelamientoGastoNIIF.Location = New System.Drawing.Point(7, 59)
        Me.TblCuentaDesmantelamientoGastoNIIF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaDesmantelamientoGastoNIIF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaDesmantelamientoGastoNIIF.Name = "TblCuentaDesmantelamientoGastoNIIF"
        Me.TblCuentaDesmantelamientoGastoNIIF.P_Edicion = 1
        Me.TblCuentaDesmantelamientoGastoNIIF.P_STT = Nothing
        Me.TblCuentaDesmantelamientoGastoNIIF.P_Tooltip = Nothing
        Me.TblCuentaDesmantelamientoGastoNIIF.PReadOnly = False
        Me.TblCuentaDesmantelamientoGastoNIIF.Size = New System.Drawing.Size(287, 20)
        Me.TblCuentaDesmantelamientoGastoNIIF.TabIndex = 83
        Me.TblCuentaDesmantelamientoGastoNIIF.Tabla = "TblPlanContableNIIF"
        Me.TblCuentaDesmantelamientoGastoNIIF.titulo = "Gasto"
        '
        'TblCuentaDesmantelamientoNIIF
        '
        Me.TblCuentaDesmantelamientoNIIF._EsConsulta = False
        Me.TblCuentaDesmantelamientoNIIF._EsGrid = False
        Me.TblCuentaDesmantelamientoNIIF._EsPersonaliza = False
        Me.TblCuentaDesmantelamientoNIIF._EsTactil = False
        Me.TblCuentaDesmantelamientoNIIF.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaDesmantelamientoNIIF.CampoClave1 = Nothing
        Me.TblCuentaDesmantelamientoNIIF.CampoDes = Nothing
        Me.TblCuentaDesmantelamientoNIIF.Location = New System.Drawing.Point(7, 38)
        Me.TblCuentaDesmantelamientoNIIF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaDesmantelamientoNIIF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaDesmantelamientoNIIF.Name = "TblCuentaDesmantelamientoNIIF"
        Me.TblCuentaDesmantelamientoNIIF.P_Edicion = 1
        Me.TblCuentaDesmantelamientoNIIF.P_STT = Nothing
        Me.TblCuentaDesmantelamientoNIIF.P_Tooltip = Nothing
        Me.TblCuentaDesmantelamientoNIIF.PReadOnly = False
        Me.TblCuentaDesmantelamientoNIIF.Size = New System.Drawing.Size(287, 20)
        Me.TblCuentaDesmantelamientoNIIF.TabIndex = 82
        Me.TblCuentaDesmantelamientoNIIF.Tabla = "TblPlanContableNIIF"
        Me.TblCuentaDesmantelamientoNIIF.titulo = "Cuenta"
        '
        'TxtVrDesmantelamientoNiif
        '
        Me.TxtVrDesmantelamientoNiif.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrDesmantelamientoNiif.EnterMoveNextControl = True
        Me.TxtVrDesmantelamientoNiif.Location = New System.Drawing.Point(79, 17)
        Me.TxtVrDesmantelamientoNiif.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrDesmantelamientoNiif.Name = "TxtVrDesmantelamientoNiif"
        Me.TxtVrDesmantelamientoNiif.P_Defecto = CType(0, Byte)
        Me.TxtVrDesmantelamientoNiif.P_Edicion = 1
        Me.TxtVrDesmantelamientoNiif.P_HgiNavegar = Nothing
        Me.TxtVrDesmantelamientoNiif.P_Muestra = True
        Me.TxtVrDesmantelamientoNiif.P_Tabla = ""
        Me.TxtVrDesmantelamientoNiif.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrDesmantelamientoNiif.Properties.Appearance.Options.UseFont = True
        Me.TxtVrDesmantelamientoNiif.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrDesmantelamientoNiif.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDesmantelamientoNiif.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrDesmantelamientoNiif.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDesmantelamientoNiif.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrDesmantelamientoNiif.Properties.Mask.EditMask = "n"
        Me.TxtVrDesmantelamientoNiif.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrDesmantelamientoNiif.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrDesmantelamientoNiif.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrDesmantelamientoNiif.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrDesmantelamientoNiif.TabIndex = 80
        Me.TxtVrDesmantelamientoNiif.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel16
        '
        Me.HgiLabel16.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel16.Appearance.Options.UseFont = True
        Me.HgiLabel16.Location = New System.Drawing.Point(7, 20)
        Me.HgiLabel16.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel16.Name = "HgiLabel16"
        Me.HgiLabel16.P_Defecto = CType(0, Byte)
        Me.HgiLabel16.P_Edicion = 1
        Me.HgiLabel16.Size = New System.Drawing.Size(24, 20)
        Me.HgiLabel16.TabIndex = 81
        Me.HgiLabel16.Text = "&Valor"
        Me.HgiLabel16.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel17
        '
        Me.HgiLabel17.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel17.Appearance.Options.UseFont = True
        Me.HgiLabel17.Location = New System.Drawing.Point(14, 220)
        Me.HgiLabel17.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel17.Name = "HgiLabel17"
        Me.HgiLabel17.P_Defecto = CType(0, Byte)
        Me.HgiLabel17.P_Edicion = 1
        Me.HgiLabel17.Size = New System.Drawing.Size(53, 20)
        Me.HgiLabel17.TabIndex = 79
        Me.HgiLabel17.Text = "&Vr Residual"
        Me.HgiLabel17.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVrResidualNiif
        '
        Me.TxtVrResidualNiif.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrResidualNiif.EnterMoveNextControl = True
        Me.TxtVrResidualNiif.Location = New System.Drawing.Point(86, 216)
        Me.TxtVrResidualNiif.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrResidualNiif.Name = "TxtVrResidualNiif"
        Me.TxtVrResidualNiif.P_Defecto = CType(0, Byte)
        Me.TxtVrResidualNiif.P_Edicion = 1
        Me.TxtVrResidualNiif.P_HgiNavegar = Nothing
        Me.TxtVrResidualNiif.P_Muestra = True
        Me.TxtVrResidualNiif.P_Tabla = ""
        Me.TxtVrResidualNiif.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrResidualNiif.Properties.Appearance.Options.UseFont = True
        Me.TxtVrResidualNiif.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrResidualNiif.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrResidualNiif.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrResidualNiif.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrResidualNiif.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrResidualNiif.Properties.Mask.EditMask = "n"
        Me.TxtVrResidualNiif.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrResidualNiif.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrResidualNiif.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrResidualNiif.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrResidualNiif.TabIndex = 78
        Me.TxtVrResidualNiif.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TblIndicador
        '
        Me.TblIndicador._EsConsulta = False
        Me.TblIndicador._EsGrid = False
        Me.TblIndicador._EsPersonaliza = False
        Me.TblIndicador._EsTactil = False
        Me.TblIndicador.BackColor = System.Drawing.Color.Transparent
        Me.TblIndicador.CampoClave1 = Nothing
        Me.TblIndicador.CampoDes = Nothing
        Me.TblIndicador.Location = New System.Drawing.Point(14, 131)
        Me.TblIndicador.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblIndicador.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblIndicador.Name = "TblIndicador"
        Me.TblIndicador.P_Edicion = 1
        Me.TblIndicador.P_STT = Nothing
        Me.TblIndicador.P_Tooltip = Nothing
        Me.TblIndicador.PReadOnly = False
        Me.TblIndicador.Size = New System.Drawing.Size(320, 20)
        Me.TblIndicador.TabIndex = 77
        Me.TblIndicador.Tabla = "TblVariables"
        Me.TblIndicador.titulo = "Indicador"
        '
        'Label26
        '
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.Label26.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label26.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label26.Location = New System.Drawing.Point(11, 90)
        Me.Label26.Name = "Label26"
        Me.Label26.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label26.Size = New System.Drawing.Size(77, 12)
        Me.Label26.TabIndex = 76
        Me.Label26.Text = "Metodo"
        '
        'RgrMetodo
        '
        Me.RgrMetodo.Location = New System.Drawing.Point(11, 103)
        Me.RgrMetodo.Name = "RgrMetodo"
        Me.RgrMetodo.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrMetodo.Properties.Appearance.Options.UseBackColor = True
        Me.RgrMetodo.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Lineal"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Basado en Uso"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Decreciente")})
        Me.RgrMetodo.Size = New System.Drawing.Size(323, 24)
        Me.RgrMetodo.TabIndex = 75
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel13.Appearance.Options.UseFont = True
        Me.HgiLabel13.Location = New System.Drawing.Point(14, 199)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = 1
        Me.HgiLabel13.Size = New System.Drawing.Size(61, 20)
        Me.HgiLabel13.TabIndex = 17
        Me.HgiLabel13.Text = "&Depreciación"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TblCuentaGastoNIIF)
        Me.GroupBox1.Controls.Add(Me.TblCuentaDepreciacionNIIF)
        Me.GroupBox1.Controls.Add(Me.TblCuentaActivoNIIF)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 3)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(397, 84)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Cuentas"
        '
        'TblCuentaGastoNIIF
        '
        Me.TblCuentaGastoNIIF._EsConsulta = False
        Me.TblCuentaGastoNIIF._EsGrid = False
        Me.TblCuentaGastoNIIF._EsPersonaliza = False
        Me.TblCuentaGastoNIIF._EsTactil = False
        Me.TblCuentaGastoNIIF.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaGastoNIIF.CampoClave1 = Nothing
        Me.TblCuentaGastoNIIF.CampoDes = Nothing
        Me.TblCuentaGastoNIIF.Location = New System.Drawing.Point(6, 58)
        Me.TblCuentaGastoNIIF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaGastoNIIF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaGastoNIIF.Name = "TblCuentaGastoNIIF"
        Me.TblCuentaGastoNIIF.P_Edicion = 1
        Me.TblCuentaGastoNIIF.P_STT = Nothing
        Me.TblCuentaGastoNIIF.P_Tooltip = Nothing
        Me.TblCuentaGastoNIIF.PReadOnly = False
        Me.TblCuentaGastoNIIF.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaGastoNIIF.TabIndex = 13
        Me.TblCuentaGastoNIIF.Tabla = "TblPlanContableNIIF"
        Me.TblCuentaGastoNIIF.titulo = "Gasto"
        '
        'TblCuentaDepreciacionNIIF
        '
        Me.TblCuentaDepreciacionNIIF._EsConsulta = False
        Me.TblCuentaDepreciacionNIIF._EsGrid = False
        Me.TblCuentaDepreciacionNIIF._EsPersonaliza = False
        Me.TblCuentaDepreciacionNIIF._EsTactil = False
        Me.TblCuentaDepreciacionNIIF.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaDepreciacionNIIF.CampoClave1 = Nothing
        Me.TblCuentaDepreciacionNIIF.CampoDes = Nothing
        Me.TblCuentaDepreciacionNIIF.Location = New System.Drawing.Point(6, 37)
        Me.TblCuentaDepreciacionNIIF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaDepreciacionNIIF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaDepreciacionNIIF.Name = "TblCuentaDepreciacionNIIF"
        Me.TblCuentaDepreciacionNIIF.P_Edicion = 1
        Me.TblCuentaDepreciacionNIIF.P_STT = Nothing
        Me.TblCuentaDepreciacionNIIF.P_Tooltip = Nothing
        Me.TblCuentaDepreciacionNIIF.PReadOnly = False
        Me.TblCuentaDepreciacionNIIF.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaDepreciacionNIIF.TabIndex = 12
        Me.TblCuentaDepreciacionNIIF.Tabla = "TblPlanContableNIIF"
        Me.TblCuentaDepreciacionNIIF.titulo = "Depreciación"
        '
        'TblCuentaActivoNIIF
        '
        Me.TblCuentaActivoNIIF._EsConsulta = False
        Me.TblCuentaActivoNIIF._EsGrid = False
        Me.TblCuentaActivoNIIF._EsPersonaliza = False
        Me.TblCuentaActivoNIIF._EsTactil = False
        Me.TblCuentaActivoNIIF.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaActivoNIIF.CampoClave1 = Nothing
        Me.TblCuentaActivoNIIF.CampoDes = Nothing
        Me.TblCuentaActivoNIIF.Location = New System.Drawing.Point(6, 16)
        Me.TblCuentaActivoNIIF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaActivoNIIF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaActivoNIIF.Name = "TblCuentaActivoNIIF"
        Me.TblCuentaActivoNIIF.P_Edicion = 1
        Me.TblCuentaActivoNIIF.P_STT = Nothing
        Me.TblCuentaActivoNIIF.P_Tooltip = Nothing
        Me.TblCuentaActivoNIIF.PReadOnly = False
        Me.TblCuentaActivoNIIF.Size = New System.Drawing.Size(380, 20)
        Me.TblCuentaActivoNIIF.TabIndex = 11
        Me.TblCuentaActivoNIIF.Tabla = "TblPlanContableNIIF"
        Me.TblCuentaActivoNIIF.titulo = "Activo"
        '
        'LblVUNIIF
        '
        Me.LblVUNIIF.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVUNIIF.Appearance.Options.UseFont = True
        Me.LblVUNIIF.Location = New System.Drawing.Point(14, 152)
        Me.LblVUNIIF.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblVUNIIF.Name = "LblVUNIIF"
        Me.LblVUNIIF.P_Defecto = CType(0, Byte)
        Me.LblVUNIIF.P_Edicion = 1
        Me.LblVUNIIF.Size = New System.Drawing.Size(38, 20)
        Me.LblVUNIIF.TabIndex = 13
        Me.LblVUNIIF.Text = "&Vida Util"
        Me.LblVUNIIF.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtVrDepreciacionNiif
        '
        Me.TxtVrDepreciacionNiif.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrDepreciacionNiif.Enabled = False
        Me.TxtVrDepreciacionNiif.EnterMoveNextControl = True
        Me.TxtVrDepreciacionNiif.Location = New System.Drawing.Point(86, 194)
        Me.TxtVrDepreciacionNiif.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrDepreciacionNiif.Name = "TxtVrDepreciacionNiif"
        Me.TxtVrDepreciacionNiif.P_Defecto = CType(0, Byte)
        Me.TxtVrDepreciacionNiif.P_Edicion = 1
        Me.TxtVrDepreciacionNiif.P_HgiNavegar = Nothing
        Me.TxtVrDepreciacionNiif.P_Muestra = True
        Me.TxtVrDepreciacionNiif.P_Tabla = ""
        Me.TxtVrDepreciacionNiif.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrDepreciacionNiif.Properties.Appearance.Options.UseFont = True
        Me.TxtVrDepreciacionNiif.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrDepreciacionNiif.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDepreciacionNiif.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrDepreciacionNiif.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrDepreciacionNiif.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrDepreciacionNiif.Properties.Mask.EditMask = "n"
        Me.TxtVrDepreciacionNiif.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrDepreciacionNiif.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrDepreciacionNiif.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrDepreciacionNiif.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrDepreciacionNiif.TabIndex = 16
        Me.TxtVrDepreciacionNiif.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel15
        '
        Me.HgiLabel15.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel15.Appearance.Options.UseFont = True
        Me.HgiLabel15.Location = New System.Drawing.Point(14, 174)
        Me.HgiLabel15.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel15.Name = "HgiLabel15"
        Me.HgiLabel15.P_Defecto = CType(0, Byte)
        Me.HgiLabel15.P_Edicion = 1
        Me.HgiLabel15.Size = New System.Drawing.Size(43, 20)
        Me.HgiLabel15.TabIndex = 15
        Me.HgiLabel15.Text = "&Vr Activo"
        Me.HgiLabel15.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtUnidades
        '
        Me.TxtUnidades.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtUnidades.EnterMoveNextControl = True
        Me.TxtUnidades.Location = New System.Drawing.Point(86, 152)
        Me.TxtUnidades.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtUnidades.Name = "TxtUnidades"
        Me.TxtUnidades.P_Defecto = CType(0, Byte)
        Me.TxtUnidades.P_Edicion = 1
        Me.TxtUnidades.P_HgiNavegar = Nothing
        Me.TxtUnidades.P_Muestra = True
        Me.TxtUnidades.P_Tabla = ""
        Me.TxtUnidades.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtUnidades.Properties.Appearance.Options.UseFont = True
        Me.TxtUnidades.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtUnidades.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtUnidades.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtUnidades.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtUnidades.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtUnidades.Size = New System.Drawing.Size(67, 20)
        Me.TxtUnidades.TabIndex = 12
        Me.TxtUnidades.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtVrActivoNiif
        '
        Me.TxtVrActivoNiif.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVrActivoNiif.Enabled = False
        Me.TxtVrActivoNiif.EnterMoveNextControl = True
        Me.TxtVrActivoNiif.Location = New System.Drawing.Point(86, 173)
        Me.TxtVrActivoNiif.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtVrActivoNiif.Name = "TxtVrActivoNiif"
        Me.TxtVrActivoNiif.P_Defecto = CType(0, Byte)
        Me.TxtVrActivoNiif.P_Edicion = 1
        Me.TxtVrActivoNiif.P_HgiNavegar = Nothing
        Me.TxtVrActivoNiif.P_Muestra = True
        Me.TxtVrActivoNiif.P_Tabla = ""
        Me.TxtVrActivoNiif.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtVrActivoNiif.Properties.Appearance.Options.UseFont = True
        Me.TxtVrActivoNiif.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVrActivoNiif.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrActivoNiif.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVrActivoNiif.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVrActivoNiif.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtVrActivoNiif.Properties.Mask.EditMask = "n"
        Me.TxtVrActivoNiif.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVrActivoNiif.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVrActivoNiif.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVrActivoNiif.Size = New System.Drawing.Size(77, 20)
        Me.TxtVrActivoNiif.TabIndex = 14
        Me.TxtVrActivoNiif.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TabOtrosDatos
        '
        Me.TabOtrosDatos.Controls.Add(Me.DgrSeguros)
        Me.TabOtrosDatos.Controls.Add(Me.HgiLabel10)
        Me.TabOtrosDatos.Controls.Add(Me.HgiLabel9)
        Me.TabOtrosDatos.Controls.Add(Me.TxtPignoracion)
        Me.TabOtrosDatos.Controls.Add(Me.TxtGarantia)
        Me.TabOtrosDatos.Name = "TabOtrosDatos"
        Me.TabOtrosDatos.Size = New System.Drawing.Size(614, 254)
        Me.TabOtrosDatos.Tag = -1
        Me.TabOtrosDatos.Text = "Otros Datos"
        '
        'DgrSeguros
        '
        Me.DgrSeguros.Adicionar = True
        Me.DgrSeguros.AutoGuardar = False
        Me.DgrSeguros.CamposAnt = True
        Me.DgrSeguros.Defecto = True
        Me.DgrSeguros.EmbeddedNavigator.Text = "Barra de desplazamiento"
        Me.DgrSeguros.Location = New System.Drawing.Point(6, 121)
        Me.DgrSeguros.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrSeguros.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrSeguros.MuestraGrupo = False
        Me.DgrSeguros.MuestraTitulo = False
        Me.DgrSeguros.Name = "DgrSeguros"
        Me.DgrSeguros.P_Edicion = 1
        Me.DgrSeguros.Size = New System.Drawing.Size(397, 48)
        Me.DgrSeguros.SoloLectura = False
        Me.DgrSeguros.SoloLecturaW = False
        Me.DgrSeguros.TabIndex = 5
        Me.DgrSeguros.TeclaMaestro = False
        Me.DgrSeguros.Titulo = Nothing
        Me.DgrSeguros.ValidaCeros = True
        Me.DgrSeguros.Visible = False
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel10.Appearance.Options.UseFont = True
        Me.HgiLabel10.Location = New System.Drawing.Point(199, 13)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = 1
        Me.HgiLabel10.Size = New System.Drawing.Size(55, 20)
        Me.HgiLabel10.TabIndex = 4
        Me.HgiLabel10.Text = "&Pignoración"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel9.Appearance.Options.UseFont = True
        Me.HgiLabel9.Location = New System.Drawing.Point(3, 13)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = 1
        Me.HgiLabel9.Size = New System.Drawing.Size(41, 20)
        Me.HgiLabel9.TabIndex = 3
        Me.HgiLabel9.Text = "&Garantia"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPignoracion
        '
        Me.TxtPignoracion.Location = New System.Drawing.Point(202, 39)
        Me.TxtPignoracion.Name = "TxtPignoracion"
        Me.TxtPignoracion.P_Defecto = CType(0, Byte)
        Me.TxtPignoracion.P_HgiNavegar = Nothing
        Me.TxtPignoracion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPignoracion.Properties.LinesCount = 6
        Me.TxtPignoracion.Size = New System.Drawing.Size(192, 64)
        Me.TxtPignoracion.TabIndex = 1
        '
        'TxtGarantia
        '
        Me.TxtGarantia.Location = New System.Drawing.Point(3, 39)
        Me.TxtGarantia.Name = "TxtGarantia"
        Me.TxtGarantia.P_Defecto = CType(0, Byte)
        Me.TxtGarantia.P_HgiNavegar = Nothing
        Me.TxtGarantia.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtGarantia.Properties.LinesCount = 6
        Me.TxtGarantia.Size = New System.Drawing.Size(192, 64)
        Me.TxtGarantia.TabIndex = 0
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(5, 4)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel2.TabIndex = 0
        Me.HgiLabel2.Text = "&Código"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(5, 25)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "&Descripción"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiTextDescripcion
        '
        Me.HgiTextDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextDescripcion.EnterMoveNextControl = True
        Me.HgiTextDescripcion.Location = New System.Drawing.Point(76, 25)
        Me.HgiTextDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiTextDescripcion.Name = "HgiTextDescripcion"
        Me.HgiTextDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiTextDescripcion.P_Edicion = 1
        Me.HgiTextDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiTextDescripcion.P_Muestra = True
        Me.HgiTextDescripcion.P_Tabla = ""
        Me.HgiTextDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseFont = True
        Me.HgiTextDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 4)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = 1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = True
        Me.HgiText1.P_Tabla = "TblConActivos"
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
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
        Me.Detalle.Size = New System.Drawing.Size(630, 335)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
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
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(630, 335)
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
        Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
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
        Me.PanelTitulo.Location = New System.Drawing.Point(-3, 1)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(657, 35)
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
        'FrmActivos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(689, 448)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmActivos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AActivos"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtEmpresa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.TabAdquisicion.ResumeLayout(False)
        Me.TabAdquisicion.PerformLayout()
        CType(Me.DatFechaRet.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaRet.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVrAdquisicion1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtObservaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSerial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAd.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaAd.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabUbicacion.ResumeLayout(False)
        Me.TabUbicacion.PerformLayout()
        CType(Me.TxtResponsable.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPcga.ResumeLayout(False)
        Me.TabPcga.PerformLayout()
        CType(Me.TxtVrResidual.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVrLibro.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Cuentas.ResumeLayout(False)
        CType(Me.TxtVrDepreciacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTiempo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVrActivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabNIIF.ResumeLayout(False)
        Me.TabNIIF.PerformLayout()
        CType(Me.ChkDesmantelamiento.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrDesmantelamiento.ResumeLayout(False)
        Me.GrDesmantelamiento.PerformLayout()
        CType(Me.TxtVrDesmantelamientoNiif.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVrResidualNiif.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgrMetodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.TxtVrDepreciacionNiif.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtUnidades.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVrActivoNiif.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabOtrosDatos.ResumeLayout(False)
        Me.TabOtrosDatos.PerformLayout()
        CType(Me.DgrSeguros, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPignoracion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtGarantia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
	Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents HgiTextDescripcion As FworkHgi.HgiText
	Public WithEvents HgiText1 As FworkHgi.HgiText
	Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
	Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents Tab As FworkHgi.HgiTab
	Friend WithEvents TabAdquisicion As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents TabUbicacion As DevExpress.XtraTab.XtraTabPage
	Public WithEvents TxtEmpresa As FworkHgi.HgiText
	Friend WithEvents CboTercero As FworkHgi.HgiComboTabla
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents TxtVrAdquisicion1 As FworkHgi.HgiText
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents TxtSerial As FworkHgi.HgiText
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents DatFechaAd As FworkHgi.HgiFecha
	Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
	Friend WithEvents TxtVrDepreciacion As FworkHgi.HgiText
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
	Friend WithEvents TxtVrActivo As FworkHgi.HgiText
	Friend WithEvents TblGrupo As FworkHgi.HgiComboTabla
	Friend WithEvents CboSubCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents CboCCosto As FworkHgi.HgiComboTabla
	Friend WithEvents CboSucursal As FworkHgi.HgiComboTabla
	Friend WithEvents TabPcga As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
	Friend WithEvents TxtTiempo As FworkHgi.HgiText
	Friend WithEvents TabOtrosDatos As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents Cuentas As System.Windows.Forms.GroupBox
	Friend WithEvents TblCuentaGasto As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaDepreciacion As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaActivo As FworkHgi.HgiComboTabla
	Friend WithEvents TxtPignoracion As FworkHgi.HgiMemoText
	Friend WithEvents TxtGarantia As FworkHgi.HgiMemoText
	Friend WithEvents DgrSeguros As FworkHgi.HgiGrid
	Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
	Friend WithEvents TxtResponsable As FworkHgi.HgiText
	Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
	Friend WithEvents TxtObservaciones As FworkHgi.HgiMemoText
	Friend WithEvents TblActivo As FworkHgi.HgiComboTabla
	Friend WithEvents TabNIIF As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents HgiLabel13 As FworkHgi.HgiLabel
	Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
	Friend WithEvents TblCuentaGastoNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaDepreciacionNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaActivoNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents LblVUNIIF As FworkHgi.HgiLabel
	Friend WithEvents TxtVrDepreciacionNiif As FworkHgi.HgiText
	Friend WithEvents HgiLabel15 As FworkHgi.HgiLabel
	Friend WithEvents TxtUnidades As FworkHgi.HgiText
	Friend WithEvents TxtVrActivoNiif As FworkHgi.HgiText
	Public WithEvents Label26 As System.Windows.Forms.Label
	Friend WithEvents RgrMetodo As DevExpress.XtraEditors.RadioGroup
	Friend WithEvents TblIndicador As FworkHgi.HgiComboTabla
	Friend WithEvents HgiLabel16 As FworkHgi.HgiLabel
	Friend WithEvents TxtVrDesmantelamientoNiif As FworkHgi.HgiText
	Friend WithEvents HgiLabel17 As FworkHgi.HgiLabel
	Friend WithEvents TxtVrResidualNiif As FworkHgi.HgiText
	Friend WithEvents ChkDesmantelamiento As FworkHgi.HgiCheck
	Friend WithEvents GrDesmantelamiento As FworkHgi.HgiGroup
	Friend WithEvents TblCuentaDesmantelamientoGastoNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents TblCuentaDesmantelamientoNIIF As FworkHgi.HgiComboTabla
	Friend WithEvents TblUbicacion As FworkHgi.HgiComboTabla
	Friend WithEvents TblParametro1 As FworkHgi.HgiComboTabla
	Friend WithEvents LblVrLibros As FworkHgi.HgiLabel
    Friend WithEvents TxtVrLibro As FworkHgi.HgiText
    Friend WithEvents TblEstado As FworkHgi.HgiComboTabla
    Friend WithEvents DatFechaRet As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel26 As FworkHgi.HgiLabel
    Friend WithEvents HgiImagen As CtrHgiImagen
    Friend WithEvents HgiLabel14 As HgiLabel
    Friend WithEvents TxtVrResidual As HgiText
#End Region
End Class