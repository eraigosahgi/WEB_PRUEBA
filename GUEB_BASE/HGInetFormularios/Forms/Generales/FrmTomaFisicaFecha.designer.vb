<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTomaFisicaFecha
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTomaFisicaFecha))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.LblResultado = New FworkHgi.HgiLabel()
        Me.CmdFinalizar = New FworkHgi.HgiBoton()
        Me.TxtFecha = New FworkHgi.HgiFecha()
        Me.LblFecha = New FworkHgi.HgiLabel()
        Me.TblUbicacionInv = New FworkHgi.HgiComboTabla()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtPrecio1 = New FworkHgi.HgiCalc()
        Me.HgiLabel15 = New FworkHgi.HgiLabel()
        Me.TxtIntCantidad = New FworkHgi.HgiCalc()
        Me.CmdImportar = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.BtnCargar = New FworkHgi.HgiBoton()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPrecio1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtIntCantidad.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(741, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.LblResultado)
        Me.PanelPpal.Controls.Add(Me.CmdFinalizar)
        Me.PanelPpal.Controls.Add(Me.TxtFecha)
        Me.PanelPpal.Controls.Add(Me.LblFecha)
        Me.PanelPpal.Controls.Add(Me.TblUbicacionInv)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtPrecio1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel15)
        Me.PanelPpal.Controls.Add(Me.TxtIntCantidad)
        Me.PanelPpal.Controls.Add(Me.CmdImportar)
        Me.PanelPpal.Controls.Add(Me.CmdEliminar)
        Me.PanelPpal.Controls.Add(Me.BtnCargar)
        Me.PanelPpal.Controls.Add(Me.TblProducto)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.TblBodega)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 37)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(741, 474)
        Me.PanelPpal.TabIndex = 1
        '
        'LblResultado
        '
        Me.LblResultado.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblResultado.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblResultado.Appearance.ForeColor = System.Drawing.Color.White
        Me.LblResultado.Appearance.Options.UseBackColor = True
        Me.LblResultado.Appearance.Options.UseFont = True
        Me.LblResultado.Appearance.Options.UseForeColor = True
        Me.LblResultado.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblResultado.ImageOptions.Alignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblResultado.ImageOptions.Image = CType(resources.GetObject("LblResultado.ImageOptions.Image"), System.Drawing.Image)
        Me.LblResultado.ImageOptions.SvgImageSize = New System.Drawing.Size(16, 16)
        Me.LblResultado.Location = New System.Drawing.Point(648, 27)
        Me.LblResultado.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblResultado.Name = "LblResultado"
        Me.LblResultado.P_Defecto = CType(0, Byte)
        Me.LblResultado.P_Edicion = 1
        Me.LblResultado.Size = New System.Drawing.Size(86, 20)
        Me.LblResultado.TabIndex = 14
        Me.LblResultado.Text = "     Finalizada"
        Me.LblResultado.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblResultado.Visible = False
        '
        'CmdFinalizar
        '
        Me.CmdFinalizar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CmdFinalizar.DeshabilitaM = True
        Me.CmdFinalizar.ImageOptions.Image = CType(resources.GetObject("CmdFinalizar.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdFinalizar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdFinalizar.Location = New System.Drawing.Point(651, 235)
        Me.CmdFinalizar.Name = "CmdFinalizar"
        Me.CmdFinalizar.Oculta = False
        Me.CmdFinalizar.P_Edicion = 1
        Me.CmdFinalizar.Size = New System.Drawing.Size(82, 55)
        Me.CmdFinalizar.TabIndex = 13
        Me.CmdFinalizar.Text = "Finalizar"
        '
        'TxtFecha
        '
        Me.TxtFecha.EditValue = Nothing
        Me.TxtFecha.EnterMoveNextControl = True
        Me.TxtFecha.Location = New System.Drawing.Point(561, 27)
        Me.TxtFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.TxtFecha.Name = "TxtFecha"
        Me.TxtFecha.P_Defecto = CType(0, Byte)
        Me.TxtFecha.P_HgiNavegar = Nothing
        Me.TxtFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtFecha.Properties.Appearance.Options.UseFont = True
        Me.TxtFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.TxtFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(), New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.TxtFecha.Properties.ValidateOnEnterKey = True
        Me.TxtFecha.Size = New System.Drawing.Size(81, 20)
        Me.TxtFecha.TabIndex = 5
        '
        'LblFecha
        '
        Me.LblFecha.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblFecha.Appearance.Options.UseFont = True
        Me.LblFecha.Location = New System.Drawing.Point(512, 26)
        Me.LblFecha.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblFecha.Name = "LblFecha"
        Me.LblFecha.P_Defecto = CType(0, Byte)
        Me.LblFecha.P_Edicion = 1
        Me.LblFecha.Size = New System.Drawing.Size(29, 20)
        Me.LblFecha.TabIndex = 4
        Me.LblFecha.Text = "Fecha"
        Me.LblFecha.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblUbicacionInv
        '
        Me.TblUbicacionInv._EsConsulta = True
        Me.TblUbicacionInv._EsGrid = False
        Me.TblUbicacionInv._EsPersonaliza = False
        Me.TblUbicacionInv._EsTactil = False
        Me.TblUbicacionInv.BackColor = System.Drawing.Color.Transparent
        Me.TblUbicacionInv.CampoClave1 = Nothing
        Me.TblUbicacionInv.CampoDes = Nothing
        Me.TblUbicacionInv.Location = New System.Drawing.Point(3, 26)
        Me.TblUbicacionInv.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUbicacionInv.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUbicacionInv.Name = "TblUbicacionInv"
        Me.TblUbicacionInv.P_Edicion = 1
        Me.TblUbicacionInv.P_STT = Nothing
        Me.TblUbicacionInv.P_Tooltip = Nothing
        Me.TblUbicacionInv.PReadOnly = False
        Me.TblUbicacionInv.Size = New System.Drawing.Size(500, 20)
        Me.TblUbicacionInv.TabIndex = 3
        Me.TblUbicacionInv.Tabla = "TblUbicaciones"
        Me.TblUbicacionInv.titulo = "Ubicación Inv"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(10, 444)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel1.TabIndex = 11
        Me.HgiLabel1.Text = "Precio 1"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPrecio1
        '
        Me.TxtPrecio1.EnterMoveNextControl = True
        Me.TxtPrecio1.Location = New System.Drawing.Point(84, 444)
        Me.TxtPrecio1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtPrecio1.Name = "TxtPrecio1"
        Me.TxtPrecio1.P_Defecto = CType(1, Byte)
        Me.TxtPrecio1.P_Edicion = -1
        Me.TxtPrecio1.P_HgiNavegar = Nothing
        Me.TxtPrecio1.P_Tabla = ""
        Me.TxtPrecio1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtPrecio1.Properties.Appearance.Options.UseFont = True
        Me.TxtPrecio1.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPrecio1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecio1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPrecio1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPrecio1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtPrecio1.Properties.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
        Me.TxtPrecio1.Properties.DisplayFormat.FormatString = "n2"
        Me.TxtPrecio1.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.TxtPrecio1.Properties.EditFormat.FormatString = "n2"
        Me.TxtPrecio1.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Custom
        Me.TxtPrecio1.Properties.Mask.EditMask = "n0"
        Me.TxtPrecio1.Properties.Mask.ShowPlaceHolders = False
        Me.TxtPrecio1.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPrecio1.Properties.ShowCloseButton = True
        Me.TxtPrecio1.Properties.ValidateOnEnterKey = True
        Me.TxtPrecio1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPrecio1.Size = New System.Drawing.Size(136, 20)
        Me.TxtPrecio1.TabIndex = 12
        Me.TxtPrecio1.TipoDato = FworkHgi.HgiCalc.TipoDatos.Precio
        '
        'HgiLabel15
        '
        Me.HgiLabel15.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel15.Appearance.Options.UseFont = True
        Me.HgiLabel15.Location = New System.Drawing.Point(512, 6)
        Me.HgiLabel15.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel15.Name = "HgiLabel15"
        Me.HgiLabel15.P_Defecto = CType(0, Byte)
        Me.HgiLabel15.P_Edicion = 1
        Me.HgiLabel15.Size = New System.Drawing.Size(43, 20)
        Me.HgiLabel15.TabIndex = 1
        Me.HgiLabel15.Text = "Cantidad"
        Me.HgiLabel15.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtIntCantidad
        '
        Me.TxtIntCantidad.EnterMoveNextControl = True
        Me.TxtIntCantidad.Location = New System.Drawing.Point(561, 3)
        Me.TxtIntCantidad.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtIntCantidad.Name = "TxtIntCantidad"
        Me.TxtIntCantidad.P_Defecto = CType(1, Byte)
        Me.TxtIntCantidad.P_Edicion = 1
        Me.TxtIntCantidad.P_HgiNavegar = Nothing
        Me.TxtIntCantidad.P_Tabla = ""
        Me.TxtIntCantidad.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtIntCantidad.Properties.Appearance.Options.UseFont = True
        Me.TxtIntCantidad.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtIntCantidad.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIntCantidad.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtIntCantidad.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtIntCantidad.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtIntCantidad.Properties.CloseUpKey = New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.Insert)
        Me.TxtIntCantidad.Properties.Mask.EditMask = "n0"
        Me.TxtIntCantidad.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtIntCantidad.Properties.ShowCloseButton = True
        Me.TxtIntCantidad.Properties.ValidateOnEnterKey = True
        Me.TxtIntCantidad.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtIntCantidad.Size = New System.Drawing.Size(53, 20)
        Me.TxtIntCantidad.TabIndex = 2
        Me.TxtIntCantidad.TipoDato = FworkHgi.HgiCalc.TipoDatos.Cantidad
        Me.TxtIntCantidad.ToolTip = "cantidad sugerida, la cual tomará por defecto en la columna físico"
        '
        'CmdImportar
        '
        Me.CmdImportar.DeshabilitaM = True
        Me.CmdImportar.ImageOptions.Image = CType(resources.GetObject("CmdImportar.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdImportar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdImportar.Location = New System.Drawing.Point(651, 113)
        Me.CmdImportar.Name = "CmdImportar"
        Me.CmdImportar.Oculta = False
        Me.CmdImportar.P_Edicion = 1
        Me.CmdImportar.Size = New System.Drawing.Size(82, 55)
        Me.CmdImportar.TabIndex = 8
        Me.CmdImportar.Text = "Importar"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.ImageOptions.Image = CType(resources.GetObject("CmdEliminar.ImageOptions.Image"), System.Drawing.Image)
        Me.CmdEliminar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.CmdEliminar.Location = New System.Drawing.Point(651, 174)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = 1
        Me.CmdEliminar.Size = New System.Drawing.Size(82, 55)
        Me.CmdEliminar.TabIndex = 9
        Me.CmdEliminar.Text = "Eliminar"
        '
        'BtnCargar
        '
        Me.BtnCargar.DeshabilitaM = True
        Me.BtnCargar.ImageOptions.Image = CType(resources.GetObject("BtnCargar.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnCargar.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.BtnCargar.Location = New System.Drawing.Point(651, 52)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Oculta = False
        Me.BtnCargar.P_Edicion = 1
        Me.BtnCargar.Size = New System.Drawing.Size(82, 55)
        Me.BtnCargar.TabIndex = 7
        Me.BtnCargar.Text = "Cargar"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = True
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto._EsTactil = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(10, 418)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(700, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(635, 20)
        Me.TblProducto.TabIndex = 10
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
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
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 52)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(642, 360)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 6
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega._EsTactil = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(3, 3)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = 1
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(500, 20)
        Me.TblBodega.TabIndex = 0
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'FrmTomaFisicaFecha
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(752, 516)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmTomaFisicaFecha"
        Me.Text = "Toma Fisica Por Fecha"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TxtFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPrecio1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtIntCantidad.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblBodega As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
    Friend WithEvents CmdEliminar As FworkHgi.HgiBoton
    Friend WithEvents BtnCargar As FworkHgi.HgiBoton
    Friend WithEvents CmdImportar As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel15 As FworkHgi.HgiLabel
    Friend WithEvents TxtIntCantidad As FworkHgi.HgiCalc
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtPrecio1 As FworkHgi.HgiCalc
    Friend WithEvents TblUbicacionInv As FworkHgi.HgiComboTabla
    Friend WithEvents LblFecha As FworkHgi.HgiLabel
    Friend WithEvents TxtFecha As FworkHgi.HgiFecha
    Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents LblResultado As FworkHgi.HgiLabel
End Class
