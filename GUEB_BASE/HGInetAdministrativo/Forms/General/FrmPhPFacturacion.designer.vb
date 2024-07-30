<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPhPFacturacion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPhPFacturacion))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdActualizaValor = New FworkHgi.HgiBoton()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.TblInmueble = New FworkHgi.HgiComboTabla()
        Me.GrDuplicar = New System.Windows.Forms.GroupBox()
        Me.ProductoAux = New FworkHgi.HgiComboTabla()
        Me.BtnCancelar = New FworkHgi.HgiBoton()
        Me.CmdGenerar = New FworkHgi.HgiBoton()
        Me.GrCrear = New System.Windows.Forms.GroupBox()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.TxtGrupo = New FworkHgi.HgiText()
        Me.TxtBase = New FworkHgi.HgiText()
        Me.LblTipo = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.LblFechaFf = New FworkHgi.HgiLabel()
        Me.DatFechaF = New DevExpress.XtraEditors.DateEdit()
        Me.LblFechaI = New FworkHgi.HgiLabel()
        Me.DatFechaI = New DevExpress.XtraEditors.DateEdit()
        Me.Tipo = New FworkHgi.HgiText()
        Me.Coeficiente = New FworkHgi.HgiComboMultiple()
        Me.BtnDuplicar = New FworkHgi.HgiBoton()
        Me.BtnEliminar = New FworkHgi.HgiBoton()
        Me.BtnCrear = New FworkHgi.HgiBoton()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.Producto = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GrDuplicar.SuspendLayout()
        Me.GrCrear.SuspendLayout()
        CType(Me.TxtGrupo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtBase.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Tipo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Coeficiente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(5, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(1083, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdActualizaValor)
        Me.PanelPpal.Controls.Add(Me.TblTercero)
        Me.PanelPpal.Controls.Add(Me.TblInmueble)
        Me.PanelPpal.Controls.Add(Me.GrDuplicar)
        Me.PanelPpal.Controls.Add(Me.BtnCancelar)
        Me.PanelPpal.Controls.Add(Me.CmdGenerar)
        Me.PanelPpal.Controls.Add(Me.GrCrear)
        Me.PanelPpal.Controls.Add(Me.BtnDuplicar)
        Me.PanelPpal.Controls.Add(Me.BtnEliminar)
        Me.PanelPpal.Controls.Add(Me.BtnCrear)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.Producto)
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
        Me.PanelPpal.Location = New System.Drawing.Point(5, 41)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(1083, 449)
        Me.PanelPpal.TabIndex = 1
        '
        'CmdActualizaValor
        '
        Me.CmdActualizaValor.DeshabilitaM = True
        Me.CmdActualizaValor.Location = New System.Drawing.Point(559, 298)
        Me.CmdActualizaValor.Name = "CmdActualizaValor"
        Me.CmdActualizaValor.Oculta = False
        Me.CmdActualizaValor.P_Edicion = 1
        Me.CmdActualizaValor.Size = New System.Drawing.Size(87, 23)
        Me.CmdActualizaValor.TabIndex = 178
        Me.CmdActualizaValor.Text = "Actualiza Valor"
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = True
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(8, 272)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = 1
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(380, 20)
        Me.TblTercero.TabIndex = 177
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        '
        'TblInmueble
        '
        Me.TblInmueble._EsConsulta = False
        Me.TblInmueble._EsGrid = True
        Me.TblInmueble._EsPersonaliza = False
        Me.TblInmueble._EsTactil = False
        Me.TblInmueble.BackColor = System.Drawing.Color.Transparent
        Me.TblInmueble.CampoClave1 = Nothing
        Me.TblInmueble.CampoDes = Nothing
        Me.TblInmueble.Location = New System.Drawing.Point(8, 295)
        Me.TblInmueble.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblInmueble.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblInmueble.Name = "TblInmueble"
        Me.TblInmueble.P_Edicion = 1
        Me.TblInmueble.P_STT = Nothing
        Me.TblInmueble.P_Tooltip = Nothing
        Me.TblInmueble.PReadOnly = False
        Me.TblInmueble.Size = New System.Drawing.Size(380, 20)
        Me.TblInmueble.TabIndex = 176
        Me.TblInmueble.Tabla = "TblLocales"
        Me.TblInmueble.titulo = "Inmueble"
        '
        'GrDuplicar
        '
        Me.GrDuplicar.Controls.Add(Me.ProductoAux)
        Me.GrDuplicar.Location = New System.Drawing.Point(9, 318)
        Me.GrDuplicar.Name = "GrDuplicar"
        Me.GrDuplicar.Size = New System.Drawing.Size(252, 124)
        Me.GrDuplicar.TabIndex = 175
        Me.GrDuplicar.TabStop = False
        Me.GrDuplicar.Text = "Duplicar"
        Me.GrDuplicar.Visible = False
        '
        'ProductoAux
        '
        Me.ProductoAux._EsConsulta = False
        Me.ProductoAux._EsGrid = False
        Me.ProductoAux._EsPersonaliza = False
        Me.ProductoAux._EsTactil = False
        Me.ProductoAux.BackColor = System.Drawing.Color.Transparent
        Me.ProductoAux.CampoClave1 = Nothing
        Me.ProductoAux.CampoDes = Nothing
        Me.ProductoAux.Location = New System.Drawing.Point(6, 20)
        Me.ProductoAux.MaximumSize = New System.Drawing.Size(500, 20)
        Me.ProductoAux.MinimumSize = New System.Drawing.Size(150, 20)
        Me.ProductoAux.Name = "ProductoAux"
        Me.ProductoAux.P_Edicion = 1
        Me.ProductoAux.P_STT = Nothing
        Me.ProductoAux.P_Tooltip = Nothing
        Me.ProductoAux.PReadOnly = False
        Me.ProductoAux.Size = New System.Drawing.Size(227, 20)
        Me.ProductoAux.TabIndex = 57
        Me.ProductoAux.Tabla = "TblProductos"
        Me.ProductoAux.titulo = "Producto"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.DeshabilitaM = True
        Me.BtnCancelar.Location = New System.Drawing.Point(261, 344)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Oculta = False
        Me.BtnCancelar.P_Edicion = 1
        Me.BtnCancelar.Size = New System.Drawing.Size(49, 23)
        Me.BtnCancelar.TabIndex = 174
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.Visible = False
        '
        'CmdGenerar
        '
        Me.CmdGenerar.DeshabilitaM = True
        Me.CmdGenerar.Location = New System.Drawing.Point(261, 318)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Oculta = False
        Me.CmdGenerar.P_Edicion = 1
        Me.CmdGenerar.Size = New System.Drawing.Size(49, 23)
        Me.CmdGenerar.TabIndex = 173
        Me.CmdGenerar.Text = "Generar"
        Me.CmdGenerar.Visible = False
        '
        'GrCrear
        '
        Me.GrCrear.Controls.Add(Me.HgiLabel3)
        Me.GrCrear.Controls.Add(Me.HgiLabel2)
        Me.GrCrear.Controls.Add(Me.TxtGrupo)
        Me.GrCrear.Controls.Add(Me.TxtBase)
        Me.GrCrear.Controls.Add(Me.LblTipo)
        Me.GrCrear.Controls.Add(Me.HgiLabel1)
        Me.GrCrear.Controls.Add(Me.LblFechaFf)
        Me.GrCrear.Controls.Add(Me.DatFechaF)
        Me.GrCrear.Controls.Add(Me.LblFechaI)
        Me.GrCrear.Controls.Add(Me.DatFechaI)
        Me.GrCrear.Controls.Add(Me.Tipo)
        Me.GrCrear.Controls.Add(Me.Coeficiente)
        Me.GrCrear.Location = New System.Drawing.Point(3, 317)
        Me.GrCrear.Name = "GrCrear"
        Me.GrCrear.Size = New System.Drawing.Size(252, 125)
        Me.GrCrear.TabIndex = 2
        Me.GrCrear.TabStop = False
        Me.GrCrear.Text = "Crear"
        Me.GrCrear.Visible = False
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 40)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(40, 20)
        Me.HgiLabel3.TabIndex = 11
        Me.HgiLabel3.Text = "Vr. Base"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(87, 63)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel2.TabIndex = 5
        Me.HgiLabel2.Text = "Grupo"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtGrupo
        '
        Me.TxtGrupo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtGrupo.EditValue = "0"
        Me.TxtGrupo.EnterMoveNextControl = True
        Me.TxtGrupo.Location = New System.Drawing.Point(138, 63)
        Me.TxtGrupo.Name = "TxtGrupo"
        Me.TxtGrupo.P_Defecto = CType(0, Byte)
        Me.TxtGrupo.P_Edicion = 1
        Me.TxtGrupo.P_HgiNavegar = Nothing
        Me.TxtGrupo.P_Muestra = True
        Me.TxtGrupo.P_Tabla = ""
        Me.TxtGrupo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtGrupo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtGrupo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtGrupo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtGrupo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtGrupo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtGrupo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtGrupo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtGrupo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtGrupo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtGrupo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtGrupo.Size = New System.Drawing.Size(24, 20)
        Me.TxtGrupo.TabIndex = 6
        Me.TxtGrupo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtBase
        '
        Me.TxtBase.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtBase.EnterMoveNextControl = True
        Me.TxtBase.Location = New System.Drawing.Point(57, 40)
        Me.TxtBase.Name = "TxtBase"
        Me.TxtBase.P_Defecto = CType(0, Byte)
        Me.TxtBase.P_Edicion = 1
        Me.TxtBase.P_HgiNavegar = Nothing
        Me.TxtBase.P_Muestra = True
        Me.TxtBase.P_Tabla = ""
        Me.TxtBase.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtBase.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtBase.Properties.Appearance.Options.UseBackColor = True
        Me.TxtBase.Properties.Appearance.Options.UseForeColor = True
        Me.TxtBase.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtBase.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtBase.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtBase.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtBase.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtBase.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtBase.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtBase.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.TxtBase.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtBase.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtBase.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtBase.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtBase.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtBase.Size = New System.Drawing.Size(103, 20)
        Me.TxtBase.TabIndex = 2
        Me.TxtBase.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LblTipo
        '
        Me.LblTipo.Location = New System.Drawing.Point(6, 63)
        Me.LblTipo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTipo.Name = "LblTipo"
        Me.LblTipo.P_Defecto = CType(0, Byte)
        Me.LblTipo.P_Edicion = 1
        Me.LblTipo.Size = New System.Drawing.Size(39, 20)
        Me.LblTipo.TabIndex = 3
        Me.LblTipo.Text = "Tipo Fra"
        Me.LblTipo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 17)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Base"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblFechaFf
        '
        Me.LblFechaFf.Location = New System.Drawing.Point(6, 103)
        Me.LblFechaFf.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFechaFf.Name = "LblFechaFf"
        Me.LblFechaFf.P_Defecto = CType(0, Byte)
        Me.LblFechaFf.P_Edicion = 1
        Me.LblFechaFf.Size = New System.Drawing.Size(28, 20)
        Me.LblFechaFf.TabIndex = 9
        Me.LblFechaFf.Text = "Hasta"
        Me.LblFechaFf.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(57, 103)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaF.TabIndex = 10
        '
        'LblFechaI
        '
        Me.LblFechaI.Location = New System.Drawing.Point(6, 83)
        Me.LblFechaI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFechaI.Name = "LblFechaI"
        Me.LblFechaI.P_Defecto = CType(0, Byte)
        Me.LblFechaI.P_Edicion = 1
        Me.LblFechaI.Size = New System.Drawing.Size(30, 20)
        Me.LblFechaI.TabIndex = 7
        Me.LblFechaI.Text = "Desde"
        Me.LblFechaI.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = ""
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(57, 83)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(90, 20)
        Me.DatFechaI.TabIndex = 8
        '
        'Tipo
        '
        Me.Tipo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Tipo.EditValue = "1"
        Me.Tipo.EnterMoveNextControl = True
        Me.Tipo.Location = New System.Drawing.Point(57, 63)
        Me.Tipo.Name = "Tipo"
        Me.Tipo.P_Defecto = CType(0, Byte)
        Me.Tipo.P_Edicion = 1
        Me.Tipo.P_HgiNavegar = Nothing
        Me.Tipo.P_Muestra = True
        Me.Tipo.P_Tabla = ""
        Me.Tipo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Tipo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Tipo.Properties.Appearance.Options.UseBackColor = True
        Me.Tipo.Properties.Appearance.Options.UseForeColor = True
        Me.Tipo.Properties.Appearance.Options.UseTextOptions = True
        Me.Tipo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Tipo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Tipo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Tipo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Tipo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Tipo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Tipo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.Tipo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Tipo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Tipo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Tipo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Tipo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Tipo.Size = New System.Drawing.Size(24, 20)
        Me.Tipo.TabIndex = 4
        Me.Tipo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Coeficiente
        '
        Me.Coeficiente.EnterMoveNextControl = True
        Me.Coeficiente.Location = New System.Drawing.Point(57, 17)
        Me.Coeficiente.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Coeficiente.Name = "Coeficiente"
        Me.Coeficiente.P_Defecto = CType(0, Byte)
        Me.Coeficiente.P_Edicion = 1
        Me.Coeficiente.P_HgiNavegar = Nothing
        Me.Coeficiente.P_OcultarColumna0 = True
        Me.Coeficiente.P_OcultarColumna2 = True
        Me.Coeficiente.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Coeficiente.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Coeficiente.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Coeficiente.Properties.Appearance.Options.UseBackColor = True
        Me.Coeficiente.Properties.Appearance.Options.UseFont = True
        Me.Coeficiente.Properties.Appearance.Options.UseForeColor = True
        Me.Coeficiente.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Coeficiente.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Coeficiente.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Coeficiente.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Coeficiente.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Coeficiente.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Coeficiente.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Coeficiente.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Coeficiente.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.Coeficiente.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Coeficiente.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Coeficiente.Size = New System.Drawing.Size(132, 20)
        Me.Coeficiente.TabIndex = 1
        '
        'BtnDuplicar
        '
        Me.BtnDuplicar.DeshabilitaM = True
        Me.BtnDuplicar.Location = New System.Drawing.Point(504, 298)
        Me.BtnDuplicar.Name = "BtnDuplicar"
        Me.BtnDuplicar.Oculta = False
        Me.BtnDuplicar.P_Edicion = 1
        Me.BtnDuplicar.Size = New System.Drawing.Size(49, 23)
        Me.BtnDuplicar.TabIndex = 4
        Me.BtnDuplicar.Text = "Duplicar"
        '
        'BtnEliminar
        '
        Me.BtnEliminar.DeshabilitaM = True
        Me.BtnEliminar.Location = New System.Drawing.Point(449, 298)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Oculta = False
        Me.BtnEliminar.P_Edicion = 1
        Me.BtnEliminar.Size = New System.Drawing.Size(49, 23)
        Me.BtnEliminar.TabIndex = 3
        Me.BtnEliminar.Text = "Eliminar"
        '
        'BtnCrear
        '
        Me.BtnCrear.DeshabilitaM = True
        Me.BtnCrear.Location = New System.Drawing.Point(394, 298)
        Me.BtnCrear.Name = "BtnCrear"
        Me.BtnCrear.Oculta = False
        Me.BtnCrear.P_Edicion = 1
        Me.BtnCrear.Size = New System.Drawing.Size(49, 23)
        Me.BtnCrear.TabIndex = 2
        Me.BtnCrear.Text = "Crear"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.DesactivarEvento = False
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(1000, 186)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'Producto
        '
        Me.Producto._EsConsulta = False
        Me.Producto._EsGrid = False
        Me.Producto._EsPersonaliza = False
        Me.Producto._EsTactil = False
        Me.Producto.BackColor = System.Drawing.Color.Transparent
        Me.Producto.CampoClave1 = Nothing
        Me.Producto.CampoDes = Nothing
        Me.Producto.Location = New System.Drawing.Point(3, 3)
        Me.Producto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Producto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Producto.Name = "Producto"
        Me.Producto.P_Edicion = 1
        Me.Producto.P_STT = Nothing
        Me.Producto.P_Tooltip = Nothing
        Me.Producto.PReadOnly = False
        Me.Producto.Size = New System.Drawing.Size(432, 20)
        Me.Producto.TabIndex = 0
        Me.Producto.Tabla = "TblProductos"
        Me.Producto.titulo = "Producto"
        '
        'FrmPhPFacturacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPhPFacturacion"
        Me.Text = "Parametros Facturacion"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.GrDuplicar.ResumeLayout(False)
        Me.GrCrear.ResumeLayout(False)
        Me.GrCrear.PerformLayout()
        CType(Me.TxtGrupo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtBase.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Tipo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Coeficiente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Producto As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents BtnDuplicar As FworkHgi.HgiBoton
    Friend WithEvents BtnEliminar As FworkHgi.HgiBoton
    Friend WithEvents BtnCrear As FworkHgi.HgiBoton
    Friend WithEvents GrCrear As System.Windows.Forms.GroupBox
    Friend WithEvents Tipo As FworkHgi.HgiText
    Friend WithEvents Coeficiente As FworkHgi.HgiComboMultiple
    Public WithEvents LblTipo As FworkHgi.HgiLabel
    Public WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents LblFechaFf As FworkHgi.HgiLabel
    Public WithEvents DatFechaF As DevExpress.XtraEditors.DateEdit
    Public WithEvents LblFechaI As FworkHgi.HgiLabel
    Public WithEvents DatFechaI As DevExpress.XtraEditors.DateEdit
    Friend WithEvents CmdGenerar As FworkHgi.HgiBoton
    Friend WithEvents BtnCancelar As FworkHgi.HgiBoton
    Friend WithEvents GrDuplicar As System.Windows.Forms.GroupBox
    Friend WithEvents ProductoAux As FworkHgi.HgiComboTabla
    Friend WithEvents TxtBase As FworkHgi.HgiText
    Public WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtGrupo As FworkHgi.HgiText
    Public WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents TblInmueble As FworkHgi.HgiComboTabla
    Friend WithEvents CmdActualizaValor As FworkHgi.HgiBoton
End Class
