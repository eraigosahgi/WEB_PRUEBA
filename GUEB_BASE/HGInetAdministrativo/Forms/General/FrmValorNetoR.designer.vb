<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmValorNetoR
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmValorNetoR))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TxtDocEntrada = New FworkHgi.HgiText()
        Me.TxtDocSalida = New FworkHgi.HgiText()
        Me.TblTransaccionEntrada = New FworkHgi.HgiComboTabla()
        Me.TblTransaccionSalida = New FworkHgi.HgiComboTabla()
        Me.CmdProceso = New FworkHgi.HgiBoton()
        Me.CmdImportar = New FworkHgi.HgiBoton()
        Me.CmdEliminar = New FworkHgi.HgiBoton()
        Me.BtnCargar = New FworkHgi.HgiBoton()
        Me.TblProducto = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblBodega = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TxtDocEntrada.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocSalida.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TxtDocEntrada)
        Me.PanelPpal.Controls.Add(Me.TxtDocSalida)
        Me.PanelPpal.Controls.Add(Me.TblTransaccionEntrada)
        Me.PanelPpal.Controls.Add(Me.TblTransaccionSalida)
        Me.PanelPpal.Controls.Add(Me.CmdProceso)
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
        Me.PanelPpal.Size = New System.Drawing.Size(571, 442)
        Me.PanelPpal.TabIndex = 29
        '
        'TxtDocEntrada
        '
        Me.TxtDocEntrada.EnterMoveNextControl = True
        Me.TxtDocEntrada.Location = New System.Drawing.Point(380, 407)
        Me.TxtDocEntrada.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocEntrada.Name = "TxtDocEntrada"
        Me.TxtDocEntrada.P_Defecto = CType(0, Byte)
        Me.TxtDocEntrada.P_Edicion = CType(1, Byte)
        Me.TxtDocEntrada.P_HgiNavegar = Nothing
        Me.TxtDocEntrada.P_Muestra = False
        Me.TxtDocEntrada.P_Tabla = ""
        Me.TxtDocEntrada.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocEntrada.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocEntrada.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocEntrada.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocEntrada.Properties.Appearance.Options.UseFont = True
        Me.TxtDocEntrada.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocEntrada.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocEntrada.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocEntrada.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDocEntrada.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocEntrada.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDocEntrada.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDocEntrada.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocEntrada.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocEntrada.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocEntrada.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocEntrada.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocEntrada.Properties.AutoHeight = False
        Me.TxtDocEntrada.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocEntrada.Size = New System.Drawing.Size(70, 20)
        Me.TxtDocEntrada.TabIndex = 54
        Me.TxtDocEntrada.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtDocSalida
        '
        Me.TxtDocSalida.EnterMoveNextControl = True
        Me.TxtDocSalida.Location = New System.Drawing.Point(380, 384)
        Me.TxtDocSalida.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocSalida.Name = "TxtDocSalida"
        Me.TxtDocSalida.P_Defecto = CType(0, Byte)
        Me.TxtDocSalida.P_Edicion = CType(1, Byte)
        Me.TxtDocSalida.P_HgiNavegar = Nothing
        Me.TxtDocSalida.P_Muestra = False
        Me.TxtDocSalida.P_Tabla = ""
        Me.TxtDocSalida.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDocSalida.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocSalida.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDocSalida.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDocSalida.Properties.Appearance.Options.UseFont = True
        Me.TxtDocSalida.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDocSalida.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocSalida.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocSalida.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtDocSalida.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocSalida.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtDocSalida.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtDocSalida.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDocSalida.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDocSalida.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDocSalida.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDocSalida.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDocSalida.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDocSalida.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDocSalida.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDocSalida.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocSalida.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocSalida.Properties.AutoHeight = False
        Me.TxtDocSalida.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocSalida.Size = New System.Drawing.Size(70, 20)
        Me.TxtDocSalida.TabIndex = 53
        Me.TxtDocSalida.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblTransaccionEntrada
        '
        Me.TblTransaccionEntrada._EsConsulta = False
        Me.TblTransaccionEntrada._EsGrid = False
        Me.TblTransaccionEntrada._EsPersonaliza = False
        Me.TblTransaccionEntrada.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionEntrada.CampoClave1 = Nothing
        Me.TblTransaccionEntrada.CampoDes = Nothing
        Me.TblTransaccionEntrada.Location = New System.Drawing.Point(10, 407)
        Me.TblTransaccionEntrada.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccionEntrada.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccionEntrada.Name = "TblTransaccionEntrada"
        Me.TblTransaccionEntrada.P_Edicion = CType(1, Byte)
        Me.TblTransaccionEntrada.P_STT = Nothing
        Me.TblTransaccionEntrada.P_Tooltip = Nothing
        Me.TblTransaccionEntrada.PReadOnly = False
        Me.TblTransaccionEntrada.Size = New System.Drawing.Size(364, 20)
        Me.TblTransaccionEntrada.TabIndex = 52
        Me.TblTransaccionEntrada.Tabla = "TblTransacciones"
        Me.TblTransaccionEntrada.titulo = "Tr. Entrada"
        '
        'TblTransaccionSalida
        '
        Me.TblTransaccionSalida._EsConsulta = False
        Me.TblTransaccionSalida._EsGrid = False
        Me.TblTransaccionSalida._EsPersonaliza = False
        Me.TblTransaccionSalida.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccionSalida.CampoClave1 = Nothing
        Me.TblTransaccionSalida.CampoDes = Nothing
        Me.TblTransaccionSalida.Location = New System.Drawing.Point(10, 384)
        Me.TblTransaccionSalida.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccionSalida.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccionSalida.Name = "TblTransaccionSalida"
        Me.TblTransaccionSalida.P_Edicion = CType(1, Byte)
        Me.TblTransaccionSalida.P_STT = Nothing
        Me.TblTransaccionSalida.P_Tooltip = Nothing
        Me.TblTransaccionSalida.PReadOnly = False
        Me.TblTransaccionSalida.Size = New System.Drawing.Size(364, 20)
        Me.TblTransaccionSalida.TabIndex = 51
        Me.TblTransaccionSalida.Tabla = "TblTransacciones"
        Me.TblTransaccionSalida.titulo = "Tr. Salida"
        '
        'CmdProceso
        '
        Me.CmdProceso.Location = New System.Drawing.Point(470, 404)
        Me.CmdProceso.Name = "CmdProceso"
        Me.CmdProceso.Oculta = False
        Me.CmdProceso.P_Edicion = CType(1, Byte)
        Me.CmdProceso.Size = New System.Drawing.Size(93, 23)
        Me.CmdProceso.TabIndex = 50
        Me.CmdProceso.Text = "Genera Deterioro"
        '
        'CmdImportar
        '
        Me.CmdImportar.Location = New System.Drawing.Point(91, 355)
        Me.CmdImportar.Name = "CmdImportar"
        Me.CmdImportar.Oculta = False
        Me.CmdImportar.P_Edicion = CType(1, Byte)
        Me.CmdImportar.Size = New System.Drawing.Size(82, 23)
        Me.CmdImportar.TabIndex = 49
        Me.CmdImportar.Text = "Importar"
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Location = New System.Drawing.Point(179, 355)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Oculta = False
        Me.CmdEliminar.P_Edicion = CType(1, Byte)
        Me.CmdEliminar.Size = New System.Drawing.Size(82, 23)
        Me.CmdEliminar.TabIndex = 48
        Me.CmdEliminar.Text = "Eliminar"
        '
        'BtnCargar
        '
        Me.BtnCargar.Location = New System.Drawing.Point(3, 355)
        Me.BtnCargar.Name = "BtnCargar"
        Me.BtnCargar.Oculta = False
        Me.BtnCargar.P_Edicion = CType(1, Byte)
        Me.BtnCargar.Size = New System.Drawing.Size(82, 23)
        Me.BtnCargar.TabIndex = 47
        Me.BtnCargar.Text = "Cargar"
        '
        'TblProducto
        '
        Me.TblProducto._EsConsulta = True
        Me.TblProducto._EsGrid = True
        Me.TblProducto._EsPersonaliza = False
        Me.TblProducto.BackColor = System.Drawing.Color.Transparent
        Me.TblProducto.CampoClave1 = Nothing
        Me.TblProducto.CampoDes = Nothing
        Me.TblProducto.Location = New System.Drawing.Point(3, 329)
        Me.TblProducto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblProducto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblProducto.Name = "TblProducto"
        Me.TblProducto.P_Edicion = CType(1, Byte)
        Me.TblProducto.P_STT = Nothing
        Me.TblProducto.P_Tooltip = Nothing
        Me.TblProducto.PReadOnly = False
        Me.TblProducto.Size = New System.Drawing.Size(432, 20)
        Me.TblProducto.TabIndex = 46
        Me.TblProducto.Tabla = "TblProductos"
        Me.TblProducto.titulo = "Producto"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(3, 29)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(550, 277)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 1
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TblBodega
        '
        Me.TblBodega._EsConsulta = False
        Me.TblBodega._EsGrid = False
        Me.TblBodega._EsPersonaliza = False
        Me.TblBodega.BackColor = System.Drawing.Color.Transparent
        Me.TblBodega.CampoClave1 = Nothing
        Me.TblBodega.CampoDes = Nothing
        Me.TblBodega.Location = New System.Drawing.Point(3, 3)
        Me.TblBodega.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblBodega.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblBodega.Name = "TblBodega"
        Me.TblBodega.P_Edicion = CType(1, Byte)
        Me.TblBodega.P_STT = Nothing
        Me.TblBodega.P_Tooltip = Nothing
        Me.TblBodega.PReadOnly = False
        Me.TblBodega.Size = New System.Drawing.Size(432, 20)
        Me.TblBodega.TabIndex = 0
        Me.TblBodega.Tabla = "TblBodegas"
        Me.TblBodega.titulo = "Bodega"
        '
        'FrmValorNetoR
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(577, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmValorNetoR"
        Me.Text = "Valor Neto Realizable"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.TxtDocEntrada.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocSalida.Properties, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents CmdProceso As FworkHgi.HgiBoton
    Friend WithEvents TblTransaccionEntrada As FworkHgi.HgiComboTabla
    Friend WithEvents TblTransaccionSalida As FworkHgi.HgiComboTabla
    Friend WithEvents TxtDocEntrada As FworkHgi.HgiText
    Friend WithEvents TxtDocSalida As FworkHgi.HgiText
End Class
