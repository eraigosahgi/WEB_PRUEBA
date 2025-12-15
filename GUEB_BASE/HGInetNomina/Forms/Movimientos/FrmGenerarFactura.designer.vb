Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmGenerarFactura

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmGenerarFactura))
        Me.TblEmpleados = New FworkHgi.HgiComboTabla()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.ColorWithAlpha1 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha2 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha4 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorWithAlpha5 = New Dna2.Forms.ColorWithAlpha()
        Me.Paneltitulo = New DevExpress.XtraEditors.PanelControl()
        Me.LbLTituloTransaccion = New FworkHgi.HgiLabel()
        Me.PanelEncabezado = New DevExpress.XtraEditors.PanelControl()
        Me.CmdGenerarNovedades = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.CmdCargarEmpleadosTurnoPeriodo = New DevExpress.XtraEditors.SimpleButton()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TblPuesto = New FworkHgi.HgiComboTabla()
        Me.TxtPorcentaje = New FworkHgi.HgiText()
        Me.TxtValor = New FworkHgi.HgiCalc()
        Me.TblProductoAdministracion = New FworkHgi.HgiComboTabla()
        Me.TblProdutoPrestacionesSociales = New FworkHgi.HgiComboTabla()
        Me.TblProductoSeguridadSocial = New FworkHgi.HgiComboTabla()
        Me.PanelDetalle = New DevExpress.XtraEditors.PanelControl()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.DgrCuotas = New FworkHgi.HgiGrid()
        CType(Me.Paneltitulo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Paneltitulo.SuspendLayout()
        CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelEncabezado.SuspendLayout()
        CType(Me.TxtPorcentaje.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelDetalle.SuspendLayout()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.TblEmpleados.Location = New System.Drawing.Point(3, 92)
        Me.TblEmpleados.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleados.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleados.Name = "TblEmpleados"
        Me.TblEmpleados.P_Edicion = 1
        Me.TblEmpleados.P_STT = Nothing
        Me.TblEmpleados.P_Tooltip = Nothing
        Me.TblEmpleados.PReadOnly = False
        Me.TblEmpleados.Size = New System.Drawing.Size(409, 20)
        Me.TblEmpleados.TabIndex = 5
        Me.TblEmpleados.Tabla = "TblEmpleados"
        Me.TblEmpleados.titulo = "Empleado"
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
        Me.TblSubCCosto.Location = New System.Drawing.Point(3, 70)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = 1
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(409, 20)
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
        Me.TblCCosto.Location = New System.Drawing.Point(3, 49)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = 1
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(409, 20)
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
        Me.TblSucursal.Location = New System.Drawing.Point(3, 28)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = 1
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(409, 20)
        Me.TblSucursal.TabIndex = 2
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'ColorWithAlpha1
        '
        Me.ColorWithAlpha1.Alpha = 255
        Me.ColorWithAlpha1.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha1.Parent = Nothing
        '
        'ColorWithAlpha2
        '
        Me.ColorWithAlpha2.Alpha = 255
        Me.ColorWithAlpha2.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha2.Parent = Nothing
        '
        'ColorWithAlpha3
        '
        Me.ColorWithAlpha3.Alpha = 255
        Me.ColorWithAlpha3.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha3.Parent = Nothing
        '
        'ColorWithAlpha4
        '
        Me.ColorWithAlpha4.Alpha = 255
        Me.ColorWithAlpha4.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha4.Parent = Nothing
        '
        'ColorWithAlpha5
        '
        Me.ColorWithAlpha5.Alpha = 255
        Me.ColorWithAlpha5.Color = System.Drawing.SystemColors.Control
        Me.ColorWithAlpha5.Parent = Nothing
        '
        'Paneltitulo
        '
        Me.Paneltitulo.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.Paneltitulo.Controls.Add(Me.LbLTituloTransaccion)
        Me.Paneltitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.Paneltitulo.Location = New System.Drawing.Point(0, 0)
        Me.Paneltitulo.Name = "Paneltitulo"
        Me.Paneltitulo.Size = New System.Drawing.Size(1073, 38)
        Me.Paneltitulo.TabIndex = 27
        Me.Paneltitulo.Visible = False
        '
        'LbLTituloTransaccion
        '
        Me.LbLTituloTransaccion.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LbLTituloTransaccion.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LbLTituloTransaccion.Appearance.Options.UseBackColor = True
        Me.LbLTituloTransaccion.Appearance.Options.UseFont = True
        Me.LbLTituloTransaccion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LbLTituloTransaccion.Location = New System.Drawing.Point(0, 0)
        Me.LbLTituloTransaccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LbLTituloTransaccion.Name = "LbLTituloTransaccion"
        Me.LbLTituloTransaccion.P_Defecto = CType(0, Byte)
        Me.LbLTituloTransaccion.P_Edicion = 1
        Me.LbLTituloTransaccion.Size = New System.Drawing.Size(180, 20)
        Me.LbLTituloTransaccion.TabIndex = 0
        Me.LbLTituloTransaccion.Text = "Generar Novedades Para Facturacion"
        Me.LbLTituloTransaccion.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'PanelEncabezado
        '
        Me.PanelEncabezado.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.PanelEncabezado.Appearance.Options.UseBackColor = True
        Me.PanelEncabezado.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelEncabezado.Controls.Add(Me.CmdGenerarNovedades)
        Me.PanelEncabezado.Controls.Add(Me.HgiLabel1)
        Me.PanelEncabezado.Controls.Add(Me.CmdCargarEmpleadosTurnoPeriodo)
        Me.PanelEncabezado.Controls.Add(Me.HgiLabel3)
        Me.PanelEncabezado.Controls.Add(Me.TblPuesto)
        Me.PanelEncabezado.Controls.Add(Me.TxtPorcentaje)
        Me.PanelEncabezado.Controls.Add(Me.TblEmpleados)
        Me.PanelEncabezado.Controls.Add(Me.TxtValor)
        Me.PanelEncabezado.Controls.Add(Me.TblSucursal)
        Me.PanelEncabezado.Controls.Add(Me.TblCCosto)
        Me.PanelEncabezado.Controls.Add(Me.TblProductoAdministracion)
        Me.PanelEncabezado.Controls.Add(Me.TblSubCCosto)
        Me.PanelEncabezado.Controls.Add(Me.TblProdutoPrestacionesSociales)
        Me.PanelEncabezado.Controls.Add(Me.TblProductoSeguridadSocial)
        Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEncabezado.Location = New System.Drawing.Point(0, 38)
        Me.PanelEncabezado.Name = "PanelEncabezado"
        Me.PanelEncabezado.Size = New System.Drawing.Size(1073, 121)
        Me.PanelEncabezado.TabIndex = 32
        '
        'CmdGenerarNovedades
        '
        Me.CmdGenerarNovedades.ImageOptions.Image = Global.HgiNetNomina.My.Resources.Resources.insertfooter_32x32
        Me.CmdGenerarNovedades.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdGenerarNovedades.Location = New System.Drawing.Point(949, 6)
        Me.CmdGenerarNovedades.Name = "CmdGenerarNovedades"
        Me.CmdGenerarNovedades.Size = New System.Drawing.Size(84, 65)
        Me.CmdGenerarNovedades.TabIndex = 170
        Me.CmdGenerarNovedades.Tag = ""
        Me.CmdGenerarNovedades.Text = "Novedades" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Factura"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(718, 78)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(52, 20)
        Me.HgiLabel1.TabIndex = 174
        Me.HgiLabel1.Text = "Porcentaje"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdCargarEmpleadosTurnoPeriodo
        '
        Me.CmdCargarEmpleadosTurnoPeriodo.ImageOptions.Image = Global.HgiNetNomina.My.Resources.Resources.assigntome_32x32
        Me.CmdCargarEmpleadosTurnoPeriodo.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdCargarEmpleadosTurnoPeriodo.Location = New System.Drawing.Point(418, 8)
        Me.CmdCargarEmpleadosTurnoPeriodo.Name = "CmdCargarEmpleadosTurnoPeriodo"
        Me.CmdCargarEmpleadosTurnoPeriodo.Size = New System.Drawing.Size(74, 66)
        Me.CmdCargarEmpleadosTurnoPeriodo.TabIndex = 12
        Me.CmdCargarEmpleadosTurnoPeriodo.Tag = ""
        Me.CmdCargarEmpleadosTurnoPeriodo.Text = "Cargar " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Empleados"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(500, 78)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = -1
        Me.HgiLabel3.Size = New System.Drawing.Size(92, 20)
        Me.HgiLabel3.TabIndex = 173
        Me.HgiLabel3.Text = "Valor por Empleado"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblPuesto
        '
        Me.TblPuesto._EsConsulta = True
        Me.TblPuesto._EsGrid = False
        Me.TblPuesto._EsPersonaliza = False
        Me.TblPuesto._EsTactil = False
        Me.TblPuesto.BackColor = System.Drawing.Color.Transparent
        Me.TblPuesto.CampoClave1 = Nothing
        Me.TblPuesto.CampoDes = Nothing
        Me.TblPuesto.Location = New System.Drawing.Point(3, 6)
        Me.TblPuesto.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblPuesto.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblPuesto.Name = "TblPuesto"
        Me.TblPuesto.P_Edicion = 1
        Me.TblPuesto.P_STT = Nothing
        Me.TblPuesto.P_Tooltip = Nothing
        Me.TblPuesto.PReadOnly = False
        Me.TblPuesto.Size = New System.Drawing.Size(409, 22)
        Me.TblPuesto.TabIndex = 11
        Me.TblPuesto.Tabla = "TblPuesto"
        Me.TblPuesto.titulo = "Puesto Trabajo"
        '
        'TxtPorcentaje
        '
        Me.TxtPorcentaje.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPorcentaje.EnterMoveNextControl = True
        Me.TxtPorcentaje.Location = New System.Drawing.Point(776, 78)
        Me.TxtPorcentaje.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPorcentaje.Name = "TxtPorcentaje"
        Me.TxtPorcentaje.P_Defecto = CType(1, Byte)
        Me.TxtPorcentaje.P_Edicion = 1
        Me.TxtPorcentaje.P_HgiNavegar = Nothing
        Me.TxtPorcentaje.P_Muestra = False
        Me.TxtPorcentaje.P_Tabla = ""
        Me.TxtPorcentaje.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtPorcentaje.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPorcentaje.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtPorcentaje.Properties.Appearance.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.Appearance.Options.UseFont = True
        Me.TxtPorcentaje.Properties.Appearance.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPorcentaje.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPorcentaje.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.Beige
        Me.TxtPorcentaje.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtPorcentaje.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtPorcentaje.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtPorcentaje.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPorcentaje.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPorcentaje.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPorcentaje.Properties.Mask.EditMask = "p2"
        Me.TxtPorcentaje.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPorcentaje.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPorcentaje.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPorcentaje.Size = New System.Drawing.Size(50, 18)
        Me.TxtPorcentaje.TabIndex = 172
        Me.TxtPorcentaje.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
        '
        'TxtValor
        '
        Me.TxtValor.EnterMoveNextControl = True
        Me.TxtValor.Location = New System.Drawing.Point(598, 77)
        Me.TxtValor.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtValor.Name = "TxtValor"
        Me.TxtValor.P_Defecto = CType(1, Byte)
        Me.TxtValor.P_Edicion = -1
        Me.TxtValor.P_HgiNavegar = Nothing
        Me.TxtValor.P_Tabla = ""
        Me.TxtValor.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtValor.Properties.Appearance.Options.UseFont = True
        Me.TxtValor.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValor.Properties.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
        Me.TxtValor.Properties.DisplayFormat.FormatString = "n2"
        Me.TxtValor.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.TxtValor.Properties.EditFormat.FormatString = "n2"
        Me.TxtValor.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom
        Me.TxtValor.Properties.Mask.EditMask = "n0"
        Me.TxtValor.Properties.Mask.ShowPlaceHolders = False
        Me.TxtValor.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValor.Properties.ShowCloseButton = True
        Me.TxtValor.Properties.ValidateOnEnterKey = True
        Me.TxtValor.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValor.Size = New System.Drawing.Size(96, 20)
        Me.TxtValor.TabIndex = 171
        Me.TxtValor.TipoDato = FworkHgi.HgiCalc.TipoDatos.Precio
        '
        'TblProductoAdministracion
        '
        Me.TblProductoAdministracion._EsConsulta = False
        Me.TblProductoAdministracion._EsGrid = False
        Me.TblProductoAdministracion._EsPersonaliza = False
        Me.TblProductoAdministracion._EsTactil = False
        Me.TblProductoAdministracion.BackColor = System.Drawing.Color.Transparent
        Me.TblProductoAdministracion.CampoClave1 = Nothing
        Me.TblProductoAdministracion.CampoDes = Nothing
        Me.TblProductoAdministracion.Location = New System.Drawing.Point(526, 53)
        Me.TblProductoAdministracion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProductoAdministracion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProductoAdministracion.Name = "TblProductoAdministracion"
        Me.TblProductoAdministracion.P_Edicion = 1
        Me.TblProductoAdministracion.P_STT = Nothing
        Me.TblProductoAdministracion.P_Tooltip = Nothing
        Me.TblProductoAdministracion.PReadOnly = False
        Me.TblProductoAdministracion.Size = New System.Drawing.Size(401, 20)
        Me.TblProductoAdministracion.TabIndex = 169
        Me.TblProductoAdministracion.Tabla = "TblProductos"
        Me.TblProductoAdministracion.titulo = "Administracion"
        '
        'TblProdutoPrestacionesSociales
        '
        Me.TblProdutoPrestacionesSociales._EsConsulta = False
        Me.TblProdutoPrestacionesSociales._EsGrid = False
        Me.TblProdutoPrestacionesSociales._EsPersonaliza = False
        Me.TblProdutoPrestacionesSociales._EsTactil = False
        Me.TblProdutoPrestacionesSociales.BackColor = System.Drawing.Color.Transparent
        Me.TblProdutoPrestacionesSociales.CampoClave1 = Nothing
        Me.TblProdutoPrestacionesSociales.CampoDes = Nothing
        Me.TblProdutoPrestacionesSociales.Location = New System.Drawing.Point(525, 30)
        Me.TblProdutoPrestacionesSociales.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProdutoPrestacionesSociales.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProdutoPrestacionesSociales.Name = "TblProdutoPrestacionesSociales"
        Me.TblProdutoPrestacionesSociales.P_Edicion = 1
        Me.TblProdutoPrestacionesSociales.P_STT = Nothing
        Me.TblProdutoPrestacionesSociales.P_Tooltip = Nothing
        Me.TblProdutoPrestacionesSociales.PReadOnly = False
        Me.TblProdutoPrestacionesSociales.Size = New System.Drawing.Size(402, 20)
        Me.TblProdutoPrestacionesSociales.TabIndex = 168
        Me.TblProdutoPrestacionesSociales.Tabla = "TblProductos"
        Me.TblProdutoPrestacionesSociales.titulo = "P. Pres. Social"
        '
        'TblProductoSeguridadSocial
        '
        Me.TblProductoSeguridadSocial._EsConsulta = False
        Me.TblProductoSeguridadSocial._EsGrid = False
        Me.TblProductoSeguridadSocial._EsPersonaliza = False
        Me.TblProductoSeguridadSocial._EsTactil = False
        Me.TblProductoSeguridadSocial.BackColor = System.Drawing.Color.Transparent
        Me.TblProductoSeguridadSocial.CampoClave1 = Nothing
        Me.TblProductoSeguridadSocial.CampoDes = Nothing
        Me.TblProductoSeguridadSocial.Location = New System.Drawing.Point(526, 8)
        Me.TblProductoSeguridadSocial.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProductoSeguridadSocial.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProductoSeguridadSocial.Name = "TblProductoSeguridadSocial"
        Me.TblProductoSeguridadSocial.P_Edicion = 1
        Me.TblProductoSeguridadSocial.P_STT = Nothing
        Me.TblProductoSeguridadSocial.P_Tooltip = Nothing
        Me.TblProductoSeguridadSocial.PReadOnly = False
        Me.TblProductoSeguridadSocial.Size = New System.Drawing.Size(401, 20)
        Me.TblProductoSeguridadSocial.TabIndex = 167
        Me.TblProductoSeguridadSocial.Tabla = "TblProductos"
        Me.TblProductoSeguridadSocial.titulo = "P.  Seg. Social"
        '
        'PanelDetalle
        '
        Me.PanelDetalle.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelDetalle.Controls.Add(Me.DgrDetalle)
        Me.PanelDetalle.Controls.Add(Me.DgrCuotas)
        Me.PanelDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDetalle.Location = New System.Drawing.Point(0, 159)
        Me.PanelDetalle.Name = "PanelDetalle"
        Me.PanelDetalle.Size = New System.Drawing.Size(1073, 511)
        Me.PanelDetalle.TabIndex = 180
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(0, 0)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(1073, 511)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 53
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'DgrCuotas
        '
        Me.DgrCuotas.Adicionar = True
        Me.DgrCuotas.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.DgrCuotas.AutoGuardar = False
        Me.DgrCuotas.CamposAnt = True
        Me.DgrCuotas.Defecto = True
        Me.DgrCuotas.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrCuotas.Location = New System.Drawing.Point(42, -209)
        Me.DgrCuotas.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrCuotas.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrCuotas.MuestraGrupo = False
        Me.DgrCuotas.MuestraTitulo = False
        Me.DgrCuotas.Name = "DgrCuotas"
        Me.DgrCuotas.P_Edicion = 1
        Me.DgrCuotas.Size = New System.Drawing.Size(201, 125)
        Me.DgrCuotas.SoloLectura = False
        Me.DgrCuotas.SoloLecturaW = False
        Me.DgrCuotas.TabIndex = 177
        Me.DgrCuotas.TeclaMaestro = True
        Me.DgrCuotas.Titulo = Nothing
        Me.DgrCuotas.ValidaCeros = True
        '
        'FrmGenerarFactura
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1073, 670)
        Me.Controls.Add(Me.PanelDetalle)
        Me.Controls.Add(Me.PanelEncabezado)
        Me.Controls.Add(Me.Paneltitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmGenerarFactura"
        Me.Opacity = 0R
        Me.Text = "Generacion Novedades Facturacion"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.Paneltitulo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Paneltitulo.ResumeLayout(False)
        Me.Paneltitulo.PerformLayout()
        CType(Me.PanelEncabezado, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        CType(Me.TxtPorcentaje.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelDetalle.ResumeLayout(False)
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrCuotas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ColorWithAlpha1 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha2 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha3 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha4 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents ColorWithAlpha5 As Dna2.Forms.ColorWithAlpha
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpleados As FworkHgi.HgiComboTabla
    Friend WithEvents Paneltitulo As DevExpress.XtraEditors.PanelControl
    Friend WithEvents LbLTituloTransaccion As HgiLabel
    Friend WithEvents PanelEncabezado As DevExpress.XtraEditors.PanelControl
    Friend WithEvents TblPuesto As HgiComboTabla
    Friend WithEvents CmdCargarEmpleadosTurnoPeriodo As DevExpress.XtraEditors.SimpleButton
    Public WithEvents PanelDetalle As DevExpress.XtraEditors.PanelControl
    Friend WithEvents HgiLabel1 As HgiLabel
    Friend WithEvents HgiLabel3 As HgiLabel
    Friend WithEvents TxtPorcentaje As HgiText
    Friend WithEvents TxtValor As HgiCalc
    Friend WithEvents CmdGenerarNovedades As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblProductoAdministracion As HgiComboTabla
    Friend WithEvents TblProdutoPrestacionesSociales As HgiComboTabla
    Friend WithEvents TblProductoSeguridadSocial As HgiComboTabla
    Public WithEvents DgrDetalle As HgiGrid
    Friend WithEvents DgrCuotas As HgiGrid
End Class
