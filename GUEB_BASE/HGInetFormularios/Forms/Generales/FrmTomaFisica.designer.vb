<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmTomaFisica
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmTomaFisica))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblUbicacionInv = New FworkHgi.HgiComboTabla()
        Me.TblUbicacion = New FworkHgi.HgiComboTabla()
        Me.ChkCargar = New FworkHgi.HgiCheck()
        Me.HgiImagen = New FworkHgi.CtrHgiImagen()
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
        CType(Me.ChkCargar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(953, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblUbicacionInv)
        Me.PanelPpal.Controls.Add(Me.TblUbicacion)
        Me.PanelPpal.Controls.Add(Me.ChkCargar)
        Me.PanelPpal.Controls.Add(Me.HgiImagen)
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
        Me.PanelPpal.Size = New System.Drawing.Size(953, 577)
        Me.PanelPpal.TabIndex = 29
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
        Me.TblUbicacionInv.TabIndex = 80
        Me.TblUbicacionInv.Tabla = "TblUbicaciones"
        Me.TblUbicacionInv.titulo = "Ubicación Inv"
        '
        'TblUbicacion
        '
        Me.TblUbicacion._EsConsulta = True
        Me.TblUbicacion._EsGrid = False
        Me.TblUbicacion._EsPersonaliza = False
        Me.TblUbicacion._EsTactil = False
        Me.TblUbicacion.BackColor = System.Drawing.Color.Transparent
        Me.TblUbicacion.CampoClave1 = Nothing
        Me.TblUbicacion.CampoDes = Nothing
        Me.TblUbicacion.Location = New System.Drawing.Point(651, 395)
        Me.TblUbicacion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUbicacion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUbicacion.Name = "TblUbicacion"
        Me.TblUbicacion.P_Edicion = 1
        Me.TblUbicacion.P_STT = Nothing
        Me.TblUbicacion.P_Tooltip = Nothing
        Me.TblUbicacion.PReadOnly = False
        Me.TblUbicacion.Size = New System.Drawing.Size(289, 20)
        Me.TblUbicacion.TabIndex = 79
        Me.TblUbicacion.Tabla = "TblUbicaciones"
        Me.TblUbicacion.TabStop = False
        Me.TblUbicacion.titulo = "Ubicación"
        '
        'ChkCargar
        '
        Me.ChkCargar.DeshabilitaM = False
        Me.ChkCargar.Location = New System.Drawing.Point(687, 6)
        Me.ChkCargar.Name = "ChkCargar"
        Me.ChkCargar.P_Edicion = 1
        Me.ChkCargar.Properties.AutoHeight = False
        Me.ChkCargar.Properties.AutoWidth = True
        Me.ChkCargar.Properties.Caption = "Cargar Imagen"
        Me.ChkCargar.Size = New System.Drawing.Size(94, 19)
        Me.ChkCargar.TabIndex = 78
        '
        'HgiImagen
        '
        Me.HgiImagen.Location = New System.Drawing.Point(664, 30)
        Me.HgiImagen.Name = "HgiImagen"
        Me.HgiImagen.Size = New System.Drawing.Size(276, 200)
        Me.HgiImagen.TabIndex = 71
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(3, 529)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(38, 20)
        Me.HgiLabel1.TabIndex = 20
        Me.HgiLabel1.Text = "Precio 1"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtPrecio1
        '
        Me.TxtPrecio1.EnterMoveNextControl = True
        Me.TxtPrecio1.Location = New System.Drawing.Point(77, 529)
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
        Me.TxtPrecio1.TabIndex = 19
        Me.TxtPrecio1.TipoDato = FworkHgi.HgiCalc.TipoDatos.Precio
        '
        'HgiLabel15
        '
        Me.HgiLabel15.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel15.Appearance.Options.UseFont = True
        Me.HgiLabel15.Location = New System.Drawing.Point(527, 6)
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
        Me.TxtIntCantidad.Location = New System.Drawing.Point(597, 3)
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
        Me.CmdImportar.Location = New System.Drawing.Point(739, 421)
        Me.CmdImportar.Name = "CmdImportar"
        Me.CmdImportar.Oculta = False
        Me.CmdImportar.P_Edicion = 1
        Me.CmdImportar.Size = New System.Drawing.Size(82, 23)
        Me.CmdImportar.TabIndex = 6
        Me.CmdImportar.Text = "Importar"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.DeshabilitaM = True
        Me.CmdEliminar.Location = New System.Drawing.Point(827, 421)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = 1
        Me.CmdEliminar.Size = New System.Drawing.Size(82, 23)
        Me.CmdEliminar.TabIndex = 7
        Me.CmdEliminar.Text = "Eliminar"
        '
        'BtnCargar
        '
        Me.BtnCargar.DeshabilitaM = True
        Me.BtnCargar.Location = New System.Drawing.Point(651, 421)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Oculta = False
        Me.BtnCargar.P_Edicion = 1
        Me.BtnCargar.Size = New System.Drawing.Size(82, 23)
        Me.BtnCargar.TabIndex = 5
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
        Me.TblProducto.Location = New System.Drawing.Point(3, 503)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(700, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(635, 20)
        Me.TblProducto.TabIndex = 4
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
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 52)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(642, 445)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 3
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
        'FrmTomaFisica
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(967, 626)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmTomaFisica"
        Me.Text = "Toma Fisica"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.ChkCargar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents HgiImagen As FworkHgi.CtrHgiImagen
    Friend WithEvents ChkCargar As FworkHgi.HgiCheck
    Friend WithEvents TblUbicacion As FworkHgi.HgiComboTabla
    Friend WithEvents TblUbicacionInv As FworkHgi.HgiComboTabla
End Class
