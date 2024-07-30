<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeleccionCorreos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionCorreos))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GrFiltrosTercero = New System.Windows.Forms.GroupBox()
        Me.GrFiltrosOportunidades = New System.Windows.Forms.GroupBox()
        Me.GrFiltrosContactos = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.CboAno = New FworkHgi.HgiCombo()
        Me.TblTercerosRetencion = New FworkHgi.HgiComboTabla()
        Me.ChkFiltroCertificado = New FworkHgi.HgiCheck()
        Me.ChkFiltroContratos = New FworkHgi.HgiCheck()
        Me.LblColumna1 = New FworkHgi.HgiLabel()
        Me.CboColumna1 = New FworkHgi.HgiCombo()
        Me.TblReferencia = New FworkHgi.HgiComboTabla()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.ChkEnviarDependencia = New FworkHgi.HgiCheck()
        Me.ChkEnviarTerceros = New FworkHgi.HgiCheck()
        Me.ChkEnviarContactos = New FworkHgi.HgiCheck()
        Me.TblTerParametro5 = New FworkHgi.HgiComboTabla()
        Me.TblTerParametro4 = New FworkHgi.HgiComboTabla()
        Me.TblTerParametro3 = New FworkHgi.HgiComboTabla()
        Me.TblTerParametro2 = New FworkHgi.HgiComboTabla()
        Me.TblTerParametro1 = New FworkHgi.HgiComboTabla()
        Me.TblZona = New FworkHgi.HgiComboTabla()
        Me.TblCiudad = New FworkHgi.HgiComboTabla()
        Me.TblTerceros = New FworkHgi.HgiComboTabla()
        Me.TblVendedor = New FworkHgi.HgiComboTabla()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TblTipoTercero = New FworkHgi.HgiComboTabla()
        Me.RgrEstado = New FworkHgi.HgiRadioGrupo()
        Me.CboMesI = New FworkHgi.HgiComboMultiple()
        Me.CboDiaF = New FworkHgi.HgiComboMultiple()
        Me.CboMesF = New FworkHgi.HgiComboMultiple()
        Me.CboDiaI = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.ChkCumpleanos = New FworkHgi.HgiCheck()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TblReferenciaContactos = New FworkHgi.HgiComboTabla()
        Me.TblProfesion = New FworkHgi.HgiComboTabla()
        Me.TblCargos1 = New FworkHgi.HgiComboTabla()
        Me.ChkFiltrosOportunidades = New FworkHgi.HgiCheck()
        Me.TblVendedorOp = New FworkHgi.HgiComboTabla()
        Me.TblResultadoOp = New FworkHgi.HgiComboTabla()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.GrFiltrosTercero.SuspendLayout()
        Me.GrFiltrosOportunidades.SuspendLayout()
        Me.GrFiltrosContactos.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltroCertificado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltroContratos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEnviarDependencia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEnviarTerceros.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkEnviarContactos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboMesI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboDiaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboMesF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboDiaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkCumpleanos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltrosOportunidades.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 0
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 1
        Me.BtnCancelar.Text = "Cancelar"
        '
        'LblTitulo
        '
        Me.LblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(806, 30)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "SELECCION DE CORREOS"
        '
        'ImageCollection2
        '
        Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection2.Images.SetKeyName(0, "RibbonUserDesigner_ZoomLarge.png")
        Me.ImageCollection2.Images.SetKeyName(1, "RibbonPrintPreview_PrintDirectLarge.png")
        Me.ImageCollection2.Images.SetKeyName(2, "RibbonPrintPreview_ExportPdfLarge.png")
        Me.ImageCollection2.Images.SetKeyName(3, "RibbonPrintPreview_ExportGraphicLarge.png")
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.Description = "Selecionar Ruta"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.BtnAceptar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 477)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(806, 50)
        Me.Panel1.TabIndex = 6
        '
        'GrFiltrosTercero
        '
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerParametro5)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerParametro4)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerParametro3)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerParametro2)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerParametro1)
        Me.GrFiltrosTercero.Controls.Add(Me.TblZona)
        Me.GrFiltrosTercero.Controls.Add(Me.TblCiudad)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTerceros)
        Me.GrFiltrosTercero.Controls.Add(Me.TblVendedor)
        Me.GrFiltrosTercero.Controls.Add(Me.HgiLabel1)
        Me.GrFiltrosTercero.Controls.Add(Me.TblTipoTercero)
        Me.GrFiltrosTercero.Controls.Add(Me.RgrEstado)
        Me.GrFiltrosTercero.Location = New System.Drawing.Point(12, 12)
        Me.GrFiltrosTercero.Name = "GrFiltrosTercero"
        Me.GrFiltrosTercero.Size = New System.Drawing.Size(361, 245)
        Me.GrFiltrosTercero.TabIndex = 0
        Me.GrFiltrosTercero.TabStop = False
        Me.GrFiltrosTercero.Text = "Terceros"
        '
        'GrFiltrosOportunidades
        '
        Me.GrFiltrosOportunidades.Controls.Add(Me.TblVendedorOp)
        Me.GrFiltrosOportunidades.Controls.Add(Me.TblResultadoOp)
        Me.GrFiltrosOportunidades.Location = New System.Drawing.Point(420, 46)
        Me.GrFiltrosOportunidades.Name = "GrFiltrosOportunidades"
        Me.GrFiltrosOportunidades.Size = New System.Drawing.Size(329, 92)
        Me.GrFiltrosOportunidades.TabIndex = 3
        Me.GrFiltrosOportunidades.TabStop = False
        '
        'GrFiltrosContactos
        '
        Me.GrFiltrosContactos.Controls.Add(Me.CboMesI)
        Me.GrFiltrosContactos.Controls.Add(Me.CboDiaF)
        Me.GrFiltrosContactos.Controls.Add(Me.CboMesF)
        Me.GrFiltrosContactos.Controls.Add(Me.CboDiaI)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel6)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel7)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel5)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel4)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel2)
        Me.GrFiltrosContactos.Controls.Add(Me.ChkCumpleanos)
        Me.GrFiltrosContactos.Controls.Add(Me.HgiLabel3)
        Me.GrFiltrosContactos.Controls.Add(Me.TblReferenciaContactos)
        Me.GrFiltrosContactos.Controls.Add(Me.TblProfesion)
        Me.GrFiltrosContactos.Controls.Add(Me.TblCargos1)
        Me.GrFiltrosContactos.Location = New System.Drawing.Point(12, 263)
        Me.GrFiltrosContactos.Name = "GrFiltrosContactos"
        Me.GrFiltrosContactos.Size = New System.Drawing.Size(384, 128)
        Me.GrFiltrosContactos.TabIndex = 1
        Me.GrFiltrosContactos.TabStop = False
        Me.GrFiltrosContactos.Text = "Contactos"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GrFiltrosTercero)
        Me.GroupBox1.Controls.Add(Me.GrFiltrosContactos)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 83)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(417, 388)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Filtros"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ChkEnviarDependencia)
        Me.GroupBox2.Controls.Add(Me.ChkEnviarTerceros)
        Me.GroupBox2.Controls.Add(Me.ChkEnviarContactos)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 32)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(400, 53)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Enviar Desde"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.LblColumna1)
        Me.GroupBox3.Controls.Add(Me.CboColumna1)
        Me.GroupBox3.Controls.Add(Me.TblReferencia)
        Me.GroupBox3.Controls.Add(Me.Intervalo)
        Me.GroupBox3.Location = New System.Drawing.Point(420, 164)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(345, 137)
        Me.GroupBox3.TabIndex = 5
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Contratos"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.HgiLabel8)
        Me.GroupBox4.Controls.Add(Me.CboAno)
        Me.GroupBox4.Controls.Add(Me.TblTercerosRetencion)
        Me.GroupBox4.Location = New System.Drawing.Point(423, 326)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(345, 75)
        Me.GroupBox4.TabIndex = 6
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Retención"
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Location = New System.Drawing.Point(6, 45)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = CType(1, Byte)
        Me.HgiLabel8.Size = New System.Drawing.Size(19, 20)
        Me.HgiLabel8.TabIndex = 165
        Me.HgiLabel8.Text = "Año"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboAno
        '
        Me.CboAno.EnterMoveNextControl = True
        Me.CboAno.Location = New System.Drawing.Point(78, 45)
        Me.CboAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAno.Name = "CboAno"
        Me.CboAno.P_Defecto = CType(0, Byte)
        Me.CboAno.P_Edicion = CType(1, Byte)
        Me.CboAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.Appearance.Options.UseBackColor = True
        Me.CboAno.Properties.Appearance.Options.UseFont = True
        Me.CboAno.Properties.Appearance.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAno.Size = New System.Drawing.Size(56, 20)
        Me.CboAno.TabIndex = 10
        Me.CboAno.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'TblTercerosRetencion
        '
        Me.TblTercerosRetencion._EsConsulta = True
        Me.TblTercerosRetencion._EsGrid = False
        Me.TblTercerosRetencion._EsPersonaliza = False
        Me.TblTercerosRetencion._EsTactil = False
        Me.TblTercerosRetencion.BackColor = System.Drawing.Color.Transparent
        Me.TblTercerosRetencion.CampoClave1 = Nothing
        Me.TblTercerosRetencion.CampoDes = Nothing
        Me.TblTercerosRetencion.Location = New System.Drawing.Point(6, 20)
        Me.TblTercerosRetencion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTercerosRetencion.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTercerosRetencion.Name = "TblTercerosRetencion"
        Me.TblTercerosRetencion.P_Edicion = CType(1, Byte)
        Me.TblTercerosRetencion.P_STT = Nothing
        Me.TblTercerosRetencion.P_Tooltip = Nothing
        Me.TblTercerosRetencion.PReadOnly = False
        Me.TblTercerosRetencion.Size = New System.Drawing.Size(334, 22)
        Me.TblTercerosRetencion.TabIndex = 9
        Me.TblTercerosRetencion.Tabla = "TblTerceros"
        Me.TblTercerosRetencion.titulo = "&Tercero"
        '
        'ChkFiltroCertificado
        '
        Me.ChkFiltroCertificado.DeshabilitaM = True
        Me.ChkFiltroCertificado.Location = New System.Drawing.Point(423, 301)
        Me.ChkFiltroCertificado.Name = "ChkFiltroCertificado"
        Me.ChkFiltroCertificado.P_Edicion = CType(1, Byte)
        Me.ChkFiltroCertificado.Properties.Caption = "Filtro Certificados Retención"
        Me.ChkFiltroCertificado.Size = New System.Drawing.Size(188, 19)
        Me.ChkFiltroCertificado.TabIndex = 7
        '
        'ChkFiltroContratos
        '
        Me.ChkFiltroContratos.DeshabilitaM = True
        Me.ChkFiltroContratos.Location = New System.Drawing.Point(423, 145)
        Me.ChkFiltroContratos.Name = "ChkFiltroContratos"
        Me.ChkFiltroContratos.P_Edicion = CType(1, Byte)
        Me.ChkFiltroContratos.Properties.Caption = "Filtro Contratos"
        Me.ChkFiltroContratos.Size = New System.Drawing.Size(124, 19)
        Me.ChkFiltroContratos.TabIndex = 4
        '
        'LblColumna1
        '
        Me.LblColumna1.Location = New System.Drawing.Point(189, 51)
        Me.LblColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblColumna1.Name = "LblColumna1"
        Me.LblColumna1.P_Defecto = CType(0, Byte)
        Me.LblColumna1.P_Edicion = CType(1, Byte)
        Me.LblColumna1.Size = New System.Drawing.Size(29, 20)
        Me.LblColumna1.TabIndex = 5
        Me.LblColumna1.Text = "Fecha"
        Me.LblColumna1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboColumna1
        '
        Me.CboColumna1.EditValue = "Vigentes"
        Me.CboColumna1.EnterMoveNextControl = True
        Me.CboColumna1.Location = New System.Drawing.Point(226, 51)
        Me.CboColumna1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboColumna1.Name = "CboColumna1"
        Me.CboColumna1.P_Defecto = CType(0, Byte)
        Me.CboColumna1.P_Edicion = CType(1, Byte)
        Me.CboColumna1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboColumna1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboColumna1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboColumna1.Properties.Appearance.Options.UseBackColor = True
        Me.CboColumna1.Properties.Appearance.Options.UseFont = True
        Me.CboColumna1.Properties.Appearance.Options.UseForeColor = True
        Me.CboColumna1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboColumna1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboColumna1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboColumna1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboColumna1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboColumna1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboColumna1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboColumna1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboColumna1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboColumna1.Properties.Items.AddRange(New Object() {"Vigentes", "Inician", "Vencen"})
        Me.CboColumna1.Size = New System.Drawing.Size(107, 20)
        Me.CboColumna1.TabIndex = 6
        Me.CboColumna1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'TblReferencia
        '
        Me.TblReferencia._EsConsulta = True
        Me.TblReferencia._EsGrid = False
        Me.TblReferencia._EsPersonaliza = False
        Me.TblReferencia._EsTactil = False
        Me.TblReferencia.BackColor = System.Drawing.Color.Transparent
        Me.TblReferencia.CampoClave1 = Nothing
        Me.TblReferencia.CampoDes = Nothing
        Me.TblReferencia.Location = New System.Drawing.Point(15, 20)
        Me.TblReferencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblReferencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblReferencia.Name = "TblReferencia"
        Me.TblReferencia.P_Edicion = CType(1, Byte)
        Me.TblReferencia.P_STT = Nothing
        Me.TblReferencia.P_Tooltip = Nothing
        Me.TblReferencia.PReadOnly = False
        Me.TblReferencia.Size = New System.Drawing.Size(318, 20)
        Me.TblReferencia.TabIndex = 0
        Me.TblReferencia.Tabla = "TblReferencias"
        Me.TblReferencia.titulo = "Referencia"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(13, 46)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 1
        '
        'ChkEnviarDependencia
        '
        Me.ChkEnviarDependencia.DeshabilitaM = True
        Me.ChkEnviarDependencia.Location = New System.Drawing.Point(114, 13)
        Me.ChkEnviarDependencia.MaximumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarDependencia.MinimumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarDependencia.Name = "ChkEnviarDependencia"
        Me.ChkEnviarDependencia.P_Edicion = CType(1, Byte)
        Me.ChkEnviarDependencia.Properties.AutoHeight = False
        Me.ChkEnviarDependencia.Properties.AutoWidth = True
        Me.ChkEnviarDependencia.Properties.Caption = "Dependencia"
        Me.ChkEnviarDependencia.Size = New System.Drawing.Size(84, 15)
        Me.ChkEnviarDependencia.TabIndex = 2
        '
        'ChkEnviarTerceros
        '
        Me.ChkEnviarTerceros.DeshabilitaM = True
        Me.ChkEnviarTerceros.Location = New System.Drawing.Point(10, 13)
        Me.ChkEnviarTerceros.MaximumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarTerceros.MinimumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarTerceros.Name = "ChkEnviarTerceros"
        Me.ChkEnviarTerceros.P_Edicion = CType(1, Byte)
        Me.ChkEnviarTerceros.Properties.AutoHeight = False
        Me.ChkEnviarTerceros.Properties.AutoWidth = True
        Me.ChkEnviarTerceros.Properties.Caption = "Terceros"
        Me.ChkEnviarTerceros.Size = New System.Drawing.Size(64, 15)
        Me.ChkEnviarTerceros.TabIndex = 0
        '
        'ChkEnviarContactos
        '
        Me.ChkEnviarContactos.DeshabilitaM = True
        Me.ChkEnviarContactos.Location = New System.Drawing.Point(10, 30)
        Me.ChkEnviarContactos.MaximumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarContactos.MinimumSize = New System.Drawing.Size(0, 15)
        Me.ChkEnviarContactos.Name = "ChkEnviarContactos"
        Me.ChkEnviarContactos.P_Edicion = CType(1, Byte)
        Me.ChkEnviarContactos.Properties.AutoHeight = False
        Me.ChkEnviarContactos.Properties.AutoWidth = True
        Me.ChkEnviarContactos.Properties.Caption = "Contactos"
        Me.ChkEnviarContactos.Size = New System.Drawing.Size(71, 15)
        Me.ChkEnviarContactos.TabIndex = 1
        '
        'TblTerParametro5
        '
        Me.TblTerParametro5._EsConsulta = True
        Me.TblTerParametro5._EsGrid = False
        Me.TblTerParametro5._EsPersonaliza = False
        Me.TblTerParametro5._EsTactil = False
        Me.TblTerParametro5.BackColor = System.Drawing.Color.Transparent
        Me.TblTerParametro5.CampoClave1 = Nothing
        Me.TblTerParametro5.CampoDes = Nothing
        Me.TblTerParametro5.Location = New System.Drawing.Point(6, 225)
        Me.TblTerParametro5.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerParametro5.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerParametro5.Name = "TblTerParametro5"
        Me.TblTerParametro5.P_Edicion = CType(1, Byte)
        Me.TblTerParametro5.P_STT = Nothing
        Me.TblTerParametro5.P_Tooltip = Nothing
        Me.TblTerParametro5.PReadOnly = False
        Me.TblTerParametro5.Size = New System.Drawing.Size(314, 20)
        Me.TblTerParametro5.TabIndex = 132
        Me.TblTerParametro5.Tabla = "TblTerParametro5"
        Me.TblTerParametro5.titulo = "Parametro5"
        '
        'TblTerParametro4
        '
        Me.TblTerParametro4._EsConsulta = True
        Me.TblTerParametro4._EsGrid = False
        Me.TblTerParametro4._EsPersonaliza = False
        Me.TblTerParametro4._EsTactil = False
        Me.TblTerParametro4.BackColor = System.Drawing.Color.Transparent
        Me.TblTerParametro4.CampoClave1 = Nothing
        Me.TblTerParametro4.CampoDes = Nothing
        Me.TblTerParametro4.Location = New System.Drawing.Point(6, 205)
        Me.TblTerParametro4.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerParametro4.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerParametro4.Name = "TblTerParametro4"
        Me.TblTerParametro4.P_Edicion = CType(1, Byte)
        Me.TblTerParametro4.P_STT = Nothing
        Me.TblTerParametro4.P_Tooltip = Nothing
        Me.TblTerParametro4.PReadOnly = False
        Me.TblTerParametro4.Size = New System.Drawing.Size(314, 20)
        Me.TblTerParametro4.TabIndex = 131
        Me.TblTerParametro4.Tabla = "TblTerParametro4"
        Me.TblTerParametro4.titulo = "Parametro4"
        '
        'TblTerParametro3
        '
        Me.TblTerParametro3._EsConsulta = True
        Me.TblTerParametro3._EsGrid = False
        Me.TblTerParametro3._EsPersonaliza = False
        Me.TblTerParametro3._EsTactil = False
        Me.TblTerParametro3.BackColor = System.Drawing.Color.Transparent
        Me.TblTerParametro3.CampoClave1 = Nothing
        Me.TblTerParametro3.CampoDes = Nothing
        Me.TblTerParametro3.Location = New System.Drawing.Point(6, 183)
        Me.TblTerParametro3.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerParametro3.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerParametro3.Name = "TblTerParametro3"
        Me.TblTerParametro3.P_Edicion = CType(1, Byte)
        Me.TblTerParametro3.P_STT = Nothing
        Me.TblTerParametro3.P_Tooltip = Nothing
        Me.TblTerParametro3.PReadOnly = False
        Me.TblTerParametro3.Size = New System.Drawing.Size(314, 20)
        Me.TblTerParametro3.TabIndex = 130
        Me.TblTerParametro3.Tabla = "TblTerParametro3"
        Me.TblTerParametro3.titulo = "Parametro3"
        '
        'TblTerParametro2
        '
        Me.TblTerParametro2._EsConsulta = True
        Me.TblTerParametro2._EsGrid = False
        Me.TblTerParametro2._EsPersonaliza = False
        Me.TblTerParametro2._EsTactil = False
        Me.TblTerParametro2.BackColor = System.Drawing.Color.Transparent
        Me.TblTerParametro2.CampoClave1 = Nothing
        Me.TblTerParametro2.CampoDes = Nothing
        Me.TblTerParametro2.Location = New System.Drawing.Point(7, 162)
        Me.TblTerParametro2.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerParametro2.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerParametro2.Name = "TblTerParametro2"
        Me.TblTerParametro2.P_Edicion = CType(1, Byte)
        Me.TblTerParametro2.P_STT = Nothing
        Me.TblTerParametro2.P_Tooltip = Nothing
        Me.TblTerParametro2.PReadOnly = False
        Me.TblTerParametro2.Size = New System.Drawing.Size(314, 20)
        Me.TblTerParametro2.TabIndex = 7
        Me.TblTerParametro2.Tabla = "TblTerParametro2"
        Me.TblTerParametro2.titulo = "Parametro2"
        '
        'TblTerParametro1
        '
        Me.TblTerParametro1._EsConsulta = True
        Me.TblTerParametro1._EsGrid = False
        Me.TblTerParametro1._EsPersonaliza = False
        Me.TblTerParametro1._EsTactil = False
        Me.TblTerParametro1.BackColor = System.Drawing.Color.Transparent
        Me.TblTerParametro1.CampoClave1 = Nothing
        Me.TblTerParametro1.CampoDes = Nothing
        Me.TblTerParametro1.Location = New System.Drawing.Point(8, 141)
        Me.TblTerParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerParametro1.Name = "TblTerParametro1"
        Me.TblTerParametro1.P_Edicion = CType(1, Byte)
        Me.TblTerParametro1.P_STT = Nothing
        Me.TblTerParametro1.P_Tooltip = Nothing
        Me.TblTerParametro1.PReadOnly = False
        Me.TblTerParametro1.Size = New System.Drawing.Size(314, 20)
        Me.TblTerParametro1.TabIndex = 6
        Me.TblTerParametro1.Tabla = "TblTerParametro1"
        Me.TblTerParametro1.titulo = "Parametro1"
        '
        'TblZona
        '
        Me.TblZona._EsConsulta = True
        Me.TblZona._EsGrid = False
        Me.TblZona._EsPersonaliza = False
        Me.TblZona._EsTactil = False
        Me.TblZona.BackColor = System.Drawing.Color.Transparent
        Me.TblZona.CampoClave1 = Nothing
        Me.TblZona.CampoDes = Nothing
        Me.TblZona.Location = New System.Drawing.Point(7, 99)
        Me.TblZona.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblZona.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblZona.Name = "TblZona"
        Me.TblZona.P_Edicion = CType(1, Byte)
        Me.TblZona.P_STT = Nothing
        Me.TblZona.P_Tooltip = Nothing
        Me.TblZona.PReadOnly = False
        Me.TblZona.Size = New System.Drawing.Size(314, 20)
        Me.TblZona.TabIndex = 4
        Me.TblZona.Tabla = "TblZonas"
        Me.TblZona.titulo = "Zona"
        '
        'TblCiudad
        '
        Me.TblCiudad._EsConsulta = True
        Me.TblCiudad._EsGrid = False
        Me.TblCiudad._EsPersonaliza = False
        Me.TblCiudad._EsTactil = False
        Me.TblCiudad.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudad.CampoClave1 = Nothing
        Me.TblCiudad.CampoDes = Nothing
        Me.TblCiudad.Location = New System.Drawing.Point(7, 120)
        Me.TblCiudad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudad.Name = "TblCiudad"
        Me.TblCiudad.P_Edicion = CType(1, Byte)
        Me.TblCiudad.P_STT = Nothing
        Me.TblCiudad.P_Tooltip = Nothing
        Me.TblCiudad.PReadOnly = False
        Me.TblCiudad.Size = New System.Drawing.Size(314, 20)
        Me.TblCiudad.TabIndex = 5
        Me.TblCiudad.Tabla = "TblCiudades"
        Me.TblCiudad.titulo = "Ciudad"
        '
        'TblTerceros
        '
        Me.TblTerceros._EsConsulta = True
        Me.TblTerceros._EsGrid = False
        Me.TblTerceros._EsPersonaliza = False
        Me.TblTerceros._EsTactil = False
        Me.TblTerceros.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceros.CampoClave1 = Nothing
        Me.TblTerceros.CampoDes = Nothing
        Me.TblTerceros.Location = New System.Drawing.Point(6, 36)
        Me.TblTerceros.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTerceros.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTerceros.Name = "TblTerceros"
        Me.TblTerceros.P_Edicion = CType(1, Byte)
        Me.TblTerceros.P_STT = Nothing
        Me.TblTerceros.P_Tooltip = Nothing
        Me.TblTerceros.PReadOnly = False
        Me.TblTerceros.Size = New System.Drawing.Size(334, 22)
        Me.TblTerceros.TabIndex = 1
        Me.TblTerceros.Tabla = "TblTerceros"
        Me.TblTerceros.titulo = "&Tercero"
        '
        'TblVendedor
        '
        Me.TblVendedor._EsConsulta = True
        Me.TblVendedor._EsGrid = False
        Me.TblVendedor._EsPersonaliza = False
        Me.TblVendedor._EsTactil = False
        Me.TblVendedor.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedor.CampoClave1 = Nothing
        Me.TblVendedor.CampoDes = Nothing
        Me.TblVendedor.Location = New System.Drawing.Point(7, 78)
        Me.TblVendedor.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVendedor.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVendedor.Name = "TblVendedor"
        Me.TblVendedor.P_Edicion = CType(1, Byte)
        Me.TblVendedor.P_STT = Nothing
        Me.TblVendedor.P_Tooltip = Nothing
        Me.TblVendedor.PReadOnly = False
        Me.TblVendedor.Size = New System.Drawing.Size(314, 20)
        Me.TblVendedor.TabIndex = 3
        Me.TblVendedor.Tabla = "TblVendedores"
        Me.TblVendedor.titulo = "Vendedor"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(10, 17)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 13)
        Me.HgiLabel1.TabIndex = 129
        Me.HgiLabel1.Text = "Estado"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblTipoTercero
        '
        Me.TblTipoTercero._EsConsulta = True
        Me.TblTipoTercero._EsGrid = False
        Me.TblTipoTercero._EsPersonaliza = False
        Me.TblTipoTercero._EsTactil = False
        Me.TblTipoTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTipoTercero.CampoClave1 = Nothing
        Me.TblTipoTercero.CampoDes = Nothing
        Me.TblTipoTercero.Location = New System.Drawing.Point(7, 57)
        Me.TblTipoTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTipoTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTipoTercero.Name = "TblTipoTercero"
        Me.TblTipoTercero.P_Edicion = CType(1, Byte)
        Me.TblTipoTercero.P_STT = Nothing
        Me.TblTipoTercero.P_Tooltip = Nothing
        Me.TblTipoTercero.PReadOnly = False
        Me.TblTipoTercero.Size = New System.Drawing.Size(314, 20)
        Me.TblTipoTercero.TabIndex = 2
        Me.TblTipoTercero.Tabla = "TblTiposTercero"
        Me.TblTipoTercero.titulo = "Tipo Tercero"
        '
        'RgrEstado
        '
        Me.RgrEstado.DeshabilitaM = True
        Me.RgrEstado.EditValue = CType(1, Short)
        Me.RgrEstado.Location = New System.Drawing.Point(79, 14)
        Me.RgrEstado.Name = "RgrEstado"
        Me.RgrEstado.P_Edicion = CType(1, Byte)
        Me.RgrEstado.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrEstado.Properties.Appearance.Options.UseBackColor = True
        Me.RgrEstado.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Activo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Inactivo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "Todos")})
        Me.RgrEstado.Size = New System.Drawing.Size(187, 22)
        Me.RgrEstado.TabIndex = 0
        '
        'CboMesI
        '
        Me.CboMesI.EnterMoveNextControl = True
        Me.CboMesI.Location = New System.Drawing.Point(137, 96)
        Me.CboMesI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboMesI.Name = "CboMesI"
        Me.CboMesI.P_Defecto = CType(0, Byte)
        Me.CboMesI.P_Edicion = CType(1, Byte)
        Me.CboMesI.P_HgiNavegar = Nothing
        Me.CboMesI.P_OcultarColumna0 = True
        Me.CboMesI.P_OcultarColumna2 = True
        Me.CboMesI.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboMesI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboMesI.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboMesI.Properties.Appearance.Options.UseBackColor = True
        Me.CboMesI.Properties.Appearance.Options.UseFont = True
        Me.CboMesI.Properties.Appearance.Options.UseForeColor = True
        Me.CboMesI.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboMesI.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboMesI.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboMesI.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboMesI.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboMesI.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboMesI.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboMesI.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboMesI.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboMesI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboMesI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboMesI.Size = New System.Drawing.Size(45, 20)
        Me.CboMesI.TabIndex = 4
        '
        'CboDiaF
        '
        Me.CboDiaF.EnterMoveNextControl = True
        Me.CboDiaF.Location = New System.Drawing.Point(333, 96)
        Me.CboDiaF.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboDiaF.Name = "CboDiaF"
        Me.CboDiaF.P_Defecto = CType(0, Byte)
        Me.CboDiaF.P_Edicion = CType(1, Byte)
        Me.CboDiaF.P_HgiNavegar = Nothing
        Me.CboDiaF.P_OcultarColumna0 = True
        Me.CboDiaF.P_OcultarColumna2 = True
        Me.CboDiaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboDiaF.Properties.Appearance.Options.UseFont = True
        Me.CboDiaF.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboDiaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboDiaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboDiaF.Size = New System.Drawing.Size(45, 20)
        Me.CboDiaF.TabIndex = 7
        '
        'CboMesF
        '
        Me.CboMesF.EnterMoveNextControl = True
        Me.CboMesF.Location = New System.Drawing.Point(282, 96)
        Me.CboMesF.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboMesF.Name = "CboMesF"
        Me.CboMesF.P_Defecto = CType(0, Byte)
        Me.CboMesF.P_Edicion = CType(1, Byte)
        Me.CboMesF.P_HgiNavegar = Nothing
        Me.CboMesF.P_OcultarColumna0 = True
        Me.CboMesF.P_OcultarColumna2 = True
        Me.CboMesF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboMesF.Properties.Appearance.Options.UseFont = True
        Me.CboMesF.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboMesF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboMesF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboMesF.Size = New System.Drawing.Size(45, 20)
        Me.CboMesF.TabIndex = 6
        '
        'CboDiaI
        '
        Me.CboDiaI.EnterMoveNextControl = True
        Me.CboDiaI.Location = New System.Drawing.Point(188, 96)
        Me.CboDiaI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboDiaI.Name = "CboDiaI"
        Me.CboDiaI.P_Defecto = CType(0, Byte)
        Me.CboDiaI.P_Edicion = CType(1, Byte)
        Me.CboDiaI.P_HgiNavegar = Nothing
        Me.CboDiaI.P_OcultarColumna0 = True
        Me.CboDiaI.P_OcultarColumna2 = True
        Me.CboDiaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboDiaI.Properties.Appearance.Options.UseFont = True
        Me.CboDiaI.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboDiaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboDiaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboDiaI.Size = New System.Drawing.Size(45, 20)
        Me.CboDiaI.TabIndex = 5
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Location = New System.Drawing.Point(342, 74)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = CType(1, Byte)
        Me.HgiLabel6.Size = New System.Drawing.Size(15, 20)
        Me.HgiLabel6.TabIndex = 167
        Me.HgiLabel6.Text = "Día"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel7.Location = New System.Drawing.Point(292, 75)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = CType(1, Byte)
        Me.HgiLabel7.Size = New System.Drawing.Size(19, 20)
        Me.HgiLabel7.TabIndex = 166
        Me.HgiLabel7.Text = "Mes"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Location = New System.Drawing.Point(199, 74)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = CType(1, Byte)
        Me.HgiLabel5.Size = New System.Drawing.Size(15, 20)
        Me.HgiLabel5.TabIndex = 165
        Me.HgiLabel5.Text = "Día"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Location = New System.Drawing.Point(149, 75)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = CType(1, Byte)
        Me.HgiLabel4.Size = New System.Drawing.Size(19, 20)
        Me.HgiLabel4.TabIndex = 164
        Me.HgiLabel4.Text = "Mes"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Location = New System.Drawing.Point(95, 97)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel2.TabIndex = 158
        Me.HgiLabel2.Text = "Desde"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkCumpleanos
        '
        Me.ChkCumpleanos.DeshabilitaM = True
        Me.ChkCumpleanos.Location = New System.Drawing.Point(7, 98)
        Me.ChkCumpleanos.Name = "ChkCumpleanos"
        Me.ChkCumpleanos.P_Edicion = CType(1, Byte)
        Me.ChkCumpleanos.Properties.Caption = "Cumpleaños"
        Me.ChkCumpleanos.Size = New System.Drawing.Size(124, 19)
        Me.ChkCumpleanos.TabIndex = 3
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Location = New System.Drawing.Point(242, 97)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(28, 20)
        Me.HgiLabel3.TabIndex = 6
        Me.HgiLabel3.Text = "Hasta"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblReferenciaContactos
        '
        Me.TblReferenciaContactos._EsConsulta = True
        Me.TblReferenciaContactos._EsGrid = False
        Me.TblReferenciaContactos._EsPersonaliza = False
        Me.TblReferenciaContactos._EsTactil = False
        Me.TblReferenciaContactos.BackColor = System.Drawing.Color.Transparent
        Me.TblReferenciaContactos.CampoClave1 = Nothing
        Me.TblReferenciaContactos.CampoDes = Nothing
        Me.TblReferenciaContactos.Location = New System.Drawing.Point(7, 54)
        Me.TblReferenciaContactos.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblReferenciaContactos.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblReferenciaContactos.Name = "TblReferenciaContactos"
        Me.TblReferenciaContactos.P_Edicion = CType(1, Byte)
        Me.TblReferenciaContactos.P_STT = Nothing
        Me.TblReferenciaContactos.P_Tooltip = Nothing
        Me.TblReferenciaContactos.PReadOnly = False
        Me.TblReferenciaContactos.Size = New System.Drawing.Size(334, 22)
        Me.TblReferenciaContactos.TabIndex = 2
        Me.TblReferenciaContactos.Tabla = "TblReferencias"
        Me.TblReferenciaContactos.titulo = "&Referencia"
        '
        'TblProfesion
        '
        Me.TblProfesion._EsConsulta = True
        Me.TblProfesion._EsGrid = False
        Me.TblProfesion._EsPersonaliza = False
        Me.TblProfesion._EsTactil = False
        Me.TblProfesion.BackColor = System.Drawing.Color.Transparent
        Me.TblProfesion.CampoClave1 = Nothing
        Me.TblProfesion.CampoDes = Nothing
        Me.TblProfesion.Location = New System.Drawing.Point(7, 11)
        Me.TblProfesion.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblProfesion.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblProfesion.Name = "TblProfesion"
        Me.TblProfesion.P_Edicion = CType(1, Byte)
        Me.TblProfesion.P_STT = Nothing
        Me.TblProfesion.P_Tooltip = Nothing
        Me.TblProfesion.PReadOnly = False
        Me.TblProfesion.Size = New System.Drawing.Size(334, 22)
        Me.TblProfesion.TabIndex = 0
        Me.TblProfesion.Tabla = "TblProfesiones"
        Me.TblProfesion.titulo = "&Profesión"
        '
        'TblCargos1
        '
        Me.TblCargos1._EsConsulta = True
        Me.TblCargos1._EsGrid = False
        Me.TblCargos1._EsPersonaliza = False
        Me.TblCargos1._EsTactil = False
        Me.TblCargos1.BackColor = System.Drawing.Color.Transparent
        Me.TblCargos1.CampoClave1 = Nothing
        Me.TblCargos1.CampoDes = Nothing
        Me.TblCargos1.Location = New System.Drawing.Point(7, 33)
        Me.TblCargos1.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblCargos1.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblCargos1.Name = "TblCargos1"
        Me.TblCargos1.P_Edicion = CType(1, Byte)
        Me.TblCargos1.P_STT = Nothing
        Me.TblCargos1.P_Tooltip = Nothing
        Me.TblCargos1.PReadOnly = False
        Me.TblCargos1.Size = New System.Drawing.Size(334, 22)
        Me.TblCargos1.TabIndex = 1
        Me.TblCargos1.Tabla = "TblCargos"
        Me.TblCargos1.titulo = "&Cargo"
        '
        'ChkFiltrosOportunidades
        '
        Me.ChkFiltrosOportunidades.DeshabilitaM = True
        Me.ChkFiltrosOportunidades.Location = New System.Drawing.Point(418, 35)
        Me.ChkFiltrosOportunidades.MaximumSize = New System.Drawing.Size(0, 15)
        Me.ChkFiltrosOportunidades.MinimumSize = New System.Drawing.Size(0, 15)
        Me.ChkFiltrosOportunidades.Name = "ChkFiltrosOportunidades"
        Me.ChkFiltrosOportunidades.P_Edicion = CType(1, Byte)
        Me.ChkFiltrosOportunidades.Properties.AutoHeight = False
        Me.ChkFiltrosOportunidades.Properties.AutoWidth = True
        Me.ChkFiltrosOportunidades.Properties.Caption = "Filtros Oportunidades"
        Me.ChkFiltrosOportunidades.Size = New System.Drawing.Size(125, 15)
        Me.ChkFiltrosOportunidades.TabIndex = 2
        '
        'TblVendedorOp
        '
        Me.TblVendedorOp._EsConsulta = True
        Me.TblVendedorOp._EsGrid = False
        Me.TblVendedorOp._EsPersonaliza = False
        Me.TblVendedorOp._EsTactil = False
        Me.TblVendedorOp.BackColor = System.Drawing.Color.Transparent
        Me.TblVendedorOp.CampoClave1 = Nothing
        Me.TblVendedorOp.CampoDes = Nothing
        Me.TblVendedorOp.Location = New System.Drawing.Point(7, 35)
        Me.TblVendedorOp.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVendedorOp.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVendedorOp.Name = "TblVendedorOp"
        Me.TblVendedorOp.P_Edicion = CType(1, Byte)
        Me.TblVendedorOp.P_STT = Nothing
        Me.TblVendedorOp.P_Tooltip = Nothing
        Me.TblVendedorOp.PReadOnly = False
        Me.TblVendedorOp.Size = New System.Drawing.Size(314, 20)
        Me.TblVendedorOp.TabIndex = 1
        Me.TblVendedorOp.Tabla = "TblVendedores"
        Me.TblVendedorOp.titulo = "Vendedor"
        '
        'TblResultadoOp
        '
        Me.TblResultadoOp._EsConsulta = True
        Me.TblResultadoOp._EsGrid = False
        Me.TblResultadoOp._EsPersonaliza = False
        Me.TblResultadoOp._EsTactil = False
        Me.TblResultadoOp.BackColor = System.Drawing.Color.Transparent
        Me.TblResultadoOp.CampoClave1 = Nothing
        Me.TblResultadoOp.CampoDes = Nothing
        Me.TblResultadoOp.Location = New System.Drawing.Point(7, 13)
        Me.TblResultadoOp.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblResultadoOp.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblResultadoOp.Name = "TblResultadoOp"
        Me.TblResultadoOp.P_Edicion = CType(1, Byte)
        Me.TblResultadoOp.P_STT = Nothing
        Me.TblResultadoOp.P_Tooltip = Nothing
        Me.TblResultadoOp.PReadOnly = False
        Me.TblResultadoOp.Size = New System.Drawing.Size(314, 20)
        Me.TblResultadoOp.TabIndex = 0
        Me.TblResultadoOp.Tabla = "TblResultados"
        Me.TblResultadoOp.titulo = "Resultado"
        '
        'FrmSeleccionCorreos
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(806, 527)
        Me.ControlBox = False
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.ChkFiltroCertificado)
        Me.Controls.Add(Me.ChkFiltroContratos)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.ChkFiltrosOportunidades)
        Me.Controls.Add(Me.GrFiltrosOportunidades)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionCorreos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.GrFiltrosTercero.ResumeLayout(False)
        Me.GrFiltrosTercero.PerformLayout()
        Me.GrFiltrosOportunidades.ResumeLayout(False)
        Me.GrFiltrosContactos.ResumeLayout(False)
        Me.GrFiltrosContactos.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltroCertificado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltroContratos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboColumna1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEnviarDependencia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEnviarTerceros.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkEnviarContactos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RgrEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboMesI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboDiaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboMesF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboDiaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkCumpleanos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltrosOportunidades.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents TblTerceros As FworkHgi.HgiComboTabla
    Public WithEvents TblCargos1 As FworkHgi.HgiComboTabla
    Friend WithEvents GrFiltrosTercero As System.Windows.Forms.GroupBox
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents RgrEstado As FworkHgi.HgiRadioGrupo
    Friend WithEvents TblVendedor As FworkHgi.HgiComboTabla
    Friend WithEvents TblTipoTercero As FworkHgi.HgiComboTabla
    Friend WithEvents ChkFiltrosOportunidades As FworkHgi.HgiCheck
    Friend WithEvents GrFiltrosOportunidades As System.Windows.Forms.GroupBox
    Friend WithEvents TblVendedorOp As FworkHgi.HgiComboTabla
    Friend WithEvents TblResultadoOp As FworkHgi.HgiComboTabla
    Friend WithEvents GrFiltrosContactos As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents ChkEnviarTerceros As FworkHgi.HgiCheck
    Friend WithEvents ChkEnviarContactos As FworkHgi.HgiCheck
    Public WithEvents TblProfesion As FworkHgi.HgiComboTabla
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Public WithEvents ChkFiltroContratos As FworkHgi.HgiCheck
    Friend WithEvents TblReferencia As FworkHgi.HgiComboTabla
    Public WithEvents TblReferenciaContactos As FworkHgi.HgiComboTabla
    Friend WithEvents TblZona As FworkHgi.HgiComboTabla
    Friend WithEvents TblCiudad As FworkHgi.HgiComboTabla
    Friend WithEvents TblTerParametro1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblTerParametro2 As FworkHgi.HgiComboTabla
    Friend WithEvents CboMesI As FworkHgi.HgiComboMultiple
    Friend WithEvents CboDiaF As FworkHgi.HgiComboMultiple
    Friend WithEvents CboMesF As FworkHgi.HgiComboMultiple
    Friend WithEvents CboDiaI As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Public WithEvents ChkCumpleanos As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Public WithEvents ChkFiltroCertificado As FworkHgi.HgiCheck
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Public WithEvents TblTercerosRetencion As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents CboAno As FworkHgi.HgiCombo
    Friend WithEvents ChkEnviarDependencia As HgiCheck
    Friend WithEvents LblColumna1 As HgiLabel
    Public WithEvents CboColumna1 As HgiCombo
    Friend WithEvents TblTerParametro5 As HgiComboTabla
    Friend WithEvents TblTerParametro4 As HgiComboTabla
    Friend WithEvents TblTerParametro3 As HgiComboTabla
End Class
