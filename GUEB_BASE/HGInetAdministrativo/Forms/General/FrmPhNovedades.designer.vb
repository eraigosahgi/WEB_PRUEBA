<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPhNovedades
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
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPhNovedades))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnGeneraContratos = New FworkHgi.HgiBoton()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.TblTerceroDet = New FworkHgi.HgiComboTabla()
        Me.TblMoneda = New FworkHgi.HgiComboTabla()
        Me.CboOrigen = New FworkHgi.HgiComboMultiple()
        Me.LblNovedades = New FworkHgi.HgiLabel()
        Me.ChkRecalcula = New FworkHgi.HgiCheck()
        Me.BtnEliminar = New FworkHgi.HgiBoton()
        Me.BtnActualizar = New FworkHgi.HgiBoton()
        Me.DgrDetalle1 = New FworkHgi.HgiGrid()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.CboOrigen.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(2, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(1276, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnGeneraContratos)
        Me.PanelPpal.Controls.Add(Me.TblProducto)
        Me.PanelPpal.Controls.Add(Me.TblTerceroDet)
        Me.PanelPpal.Controls.Add(Me.TblMoneda)
        Me.PanelPpal.Controls.Add(Me.CboOrigen)
        Me.PanelPpal.Controls.Add(Me.LblNovedades)
        Me.PanelPpal.Controls.Add(Me.ChkRecalcula)
        Me.PanelPpal.Controls.Add(Me.BtnEliminar)
        Me.PanelPpal.Controls.Add(Me.BtnActualizar)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(2, 41)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(1276, 471)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnGeneraContratos
        '
        Me.BtnGeneraContratos.DeshabilitaM = True
        Me.BtnGeneraContratos.Location = New System.Drawing.Point(124, 419)
        Me.BtnGeneraContratos.Name = "BtnGeneraContratos"
        Me.BtnGeneraContratos.Oculta = False
        Me.BtnGeneraContratos.P_Edicion = 1
        Me.BtnGeneraContratos.Size = New System.Drawing.Size(105, 24)
        Me.BtnGeneraContratos.TabIndex = 38
        Me.BtnGeneraContratos.Text = "Generar Contratos"
        Me.BtnGeneraContratos.Visible = False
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
        Me.TblProducto.Location = New System.Drawing.Point(9, 372)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = 1
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(355, 20)
        Me.TblProducto.TabIndex = 37
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'TblTerceroDet
        '
        Me.TblTerceroDet._EsConsulta = True
        Me.TblTerceroDet._EsGrid = True
        Me.TblTerceroDet._EsPersonaliza = False
        Me.TblTerceroDet._EsTactil = False
        Me.TblTerceroDet.BackColor = System.Drawing.Color.Transparent
        Me.TblTerceroDet.CampoClave1 = Nothing
        Me.TblTerceroDet.CampoDes = Nothing
        Me.TblTerceroDet.Location = New System.Drawing.Point(8, 394)
        Me.TblTerceroDet.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTerceroDet.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTerceroDet.Name = "TblTerceroDet"
        Me.TblTerceroDet.P_Edicion = 1
        Me.TblTerceroDet.P_STT = Nothing
        Me.TblTerceroDet.P_Tooltip = Nothing
        Me.TblTerceroDet.PReadOnly = False
        Me.TblTerceroDet.Size = New System.Drawing.Size(355, 20)
        Me.TblTerceroDet.TabIndex = 36
        Me.TblTerceroDet.Tabla = "TblTerceros"
        Me.TblTerceroDet.titulo = "Tercero"
        '
        'TblMoneda
        '
        Me.TblMoneda._EsConsulta = True
        Me.TblMoneda._EsGrid = True
        Me.TblMoneda._EsPersonaliza = False
        Me.TblMoneda._EsTactil = False
        Me.TblMoneda.BackColor = System.Drawing.Color.Transparent
        Me.TblMoneda.CampoClave1 = Nothing
        Me.TblMoneda.CampoDes = Nothing
        Me.TblMoneda.Location = New System.Drawing.Point(10, 350)
        Me.TblMoneda.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblMoneda.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblMoneda.Name = "TblMoneda"
        Me.TblMoneda.P_Edicion = 1
        Me.TblMoneda.P_STT = Nothing
        Me.TblMoneda.P_Tooltip = Nothing
        Me.TblMoneda.PReadOnly = False
        Me.TblMoneda.Size = New System.Drawing.Size(355, 20)
        Me.TblMoneda.TabIndex = 35
        Me.TblMoneda.Tabla = "TblMonedas"
        Me.TblMoneda.titulo = "Moneda"
        '
        'CboOrigen
        '
        Me.CboOrigen.EditValue = 0
        Me.CboOrigen.EnterMoveNextControl = True
        Me.CboOrigen.Location = New System.Drawing.Point(66, 9)
        Me.CboOrigen.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboOrigen.Name = "CboOrigen"
        Me.CboOrigen.P_Defecto = CType(0, Byte)
        Me.CboOrigen.P_Edicion = 1
        Me.CboOrigen.P_HgiNavegar = Nothing
        Me.CboOrigen.P_OcultarColumna0 = True
        Me.CboOrigen.P_OcultarColumna2 = True
        Me.CboOrigen.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboOrigen.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboOrigen.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboOrigen.Properties.Appearance.Options.UseBackColor = True
        Me.CboOrigen.Properties.Appearance.Options.UseFont = True
        Me.CboOrigen.Properties.Appearance.Options.UseForeColor = True
        Me.CboOrigen.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboOrigen.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboOrigen.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboOrigen.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboOrigen.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboOrigen.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboOrigen.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboOrigen.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboOrigen.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboOrigen.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboOrigen.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboOrigen.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre2", "Tercero")})
        Me.CboOrigen.Size = New System.Drawing.Size(83, 20)
        Me.CboOrigen.TabIndex = 34
        '
        'LblNovedades
        '
        Me.LblNovedades.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNovedades.Appearance.Options.UseFont = True
        Me.LblNovedades.Location = New System.Drawing.Point(8, 9)
        Me.LblNovedades.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblNovedades.Name = "LblNovedades"
        Me.LblNovedades.P_Defecto = CType(0, Byte)
        Me.LblNovedades.P_Edicion = 1
        Me.LblNovedades.Size = New System.Drawing.Size(54, 20)
        Me.LblNovedades.TabIndex = 33
        Me.LblNovedades.Text = "Novedades"
        Me.LblNovedades.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkRecalcula
        '
        Me.ChkRecalcula.DeshabilitaM = True
        Me.ChkRecalcula.Location = New System.Drawing.Point(6, 446)
        Me.ChkRecalcula.Name = "ChkRecalcula"
        Me.ChkRecalcula.P_Edicion = 1
        Me.ChkRecalcula.Properties.Caption = "Recalcula Cantidad"
        Me.ChkRecalcula.Size = New System.Drawing.Size(122, 19)
        ToolTipItem1.Text = "La Cantidad Es el Resultado de Restar la serie y el docRef"
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.ChkRecalcula.SuperTip = SuperToolTip1
        Me.ChkRecalcula.TabIndex = 4
        '
        'BtnEliminar
        '
        Me.BtnEliminar.DeshabilitaM = True
        Me.BtnEliminar.Location = New System.Drawing.Point(64, 419)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Oculta = False
        Me.BtnEliminar.P_Edicion = 1
        Me.BtnEliminar.Size = New System.Drawing.Size(54, 24)
        Me.BtnEliminar.TabIndex = 3
        Me.BtnEliminar.Text = "Eliminar"
        '
        'BtnActualizar
        '
        Me.BtnActualizar.DeshabilitaM = True
        Me.BtnActualizar.Location = New System.Drawing.Point(4, 419)
        Me.BtnActualizar.Name = "BtnActualizar"
        Me.BtnActualizar.Oculta = False
        Me.BtnActualizar.P_Edicion = 1
        Me.BtnActualizar.Size = New System.Drawing.Size(54, 24)
        Me.BtnActualizar.TabIndex = 2
        Me.BtnActualizar.Text = "Actualizar"
        '
        'DgrDetalle1
        '
        Me.DgrDetalle1.Adicionar = True
        Me.DgrDetalle1.AutoGuardar = False
        Me.DgrDetalle1.CamposAnt = True
        Me.DgrDetalle1.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle1.Defecto = True
        Me.DgrDetalle1.DesactivarEvento = False
        Me.DgrDetalle1.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle1.Location = New System.Drawing.Point(4, 32)
        Me.DgrDetalle1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle1.MuestraGrupo = False
        Me.DgrDetalle1.MuestraTitulo = False
        Me.DgrDetalle1.Name = "DgrDetalle1"
        Me.DgrDetalle1.P_Edicion = 1
        Me.DgrDetalle1.Size = New System.Drawing.Size(1218, 288)
        Me.DgrDetalle1.SoloLectura = False
        Me.DgrDetalle1.SoloLecturaW = False
        Me.DgrDetalle1.TabIndex = 1
        Me.DgrDetalle1.TeclaMaestro = False
        Me.DgrDetalle1.Titulo = Nothing
        Me.DgrDetalle1.ValidaCeros = True
        '
        'FrmPhNovedades
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1311, 513)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPhNovedades"
        Me.Text = "Novedades de Facturacion"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.CboOrigen.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents DgrDetalle1 As FworkHgi.HgiGrid
    Friend WithEvents BtnActualizar As FworkHgi.HgiBoton
    Friend WithEvents BtnEliminar As FworkHgi.HgiBoton
	Friend WithEvents ChkRecalcula As FworkHgi.HgiCheck
    Friend WithEvents CboOrigen As FworkHgi.HgiComboMultiple
	Friend WithEvents LblNovedades As FworkHgi.HgiLabel
	Friend WithEvents TblProducto As FworkHgi.HgiComboTabla
	Friend WithEvents TblTerceroDet As FworkHgi.HgiComboTabla
	Friend WithEvents TblMoneda As FworkHgi.HgiComboTabla
    Friend WithEvents BtnGeneraContratos As FworkHgi.HgiBoton
End Class
