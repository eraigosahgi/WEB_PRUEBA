<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmGeneraNovedades
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGeneraNovedades))
        Me.CmdGenerarNovPedidos = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiTab1 = New FworkHgi.HgiTab()
        Me.Pedidos = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.ChkActualizaValorUnitario = New FworkHgi.HgiCheck()
        Me.TblDependencia = New FworkHgi.HgiComboTabla()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.Contratos = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.CboReferenciaMarcada = New FworkHgi.HgiCombo()
        Me.TblReferencia = New FworkHgi.HgiComboTabla()
        Me.TblTiposTercero = New FworkHgi.HgiComboTabla()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Intervalo = New FworkHgi.IntervaloReporte()
        Me.CmdGenerarNovContratos = New DevExpress.XtraEditors.SimpleButton()
        Me.OrdenCompra = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.OCTblBodega = New FworkHgi.HgiComboTabla()
        Me.OCTblProducto = New FworkHgi.HgiComboTabla()
        Me.CmdGenerarNovOrdenCompra = New DevExpress.XtraEditors.SimpleButton()
        Me.OCTblTercero = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiTab1.SuspendLayout()
        Me.Pedidos.SuspendLayout()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.ChkActualizaValorUnitario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Contratos.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.CboReferenciaMarcada.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.OrdenCompra.SuspendLayout()
        Me.HgiGroup3.SuspendLayout()
        Me.SuspendLayout()
        '
        'CmdGenerarNovPedidos
        '
        Me.CmdGenerarNovPedidos.Location = New System.Drawing.Point(276, 131)
        Me.CmdGenerarNovPedidos.Name = "CmdGenerarNovPedidos"
        Me.CmdGenerarNovPedidos.Size = New System.Drawing.Size(96, 24)
        Me.CmdGenerarNovPedidos.TabIndex = 7
        Me.CmdGenerarNovPedidos.Text = "Generar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 8)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiTab1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 46)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiTab1
        '
        Me.HgiTab1.Location = New System.Drawing.Point(3, 3)
        Me.HgiTab1.LookAndFeel.SkinName = "Black"
        Me.HgiTab1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiTab1.Name = "HgiTab1"
        Me.HgiTab1.SelectedTabPage = Me.Pedidos
        Me.HgiTab1.Size = New System.Drawing.Size(471, 291)
        Me.HgiTab1.TabIndex = 0
        Me.HgiTab1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Pedidos, Me.Contratos, Me.OrdenCompra})
        Me.HgiTab1.TabStop = False
        '
        'Pedidos
        '
        Me.Pedidos.Controls.Add(Me.HgiGroup1)
        Me.Pedidos.Name = "Pedidos"
        Me.Pedidos.Size = New System.Drawing.Size(466, 265)
        Me.Pedidos.Tag = -1
        Me.Pedidos.Text = "Pedidos"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.ChkActualizaValorUnitario)
        Me.HgiGroup1.Controls.Add(Me.TblDependencia)
        Me.HgiGroup1.Controls.Add(Me.TblTransaccion)
        Me.HgiGroup1.Controls.Add(Me.TblProducto)
        Me.HgiGroup1.Controls.Add(Me.CmdGenerarNovPedidos)
        Me.HgiGroup1.Controls.Add(Me.DatFecha)
        Me.HgiGroup1.Controls.Add(Me.TblTercero)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel7)
        Me.HgiGroup1.Controls.Add(Me.TblBodega)
        Me.HgiGroup1.Location = New System.Drawing.Point(12, 16)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = 1
        Me.HgiGroup1.Size = New System.Drawing.Size(443, 194)
        Me.HgiGroup1.TabIndex = 0
        Me.HgiGroup1.TabStop = False
        '
        'ChkActualizaValorUnitario
        '
        Me.ChkActualizaValorUnitario.DeshabilitaM = True
        Me.ChkActualizaValorUnitario.Location = New System.Drawing.Point(78, 153)
        Me.ChkActualizaValorUnitario.Name = "ChkActualizaValorUnitario"
        Me.ChkActualizaValorUnitario.P_Edicion = 1
        Me.ChkActualizaValorUnitario.Properties.AutoHeight = False
        Me.ChkActualizaValorUnitario.Properties.AutoWidth = True
        Me.ChkActualizaValorUnitario.Properties.Caption = "Actualiza Valor Unitario"
        Me.ChkActualizaValorUnitario.Size = New System.Drawing.Size(132, 19)
        Me.ChkActualizaValorUnitario.TabIndex = 128
        '
        'TblDependencia
        '
        Me.TblDependencia._EsConsulta = True
        Me.TblDependencia._EsGrid = False
        Me.TblDependencia._EsPersonaliza = False
        Me.TblDependencia._EsTactil = False
        Me.TblDependencia.BackColor = System.Drawing.Color.Transparent
        Me.TblDependencia.CampoClave1 = Nothing
        Me.TblDependencia.CampoDes = Nothing
        Me.TblDependencia.Location = New System.Drawing.Point(6, 62)
        Me.TblDependencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblDependencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblDependencia.Name = "TblDependencia"
        Me.TblDependencia.P_Edicion = 1
        Me.TblDependencia.P_STT = Nothing
        Me.TblDependencia.P_Tooltip = Nothing
        Me.TblDependencia.PReadOnly = False
        Me.TblDependencia.Size = New System.Drawing.Size(366, 20)
        Me.TblDependencia.TabIndex = 2
        Me.TblDependencia.Tabla = "TblVinculados"
        Me.TblDependencia.titulo = "&Dependencia"
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = True
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(6, 20)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(366, 20)
        Me.TblTransaccion.TabIndex = 0
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transacción"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = False
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto._EsTactil = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(6, 84)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(366, 20)
        Me.TblProducto.TabIndex = 3
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(78, 127)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Size = New System.Drawing.Size(86, 20)
        Me.DatFecha.TabIndex = 6
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = True
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(6, 41)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = 1
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(366, 20)
        Me.TblTercero.TabIndex = 1
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Location = New System.Drawing.Point(6, 128)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(59, 20)
        Me.HgiLabel7.TabIndex = 5
        Me.HgiLabel7.Text = "Fecha Corte"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = True
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega._EsTactil = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(6, 105)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = 1
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(366, 20)
        Me.TblBodega.TabIndex = 4
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'Contratos
        '
        Me.Contratos.Controls.Add(Me.HgiGroup2)
        Me.Contratos.Name = "Contratos"
        Me.Contratos.Size = New System.Drawing.Size(466, 265)
        Me.Contratos.Tag = -1
        Me.Contratos.Text = "Contratos"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.CboReferenciaMarcada)
        Me.HgiGroup2.Controls.Add(Me.TblReferencia)
        Me.HgiGroup2.Controls.Add(Me.TblTiposTercero)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel4)
        Me.HgiGroup2.Controls.Add(Me.DatFechaI)
        Me.HgiGroup2.Controls.Add(Me.Label18)
        Me.HgiGroup2.Controls.Add(Me.Intervalo)
        Me.HgiGroup2.Controls.Add(Me.CmdGenerarNovContratos)
        Me.HgiGroup2.Location = New System.Drawing.Point(3, 3)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = 1
        Me.HgiGroup2.Size = New System.Drawing.Size(443, 240)
        Me.HgiGroup2.TabIndex = 0
        Me.HgiGroup2.TabStop = False
        '
        'CboReferenciaMarcada
        '
        Me.CboReferenciaMarcada.EditValue = "Todos"
        Me.CboReferenciaMarcada.EnterMoveNextControl = True
        Me.CboReferenciaMarcada.Location = New System.Drawing.Point(87, 71)
        Me.CboReferenciaMarcada.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboReferenciaMarcada.Name = "CboReferenciaMarcada"
        Me.CboReferenciaMarcada.P_Defecto = CType(0, Byte)
        Me.CboReferenciaMarcada.P_Edicion = 1
        Me.CboReferenciaMarcada.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboReferenciaMarcada.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboReferenciaMarcada.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboReferenciaMarcada.Properties.Appearance.Options.UseBackColor = True
        Me.CboReferenciaMarcada.Properties.Appearance.Options.UseFont = True
        Me.CboReferenciaMarcada.Properties.Appearance.Options.UseForeColor = True
        Me.CboReferenciaMarcada.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboReferenciaMarcada.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboReferenciaMarcada.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboReferenciaMarcada.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboReferenciaMarcada.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboReferenciaMarcada.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboReferenciaMarcada.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboReferenciaMarcada.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboReferenciaMarcada.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboReferenciaMarcada.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboReferenciaMarcada.Properties.Items.AddRange(New Object() {"Todos", "Marcados", "No Marcados"})
        Me.CboReferenciaMarcada.Size = New System.Drawing.Size(70, 20)
        Me.CboReferenciaMarcada.TabIndex = 2
        Me.CboReferenciaMarcada.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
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
        Me.TblReferencia.Location = New System.Drawing.Point(16, 46)
        Me.TblReferencia.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblReferencia.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblReferencia.Name = "TblReferencia"
        Me.TblReferencia.P_Edicion = 1
        Me.TblReferencia.P_STT = Nothing
        Me.TblReferencia.P_Tooltip = Nothing
        Me.TblReferencia.PReadOnly = False
        Me.TblReferencia.Size = New System.Drawing.Size(366, 20)
        Me.TblReferencia.TabIndex = 1
        Me.TblReferencia.Tabla = "TblReferencias"
        Me.TblReferencia.titulo = "Referencia"
        '
        'TblTiposTercero
        '
        Me.TblTiposTercero._EsConsulta = True
        Me.TblTiposTercero._EsGrid = False
        Me.TblTiposTercero._EsPersonaliza = False
        Me.TblTiposTercero._EsTactil = False
        Me.TblTiposTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTiposTercero.CampoClave1 = Nothing
        Me.TblTiposTercero.CampoDes = Nothing
        Me.TblTiposTercero.Location = New System.Drawing.Point(16, 20)
        Me.TblTiposTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTiposTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTiposTercero.Name = "TblTiposTercero"
        Me.TblTiposTercero.P_Edicion = 1
        Me.TblTiposTercero.P_STT = Nothing
        Me.TblTiposTercero.P_Tooltip = Nothing
        Me.TblTiposTercero.PReadOnly = False
        Me.TblTiposTercero.Size = New System.Drawing.Size(366, 20)
        Me.TblTiposTercero.TabIndex = 0
        Me.TblTiposTercero.Tabla = "TblTiposTercero"
        Me.TblTiposTercero.titulo = "Tipos Terceros"
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(213, 107)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel4.TabIndex = 3
        Me.HgiLabel4.Text = "Fecha Inicial"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel4.ToolTip = "Fecha en la cual iniciara el proximo contrato."
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(285, 103)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaI.TabIndex = 4
        Me.DatFechaI.ToolTip = "Fecha en la cual Iniciara el próximo Contrato."
        '
        'Label18
        '
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.Label18.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label18.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label18.Location = New System.Drawing.Point(22, 96)
        Me.Label18.Name = "Label18"
        Me.Label18.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label18.Size = New System.Drawing.Size(68, 13)
        Me.Label18.TabIndex = 5
        Me.Label18.Text = "Vence"
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(16, 107)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MuestraHora = False
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 6
        '
        'CmdGenerarNovContratos
        '
        Me.CmdGenerarNovContratos.Location = New System.Drawing.Point(16, 198)
        Me.CmdGenerarNovContratos.Name = "CmdGenerarNovContratos"
        Me.CmdGenerarNovContratos.Size = New System.Drawing.Size(96, 24)
        Me.CmdGenerarNovContratos.TabIndex = 7
        Me.CmdGenerarNovContratos.Text = "Generar"
        '
        'OrdenCompra
        '
        Me.OrdenCompra.Controls.Add(Me.HgiGroup3)
        Me.OrdenCompra.Name = "OrdenCompra"
        Me.OrdenCompra.Size = New System.Drawing.Size(466, 265)
        Me.OrdenCompra.Tag = -1
        Me.OrdenCompra.Text = "Orden de Compra"
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.OCTblBodega)
        Me.HgiGroup3.Controls.Add(Me.OCTblProducto)
        Me.HgiGroup3.Controls.Add(Me.CmdGenerarNovOrdenCompra)
        Me.HgiGroup3.Controls.Add(Me.OCTblTercero)
        Me.HgiGroup3.Location = New System.Drawing.Point(18, 17)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = 1
        Me.HgiGroup3.Size = New System.Drawing.Size(443, 155)
        Me.HgiGroup3.TabIndex = 1
        Me.HgiGroup3.TabStop = False
        '
        'OCTblBodega
        '
        Me.OCTblBodega._EsConsulta = True
        Me.OCTblBodega._EsGrid = False
        Me.OCTblBodega._EsPersonaliza = False
        Me.OCTblBodega._EsTactil = False
        Me.OCTblBodega.BackColor = System.Drawing.Color.Transparent
        Me.OCTblBodega.CampoClave1 = Nothing
        Me.OCTblBodega.CampoDes = Nothing
        Me.OCTblBodega.Location = New System.Drawing.Point(6, 64)
        Me.OCTblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.OCTblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.OCTblBodega.Name = "OCTblBodega"
        Me.OCTblBodega.P_Edicion = 1
        Me.OCTblBodega.P_STT = Nothing
        Me.OCTblBodega.P_Tooltip = Nothing
        Me.OCTblBodega.PReadOnly = False
        Me.OCTblBodega.Size = New System.Drawing.Size(366, 20)
        Me.OCTblBodega.TabIndex = 7
        Me.OCTblBodega.Tabla = "TblBodegas"
        Me.OCTblBodega.titulo = "Bodega"
        '
        'OCTblProducto
        '
        Me.OCTblProducto._EsConsulta = True
        Me.OCTblProducto._EsGrid = False
        Me.OCTblProducto._EsPersonaliza = False
        Me.OCTblProducto._EsTactil = False
        Me.OCTblProducto.BackColor = System.Drawing.Color.Transparent
        Me.OCTblProducto.CampoClave1 = Nothing
        Me.OCTblProducto.CampoDes = Nothing
        Me.OCTblProducto.Location = New System.Drawing.Point(6, 41)
        Me.OCTblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.OCTblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.OCTblProducto.Name = "OCTblProducto"
        Me.OCTblProducto.P_Edicion = 1
        Me.OCTblProducto.P_STT = Nothing
        Me.OCTblProducto.P_Tooltip = Nothing
        Me.OCTblProducto.PReadOnly = False
        Me.OCTblProducto.Size = New System.Drawing.Size(366, 20)
        Me.OCTblProducto.TabIndex = 2
        Me.OCTblProducto.Tabla = "TblProductos"
        Me.OCTblProducto.titulo = "Producto"
        '
        'CmdGenerarNovOrdenCompra
        '
        Me.CmdGenerarNovOrdenCompra.Location = New System.Drawing.Point(276, 109)
        Me.CmdGenerarNovOrdenCompra.Name = "CmdGenerarNovOrdenCompra"
        Me.CmdGenerarNovOrdenCompra.Size = New System.Drawing.Size(96, 24)
        Me.CmdGenerarNovOrdenCompra.TabIndex = 6
        Me.CmdGenerarNovOrdenCompra.Text = "Generar"
        '
        'OCTblTercero
        '
        Me.OCTblTercero._EsConsulta = True
        Me.OCTblTercero._EsGrid = False
        Me.OCTblTercero._EsPersonaliza = False
        Me.OCTblTercero._EsTactil = False
        Me.OCTblTercero.BackColor = System.Drawing.Color.Transparent
        Me.OCTblTercero.CampoClave1 = Nothing
        Me.OCTblTercero.CampoDes = Nothing
        Me.OCTblTercero.Location = New System.Drawing.Point(6, 20)
        Me.OCTblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.OCTblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.OCTblTercero.Name = "OCTblTercero"
        Me.OCTblTercero.P_Edicion = 1
        Me.OCTblTercero.P_STT = Nothing
        Me.OCTblTercero.P_Tooltip = Nothing
        Me.OCTblTercero.PReadOnly = False
        Me.OCTblTercero.Size = New System.Drawing.Size(366, 20)
        Me.OCTblTercero.TabIndex = 1
        Me.OCTblTercero.Tabla = "TblTerceros"
        Me.OCTblTercero.titulo = "Tercero"
        '
        'FrmGeneraNovedades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(591, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGeneraNovedades"
        Me.Text = "Generación de Novedades"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.HgiTab1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiTab1.ResumeLayout(False)
        Me.Pedidos.ResumeLayout(False)
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.ChkActualizaValorUnitario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Contratos.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.CboReferenciaMarcada.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.OrdenCompra.ResumeLayout(False)
        Me.HgiGroup3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CmdGenerarNovPedidos As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents HgiTab1 As FworkHgi.HgiTab
    Friend WithEvents Pedidos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents Contratos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents CmdGenerarNovContratos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents OrdenCompra As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
    Friend WithEvents OCTblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents CmdGenerarNovOrdenCompra As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents OCTblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblDependencia As FworkHgi.HgiComboTabla
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Public WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
    Friend WithEvents TblTiposTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblReferencia As FworkHgi.HgiComboTabla
    Friend WithEvents CboReferenciaMarcada As FworkHgi.HgiCombo
    Friend WithEvents ChkActualizaValorUnitario As FworkHgi.HgiCheck
    Friend WithEvents OCTblBodega As FworkHgi.HgiComboTabla
End Class
