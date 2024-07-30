<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEstadoCaja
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
		Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
		Me.Panel1 = New System.Windows.Forms.Panel()
		Me.PanelEstadoCaja = New System.Windows.Forms.Panel()
		Me.LblBase = New FworkHgi.HgiLabel()
		Me.HgiTextBase = New FworkHgi.HgiText()
		Me.LblVentas = New FworkHgi.HgiLabel()
		Me.HgiTextVentas = New FworkHgi.HgiText()
		Me.LblRecaudos = New FworkHgi.HgiLabel()
		Me.TxtRecaudos = New FworkHgi.HgiText()
		Me.LblCredito = New FworkHgi.HgiLabel()
		Me.TextCreditos = New FworkHgi.HgiText()
		Me.LblRetiros = New FworkHgi.HgiLabel()
		Me.TxtRetiros = New FworkHgi.HgiText()
		Me.LblSaldo = New FworkHgi.HgiLabel()
		Me.HgiTextSaldo = New FworkHgi.HgiText()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.Panel1.SuspendLayout
		Me.PanelEstadoCaja.SuspendLayout
		CType(Me.HgiTextBase.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiTextVentas.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtRecaudos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TextCreditos.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtRetiros.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiTextSaldo.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'BtnAceptar
		'
		Me.BtnAceptar.Location = New System.Drawing.Point(97, 12)
		Me.BtnAceptar.Name = "BtnAceptar"
		Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
		Me.BtnAceptar.TabIndex = 2
		Me.BtnAceptar.Text = "Cerrar"
		'
		'Panel1
		'
		Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
		Me.Panel1.Controls.Add(Me.BtnAceptar)
		Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.Panel1.Location = New System.Drawing.Point(0, 328)
		Me.Panel1.Name = "Panel1"
		Me.Panel1.Size = New System.Drawing.Size(322, 61)
		Me.Panel1.TabIndex = 63
		'
		'PanelEstadoCaja
		'
		Me.PanelEstadoCaja.BackColor = System.Drawing.Color.White
		Me.PanelEstadoCaja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.PanelEstadoCaja.Controls.Add(Me.LblBase)
		Me.PanelEstadoCaja.Controls.Add(Me.HgiTextBase)
		Me.PanelEstadoCaja.Controls.Add(Me.LblVentas)
		Me.PanelEstadoCaja.Controls.Add(Me.HgiTextVentas)
		Me.PanelEstadoCaja.Controls.Add(Me.LblRecaudos)
		Me.PanelEstadoCaja.Controls.Add(Me.TxtRecaudos)
		Me.PanelEstadoCaja.Controls.Add(Me.LblCredito)
		Me.PanelEstadoCaja.Controls.Add(Me.TextCreditos)
		Me.PanelEstadoCaja.Controls.Add(Me.LblRetiros)
		Me.PanelEstadoCaja.Controls.Add(Me.TxtRetiros)
		Me.PanelEstadoCaja.Controls.Add(Me.LblSaldo)
		Me.PanelEstadoCaja.Controls.Add(Me.HgiTextSaldo)
		Me.PanelEstadoCaja.Controls.Add(Me.HgiLabel3)
		Me.PanelEstadoCaja.Dock = System.Windows.Forms.DockStyle.Right
		Me.PanelEstadoCaja.Location = New System.Drawing.Point(0, 0)
		Me.PanelEstadoCaja.Name = "PanelEstadoCaja"
		Me.PanelEstadoCaja.Size = New System.Drawing.Size(322, 328)
		Me.PanelEstadoCaja.TabIndex = 64
		'
		'LblBase
		'
		Me.LblBase.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblBase.Appearance.Options.UseFont = true
		Me.LblBase.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblBase.Location = New System.Drawing.Point(0, 43)
		Me.LblBase.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblBase.Name = "LblBase"
		Me.LblBase.P_Defecto = CType(0,Byte)
		Me.LblBase.P_Edicion = 1
		Me.LblBase.Size = New System.Drawing.Size(56, 20)
		Me.LblBase.TabIndex = 49
		Me.LblBase.Text = "Base(+)"
		Me.LblBase.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiTextBase
		'
		Me.HgiTextBase.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextBase.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.HgiTextBase.EditValue = "0"
		Me.HgiTextBase.EnterMoveNextControl = true
		Me.HgiTextBase.Location = New System.Drawing.Point(0, 63)
		Me.HgiTextBase.Name = "HgiTextBase"
		Me.HgiTextBase.P_Defecto = CType(0,Byte)
		Me.HgiTextBase.P_Edicion = 1
		Me.HgiTextBase.P_HgiNavegar = Nothing
		Me.HgiTextBase.P_Muestra = false
		Me.HgiTextBase.P_Tabla = ""
		Me.HgiTextBase.Properties.Appearance.BackColor = System.Drawing.Color.Silver
		Me.HgiTextBase.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextBase.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextBase.Properties.Appearance.Options.UseBackColor = true
		Me.HgiTextBase.Properties.Appearance.Options.UseFont = true
		Me.HgiTextBase.Properties.Appearance.Options.UseForeColor = true
		Me.HgiTextBase.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiTextBase.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextBase.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiTextBase.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.HgiTextBase.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.HgiTextBase.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextBase.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextBase.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextBase.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiTextBase.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiTextBase.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.HgiTextBase.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextBase.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.LightSteelBlue
		Me.HgiTextBase.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextBase.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiTextBase.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiTextBase.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextBase.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextBase.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.HgiTextBase.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.HgiTextBase.Properties.Mask.EditMask = "n"
		Me.HgiTextBase.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiTextBase.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.HgiTextBase.Properties.ReadOnly = true
		Me.HgiTextBase.Properties.ValidateOnEnterKey = true
		Me.HgiTextBase.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiTextBase.Size = New System.Drawing.Size(320, 26)
		Me.HgiTextBase.TabIndex = 48
		Me.HgiTextBase.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblVentas
		'
		Me.LblVentas.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblVentas.Appearance.Options.UseFont = true
		Me.LblVentas.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblVentas.Location = New System.Drawing.Point(0, 89)
		Me.LblVentas.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblVentas.Name = "LblVentas"
		Me.LblVentas.P_Defecto = CType(0,Byte)
		Me.LblVentas.P_Edicion = 1
		Me.LblVentas.Size = New System.Drawing.Size(71, 20)
		Me.LblVentas.TabIndex = 43
		Me.LblVentas.Text = "Ventas(+)"
		Me.LblVentas.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiTextVentas
		'
		Me.HgiTextVentas.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextVentas.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.HgiTextVentas.EditValue = "0"
		Me.HgiTextVentas.EnterMoveNextControl = true
		Me.HgiTextVentas.Location = New System.Drawing.Point(0, 109)
		Me.HgiTextVentas.Name = "HgiTextVentas"
		Me.HgiTextVentas.P_Defecto = CType(0,Byte)
		Me.HgiTextVentas.P_Edicion = 1
		Me.HgiTextVentas.P_HgiNavegar = Nothing
		Me.HgiTextVentas.P_Muestra = false
		Me.HgiTextVentas.P_Tabla = ""
		Me.HgiTextVentas.Properties.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
		Me.HgiTextVentas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextVentas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiTextVentas.Properties.Appearance.Options.UseBackColor = true
		Me.HgiTextVentas.Properties.Appearance.Options.UseFont = true
		Me.HgiTextVentas.Properties.Appearance.Options.UseForeColor = true
		Me.HgiTextVentas.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiTextVentas.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextVentas.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiTextVentas.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextVentas.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.HgiTextVentas.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.HgiTextVentas.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.HgiTextVentas.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextVentas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextVentas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextVentas.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiTextVentas.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiTextVentas.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.HgiTextVentas.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextVentas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
		Me.HgiTextVentas.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextVentas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.HgiTextVentas.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiTextVentas.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.HgiTextVentas.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiTextVentas.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiTextVentas.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextVentas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextVentas.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.HgiTextVentas.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.HgiTextVentas.Properties.Mask.EditMask = "n"
		Me.HgiTextVentas.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiTextVentas.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.HgiTextVentas.Properties.ReadOnly = true
		Me.HgiTextVentas.Properties.ValidateOnEnterKey = true
		Me.HgiTextVentas.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiTextVentas.Size = New System.Drawing.Size(320, 26)
		Me.HgiTextVentas.TabIndex = 42
		Me.HgiTextVentas.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblRecaudos
		'
		Me.LblRecaudos.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblRecaudos.Appearance.Options.UseFont = true
		Me.LblRecaudos.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblRecaudos.Location = New System.Drawing.Point(0, 135)
		Me.LblRecaudos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblRecaudos.Name = "LblRecaudos"
		Me.LblRecaudos.P_Defecto = CType(0,Byte)
		Me.LblRecaudos.P_Edicion = 1
		Me.LblRecaudos.Size = New System.Drawing.Size(91, 20)
		Me.LblRecaudos.TabIndex = 41
		Me.LblRecaudos.Text = "Recaudos(+)"
		Me.LblRecaudos.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRecaudos
		'
		Me.TxtRecaudos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRecaudos.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.TxtRecaudos.EditValue = "0"
		Me.TxtRecaudos.EnterMoveNextControl = true
		Me.TxtRecaudos.Location = New System.Drawing.Point(0, 155)
		Me.TxtRecaudos.Name = "TxtRecaudos"
		Me.TxtRecaudos.P_Defecto = CType(0,Byte)
		Me.TxtRecaudos.P_Edicion = 1
		Me.TxtRecaudos.P_HgiNavegar = Nothing
		Me.TxtRecaudos.P_Muestra = false
		Me.TxtRecaudos.P_Tabla = ""
		Me.TxtRecaudos.Properties.Appearance.BackColor = System.Drawing.Color.MediumSpringGreen
		Me.TxtRecaudos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TxtRecaudos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRecaudos.Properties.Appearance.Options.UseBackColor = true
		Me.TxtRecaudos.Properties.Appearance.Options.UseFont = true
		Me.TxtRecaudos.Properties.Appearance.Options.UseForeColor = true
		Me.TxtRecaudos.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtRecaudos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRecaudos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRecaudos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtRecaudos.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.TxtRecaudos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRecaudos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRecaudos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtRecaudos.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.TxtRecaudos.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRecaudos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.MediumSpringGreen
		Me.TxtRecaudos.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TxtRecaudos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtRecaudos.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtRecaudos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRecaudos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRecaudos.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtRecaudos.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TxtRecaudos.Properties.Mask.EditMask = "n"
		Me.TxtRecaudos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRecaudos.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.TxtRecaudos.Properties.ReadOnly = true
		Me.TxtRecaudos.Properties.ValidateOnEnterKey = true
		Me.TxtRecaudos.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRecaudos.Size = New System.Drawing.Size(320, 26)
		Me.TxtRecaudos.TabIndex = 40
		Me.TxtRecaudos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblCredito
		'
		Me.LblCredito.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblCredito.Appearance.Options.UseFont = true
		Me.LblCredito.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblCredito.Location = New System.Drawing.Point(0, 181)
		Me.LblCredito.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblCredito.Name = "LblCredito"
		Me.LblCredito.P_Defecto = CType(0,Byte)
		Me.LblCredito.P_Edicion = 1
		Me.LblCredito.Size = New System.Drawing.Size(121, 20)
		Me.LblCredito.TabIndex = 45
		Me.LblCredito.Text = "Ventas Crédito(-)"
		Me.LblCredito.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TextCreditos
		'
		Me.TextCreditos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TextCreditos.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.TextCreditos.EditValue = "0"
		Me.TextCreditos.EnterMoveNextControl = true
		Me.TextCreditos.Location = New System.Drawing.Point(0, 201)
		Me.TextCreditos.Name = "TextCreditos"
		Me.TextCreditos.P_Defecto = CType(0,Byte)
		Me.TextCreditos.P_Edicion = 1
		Me.TextCreditos.P_HgiNavegar = Nothing
		Me.TextCreditos.P_Muestra = false
		Me.TextCreditos.P_Tabla = ""
		Me.TextCreditos.Properties.Appearance.BackColor = System.Drawing.Color.Red
		Me.TextCreditos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TextCreditos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TextCreditos.Properties.Appearance.Options.UseBackColor = true
		Me.TextCreditos.Properties.Appearance.Options.UseFont = true
		Me.TextCreditos.Properties.Appearance.Options.UseForeColor = true
		Me.TextCreditos.Properties.Appearance.Options.UseTextOptions = true
		Me.TextCreditos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TextCreditos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TextCreditos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TextCreditos.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TextCreditos.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TextCreditos.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.TextCreditos.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TextCreditos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TextCreditos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TextCreditos.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TextCreditos.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TextCreditos.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.TextCreditos.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TextCreditos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
		Me.TextCreditos.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TextCreditos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TextCreditos.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TextCreditos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TextCreditos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TextCreditos.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TextCreditos.Properties.EditFormat.FormatString = "{0:#,#}"
		Me.TextCreditos.Properties.Mask.EditMask = "n"
		Me.TextCreditos.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TextCreditos.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.TextCreditos.Properties.ReadOnly = true
		Me.TextCreditos.Properties.ValidateOnEnterKey = true
		Me.TextCreditos.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TextCreditos.Size = New System.Drawing.Size(320, 26)
		Me.TextCreditos.TabIndex = 44
		Me.TextCreditos.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblRetiros
		'
		Me.LblRetiros.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblRetiros.Appearance.Options.UseFont = true
		Me.LblRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblRetiros.Location = New System.Drawing.Point(0, 227)
		Me.LblRetiros.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblRetiros.Name = "LblRetiros"
		Me.LblRetiros.P_Defecto = CType(0,Byte)
		Me.LblRetiros.P_Edicion = 1
		Me.LblRetiros.Size = New System.Drawing.Size(67, 20)
		Me.LblRetiros.TabIndex = 39
		Me.LblRetiros.Text = "Retiros(-)"
		Me.LblRetiros.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtRetiros
		'
		Me.TxtRetiros.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtRetiros.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.TxtRetiros.EditValue = "0"
		Me.TxtRetiros.EnterMoveNextControl = true
		Me.TxtRetiros.Location = New System.Drawing.Point(0, 247)
		Me.TxtRetiros.Name = "TxtRetiros"
		Me.TxtRetiros.P_Defecto = CType(0,Byte)
		Me.TxtRetiros.P_Edicion = 1
		Me.TxtRetiros.P_HgiNavegar = Nothing
		Me.TxtRetiros.P_Muestra = false
		Me.TxtRetiros.P_Tabla = ""
		Me.TxtRetiros.Properties.Appearance.BackColor = System.Drawing.Color.Red
		Me.TxtRetiros.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TxtRetiros.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtRetiros.Properties.Appearance.Options.UseBackColor = true
		Me.TxtRetiros.Properties.Appearance.Options.UseFont = true
		Me.TxtRetiros.Properties.Appearance.Options.UseForeColor = true
		Me.TxtRetiros.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtRetiros.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetiros.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtRetiros.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.TxtRetiros.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.TxtRetiros.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetiros.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtRetiros.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtRetiros.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.TxtRetiros.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.TxtRetiros.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.TxtRetiros.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetiros.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Red
		Me.TxtRetiros.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.TxtRetiros.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.TxtRetiros.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtRetiros.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.TxtRetiros.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtRetiros.Properties.DisplayFormat.FormatString = "{0:#,#}"
		Me.TxtRetiros.Properties.Mask.EditMask = "n"
		Me.TxtRetiros.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.TxtRetiros.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.TxtRetiros.Properties.ReadOnly = true
		Me.TxtRetiros.Properties.ValidateOnEnterKey = true
		Me.TxtRetiros.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.TxtRetiros.Size = New System.Drawing.Size(320, 26)
		Me.TxtRetiros.TabIndex = 38
		Me.TxtRetiros.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'LblSaldo
		'
		Me.LblSaldo.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.LblSaldo.Appearance.Options.UseFont = true
		Me.LblSaldo.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.LblSaldo.Location = New System.Drawing.Point(0, 273)
		Me.LblSaldo.MinimumSize = New System.Drawing.Size(0, 20)
		Me.LblSaldo.Name = "LblSaldo"
		Me.LblSaldo.P_Defecto = CType(0,Byte)
		Me.LblSaldo.P_Edicion = 1
		Me.LblSaldo.Size = New System.Drawing.Size(46, 23)
		Me.LblSaldo.TabIndex = 37
		Me.LblSaldo.Text = "Saldo"
		Me.LblSaldo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiTextSaldo
		'
		Me.HgiTextSaldo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.HgiTextSaldo.Dock = System.Windows.Forms.DockStyle.Bottom
		Me.HgiTextSaldo.EditValue = "0"
		Me.HgiTextSaldo.EnterMoveNextControl = true
		Me.HgiTextSaldo.Location = New System.Drawing.Point(0, 296)
		Me.HgiTextSaldo.Name = "HgiTextSaldo"
		Me.HgiTextSaldo.P_Defecto = CType(0,Byte)
		Me.HgiTextSaldo.P_Edicion = 1
		Me.HgiTextSaldo.P_HgiNavegar = Nothing
		Me.HgiTextSaldo.P_Muestra = false
		Me.HgiTextSaldo.P_Tabla = ""
		Me.HgiTextSaldo.Properties.Appearance.BackColor = System.Drawing.Color.Black
		Me.HgiTextSaldo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextSaldo.Properties.Appearance.ForeColor = System.Drawing.Color.White
		Me.HgiTextSaldo.Properties.Appearance.Options.UseBackColor = true
		Me.HgiTextSaldo.Properties.Appearance.Options.UseFont = true
		Me.HgiTextSaldo.Properties.Appearance.Options.UseForeColor = true
		Me.HgiTextSaldo.Properties.Appearance.Options.UseTextOptions = true
		Me.HgiTextSaldo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextSaldo.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.HgiTextSaldo.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.HgiTextSaldo.Properties.AppearanceDisabled.Options.UseBackColor = true
		Me.HgiTextSaldo.Properties.AppearanceDisabled.Options.UseForeColor = true
		Me.HgiTextSaldo.Properties.AppearanceDisabled.Options.UseTextOptions = true
		Me.HgiTextSaldo.Properties.AppearanceDisabled.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextSaldo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiTextSaldo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiTextSaldo.Properties.AppearanceFocused.Options.UseBackColor = true
		Me.HgiTextSaldo.Properties.AppearanceFocused.Options.UseForeColor = true
		Me.HgiTextSaldo.Properties.AppearanceFocused.Options.UseTextOptions = true
		Me.HgiTextSaldo.Properties.AppearanceFocused.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Black
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.White
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.Options.UseBackColor = true
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.Options.UseFont = true
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.Options.UseForeColor = true
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.HgiTextSaldo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
		Me.HgiTextSaldo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiTextSaldo.Properties.DisplayFormat.FormatString = "n0"
		Me.HgiTextSaldo.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.HgiTextSaldo.Properties.EditFormat.FormatString = "n0"
		Me.HgiTextSaldo.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric
		Me.HgiTextSaldo.Properties.Mask.EditMask = "n"
		Me.HgiTextSaldo.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
		Me.HgiTextSaldo.Properties.Mask.UseMaskAsDisplayFormat = true
		Me.HgiTextSaldo.Properties.ReadOnly = true
		Me.HgiTextSaldo.Properties.ValidateOnEnterKey = true
		Me.HgiTextSaldo.RightToLeft = System.Windows.Forms.RightToLeft.No
		Me.HgiTextSaldo.Size = New System.Drawing.Size(320, 30)
		Me.HgiTextSaldo.TabIndex = 36
		Me.HgiTextSaldo.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
		Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiLabel3.Appearance.Options.UseBackColor = true
		Me.HgiLabel3.Appearance.Options.UseFont = true
		Me.HgiLabel3.Dock = System.Windows.Forms.DockStyle.Top
		Me.HgiLabel3.Location = New System.Drawing.Point(0, 0)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0,Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(97, 20)
		Me.HgiLabel3.TabIndex = 0
		Me.HgiLabel3.Text = "Estado Caja"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.TopCenter
		'
		'FrmEstadoCaja
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(322, 389)
		Me.ControlBox = false
		Me.Controls.Add(Me.PanelEstadoCaja)
		Me.Controls.Add(Me.Panel1)
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
		Me.Name = "FrmEstadoCaja"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		Me.Panel1.ResumeLayout(false)
		Me.PanelEstadoCaja.ResumeLayout(false)
		Me.PanelEstadoCaja.PerformLayout
		CType(Me.HgiTextBase.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiTextVentas.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtRecaudos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TextCreditos.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtRetiros.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiTextSaldo.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)

End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
	Friend WithEvents PanelEstadoCaja As Panel
	Friend WithEvents LblBase As FworkHgi.HgiLabel
	Friend WithEvents HgiTextBase As FworkHgi.HgiText
	Friend WithEvents LblVentas As FworkHgi.HgiLabel
	Friend WithEvents HgiTextVentas As FworkHgi.HgiText
	Friend WithEvents LblRecaudos As FworkHgi.HgiLabel
	Friend WithEvents TxtRecaudos As FworkHgi.HgiText
	Friend WithEvents LblCredito As FworkHgi.HgiLabel
	Friend WithEvents TextCreditos As FworkHgi.HgiText
	Friend WithEvents LblRetiros As FworkHgi.HgiLabel
	Friend WithEvents TxtRetiros As FworkHgi.HgiText
	Friend WithEvents LblSaldo As FworkHgi.HgiLabel
	Friend WithEvents HgiTextSaldo As FworkHgi.HgiText
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
End Class
