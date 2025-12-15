<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCompradores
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
		Me.components = New System.ComponentModel.Container()
		Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.XtraTabControl1 = New FworkHgi.HgiTab()
		Me.Registro = New DevExpress.XtraTab.XtraTabPage()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.HgiPerfilComprador = New FworkHgi.HgiComboMultiple()
		Me.HgiLabel6 = New FworkHgi.HgiLabel()
		Me.BtnCrearTercero = New DevExpress.XtraEditors.SimpleButton()
		Me.HgiLabel5 = New FworkHgi.HgiLabel()
		Me.HgiLabel4 = New FworkHgi.HgiLabel()
		Me.lblclave = New FworkHgi.HgiLabel()
		Me.txtClave = New FworkHgi.HgiText()
		Me.chkCorreoValidado = New FworkHgi.HgiCheck()
		Me.ChkValidadoComoTercero = New FworkHgi.HgiCheck()
		Me.HgiLabel3 = New FworkHgi.HgiLabel()
		Me.HgiLabel30 = New FworkHgi.HgiLabel()
		Me.TxtCodPostal = New FworkHgi.HgiText()
		Me.TxtEmail = New FworkHgi.HgiText()
		Me.HgiLabel17 = New FworkHgi.HgiLabel()
		Me.HgiLabel12 = New FworkHgi.HgiLabel()
		Me.CboCiudad = New FworkHgi.HgiComboTabla()
		Me.TxtDireccion = New FworkHgi.HgiText()
		Me.txtTelefono = New FworkHgi.HgiText()
		Me.HgiLabel14 = New FworkHgi.HgiLabel()
		Me.txtApellidos = New FworkHgi.HgiText()
		Me.HgiLabel10 = New FworkHgi.HgiLabel()
		Me.CboTipoId = New FworkHgi.HgiComboMultiple()
		Me.HgiLabel2 = New FworkHgi.HgiLabel()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.TxtNombres = New FworkHgi.HgiText()
		Me.txtIdentificacion = New FworkHgi.HgiText()
		Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
		Me.HgiGrid1 = New FworkHgi.HgiGrid()
		Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider(Me.components)
		Me.PanelTitulo.SuspendLayout()
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.XtraTabControl1.SuspendLayout()
		Me.Registro.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.HgiPerfilComprador.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.chkCorreoValidado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkValidadoComoTercero.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtCodPostal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtEmail.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtApellidos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.CboTipoId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TxtNombres.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.txtIdentificacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.Detalle.SuspendLayout()
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.SuspendLayout()
		'
		'HgiNavegar1
		'
		Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
		Me.HgiNavegar1.Location = New System.Drawing.Point(1, 250)
		Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(490, 55)
		Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(490, 55)
		Me.HgiNavegar1.Name = "HgiNavegar1"
		Me.HgiNavegar1.Size = New System.Drawing.Size(490, 55)
		Me.HgiNavegar1.TabIndex = 3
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
		Me.PanelTitulo.Location = New System.Drawing.Point(1, 12)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(665, 35)
		Me.PanelTitulo.TabIndex = 4
		'
		'LblTitulo
		'
		Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
		Me.LblTitulo.Name = "LblTitulo"
		Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
		Me.LblTitulo.TabIndex = 0
		Me.LblTitulo.Text = "LabelControl1"
		'
		'XtraTabControl1
		'
		Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
		Me.XtraTabControl1.Location = New System.Drawing.Point(1, 53)
		Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
		Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.XtraTabControl1.Name = "XtraTabControl1"
		Me.XtraTabControl1.SelectedTabPage = Me.Registro
		Me.XtraTabControl1.Size = New System.Drawing.Size(673, 191)
		Me.XtraTabControl1.TabIndex = 5
		Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
		Me.XtraTabControl1.TabStop = False
		'
		'Registro
		'
		Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
		Me.Registro.Appearance.PageClient.Options.UseBackColor = True
		Me.Registro.Controls.Add(Me.PanelPpal)
		Me.Registro.Name = "Registro"
		Me.Registro.Size = New System.Drawing.Size(646, 186)
		Me.Registro.Tag = -1
		Me.Registro.Text = "Registro"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.HgiPerfilComprador)
		Me.PanelPpal.Controls.Add(Me.HgiLabel6)
		Me.PanelPpal.Controls.Add(Me.BtnCrearTercero)
		Me.PanelPpal.Controls.Add(Me.HgiLabel5)
		Me.PanelPpal.Controls.Add(Me.HgiLabel4)
		Me.PanelPpal.Controls.Add(Me.lblclave)
		Me.PanelPpal.Controls.Add(Me.txtClave)
		Me.PanelPpal.Controls.Add(Me.chkCorreoValidado)
		Me.PanelPpal.Controls.Add(Me.ChkValidadoComoTercero)
		Me.PanelPpal.Controls.Add(Me.HgiLabel3)
		Me.PanelPpal.Controls.Add(Me.HgiLabel30)
		Me.PanelPpal.Controls.Add(Me.TxtCodPostal)
		Me.PanelPpal.Controls.Add(Me.TxtEmail)
		Me.PanelPpal.Controls.Add(Me.HgiLabel17)
		Me.PanelPpal.Controls.Add(Me.HgiLabel12)
		Me.PanelPpal.Controls.Add(Me.CboCiudad)
		Me.PanelPpal.Controls.Add(Me.TxtDireccion)
		Me.PanelPpal.Controls.Add(Me.txtTelefono)
		Me.PanelPpal.Controls.Add(Me.HgiLabel14)
		Me.PanelPpal.Controls.Add(Me.txtApellidos)
		Me.PanelPpal.Controls.Add(Me.HgiLabel10)
		Me.PanelPpal.Controls.Add(Me.CboTipoId)
		Me.PanelPpal.Controls.Add(Me.HgiLabel2)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.TxtNombres)
		Me.PanelPpal.Controls.Add(Me.txtIdentificacion)
		Me.PanelPpal.CornerRadius = 20
		Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
			Or Dna2.Forms.Corner.BottomLeft) _
			Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
		Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
		Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(646, 186)
		Me.PanelPpal.TabIndex = 0
		'
		'HgiPerfilComprador
		'
		Me.HgiPerfilComprador.EnterMoveNextControl = True
		Me.HgiPerfilComprador.Location = New System.Drawing.Point(82, 120)
		Me.HgiPerfilComprador.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiPerfilComprador.Name = "HgiPerfilComprador"
		Me.HgiPerfilComprador.P_Defecto = CType(0, Byte)
		Me.HgiPerfilComprador.P_Edicion = -1
		Me.HgiPerfilComprador.P_HgiNavegar = Nothing
		Me.HgiPerfilComprador.P_OcultarColumna0 = True
		Me.HgiPerfilComprador.P_OcultarColumna2 = True
		Me.HgiPerfilComprador.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.HgiPerfilComprador.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiPerfilComprador.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.HgiPerfilComprador.Properties.Appearance.Options.UseBackColor = True
		Me.HgiPerfilComprador.Properties.Appearance.Options.UseFont = True
		Me.HgiPerfilComprador.Properties.Appearance.Options.UseForeColor = True
		Me.HgiPerfilComprador.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.HgiPerfilComprador.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.HgiPerfilComprador.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.HgiPerfilComprador.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.HgiPerfilComprador.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.HgiPerfilComprador.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.HgiPerfilComprador.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.HgiPerfilComprador.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.HgiPerfilComprador.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.HgiPerfilComprador.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiPerfilComprador.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.HgiPerfilComprador.Size = New System.Drawing.Size(225, 20)
		Me.HgiPerfilComprador.TabIndex = 67
		'
		'HgiLabel6
		'
		Me.HgiLabel6.Location = New System.Drawing.Point(10, 120)
		Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel6.Name = "HgiLabel6"
		Me.HgiLabel6.P_Defecto = CType(0, Byte)
		Me.HgiLabel6.P_Edicion = 1
		Me.HgiLabel6.Size = New System.Drawing.Size(24, 20)
		Me.HgiLabel6.TabIndex = 66
		Me.HgiLabel6.Text = "Perfil"
		Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'BtnCrearTercero
		'
		Me.BtnCrearTercero.Location = New System.Drawing.Point(516, 145)
		Me.BtnCrearTercero.Name = "BtnCrearTercero"
		Me.BtnCrearTercero.Size = New System.Drawing.Size(115, 32)
		Me.BtnCrearTercero.TabIndex = 65
		Me.BtnCrearTercero.Text = "Validar Tercero"
		Me.BtnCrearTercero.Visible = False
		'
		'HgiLabel5
		'
		Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel5.Appearance.Options.UseFont = True
		Me.HgiLabel5.Location = New System.Drawing.Point(339, 102)
		Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel5.Name = "HgiLabel5"
		Me.HgiLabel5.P_Defecto = CType(0, Byte)
		Me.HgiLabel5.P_Edicion = -1
		Me.HgiLabel5.Size = New System.Drawing.Size(106, 20)
		Me.HgiLabel5.TabIndex = 64
		Me.HgiLabel5.Text = "Validado como tercero"
		Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel4
		'
		Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel4.Appearance.Options.UseFont = True
		Me.HgiLabel4.Location = New System.Drawing.Point(554, 101)
		Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel4.Name = "HgiLabel4"
		Me.HgiLabel4.P_Defecto = CType(0, Byte)
		Me.HgiLabel4.P_Edicion = -1
		Me.HgiLabel4.Size = New System.Drawing.Size(76, 20)
		Me.HgiLabel4.TabIndex = 63
		Me.HgiLabel4.Text = "Correo validado"
		Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'lblclave
		'
		Me.lblclave.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblclave.Appearance.Options.UseFont = True
		Me.lblclave.Location = New System.Drawing.Point(147, 101)
		Me.lblclave.MinimumSize = New System.Drawing.Size(0, 20)
		Me.lblclave.Name = "lblclave"
		Me.lblclave.P_Defecto = CType(0, Byte)
		Me.lblclave.P_Edicion = -1
		Me.lblclave.Size = New System.Drawing.Size(27, 20)
		Me.lblclave.TabIndex = 62
		Me.lblclave.Text = "Clave"
		Me.lblclave.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.lblclave.Visible = False
		'
		'txtClave
		'
		Me.txtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.txtClave.EnterMoveNextControl = True
		Me.txtClave.Location = New System.Drawing.Point(182, 98)
		Me.txtClave.MinimumSize = New System.Drawing.Size(0, 20)
		Me.txtClave.Name = "txtClave"
		Me.txtClave.P_Defecto = CType(0, Byte)
		Me.txtClave.P_Edicion = -1
		Me.txtClave.P_HgiNavegar = Nothing
		Me.txtClave.P_Muestra = False
		Me.txtClave.P_Tabla = ""
		Me.txtClave.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.txtClave.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.txtClave.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.txtClave.Properties.Appearance.Options.UseBackColor = True
		Me.txtClave.Properties.Appearance.Options.UseFont = True
		Me.txtClave.Properties.Appearance.Options.UseForeColor = True
		Me.txtClave.Properties.Appearance.Options.UseTextOptions = True
		Me.txtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtClave.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.txtClave.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.txtClave.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.txtClave.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.txtClave.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.txtClave.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.txtClave.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.txtClave.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.txtClave.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.txtClave.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.txtClave.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.txtClave.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.txtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.txtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.txtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
		Me.txtClave.Size = New System.Drawing.Size(79, 20)
		Me.txtClave.TabIndex = 61
		Me.txtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.txtClave.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Exclamation
		Me.txtClave.Visible = False
		'
		'chkCorreoValidado
		'
		Me.chkCorreoValidado.DeshabilitaM = True
		Me.chkCorreoValidado.Enabled = False
		Me.chkCorreoValidado.Location = New System.Drawing.Point(529, 102)
		Me.chkCorreoValidado.Name = "chkCorreoValidado"
		Me.chkCorreoValidado.P_Edicion = 1
		Me.chkCorreoValidado.Properties.AutoHeight = False
		Me.chkCorreoValidado.Properties.AutoWidth = True
		Me.chkCorreoValidado.Properties.Caption = ""
		Me.chkCorreoValidado.Properties.ReadOnly = True
		Me.chkCorreoValidado.Size = New System.Drawing.Size(19, 19)
		Me.chkCorreoValidado.TabIndex = 60
		'
		'ChkValidadoComoTercero
		'
		Me.ChkValidadoComoTercero.DeshabilitaM = True
		Me.ChkValidadoComoTercero.Enabled = False
		Me.ChkValidadoComoTercero.Location = New System.Drawing.Point(314, 102)
		Me.ChkValidadoComoTercero.Name = "ChkValidadoComoTercero"
		Me.ChkValidadoComoTercero.P_Edicion = 1
		Me.ChkValidadoComoTercero.Properties.AutoHeight = False
		Me.ChkValidadoComoTercero.Properties.AutoWidth = True
		Me.ChkValidadoComoTercero.Properties.Caption = ""
		Me.ChkValidadoComoTercero.Properties.ReadOnly = True
		Me.ChkValidadoComoTercero.Size = New System.Drawing.Size(19, 19)
		Me.ChkValidadoComoTercero.TabIndex = 59
		'
		'HgiLabel3
		'
		Me.HgiLabel3.Location = New System.Drawing.Point(316, 10)
		Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel3.Name = "HgiLabel3"
		Me.HgiLabel3.P_Defecto = CType(0, Byte)
		Me.HgiLabel3.P_Edicion = 1
		Me.HgiLabel3.Size = New System.Drawing.Size(64, 20)
		Me.HgiLabel3.TabIndex = 58
		Me.HgiLabel3.Text = "Identificación"
		Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel30
		'
		Me.HgiLabel30.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel30.Appearance.Options.UseFont = True
		Me.HgiLabel30.Location = New System.Drawing.Point(10, 101)
		Me.HgiLabel30.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel30.Name = "HgiLabel30"
		Me.HgiLabel30.P_Defecto = CType(0, Byte)
		Me.HgiLabel30.P_Edicion = -1
		Me.HgiLabel30.Size = New System.Drawing.Size(55, 20)
		Me.HgiLabel30.TabIndex = 56
		Me.HgiLabel30.Text = "Cod. Postal"
		Me.HgiLabel30.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtCodPostal
		'
		Me.TxtCodPostal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtCodPostal.EnterMoveNextControl = True
		Me.TxtCodPostal.Location = New System.Drawing.Point(82, 98)
		Me.TxtCodPostal.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtCodPostal.Name = "TxtCodPostal"
		Me.TxtCodPostal.P_Defecto = CType(0, Byte)
		Me.TxtCodPostal.P_Edicion = -1
		Me.TxtCodPostal.P_HgiNavegar = Nothing
		Me.TxtCodPostal.P_Muestra = False
		Me.TxtCodPostal.P_Tabla = ""
		Me.TxtCodPostal.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtCodPostal.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtCodPostal.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtCodPostal.Properties.Appearance.Options.UseBackColor = True
		Me.TxtCodPostal.Properties.Appearance.Options.UseFont = True
		Me.TxtCodPostal.Properties.Appearance.Options.UseForeColor = True
		Me.TxtCodPostal.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtCodPostal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCodPostal.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtCodPostal.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtCodPostal.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtCodPostal.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtCodPostal.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtCodPostal.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtCodPostal.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtCodPostal.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtCodPostal.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtCodPostal.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtCodPostal.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtCodPostal.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtCodPostal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtCodPostal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtCodPostal.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtCodPostal.Size = New System.Drawing.Size(57, 20)
		Me.TxtCodPostal.TabIndex = 9
		Me.TxtCodPostal.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtCodPostal.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Exclamation
		'
		'TxtEmail
		'
		Me.TxtEmail.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtEmail.EnterMoveNextControl = True
		Me.TxtEmail.Location = New System.Drawing.Point(82, 54)
		Me.TxtEmail.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtEmail.Name = "TxtEmail"
		Me.TxtEmail.P_Defecto = CType(0, Byte)
		Me.TxtEmail.P_Edicion = -1
		Me.TxtEmail.P_HgiNavegar = Nothing
		Me.TxtEmail.P_Muestra = False
		Me.TxtEmail.P_Tabla = ""
		Me.TxtEmail.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtEmail.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtEmail.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtEmail.Properties.Appearance.Options.UseBackColor = True
		Me.TxtEmail.Properties.Appearance.Options.UseFont = True
		Me.TxtEmail.Properties.Appearance.Options.UseForeColor = True
		Me.TxtEmail.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtEmail.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtEmail.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtEmail.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtEmail.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtEmail.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtEmail.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtEmail.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtEmail.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtEmail.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtEmail.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtEmail.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtEmail.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtEmail.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtEmail.Size = New System.Drawing.Size(225, 20)
		Me.TxtEmail.TabIndex = 5
		Me.TxtEmail.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtEmail.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Exclamation
		'
		'HgiLabel17
		'
		Me.HgiLabel17.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel17.Appearance.Options.UseFont = True
		Me.HgiLabel17.Location = New System.Drawing.Point(10, 54)
		Me.HgiLabel17.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel17.Name = "HgiLabel17"
		Me.HgiLabel17.P_Defecto = CType(0, Byte)
		Me.HgiLabel17.P_Edicion = -1
		Me.HgiLabel17.Size = New System.Drawing.Size(33, 20)
		Me.HgiLabel17.TabIndex = 53
		Me.HgiLabel17.Text = "Correo"
		Me.HgiLabel17.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel12
		'
		Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel12.Appearance.Options.UseFont = True
		Me.HgiLabel12.Location = New System.Drawing.Point(316, 54)
		Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel12.Name = "HgiLabel12"
		Me.HgiLabel12.P_Defecto = CType(0, Byte)
		Me.HgiLabel12.P_Edicion = -1
		Me.HgiLabel12.Size = New System.Drawing.Size(43, 20)
		Me.HgiLabel12.TabIndex = 49
		Me.HgiLabel12.Text = "Dirección"
		Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboCiudad
		'
		Me.CboCiudad._EsConsulta = False
		Me.CboCiudad._EsGrid = False
		Me.CboCiudad._EsPersonaliza = False
		Me.CboCiudad._EsTactil = False
		Me.CboCiudad.BackColor = System.Drawing.Color.Transparent
		Me.CboCiudad.CampoClave1 = Nothing
		Me.CboCiudad.CampoDes = Nothing
		Me.CboCiudad.Location = New System.Drawing.Point(316, 76)
		Me.CboCiudad.MaximumSize = New System.Drawing.Size(500, 20)
		Me.CboCiudad.MinimumSize = New System.Drawing.Size(150, 20)
		Me.CboCiudad.Name = "CboCiudad"
		Me.CboCiudad.P_Edicion = -1
		Me.CboCiudad.P_STT = Nothing
		Me.CboCiudad.P_Tooltip = Nothing
		Me.CboCiudad.PReadOnly = False
		Me.CboCiudad.Size = New System.Drawing.Size(315, 20)
		Me.CboCiudad.TabIndex = 8
		Me.CboCiudad.Tabla = "TblCiudades"
		Me.CboCiudad.titulo = "Ciudad"
		'
		'TxtDireccion
		'
		Me.TxtDireccion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtDireccion.EnterMoveNextControl = True
		Me.TxtDireccion.Location = New System.Drawing.Point(388, 54)
		Me.TxtDireccion.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TxtDireccion.Name = "TxtDireccion"
		Me.TxtDireccion.P_Defecto = CType(0, Byte)
		Me.TxtDireccion.P_Edicion = -1
		Me.TxtDireccion.P_HgiNavegar = Nothing
		Me.TxtDireccion.P_Muestra = False
		Me.TxtDireccion.P_Tabla = ""
		Me.TxtDireccion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtDireccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TxtDireccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtDireccion.Properties.Appearance.Options.UseBackColor = True
		Me.TxtDireccion.Properties.Appearance.Options.UseFont = True
		Me.TxtDireccion.Properties.Appearance.Options.UseForeColor = True
		Me.TxtDireccion.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtDireccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDireccion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtDireccion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtDireccion.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtDireccion.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtDireccion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtDireccion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
		Me.TxtDireccion.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtDireccion.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtDireccion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.TxtDireccion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtDireccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtDireccion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtDireccion.Size = New System.Drawing.Size(242, 20)
		Me.TxtDireccion.TabIndex = 6
		Me.TxtDireccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		Me.TxtDireccion.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Exclamation
		'
		'txtTelefono
		'
		Me.txtTelefono.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.txtTelefono.EnterMoveNextControl = True
		Me.txtTelefono.Location = New System.Drawing.Point(82, 76)
		Me.txtTelefono.MinimumSize = New System.Drawing.Size(0, 20)
		Me.txtTelefono.Name = "txtTelefono"
		Me.txtTelefono.P_Defecto = CType(1, Byte)
		Me.txtTelefono.P_Edicion = -1
		Me.txtTelefono.P_HgiNavegar = Nothing
		Me.txtTelefono.P_Muestra = False
		Me.txtTelefono.P_Tabla = ""
		Me.txtTelefono.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.txtTelefono.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.txtTelefono.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.txtTelefono.Properties.Appearance.Options.UseBackColor = True
		Me.txtTelefono.Properties.Appearance.Options.UseFont = True
		Me.txtTelefono.Properties.Appearance.Options.UseForeColor = True
		Me.txtTelefono.Properties.Appearance.Options.UseTextOptions = True
		Me.txtTelefono.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtTelefono.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.txtTelefono.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.txtTelefono.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.txtTelefono.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.txtTelefono.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.txtTelefono.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.txtTelefono.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.txtTelefono.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.txtTelefono.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.txtTelefono.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.txtTelefono.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.txtTelefono.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.txtTelefono.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.txtTelefono.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtTelefono.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.txtTelefono.Size = New System.Drawing.Size(225, 20)
		Me.txtTelefono.TabIndex = 7
		Me.txtTelefono.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel14
		'
		Me.HgiLabel14.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel14.Appearance.Options.UseFont = True
		Me.HgiLabel14.Location = New System.Drawing.Point(10, 79)
		Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel14.Name = "HgiLabel14"
		Me.HgiLabel14.P_Defecto = CType(0, Byte)
		Me.HgiLabel14.P_Edicion = -1
		Me.HgiLabel14.Size = New System.Drawing.Size(42, 20)
		Me.HgiLabel14.TabIndex = 51
		Me.HgiLabel14.Text = "Teléfono"
		Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'txtApellidos
		'
		Me.txtApellidos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.txtApellidos.EnterMoveNextControl = True
		Me.txtApellidos.Location = New System.Drawing.Point(388, 32)
		Me.txtApellidos.MinimumSize = New System.Drawing.Size(0, 20)
		Me.txtApellidos.Name = "txtApellidos"
		Me.txtApellidos.P_Defecto = CType(1, Byte)
		Me.txtApellidos.P_Edicion = -1
		Me.txtApellidos.P_HgiNavegar = Nothing
		Me.txtApellidos.P_Muestra = False
		Me.txtApellidos.P_Tabla = ""
		Me.txtApellidos.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.txtApellidos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.txtApellidos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.txtApellidos.Properties.Appearance.Options.UseBackColor = True
		Me.txtApellidos.Properties.Appearance.Options.UseFont = True
		Me.txtApellidos.Properties.Appearance.Options.UseForeColor = True
		Me.txtApellidos.Properties.Appearance.Options.UseTextOptions = True
		Me.txtApellidos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtApellidos.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.txtApellidos.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.txtApellidos.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.txtApellidos.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.txtApellidos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.txtApellidos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.txtApellidos.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.txtApellidos.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.txtApellidos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
		Me.txtApellidos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
		Me.txtApellidos.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.txtApellidos.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.txtApellidos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.txtApellidos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtApellidos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.txtApellidos.Size = New System.Drawing.Size(242, 20)
		Me.txtApellidos.TabIndex = 4
		Me.txtApellidos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiLabel10
		'
		Me.HgiLabel10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.HgiLabel10.Appearance.Options.UseFont = True
		Me.HgiLabel10.Location = New System.Drawing.Point(316, 32)
		Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel10.Name = "HgiLabel10"
		Me.HgiLabel10.P_Defecto = CType(0, Byte)
		Me.HgiLabel10.P_Edicion = -1
		Me.HgiLabel10.Size = New System.Drawing.Size(42, 20)
		Me.HgiLabel10.TabIndex = 10
		Me.HgiLabel10.Text = "Apellidos"
		Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'CboTipoId
		'
		Me.CboTipoId.EnterMoveNextControl = True
		Me.CboTipoId.Location = New System.Drawing.Point(82, 10)
		Me.CboTipoId.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboTipoId.Name = "CboTipoId"
		Me.CboTipoId.P_Defecto = CType(0, Byte)
		Me.CboTipoId.P_Edicion = -1
		Me.CboTipoId.P_HgiNavegar = Nothing
		Me.CboTipoId.P_OcultarColumna0 = True
		Me.CboTipoId.P_OcultarColumna2 = True
		Me.CboTipoId.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.CboTipoId.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.CboTipoId.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.CboTipoId.Properties.Appearance.Options.UseBackColor = True
		Me.CboTipoId.Properties.Appearance.Options.UseFont = True
		Me.CboTipoId.Properties.Appearance.Options.UseForeColor = True
		Me.CboTipoId.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.CboTipoId.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.CboTipoId.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.CboTipoId.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.CboTipoId.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.CboTipoId.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.CboTipoId.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.CboTipoId.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.CboTipoId.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
		Me.CboTipoId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboTipoId.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboTipoId.Size = New System.Drawing.Size(44, 20)
		Me.CboTipoId.TabIndex = 1
		'
		'HgiLabel2
		'
		Me.HgiLabel2.Location = New System.Drawing.Point(10, 32)
		Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel2.Name = "HgiLabel2"
		Me.HgiLabel2.P_Defecto = CType(0, Byte)
		Me.HgiLabel2.P_Edicion = 1
		Me.HgiLabel2.Size = New System.Drawing.Size(42, 20)
		Me.HgiLabel2.TabIndex = 2
		Me.HgiLabel2.Text = "Nombres"
		Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(10, 10)
		Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = 1
		Me.HgiLabel1.Size = New System.Drawing.Size(37, 20)
		Me.HgiLabel1.TabIndex = 0
		Me.HgiLabel1.Text = "Tipo Id."
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TxtNombres
		'
		Me.TxtNombres.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtNombres.EnterMoveNextControl = True
		Me.TxtNombres.Location = New System.Drawing.Point(82, 32)
		Me.TxtNombres.Name = "TxtNombres"
		Me.TxtNombres.P_Defecto = CType(0, Byte)
		Me.TxtNombres.P_Edicion = 1
		Me.TxtNombres.P_HgiNavegar = Me.HgiNavegar1
		Me.TxtNombres.P_Muestra = True
		Me.TxtNombres.P_Tabla = ""
		Me.TxtNombres.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.TxtNombres.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtNombres.Properties.Appearance.Options.UseBackColor = True
		Me.TxtNombres.Properties.Appearance.Options.UseForeColor = True
		Me.TxtNombres.Properties.Appearance.Options.UseTextOptions = True
		Me.TxtNombres.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNombres.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.TxtNombres.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.TxtNombres.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.TxtNombres.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.TxtNombres.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.TxtNombres.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.TxtNombres.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.TxtNombres.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.TxtNombres.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.TxtNombres.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.TxtNombres.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.TxtNombres.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.TxtNombres.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.TxtNombres.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtNombres.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TxtNombres.Properties.ValidateOnEnterKey = True
		Me.TxtNombres.Size = New System.Drawing.Size(225, 20)
		Me.TxtNombres.TabIndex = 3
		Me.TxtNombres.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'txtIdentificacion
		'
		Me.txtIdentificacion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.txtIdentificacion.EnterMoveNextControl = True
		Me.txtIdentificacion.Location = New System.Drawing.Point(388, 10)
		Me.txtIdentificacion.Name = "txtIdentificacion"
		Me.txtIdentificacion.P_Defecto = CType(0, Byte)
		Me.txtIdentificacion.P_Edicion = 1
		Me.txtIdentificacion.P_HgiNavegar = Me.HgiNavegar1
		Me.txtIdentificacion.P_Muestra = True
		Me.txtIdentificacion.P_Tabla = ""
		Me.txtIdentificacion.Properties.Appearance.BackColor = System.Drawing.Color.White
		Me.txtIdentificacion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.txtIdentificacion.Properties.Appearance.Options.UseBackColor = True
		Me.txtIdentificacion.Properties.Appearance.Options.UseForeColor = True
		Me.txtIdentificacion.Properties.Appearance.Options.UseTextOptions = True
		Me.txtIdentificacion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtIdentificacion.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
		Me.txtIdentificacion.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
		Me.txtIdentificacion.Properties.AppearanceDisabled.Options.UseBackColor = True
		Me.txtIdentificacion.Properties.AppearanceDisabled.Options.UseForeColor = True
		Me.txtIdentificacion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
		Me.txtIdentificacion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
		Me.txtIdentificacion.Properties.AppearanceFocused.Options.UseBackColor = True
		Me.txtIdentificacion.Properties.AppearanceFocused.Options.UseForeColor = True
		Me.txtIdentificacion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
		Me.txtIdentificacion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
		Me.txtIdentificacion.Properties.AppearanceReadOnly.Options.UseBackColor = True
		Me.txtIdentificacion.Properties.AppearanceReadOnly.Options.UseForeColor = True
		Me.txtIdentificacion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
		Me.txtIdentificacion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.txtIdentificacion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.txtIdentificacion.Properties.ValidateOnEnterKey = True
		Me.txtIdentificacion.Size = New System.Drawing.Size(125, 20)
		Me.txtIdentificacion.TabIndex = 2
		Me.txtIdentificacion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'Detalle
		'
		Me.Detalle.Controls.Add(Me.HgiGrid1)
		Me.Detalle.Name = "Detalle"
		Me.Detalle.Size = New System.Drawing.Size(646, 186)
		Me.Detalle.Tag = -1
		Me.Detalle.Text = "Detalle"
		'
		'HgiGrid1
		'
		Me.HgiGrid1.Adicionar = True
		Me.HgiGrid1.AutoGuardar = False
		Me.HgiGrid1.CamposAnt = True
		Me.HgiGrid1.Defecto = True
		Me.HgiGrid1.DesactivarEvento = True
		Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
		Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
		Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
		Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
		Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
		Me.HgiGrid1.MuestraGrupo = False
		Me.HgiGrid1.MuestraTitulo = False
		Me.HgiGrid1.Name = "HgiGrid1"
		Me.HgiGrid1.P_Edicion = 1
		Me.HgiGrid1.Size = New System.Drawing.Size(646, 186)
		Me.HgiGrid1.SoloLectura = True
		Me.HgiGrid1.SoloLecturaW = False
		Me.HgiGrid1.TabIndex = 0
		Me.HgiGrid1.TeclaMaestro = False
		Me.HgiGrid1.Titulo = Nothing
		Me.HgiGrid1.ValidaCeros = True
		'
		'DxErrorProvider1
		'
		Me.DxErrorProvider1.ContainerControl = Me
		'
		'FrmCompradores
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(696, 309)
		Me.Controls.Add(Me.XtraTabControl1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Controls.Add(Me.HgiNavegar1)
		Me.Name = "FrmCompradores"
		Me.Tag = "ACompradores"
		Me.Text = "Compradores"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.XtraTabControl1.ResumeLayout(False)
		Me.Registro.ResumeLayout(False)
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		CType(Me.HgiPerfilComprador.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.chkCorreoValidado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkValidadoComoTercero.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtCodPostal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtEmail.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtApellidos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.CboTipoId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TxtNombres.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.txtIdentificacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.Detalle.ResumeLayout(False)
		CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub

	Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
	Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
	Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
	Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
	Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
	Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
	Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
	Friend WithEvents TxtNombres As FworkHgi.HgiText
	Public WithEvents txtIdentificacion As FworkHgi.HgiText
	Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
	Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
	Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
	Friend WithEvents CboTipoId As FworkHgi.HgiComboMultiple
	Friend WithEvents txtApellidos As FworkHgi.HgiText
	Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel30 As FworkHgi.HgiLabel
	Friend WithEvents TxtCodPostal As FworkHgi.HgiText
	Friend WithEvents TxtEmail As FworkHgi.HgiText
	Friend WithEvents HgiLabel17 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel12 As FworkHgi.HgiLabel
	Friend WithEvents CboCiudad As FworkHgi.HgiComboTabla
	Friend WithEvents TxtDireccion As FworkHgi.HgiText
	Friend WithEvents txtTelefono As FworkHgi.HgiText
	Friend WithEvents HgiLabel14 As FworkHgi.HgiLabel
	Friend WithEvents ChkValidadoComoTercero As FworkHgi.HgiCheck
	Friend WithEvents chkCorreoValidado As FworkHgi.HgiCheck
	Friend WithEvents lblclave As FworkHgi.HgiLabel
	Friend WithEvents txtClave As FworkHgi.HgiText
	Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
	Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
	Friend WithEvents BtnCrearTercero As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents HgiPerfilComprador As FworkHgi.HgiComboMultiple
	Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
End Class
