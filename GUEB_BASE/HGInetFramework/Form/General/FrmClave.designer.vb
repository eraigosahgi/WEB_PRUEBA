<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class frmClave
#Region "Código generado por el Diseñador de Windows Forms "
	<System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
		MyBase.New()
		'Llamada necesaria para el Diseñador de Windows Forms.
		InitializeComponent()
	End Sub
	'Form reemplaza a Dispose para limpiar la lista de componentes.
	<System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
		If Disposing Then
			If Not components Is Nothing Then
				components.Dispose()
			End If
		End If
		MyBase.Dispose(Disposing)
	End Sub
	'Requerido por el Diseñador de Windows Forms
	Private components As System.ComponentModel.IContainer
	Public ToolTip1 As System.Windows.Forms.ToolTip
	Public WithEvents txtUsuario As System.Windows.Forms.TextBox
    Public WithEvents CboCompania As System.Windows.Forms.ComboBox
    Public WithEvents TxtCompania As System.Windows.Forms.TextBox
    Public WithEvents CmdCancelar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents _lblLabels_0 As System.Windows.Forms.Label
    Public WithEvents _lblLabels_1 As System.Windows.Forms.Label
    Public WithEvents LblCompania As System.Windows.Forms.Label
    Public WithEvents LblVersion1 As System.Windows.Forms.Label
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmClave))
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.TxtCompania = New System.Windows.Forms.TextBox()
        Me.CmdCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnRegistrar = New DevExpress.XtraEditors.SimpleButton()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Cboconsulta = New System.Windows.Forms.ComboBox()
        Me.LblServidor = New System.Windows.Forms.Label()
        Me.BtnIngresar = New DevExpress.XtraEditors.SimpleButton()
        Me.CboCompania = New System.Windows.Forms.ComboBox()
        Me._lblLabels_0 = New System.Windows.Forms.Label()
        Me._lblLabels_1 = New System.Windows.Forms.Label()
        Me.LblCompania = New System.Windows.Forms.Label()
        Me.LblNombreVersion = New System.Windows.Forms.Label()
        Me.LblVersion1 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.LblAutorizadoA = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LblIdentificacion = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.BtnCambioClave = New DevExpress.XtraEditors.SimpleButton()
        Me.SimpleButton1 = New DevExpress.XtraEditors.SimpleButton()
        Me.TxtClave = New FworkHgi.HgiText()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ShowAlways = True
        Me.ToolTip1.ToolTipTitle = "HgiNet"
        '
        'txtUsuario
        '
        Me.txtUsuario.AcceptsReturn = True
        Me.txtUsuario.BackColor = System.Drawing.SystemColors.Window
        Me.txtUsuario.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtUsuario.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtUsuario.Location = New System.Drawing.Point(73, 210)
        Me.txtUsuario.MaxLength = 0
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtUsuario.Size = New System.Drawing.Size(82, 20)
        Me.txtUsuario.TabIndex = 3
        Me.ToolTip1.SetToolTip(Me.txtUsuario, "Usuario que desea ingresar al Sistema")
        '
        'TxtCompania
        '
        Me.TxtCompania.AcceptsReturn = True
        Me.TxtCompania.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TxtCompania.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCompania.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TxtCompania.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TxtCompania.Location = New System.Drawing.Point(73, 189)
        Me.TxtCompania.MaxLength = 10
        Me.TxtCompania.Name = "TxtCompania"
        Me.TxtCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCompania.Size = New System.Drawing.Size(42, 20)
        Me.TxtCompania.TabIndex = 1
        Me.ToolTip1.SetToolTip(Me.TxtCompania, "Selecciona la Compañia de Trabajo")
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Appearance.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdCancelar.Appearance.Options.UseForeColor = True
        Me.CmdCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CmdCancelar.Location = New System.Drawing.Point(147, 257)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdCancelar.Size = New System.Drawing.Size(67, 23)
        Me.CmdCancelar.TabIndex = 6
        Me.CmdCancelar.TabStop = False
        Me.CmdCancelar.Text = "&Salir"
        Me.ToolTip1.SetToolTip(Me.CmdCancelar, "Cancela el Ingreso al sistema")
        '
        'BtnRegistrar
        '
        Me.BtnRegistrar.Appearance.ForeColor = System.Drawing.SystemColors.ControlText
        Me.BtnRegistrar.Appearance.Options.UseForeColor = True
        Me.BtnRegistrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnRegistrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnRegistrar.Location = New System.Drawing.Point(315, 257)
        Me.BtnRegistrar.Name = "BtnRegistrar"
        Me.BtnRegistrar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.BtnRegistrar.Size = New System.Drawing.Size(128, 23)
        Me.BtnRegistrar.TabIndex = 28
        Me.BtnRegistrar.TabStop = False
        Me.BtnRegistrar.Text = "&Registro Compañías>>"
        Me.ToolTip1.SetToolTip(Me.BtnRegistrar, "Registra Una Nueva Compañía")
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.PictureBox1.Image = Global.FworkHgi.My.Resources.Resources.Database1
        Me.PictureBox1.Location = New System.Drawing.Point(158, 208)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(19, 20)
        Me.PictureBox1.TabIndex = 27
        Me.PictureBox1.TabStop = False
        '
        'Cboconsulta
        '
        Me.Cboconsulta.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.Cboconsulta.Cursor = System.Windows.Forms.Cursors.Default
        Me.Cboconsulta.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Cboconsulta.Location = New System.Drawing.Point(12, 12)
        Me.Cboconsulta.MaxDropDownItems = 20
        Me.Cboconsulta.Name = "Cboconsulta"
        Me.Cboconsulta.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Cboconsulta.Size = New System.Drawing.Size(94, 21)
        Me.Cboconsulta.TabIndex = 22
        Me.Cboconsulta.TabStop = False
        Me.Cboconsulta.Visible = False
        '
        'LblServidor
        '
        Me.LblServidor.BackColor = System.Drawing.Color.Transparent
        Me.LblServidor.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblServidor.Font = New System.Drawing.Font("Calibri", 8.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblServidor.ForeColor = System.Drawing.SystemColors.InfoText
        Me.LblServidor.Location = New System.Drawing.Point(178, 212)
        Me.LblServidor.Name = "LblServidor"
        Me.LblServidor.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblServidor.Size = New System.Drawing.Size(363, 14)
        Me.LblServidor.TabIndex = 27
        Me.LblServidor.Text = "Servidor"
        '
        'BtnIngresar
        '
        Me.BtnIngresar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnIngresar.Location = New System.Drawing.Point(73, 257)
        Me.BtnIngresar.Name = "BtnIngresar"
        Me.BtnIngresar.Size = New System.Drawing.Size(68, 23)
        Me.BtnIngresar.TabIndex = 5
        Me.BtnIngresar.Text = "&Ingresar"
        '
        'CboCompania
        '
        Me.CboCompania.BackColor = System.Drawing.SystemColors.Window
        Me.CboCompania.Cursor = System.Windows.Forms.Cursors.Default
        Me.CboCompania.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.CboCompania.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CboCompania.Location = New System.Drawing.Point(115, 189)
        Me.CboCompania.MaxDropDownItems = 20
        Me.CboCompania.Name = "CboCompania"
        Me.CboCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CboCompania.Size = New System.Drawing.Size(318, 21)
        Me.CboCompania.TabIndex = 2
        Me.CboCompania.TabStop = False
        '
        '_lblLabels_0
        '
        Me._lblLabels_0.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_0.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_0.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_0.Location = New System.Drawing.Point(14, 212)
        Me._lblLabels_0.Name = "_lblLabels_0"
        Me._lblLabels_0.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_0.Size = New System.Drawing.Size(44, 13)
        Me._lblLabels_0.TabIndex = 3
        Me._lblLabels_0.Text = "Usuario"
        '
        '_lblLabels_1
        '
        Me._lblLabels_1.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_1.Location = New System.Drawing.Point(14, 233)
        Me._lblLabels_1.Name = "_lblLabels_1"
        Me._lblLabels_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_1.Size = New System.Drawing.Size(44, 13)
        Me._lblLabels_1.TabIndex = 5
        Me._lblLabels_1.Text = "Clave"
        '
        'LblCompania
        '
        Me.LblCompania.BackColor = System.Drawing.Color.Transparent
        Me.LblCompania.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblCompania.ForeColor = System.Drawing.Color.Black
        Me.LblCompania.Location = New System.Drawing.Point(14, 189)
        Me.LblCompania.Name = "LblCompania"
        Me.LblCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblCompania.Size = New System.Drawing.Size(60, 21)
        Me.LblCompania.TabIndex = 0
        Me.LblCompania.Text = "Compañía"
        Me.LblCompania.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblNombreVersion
        '
        Me.LblNombreVersion.BackColor = System.Drawing.Color.Transparent
        Me.LblNombreVersion.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblNombreVersion.Font = New System.Drawing.Font("Calibri", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNombreVersion.ForeColor = System.Drawing.SystemColors.ControlDarkDark
        Me.LblNombreVersion.Location = New System.Drawing.Point(246, 166)
        Me.LblNombreVersion.Name = "LblNombreVersion"
        Me.LblNombreVersion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblNombreVersion.Size = New System.Drawing.Size(187, 20)
        Me.LblNombreVersion.TabIndex = 20
        Me.LblNombreVersion.Text = "Software Administrativo"
        Me.LblNombreVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblVersion1
        '
        Me.LblVersion1.BackColor = System.Drawing.Color.Transparent
        Me.LblVersion1.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblVersion1.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVersion1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblVersion1.Location = New System.Drawing.Point(342, 315)
        Me.LblVersion1.Name = "LblVersion1"
        Me.LblVersion1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblVersion1.Size = New System.Drawing.Size(187, 16)
        Me.LblVersion1.TabIndex = 17
        Me.LblVersion1.Text = "Version "
        Me.LblVersion1.TextAlign = System.Drawing.ContentAlignment.BottomRight
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 200
        '
        'LblAutorizadoA
        '
        Me.LblAutorizadoA.BackColor = System.Drawing.Color.Transparent
        Me.LblAutorizadoA.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblAutorizadoA.ForeColor = System.Drawing.Color.Black
        Me.LblAutorizadoA.Location = New System.Drawing.Point(112, 293)
        Me.LblAutorizadoA.Name = "LblAutorizadoA"
        Me.LblAutorizadoA.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblAutorizadoA.Size = New System.Drawing.Size(222, 21)
        Me.LblAutorizadoA.TabIndex = 21
        Me.LblAutorizadoA.Text = "Hgi SAS"
        Me.LblAutorizadoA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(2, 293)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(113, 21)
        Me.Label2.TabIndex = 22
        Me.Label2.Text = "Uso Autorizado a: "
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(2, 310)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(93, 21)
        Me.Label3.TabIndex = 24
        Me.Label3.Text = "Identificación : "
        Me.Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblIdentificacion
        '
        Me.LblIdentificacion.BackColor = System.Drawing.Color.Transparent
        Me.LblIdentificacion.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblIdentificacion.ForeColor = System.Drawing.Color.Black
        Me.LblIdentificacion.Location = New System.Drawing.Point(112, 310)
        Me.LblIdentificacion.Name = "LblIdentificacion"
        Me.LblIdentificacion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblIdentificacion.Size = New System.Drawing.Size(108, 21)
        Me.LblIdentificacion.TabIndex = 23
        Me.LblIdentificacion.Text = "811021438"
        Me.LblIdentificacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PictureBox2.Location = New System.Drawing.Point(0, 334)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(540, 61)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 29
        Me.PictureBox2.TabStop = False
        '
        'BtnCambioClave
        '
        Me.BtnCambioClave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCambioClave.Location = New System.Drawing.Point(220, 257)
        Me.BtnCambioClave.Name = "BtnCambioClave"
        Me.BtnCambioClave.Size = New System.Drawing.Size(89, 23)
        ToolTipTitleItem1.Text = "Cambio de Clave"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Permite cambiar la clave de los usuarios"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.BtnCambioClave.SuperTip = SuperToolTip1
        Me.BtnCambioClave.TabIndex = 30
        Me.BtnCambioClave.Text = "&Cambio de Clave"
        '
        'SimpleButton1
        '
        Me.SimpleButton1.AllowFocus = False
        Me.SimpleButton1.Appearance.BorderColor = System.Drawing.Color.Black
        Me.SimpleButton1.Appearance.Options.UseBorderColor = True
        Me.SimpleButton1.AppearanceHovered.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.SimpleButton1.AppearanceHovered.BorderColor = System.Drawing.Color.Black
        Me.SimpleButton1.AppearanceHovered.Options.UseBackColor = True
        Me.SimpleButton1.AppearanceHovered.Options.UseBorderColor = True
        Me.SimpleButton1.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.SimpleButton1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.SimpleButton1.ImageOptions.Image = CType(resources.GetObject("SimpleButton1.ImageOptions.Image"), System.Drawing.Image)
        Me.SimpleButton1.Location = New System.Drawing.Point(158, 231)
        Me.SimpleButton1.Name = "SimpleButton1"
        Me.SimpleButton1.Size = New System.Drawing.Size(23, 21)
        ToolTipTitleItem2.Text = "Mostrar Clave"
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        Me.SimpleButton1.SuperTip = SuperToolTip2
        Me.SimpleButton1.TabIndex = 127
        '
        'TxtClave
        '
        Me.TxtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtClave.EnterMoveNextControl = True
        Me.TxtClave.Location = New System.Drawing.Point(73, 231)
        Me.TxtClave.Name = "TxtClave"
        Me.TxtClave.P_Defecto = CType(0, Byte)
        Me.TxtClave.P_Edicion = -1
        Me.TxtClave.P_HgiNavegar = Nothing
        Me.TxtClave.P_Muestra = False
        Me.TxtClave.P_Tabla = ""
        Me.TxtClave.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtClave.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtClave.Properties.Appearance.Options.UseBackColor = True
        Me.TxtClave.Properties.Appearance.Options.UseForeColor = True
        Me.TxtClave.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtClave.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtClave.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtClave.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.TxtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TxtClave.Properties.ValidateOnEnterKey = True
        Me.TxtClave.Size = New System.Drawing.Size(82, 20)
        Me.TxtClave.TabIndex = 4
        Me.TxtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'frmClave
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.CancelButton = Me.CmdCancelar
        Me.ClientSize = New System.Drawing.Size(534, 394)
        Me.Controls.Add(Me.TxtClave)
        Me.Controls.Add(Me.SimpleButton1)
        Me.Controls.Add(Me.BtnCambioClave)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.BtnRegistrar)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Cboconsulta)
        Me.Controls.Add(Me.LblIdentificacion)
        Me.Controls.Add(Me.LblServidor)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.LblAutorizadoA)
        Me.Controls.Add(Me.BtnIngresar)
        Me.Controls.Add(Me.LblVersion1)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.LblNombreVersion)
        Me.Controls.Add(Me.CboCompania)
        Me.Controls.Add(Me.TxtCompania)
        Me.Controls.Add(Me.LblCompania)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me._lblLabels_1)
        Me.Controls.Add(Me._lblLabels_0)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.HelpButton = True
        Me.Location = New System.Drawing.Point(140, 152)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(550, 443)
        Me.MinimizeBox = False
        Me.Name = "frmClave"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Inicio de sesión"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnIngresar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents Cboconsulta As System.Windows.Forms.ComboBox
    Public WithEvents LblNombreVersion As System.Windows.Forms.Label
    Public WithEvents LblServidor As System.Windows.Forms.Label
    Public WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Public WithEvents Timer1 As System.Windows.Forms.Timer
    Public WithEvents LblAutorizadoA As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Label3 As System.Windows.Forms.Label
    Public WithEvents LblIdentificacion As System.Windows.Forms.Label
    Public WithEvents BtnRegistrar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnCambioClave As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents SimpleButton1 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TxtClave As HgiText
#End Region

End Class