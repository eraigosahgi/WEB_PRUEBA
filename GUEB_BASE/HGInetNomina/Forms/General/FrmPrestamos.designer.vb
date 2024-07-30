<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPrestamos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPrestamos))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.TabGeneral = New FworkHgi.HgiTab()
        Me.TabPrestamo = New DevExpress.XtraTab.XtraTabPage()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtTasa = New FworkHgi.HgiText()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtCuota = New FworkHgi.HgiText()
        Me.LblUsuario = New FworkHgi.HgiLabel()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtValor = New FworkHgi.HgiText()
        Me.TxtIdPrestamo = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.Observacion = New FworkHgi.HgiMemoText()
        Me.TabFinanciacion = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.TxtValorPeriodo = New FworkHgi.HgiText()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.TxtValorMes = New FworkHgi.HgiText()
        Me.BtnAdicionar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCalcular = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtMeses = New FworkHgi.HgiText()
        Me.TxtInteresFinanciacion = New FworkHgi.HgiText()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TxtValorfinanciacion = New FworkHgi.HgiText()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.ObservacionFinanciacion = New FworkHgi.HgiMemoText()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.TblConcepto = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabGeneral.SuspendLayout()
        Me.TabPrestamo.SuspendLayout()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCuota.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtIdPrestamo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Observacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabFinanciacion.SuspendLayout()
        CType(Me.TxtValorPeriodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValorMes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtInteresFinanciacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValorfinanciacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ObservacionFinanciacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(1, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(686, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblEmpleado)
        Me.PanelPpal.Controls.Add(Me.TabGeneral)
        Me.PanelPpal.Controls.Add(Me.DgrDetalle)
        Me.PanelPpal.Controls.Add(Me.TblConcepto)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.TxtIdPrestamo)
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
        Me.PanelPpal.Location = New System.Drawing.Point(1, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(686, 367)
        Me.PanelPpal.TabIndex = 1
        '
        'TblEmpleado
        '
        Me.TblEmpleado._EsConsulta = True
        Me.TblEmpleado._EsGrid = False
        Me.TblEmpleado._EsPersonaliza = False
        Me.TblEmpleado._EsTactil = False
        Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleado.CampoClave1 = Nothing
        Me.TblEmpleado.CampoDes = Nothing
        Me.TblEmpleado.Location = New System.Drawing.Point(9, 7)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = 1
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(455, 20)
        Me.TblEmpleado.TabIndex = 0
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'TabGeneral
        '
        Me.TabGeneral.Location = New System.Drawing.Point(9, 73)
        Me.TabGeneral.Name = "TabGeneral"
        Me.TabGeneral.SelectedTabPage = Me.TabPrestamo
        Me.TabGeneral.Size = New System.Drawing.Size(666, 110)
        Me.TabGeneral.TabIndex = 2
        Me.TabGeneral.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.TabPrestamo, Me.TabFinanciacion})
        Me.TabGeneral.TabStop = False
        '
        'TabPrestamo
        '
        Me.TabPrestamo.Controls.Add(Me.BtnAceptar)
        Me.TabPrestamo.Controls.Add(Me.TxtTasa)
        Me.TabPrestamo.Controls.Add(Me.HgiLabel4)
        Me.TabPrestamo.Controls.Add(Me.TxtCuota)
        Me.TabPrestamo.Controls.Add(Me.LblUsuario)
        Me.TabPrestamo.Controls.Add(Me.HgiLabel3)
        Me.TabPrestamo.Controls.Add(Me.TxtValor)
        Me.TabPrestamo.Controls.Add(Me.HgiLabel1)
        Me.TabPrestamo.Controls.Add(Me.Observacion)
        Me.TabPrestamo.Name = "TabPrestamo"
        Me.TabPrestamo.Size = New System.Drawing.Size(660, 82)
        Me.TabPrestamo.Tag = -1
        Me.TabPrestamo.Text = "Prestamo"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(490, 3)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(52, 24)
        Me.BtnAceptar.TabIndex = 10
        Me.BtnAceptar.Text = "Adicionar"
        '
        'TxtTasa
        '
        Me.TxtTasa.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTasa.EditValue = "0"
        Me.TxtTasa.EnterMoveNextControl = True
        Me.TxtTasa.Location = New System.Drawing.Point(297, 3)
        Me.TxtTasa.Name = "TxtTasa"
        Me.TxtTasa.P_Defecto = CType(0, Byte)
        Me.TxtTasa.P_Edicion = 1
        Me.TxtTasa.P_HgiNavegar = Nothing
        Me.TxtTasa.P_Muestra = True
        Me.TxtTasa.P_Tabla = ""
        Me.TxtTasa.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTasa.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTasa.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTasa.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTasa.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTasa.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTasa.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTasa.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTasa.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTasa.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTasa.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTasa.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTasa.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTasa.Properties.Mask.EditMask = "p2"
        Me.TxtTasa.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTasa.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTasa.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTasa.Size = New System.Drawing.Size(43, 20)
        Me.TxtTasa.TabIndex = 7
        Me.TxtTasa.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(266, 3)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel4.TabIndex = 6
        Me.HgiLabel4.Text = "Tasa"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtCuota
        '
        Me.TxtCuota.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCuota.EditValue = "0"
        Me.TxtCuota.EnterMoveNextControl = True
        Me.TxtCuota.Location = New System.Drawing.Point(175, 3)
        Me.TxtCuota.Name = "TxtCuota"
        Me.TxtCuota.P_Defecto = CType(0, Byte)
        Me.TxtCuota.P_Edicion = 1
        Me.TxtCuota.P_HgiNavegar = Nothing
        Me.TxtCuota.P_Muestra = True
        Me.TxtCuota.P_Tabla = ""
        Me.TxtCuota.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtCuota.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtCuota.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCuota.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCuota.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCuota.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCuota.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtCuota.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtCuota.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtCuota.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtCuota.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtCuota.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtCuota.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtCuota.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtCuota.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCuota.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtCuota.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtCuota.Properties.Mask.EditMask = "n"
        Me.TxtCuota.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtCuota.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtCuota.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCuota.Size = New System.Drawing.Size(88, 20)
        Me.TxtCuota.TabIndex = 5
        Me.TxtCuota.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'LblUsuario
        '
        Me.LblUsuario.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUsuario.Appearance.Options.UseFont = True
        Me.LblUsuario.Location = New System.Drawing.Point(8, 3)
        Me.LblUsuario.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblUsuario.Name = "LblUsuario"
        Me.LblUsuario.P_Defecto = CType(0, Byte)
        Me.LblUsuario.P_Edicion = 1
        Me.LblUsuario.Size = New System.Drawing.Size(24, 20)
        Me.LblUsuario.TabIndex = 2
        Me.LblUsuario.Text = "Valor"
        Me.LblUsuario.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(136, 3)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 4
        Me.HgiLabel3.Text = "Cuota"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValor
        '
        Me.TxtValor.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValor.EditValue = "0"
        Me.TxtValor.EnterMoveNextControl = True
        Me.TxtValor.Location = New System.Drawing.Point(47, 3)
        Me.TxtValor.Name = "TxtValor"
        Me.TxtValor.P_Defecto = CType(0, Byte)
        Me.TxtValor.P_Edicion = 1
        Me.TxtValor.P_HgiNavegar = Nothing
        Me.TxtValor.P_Muestra = True
        Me.TxtValor.P_Tabla = ""
        Me.TxtValor.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValor.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValor.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValor.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValor.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValor.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValor.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValor.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValor.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValor.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValor.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValor.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValor.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValor.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValor.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValor.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValor.Properties.Mask.EditMask = "n"
        Me.TxtValor.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValor.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValor.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValor.Size = New System.Drawing.Size(83, 20)
        Me.TxtValor.TabIndex = 3
        Me.TxtValor.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtIdPrestamo
        '
        Me.TxtIdPrestamo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtIdPrestamo.EnterMoveNextControl = True
        Me.TxtIdPrestamo.Location = New System.Drawing.Point(82, 51)
        Me.TxtIdPrestamo.Name = "TxtIdPrestamo"
        Me.TxtIdPrestamo.P_Defecto = CType(0, Byte)
        Me.TxtIdPrestamo.P_Edicion = 1
        Me.TxtIdPrestamo.P_HgiNavegar = Nothing
        Me.TxtIdPrestamo.P_Muestra = True
        Me.TxtIdPrestamo.P_Tabla = ""
        Me.TxtIdPrestamo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtIdPrestamo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtIdPrestamo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtIdPrestamo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtIdPrestamo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtIdPrestamo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtIdPrestamo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtIdPrestamo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtIdPrestamo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtIdPrestamo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtIdPrestamo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtIdPrestamo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtIdPrestamo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtIdPrestamo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtIdPrestamo.Size = New System.Drawing.Size(63, 20)
        Me.TxtIdPrestamo.TabIndex = 1
        Me.TxtIdPrestamo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(8, 29)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(60, 20)
        Me.HgiLabel1.TabIndex = 8
        Me.HgiLabel1.Text = "Observacion"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(11, 51)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 0
        Me.HgiLabel2.Text = "Documento"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'Observacion
        '
        Me.Observacion.Location = New System.Drawing.Point(83, 29)
        Me.Observacion.Name = "Observacion"
        Me.Observacion.P_Defecto = CType(0, Byte)
        Me.Observacion.P_HgiNavegar = Nothing
        Me.Observacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Observacion.Properties.LinesCount = 6
        Me.Observacion.Size = New System.Drawing.Size(278, 42)
        Me.Observacion.TabIndex = 9
        '
        'TabFinanciacion
        '
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel11)
        Me.TabFinanciacion.Controls.Add(Me.TxtValorPeriodo)
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel10)
        Me.TabFinanciacion.Controls.Add(Me.TxtValorMes)
        Me.TabFinanciacion.Controls.Add(Me.BtnAdicionar)
        Me.TabFinanciacion.Controls.Add(Me.BtnCalcular)
        Me.TabFinanciacion.Controls.Add(Me.TxtMeses)
        Me.TabFinanciacion.Controls.Add(Me.TxtInteresFinanciacion)
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel5)
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel6)
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel7)
        Me.TabFinanciacion.Controls.Add(Me.TxtValorfinanciacion)
        Me.TabFinanciacion.Controls.Add(Me.HgiLabel8)
        Me.TabFinanciacion.Controls.Add(Me.ObservacionFinanciacion)
        Me.TabFinanciacion.Name = "TabFinanciacion"
        Me.TabFinanciacion.Size = New System.Drawing.Size(660, 82)
        Me.TabFinanciacion.Tag = "-3"
        Me.TabFinanciacion.Text = "Financiación"
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel11.Appearance.Options.UseFont = True
        Me.HgiLabel11.Location = New System.Drawing.Point(465, 51)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = 1
        Me.HgiLabel11.Size = New System.Drawing.Size(63, 20)
        Me.HgiLabel11.TabIndex = 16
        Me.HgiLabel11.Text = "Valor Periodo"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorPeriodo
        '
        Me.TxtValorPeriodo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorPeriodo.EditValue = "0"
        Me.TxtValorPeriodo.Enabled = False
        Me.TxtValorPeriodo.EnterMoveNextControl = True
        Me.TxtValorPeriodo.Location = New System.Drawing.Point(534, 51)
        Me.TxtValorPeriodo.Name = "TxtValorPeriodo"
        Me.TxtValorPeriodo.P_Defecto = CType(0, Byte)
        Me.TxtValorPeriodo.P_Edicion = 1
        Me.TxtValorPeriodo.P_HgiNavegar = Nothing
        Me.TxtValorPeriodo.P_Muestra = True
        Me.TxtValorPeriodo.P_Tabla = ""
        Me.TxtValorPeriodo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorPeriodo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorPeriodo.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorPeriodo.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorPeriodo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorPeriodo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorPeriodo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorPeriodo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorPeriodo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorPeriodo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorPeriodo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorPeriodo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorPeriodo.Properties.Mask.EditMask = "n"
        Me.TxtValorPeriodo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorPeriodo.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorPeriodo.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorPeriodo.Size = New System.Drawing.Size(83, 20)
        Me.TxtValorPeriodo.TabIndex = 17
        Me.TxtValorPeriodo.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel10.Appearance.Options.UseFont = True
        Me.HgiLabel10.Location = New System.Drawing.Point(482, 28)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = 1
        Me.HgiLabel10.Size = New System.Drawing.Size(46, 20)
        Me.HgiLabel10.TabIndex = 14
        Me.HgiLabel10.Text = "Valor Mes"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorMes
        '
        Me.TxtValorMes.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorMes.EditValue = "0"
        Me.TxtValorMes.Enabled = False
        Me.TxtValorMes.EnterMoveNextControl = True
        Me.TxtValorMes.Location = New System.Drawing.Point(534, 30)
        Me.TxtValorMes.Name = "TxtValorMes"
        Me.TxtValorMes.P_Defecto = CType(0, Byte)
        Me.TxtValorMes.P_Edicion = 1
        Me.TxtValorMes.P_HgiNavegar = Nothing
        Me.TxtValorMes.P_Muestra = True
        Me.TxtValorMes.P_Tabla = ""
        Me.TxtValorMes.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorMes.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorMes.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorMes.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorMes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorMes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorMes.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorMes.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorMes.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorMes.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorMes.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorMes.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorMes.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorMes.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorMes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorMes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorMes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorMes.Properties.Mask.EditMask = "n"
        Me.TxtValorMes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorMes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorMes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorMes.Size = New System.Drawing.Size(83, 20)
        Me.TxtValorMes.TabIndex = 15
        Me.TxtValorMes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'BtnAdicionar
        '
        Me.BtnAdicionar.Location = New System.Drawing.Point(571, 3)
        Me.BtnAdicionar.Name = "BtnAdicionar"
        Me.BtnAdicionar.Size = New System.Drawing.Size(52, 24)
        Me.BtnAdicionar.TabIndex = 11
        Me.BtnAdicionar.Text = "Adicionar"
        '
        'BtnCalcular
        '
        Me.BtnCalcular.Location = New System.Drawing.Point(482, 3)
        Me.BtnCalcular.Name = "BtnCalcular"
        Me.BtnCalcular.Size = New System.Drawing.Size(52, 24)
        Me.BtnCalcular.TabIndex = 10
        Me.BtnCalcular.Text = "Calcular"
        '
        'TxtMeses
        '
        Me.TxtMeses.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.SoloNumeros
        Me.TxtMeses.EnterMoveNextControl = True
        Me.TxtMeses.Location = New System.Drawing.Point(182, 3)
        Me.TxtMeses.Name = "TxtMeses"
        Me.TxtMeses.P_Defecto = CType(0, Byte)
        Me.TxtMeses.P_Edicion = 1
        Me.TxtMeses.P_HgiNavegar = Nothing
        Me.TxtMeses.P_Muestra = True
        Me.TxtMeses.P_Tabla = ""
        Me.TxtMeses.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtMeses.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtMeses.Properties.Appearance.Options.UseBackColor = True
        Me.TxtMeses.Properties.Appearance.Options.UseForeColor = True
        Me.TxtMeses.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMeses.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMeses.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtMeses.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtMeses.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtMeses.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtMeses.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtMeses.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMeses.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMeses.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMeses.Properties.Mask.EditMask = "n"
        Me.TxtMeses.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMeses.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMeses.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMeses.Size = New System.Drawing.Size(45, 20)
        Me.TxtMeses.TabIndex = 5
        Me.TxtMeses.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'TxtInteresFinanciacion
        '
        Me.TxtInteresFinanciacion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtInteresFinanciacion.EditValue = "0"
        Me.TxtInteresFinanciacion.EnterMoveNextControl = True
        Me.TxtInteresFinanciacion.Location = New System.Drawing.Point(297, 3)
        Me.TxtInteresFinanciacion.Name = "TxtInteresFinanciacion"
        Me.TxtInteresFinanciacion.P_Defecto = CType(0, Byte)
        Me.TxtInteresFinanciacion.P_Edicion = 1
        Me.TxtInteresFinanciacion.P_HgiNavegar = Nothing
        Me.TxtInteresFinanciacion.P_Muestra = True
        Me.TxtInteresFinanciacion.P_Tabla = ""
        Me.TxtInteresFinanciacion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtInteresFinanciacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresFinanciacion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtInteresFinanciacion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtInteresFinanciacion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtInteresFinanciacion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresFinanciacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtInteresFinanciacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtInteresFinanciacion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtInteresFinanciacion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtInteresFinanciacion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtInteresFinanciacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtInteresFinanciacion.Properties.Mask.EditMask = "p2"
        Me.TxtInteresFinanciacion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtInteresFinanciacion.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtInteresFinanciacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtInteresFinanciacion.Size = New System.Drawing.Size(43, 20)
        Me.TxtInteresFinanciacion.TabIndex = 7
        Me.TxtInteresFinanciacion.TipoDato = FworkHgi.HgiText.TipoDatos.Porcentaje2
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(266, 3)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = 1
        Me.HgiLabel5.Size = New System.Drawing.Size(23, 20)
        Me.HgiLabel5.TabIndex = 6
        Me.HgiLabel5.Text = "Tasa"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(8, 3)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(24, 20)
        Me.HgiLabel6.TabIndex = 2
        Me.HgiLabel6.Text = "Valor"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel7.Appearance.Options.UseFont = True
        Me.HgiLabel7.Location = New System.Drawing.Point(136, 3)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = 1
        Me.HgiLabel7.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel7.TabIndex = 4
        Me.HgiLabel7.Text = "Meses"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtValorfinanciacion
        '
        Me.TxtValorfinanciacion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorfinanciacion.EditValue = "0"
        Me.TxtValorfinanciacion.EnterMoveNextControl = True
        Me.TxtValorfinanciacion.Location = New System.Drawing.Point(47, 3)
        Me.TxtValorfinanciacion.Name = "TxtValorfinanciacion"
        Me.TxtValorfinanciacion.P_Defecto = CType(0, Byte)
        Me.TxtValorfinanciacion.P_Edicion = 1
        Me.TxtValorfinanciacion.P_HgiNavegar = Nothing
        Me.TxtValorfinanciacion.P_Muestra = True
        Me.TxtValorfinanciacion.P_Tabla = ""
        Me.TxtValorfinanciacion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtValorfinanciacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorfinanciacion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorfinanciacion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorfinanciacion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorfinanciacion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorfinanciacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorfinanciacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorfinanciacion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorfinanciacion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorfinanciacion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtValorfinanciacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorfinanciacion.Properties.Mask.EditMask = "n"
        Me.TxtValorfinanciacion.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtValorfinanciacion.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtValorfinanciacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtValorfinanciacion.Size = New System.Drawing.Size(83, 20)
        Me.TxtValorfinanciacion.TabIndex = 3
        Me.TxtValorfinanciacion.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Appearance.Options.UseFont = True
        Me.HgiLabel8.Location = New System.Drawing.Point(8, 29)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = 1
        Me.HgiLabel8.Size = New System.Drawing.Size(60, 20)
        Me.HgiLabel8.TabIndex = 8
        Me.HgiLabel8.Text = "Observacion"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ObservacionFinanciacion
        '
        Me.ObservacionFinanciacion.Location = New System.Drawing.Point(83, 29)
        Me.ObservacionFinanciacion.Name = "ObservacionFinanciacion"
        Me.ObservacionFinanciacion.P_Defecto = CType(0, Byte)
        Me.ObservacionFinanciacion.P_HgiNavegar = Nothing
        Me.ObservacionFinanciacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.ObservacionFinanciacion.Properties.LinesCount = 6
        Me.ObservacionFinanciacion.Size = New System.Drawing.Size(278, 42)
        Me.ObservacionFinanciacion.TabIndex = 9
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Cursor = System.Windows.Forms.Cursors.Default
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(11, 189)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = 1
        Me.DgrDetalle.Size = New System.Drawing.Size(452, 166)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 3
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'TblConcepto
        '
        Me.TblConcepto._EsConsulta = True
        Me.TblConcepto._EsGrid = False
        Me.TblConcepto._EsPersonaliza = False
        Me.TblConcepto._EsTactil = False
        Me.TblConcepto.BackColor = System.Drawing.Color.Transparent
        Me.TblConcepto.CampoClave1 = Nothing
        Me.TblConcepto.CampoDes = Nothing
        Me.TblConcepto.Location = New System.Drawing.Point(9, 29)
        Me.TblConcepto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblConcepto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblConcepto.Name = "TblConcepto"
        Me.TblConcepto.P_Edicion = 1
        Me.TblConcepto.P_STT = Nothing
        Me.TblConcepto.P_Tooltip = Nothing
        Me.TblConcepto.PReadOnly = False
        Me.TblConcepto.Size = New System.Drawing.Size(455, 20)
        Me.TblConcepto.TabIndex = 1
        Me.TblConcepto.Tabla = "TblConceptosnom"
        Me.TblConcepto.titulo = "Concepto"
        '
        'FrmPrestamos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(710, 431)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmPrestamos"
        Me.Text = "Prestamos / Cuenta Corriente"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.TabGeneral, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabGeneral.ResumeLayout(False)
        Me.TabPrestamo.ResumeLayout(False)
        Me.TabPrestamo.PerformLayout()
        CType(Me.TxtTasa.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCuota.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValor.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtIdPrestamo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Observacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabFinanciacion.ResumeLayout(False)
        Me.TabFinanciacion.PerformLayout()
        CType(Me.TxtValorPeriodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValorMes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMeses.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtInteresFinanciacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValorfinanciacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ObservacionFinanciacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblConcepto As FworkHgi.HgiComboTabla
    Friend WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TxtValor As FworkHgi.HgiText
    Friend WithEvents LblUsuario As FworkHgi.HgiLabel
    Friend WithEvents Observacion As FworkHgi.HgiMemoText
    Friend WithEvents TxtIdPrestamo As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtTasa As FworkHgi.HgiText
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents TxtCuota As FworkHgi.HgiText
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents TabGeneral As FworkHgi.HgiTab
    Friend WithEvents TabPrestamo As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TabFinanciacion As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TxtInteresFinanciacion As FworkHgi.HgiText
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorfinanciacion As FworkHgi.HgiText
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents ObservacionFinanciacion As FworkHgi.HgiMemoText
    Friend WithEvents TxtMeses As FworkHgi.HgiText
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorPeriodo As FworkHgi.HgiText
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents TxtValorMes As FworkHgi.HgiText
    Friend WithEvents BtnAdicionar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCalcular As DevExpress.XtraEditors.SimpleButton
End Class
