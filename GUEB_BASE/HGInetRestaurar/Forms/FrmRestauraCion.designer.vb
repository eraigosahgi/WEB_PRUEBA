<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRestauraCion
    'Inherits System.Windows.Forms.Form
    Inherits DevExpress.XtraEditors.XtraForm

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
		Me.components = New System.ComponentModel.Container()
		Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
		Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
		Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRestauraCion))
		Me.DefaultLookAndFeel1 = New DevExpress.LookAndFeel.DefaultLookAndFeel(Me.components)
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.GroupBox3 = New System.Windows.Forms.GroupBox()
		Me.ChkReemplazar = New FworkHgi.HgiCheck()
		Me.ChkMover = New FworkHgi.HgiCheck()
		Me.HgiRuta = New FworkHgi.HgiArchivo()
		Me.GroupBox1 = New System.Windows.Forms.GroupBox()
		Me.HgiArchivo = New FworkHgi.HgiArchivo()
		Me.GroupBox2 = New System.Windows.Forms.GroupBox()
		Me.HgrUsr1 = New FworkHgi.HgiGroup()
		Me.TxtPwd = New FworkHgi.HgiText()
		Me.LblUsuario = New System.Windows.Forms.Label()
		Me.LblPwd = New System.Windows.Forms.Label()
		Me.TxtUsr = New FworkHgi.HgiText()
		Me.HgiRadioAut = New FworkHgi.HgiRadioGrupo()
		Me.CboBD = New FworkHgi.HgiCombo()
		Me.HgiComboServidor = New FworkHgi.HgiCombo()
		Me.Label9 = New System.Windows.Forms.Label()
		Me.Label8 = New System.Windows.Forms.Label()
		Me.Label10 = New System.Windows.Forms.Label()
		Me.BtnBasesDatos = New DevExpress.XtraEditors.SimpleButton()
		Me.BtnBuscarServidores = New DevExpress.XtraEditors.SimpleButton()
		Me.CmdCheck = New FworkHgi.HgiBoton()
		Me.PictureBox1 = New System.Windows.Forms.PictureBox()
		Me.AlphaGradientPanel1 = New Dna2.Forms.AlphaGradientPanel()
		Me.CmdRestaurar = New FworkHgi.HgiBoton()
		Me.CmdUtilidad = New FworkHgi.HgiBoton()
		Me.PanelTitulo.SuspendLayout
		Me.GroupBox3.SuspendLayout
		CType(Me.ChkReemplazar.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.ChkMover.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		Me.GroupBox1.SuspendLayout
		Me.GroupBox2.SuspendLayout
		Me.HgrUsr1.SuspendLayout
		CType(Me.TxtPwd.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.TxtUsr.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiRadioAut.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.CboBD.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.HgiComboServidor.Properties,System.ComponentModel.ISupportInitialize).BeginInit
		CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.AlphaGradientPanel1.SuspendLayout
		Me.SuspendLayout
		'
		'DefaultLookAndFeel1
		'
		Me.DefaultLookAndFeel1.LookAndFeel.SkinName = "Black"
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
		Me.PanelTitulo.Border = true
		Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelTitulo.Controls.Add(Me.LblTitulo)
		Me.PanelTitulo.CornerRadius = 20
		Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.PanelTitulo.Gradient = true
		Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.PanelTitulo.GradientOffset = 1!
		Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
		Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.PanelTitulo.Grayscale = false
		Me.PanelTitulo.Image = Nothing
		Me.PanelTitulo.ImageAlpha = 75
		Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 1)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = true
		Me.PanelTitulo.Size = New System.Drawing.Size(428, 35)
		Me.PanelTitulo.TabIndex = 24
		'
		'GroupBox3
		'
		Me.GroupBox3.Controls.Add(Me.ChkReemplazar)
		Me.GroupBox3.Controls.Add(Me.ChkMover)
		Me.GroupBox3.Controls.Add(Me.HgiRuta)
		Me.GroupBox3.Location = New System.Drawing.Point(18, 190)
		Me.GroupBox3.Name = "GroupBox3"
		Me.GroupBox3.Size = New System.Drawing.Size(386, 47)
		Me.GroupBox3.TabIndex = 2
		Me.GroupBox3.TabStop = false
		Me.GroupBox3.Text = "Opciones"
		'
		'ChkReemplazar
		'
		Me.ChkReemplazar.DeshabilitaM = true
		Me.ChkReemplazar.Location = New System.Drawing.Point(6, 11)
		Me.ChkReemplazar.Name = "ChkReemplazar"
		Me.ChkReemplazar.P_Edicion = 1
		Me.ChkReemplazar.Properties.AutoHeight = false
		Me.ChkReemplazar.Properties.AutoWidth = true
		Me.ChkReemplazar.Properties.Caption = "Reemplazar"
		Me.ChkReemplazar.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
		Me.ChkReemplazar.Size = New System.Drawing.Size(77, 19)
		Me.ChkReemplazar.TabIndex = 0
		'
		'ChkMover
		'
		Me.ChkMover.DeshabilitaM = true
		Me.ChkMover.Location = New System.Drawing.Point(6, 28)
		Me.ChkMover.Name = "ChkMover"
		Me.ChkMover.P_Edicion = 1
		Me.ChkMover.Properties.AutoHeight = false
		Me.ChkMover.Properties.AutoWidth = true
		Me.ChkMover.Properties.Caption = "Mover"
		Me.ChkMover.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.[Default]
		Me.ChkMover.Size = New System.Drawing.Size(51, 19)
		Me.ChkMover.TabIndex = 1
		'
		'HgiRuta
		'
		Me.HgiRuta.Archivos = "Archivos de Copia (*.Bak)|*.Bak|Todos los archivos (*.*)|*.*"
		Me.HgiRuta.Enabled = false
		Me.HgiRuta.EsCopia = false
		Me.HgiRuta.Location = New System.Drawing.Point(95, 19)
		Me.HgiRuta.Margin = New System.Windows.Forms.Padding(4)
		Me.HgiRuta.Name = "HgiRuta"
		Me.HgiRuta.Size = New System.Drawing.Size(279, 21)
		Me.HgiRuta.TabIndex = 2
		Me.HgiRuta.TipoDialogo = CType(3,Byte)
		Me.HgiRuta.Titulo = "Ruta"
		'
		'GroupBox1
		'
		Me.GroupBox1.Controls.Add(Me.HgiArchivo)
		Me.GroupBox1.Location = New System.Drawing.Point(18, 145)
		Me.GroupBox1.Name = "GroupBox1"
		Me.GroupBox1.Size = New System.Drawing.Size(390, 44)
		Me.GroupBox1.TabIndex = 1
		Me.GroupBox1.TabStop = false
		Me.GroupBox1.Text = "Archivo de Copia"
		'
		'HgiArchivo
		'
		Me.HgiArchivo.Archivos = "Archivos de Copia (*.Bak)|*.Bak|Todos los archivos (*.*)|*.*"
		Me.HgiArchivo.EsCopia = false
		Me.HgiArchivo.Location = New System.Drawing.Point(10, 14)
		Me.HgiArchivo.Margin = New System.Windows.Forms.Padding(4)
		Me.HgiArchivo.Name = "HgiArchivo"
		Me.HgiArchivo.Size = New System.Drawing.Size(367, 21)
		Me.HgiArchivo.TabIndex = 0
		Me.HgiArchivo.TipoDialogo = CType(1,Byte)
		Me.HgiArchivo.Titulo = "Archivo"
		'
		'GroupBox2
		'
		Me.GroupBox2.Controls.Add(Me.HgrUsr1)
		Me.GroupBox2.Controls.Add(Me.HgiRadioAut)
		Me.GroupBox2.Controls.Add(Me.CboBD)
		Me.GroupBox2.Controls.Add(Me.HgiComboServidor)
		Me.GroupBox2.Controls.Add(Me.Label9)
		Me.GroupBox2.Controls.Add(Me.Label8)
		Me.GroupBox2.Controls.Add(Me.Label10)
		Me.GroupBox2.Controls.Add(Me.BtnBasesDatos)
		Me.GroupBox2.Controls.Add(Me.BtnBuscarServidores)
		Me.GroupBox2.Location = New System.Drawing.Point(18, 15)
		Me.GroupBox2.Name = "GroupBox2"
		Me.GroupBox2.Size = New System.Drawing.Size(390, 119)
		Me.GroupBox2.TabIndex = 0
		Me.GroupBox2.TabStop = false
		Me.GroupBox2.Text = "Parametros de la Base de Datos"
		'
		'HgrUsr1
		'
		Me.HgrUsr1.BackColor = System.Drawing.Color.Transparent
		Me.HgrUsr1.Controls.Add(Me.TxtPwd)
		Me.HgrUsr1.Controls.Add(Me.LblUsuario)
		Me.HgrUsr1.Controls.Add(Me.LblPwd)
		Me.HgrUsr1.Controls.Add(Me.TxtUsr)
		Me.HgrUsr1.Location = New System.Drawing.Point(172, 61)
		Me.HgrUsr1.Name = "HgrUsr1"
		Me.HgrUsr1.P_Edicion = 1
		Me.HgrUsr1.Size = New System.Drawing.Size(157, 58)
		Me.HgrUsr1.TabIndex = 117
		Me.HgrUsr1.TabStop = false
		Me.HgrUsr1.Text = "Datos del Usuario"
		Me.HgrUsr1.Visible = false
		'
		'TxtPwd
		'
		Me.TxtPwd.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtPwd.EnterMoveNextControl = true
		Me.TxtPwd.Location = New System.Drawing.Point(60, 33)
		Me.TxtPwd.Name = "TxtPwd"
		Me.TxtPwd.P_Defecto = CType(0,Byte)
		Me.TxtPwd.P_Edicion = 1
		Me.TxtPwd.P_HgiNavegar = Nothing
		Me.TxtPwd.P_Muestra = false
		Me.TxtPwd.P_Tabla = ""
		Me.TxtPwd.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
		Me.TxtPwd.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtPwd.Properties.Appearance.Options.UseBackColor = true
		Me.TxtPwd.Properties.Appearance.Options.UseForeColor = true
		Me.TxtPwd.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtPwd.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPwd.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtPwd.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtPwd.Size = New System.Drawing.Size(94, 20)
		Me.TxtPwd.TabIndex = 86
		Me.TxtPwd.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'LblUsuario
		'
		Me.LblUsuario.AutoSize = true
		Me.LblUsuario.BackColor = System.Drawing.Color.Transparent
		Me.LblUsuario.Location = New System.Drawing.Point(5, 16)
		Me.LblUsuario.Name = "LblUsuario"
		Me.LblUsuario.Size = New System.Drawing.Size(43, 13)
		Me.LblUsuario.TabIndex = 83
		Me.LblUsuario.Text = "Usuario"
		'
		'LblPwd
		'
		Me.LblPwd.AutoSize = true
		Me.LblPwd.BackColor = System.Drawing.Color.Transparent
		Me.LblPwd.Location = New System.Drawing.Point(5, 37)
		Me.LblPwd.Name = "LblPwd"
		Me.LblPwd.Size = New System.Drawing.Size(27, 13)
		Me.LblPwd.TabIndex = 85
		Me.LblPwd.Text = "Pwd"
		'
		'TxtUsr
		'
		Me.TxtUsr.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
		Me.TxtUsr.EnterMoveNextControl = true
		Me.TxtUsr.Location = New System.Drawing.Point(60, 12)
		Me.TxtUsr.Name = "TxtUsr"
		Me.TxtUsr.P_Defecto = CType(0,Byte)
		Me.TxtUsr.P_Edicion = 1
		Me.TxtUsr.P_HgiNavegar = Nothing
		Me.TxtUsr.P_Muestra = false
		Me.TxtUsr.P_Tabla = ""
		Me.TxtUsr.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
		Me.TxtUsr.Properties.Appearance.ForeColor = System.Drawing.Color.Black
		Me.TxtUsr.Properties.Appearance.Options.UseBackColor = true
		Me.TxtUsr.Properties.Appearance.Options.UseForeColor = true
		Me.TxtUsr.Properties.Appearance.Options.UseTextOptions = true
		Me.TxtUsr.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtUsr.Properties.AppearanceReadOnly.Options.UseTextOptions = true
		Me.TxtUsr.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
		Me.TxtUsr.Size = New System.Drawing.Size(94, 20)
		Me.TxtUsr.TabIndex = 84
		Me.TxtUsr.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
		'
		'HgiRadioAut
		'
		Me.HgiRadioAut.DeshabilitaM = true
		Me.HgiRadioAut.EditValue = 0
		Me.HgiRadioAut.Location = New System.Drawing.Point(77, 69)
		Me.HgiRadioAut.Name = "HgiRadioAut"
		Me.HgiRadioAut.P_Edicion = 1
		Me.HgiRadioAut.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.HgiRadioAut.Properties.Appearance.Options.UseBackColor = true
		Me.HgiRadioAut.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(0, "Aut Windows"), New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Aut SQL")})
		Me.HgiRadioAut.Size = New System.Drawing.Size(89, 47)
		Me.HgiRadioAut.TabIndex = 1
		'
		'CboBD
		'
		Me.CboBD.EnterMoveNextControl = true
		Me.CboBD.Location = New System.Drawing.Point(75, 41)
		Me.CboBD.MinimumSize = New System.Drawing.Size(0, 20)
		Me.CboBD.Name = "CboBD"
		Me.CboBD.P_Defecto = CType(0,Byte)
		Me.CboBD.P_Edicion = 1
		Me.CboBD.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.CboBD.Properties.Appearance.Options.UseFont = true
		Me.CboBD.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.CboBD.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.CboBD.Size = New System.Drawing.Size(254, 20)
		Me.CboBD.TabIndex = 6
		Me.CboBD.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'HgiComboServidor
		'
		Me.HgiComboServidor.EnterMoveNextControl = true
		Me.HgiComboServidor.Location = New System.Drawing.Point(75, 18)
		Me.HgiComboServidor.MinimumSize = New System.Drawing.Size(0, 20)
		Me.HgiComboServidor.Name = "HgiComboServidor"
		Me.HgiComboServidor.P_Defecto = CType(0,Byte)
		Me.HgiComboServidor.P_Edicion = 1
		Me.HgiComboServidor.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.HgiComboServidor.Properties.Appearance.Options.UseFont = true
		Me.HgiComboServidor.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.HgiComboServidor.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.HgiComboServidor.Size = New System.Drawing.Size(256, 20)
		Me.HgiComboServidor.TabIndex = 3
		Me.HgiComboServidor.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'Label9
		'
		Me.Label9.AutoSize = true
		Me.Label9.BackColor = System.Drawing.Color.Transparent
		Me.Label9.Location = New System.Drawing.Point(7, 48)
		Me.Label9.Name = "Label9"
		Me.Label9.Size = New System.Drawing.Size(60, 13)
		Me.Label9.TabIndex = 5
		Me.Label9.Text = "Nombre BD"
		'
		'Label8
		'
		Me.Label8.AutoSize = true
		Me.Label8.BackColor = System.Drawing.Color.Transparent
		Me.Label8.Location = New System.Drawing.Point(7, 21)
		Me.Label8.Name = "Label8"
		Me.Label8.Size = New System.Drawing.Size(47, 13)
		Me.Label8.TabIndex = 2
		Me.Label8.Text = "Servidor"
		'
		'Label10
		'
		Me.Label10.AutoSize = true
		Me.Label10.BackColor = System.Drawing.Color.Transparent
		Me.Label10.Location = New System.Drawing.Point(7, 77)
		Me.Label10.Name = "Label10"
		Me.Label10.Size = New System.Drawing.Size(72, 13)
		Me.Label10.TabIndex = 0
		Me.Label10.Text = "Autenticación"
		'
		'BtnBasesDatos
		'
		Me.BtnBasesDatos.Appearance.Options.UseTextOptions = true
		Me.BtnBasesDatos.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.BtnBasesDatos.Location = New System.Drawing.Point(351, 44)
		Me.BtnBasesDatos.Name = "BtnBasesDatos"
		Me.BtnBasesDatos.Size = New System.Drawing.Size(27, 18)
		ToolTipTitleItem1.Text = "HgiNet"
		ToolTipItem1.Appearance.Options.UseImage = true
		ToolTipItem1.LeftIndent = 6
		ToolTipItem1.Text = "Buscar Bases de Datos SQL Server Disponibles en red"
		SuperToolTip1.Items.Add(ToolTipTitleItem1)
		SuperToolTip1.Items.Add(ToolTipItem1)
		Me.BtnBasesDatos.SuperTip = SuperToolTip1
		Me.BtnBasesDatos.TabIndex = 7
		Me.BtnBasesDatos.Text = "..."
		Me.BtnBasesDatos.Visible = false
		'
		'BtnBuscarServidores
		'
		Me.BtnBuscarServidores.Appearance.Options.UseTextOptions = true
		Me.BtnBuscarServidores.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
		Me.BtnBuscarServidores.Location = New System.Drawing.Point(351, 20)
		Me.BtnBuscarServidores.Name = "BtnBuscarServidores"
		Me.BtnBuscarServidores.Size = New System.Drawing.Size(27, 18)
		ToolTipTitleItem2.Text = "HgiNet"
		ToolTipItem2.Appearance.Options.UseImage = true
		ToolTipItem2.LeftIndent = 6
		ToolTipItem2.Text = "Buscar Servidores SQL Server Disponibles en red"
		SuperToolTip2.Items.Add(ToolTipTitleItem2)
		SuperToolTip2.Items.Add(ToolTipItem2)
		Me.BtnBuscarServidores.SuperTip = SuperToolTip2
		Me.BtnBuscarServidores.TabIndex = 4
		Me.BtnBuscarServidores.Text = "..."
		Me.BtnBuscarServidores.Visible = false
		'
		'CmdCheck
		'
		Me.CmdCheck.DeshabilitaM = true
		Me.CmdCheck.Location = New System.Drawing.Point(263, 266)
		Me.CmdCheck.Name = "CmdCheck"
		Me.CmdCheck.Oculta = false
		Me.CmdCheck.P_Edicion = 1
		Me.CmdCheck.Size = New System.Drawing.Size(74, 29)
		Me.CmdCheck.TabIndex = 5
		Me.CmdCheck.Text = "Comprobar"
		'
		'PictureBox1
		'
		Me.PictureBox1.ErrorImage = Global.HgiRestaurar.My.Resources.Resources.LogoHGI
		Me.PictureBox1.Image = Global.HgiRestaurar.My.Resources.Resources.LogoHGI
		Me.PictureBox1.InitialImage = Global.HgiRestaurar.My.Resources.Resources.LogoHGI
		Me.PictureBox1.Location = New System.Drawing.Point(10, 237)
		Me.PictureBox1.Name = "PictureBox1"
		Me.PictureBox1.Size = New System.Drawing.Size(164, 54)
		Me.PictureBox1.TabIndex = 4
		Me.PictureBox1.TabStop = false
		'
		'AlphaGradientPanel1
		'
		Me.AlphaGradientPanel1.BackColor = System.Drawing.Color.Transparent
		Me.AlphaGradientPanel1.Border = true
		Me.AlphaGradientPanel1.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.AlphaGradientPanel1.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.AlphaGradientPanel1.Controls.Add(Me.CmdUtilidad)
		Me.AlphaGradientPanel1.Controls.Add(Me.CmdCheck)
		Me.AlphaGradientPanel1.Controls.Add(Me.PictureBox1)
		Me.AlphaGradientPanel1.Controls.Add(Me.GroupBox2)
		Me.AlphaGradientPanel1.Controls.Add(Me.CmdRestaurar)
		Me.AlphaGradientPanel1.Controls.Add(Me.GroupBox1)
		Me.AlphaGradientPanel1.Controls.Add(Me.GroupBox3)
		Me.AlphaGradientPanel1.CornerRadius = 20
		Me.AlphaGradientPanel1.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight)  _
            Or Dna2.Forms.Corner.BottomLeft)  _
            Or Dna2.Forms.Corner.BottomRight),Dna2.Forms.Corner)
		Me.AlphaGradientPanel1.Gradient = true
		Me.AlphaGradientPanel1.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
		Me.AlphaGradientPanel1.GradientOffset = 1!
		Me.AlphaGradientPanel1.GradientSize = New System.Drawing.Size(0, 0)
		Me.AlphaGradientPanel1.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
		Me.AlphaGradientPanel1.Grayscale = false
		Me.AlphaGradientPanel1.Image = Nothing
		Me.AlphaGradientPanel1.ImageAlpha = 75
		Me.AlphaGradientPanel1.ImagePadding = New System.Windows.Forms.Padding(5)
		Me.AlphaGradientPanel1.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
		Me.AlphaGradientPanel1.ImageSize = New System.Drawing.Size(48, 48)
		Me.AlphaGradientPanel1.Location = New System.Drawing.Point(3, 41)
		Me.AlphaGradientPanel1.Name = "AlphaGradientPanel1"
		Me.AlphaGradientPanel1.Rounded = true
		Me.AlphaGradientPanel1.Size = New System.Drawing.Size(428, 306)
		Me.AlphaGradientPanel1.TabIndex = 25
		'
		'CmdRestaurar
		'
		Me.CmdRestaurar.DeshabilitaM = true
		Me.CmdRestaurar.Location = New System.Drawing.Point(180, 266)
		Me.CmdRestaurar.Name = "CmdRestaurar"
		Me.CmdRestaurar.Oculta = false
		Me.CmdRestaurar.P_Edicion = 1
		Me.CmdRestaurar.Size = New System.Drawing.Size(77, 29)
		Me.CmdRestaurar.TabIndex = 3
		Me.CmdRestaurar.Text = "Restaurar"
		'
		'CmdUtilidad
		'
		Me.CmdUtilidad.DeshabilitaM = true
		Me.CmdUtilidad.Location = New System.Drawing.Point(343, 266)
		Me.CmdUtilidad.Name = "CmdUtilidad"
		Me.CmdUtilidad.Oculta = false
		Me.CmdUtilidad.P_Edicion = 1
		Me.CmdUtilidad.Size = New System.Drawing.Size(77, 29)
		Me.CmdUtilidad.TabIndex = 6
		Me.CmdUtilidad.Text = "Utilidad"
		'
		'FrmRestauraCion
		'
		Me.AllowMdiBar = true
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(432, 348)
		Me.Controls.Add(Me.AlphaGradientPanel1)
		Me.Controls.Add(Me.PanelTitulo)
		Me.DoubleBuffered = true
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.LookAndFeel.SkinName = "Black"
		Me.LookAndFeel.UseDefaultLookAndFeel = false
		Me.MaximizeBox = false
		Me.MaximumSize = New System.Drawing.Size(522, 475)
		Me.MinimizeBox = false
		Me.MinimumSize = New System.Drawing.Size(438, 380)
		Me.Name = "FrmRestauraCion"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "Restaurar Copia de Seguridad"
		Me.PanelTitulo.ResumeLayout(false)
		Me.PanelTitulo.PerformLayout
		Me.GroupBox3.ResumeLayout(false)
		Me.GroupBox3.PerformLayout
		CType(Me.ChkReemplazar.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.ChkMover.Properties,System.ComponentModel.ISupportInitialize).EndInit
		Me.GroupBox1.ResumeLayout(false)
		Me.GroupBox2.ResumeLayout(false)
		Me.GroupBox2.PerformLayout
		Me.HgrUsr1.ResumeLayout(false)
		Me.HgrUsr1.PerformLayout
		CType(Me.TxtPwd.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.TxtUsr.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiRadioAut.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.CboBD.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.HgiComboServidor.Properties,System.ComponentModel.ISupportInitialize).EndInit
		CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).EndInit
		Me.AlphaGradientPanel1.ResumeLayout(false)
		Me.ResumeLayout(false)

End Sub
    Friend WithEvents DefaultLookAndFeel1 As DevExpress.LookAndFeel.DefaultLookAndFeel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents ChkReemplazar As FworkHgi.HgiCheck
    Friend WithEvents ChkMover As FworkHgi.HgiCheck
    Friend WithEvents HgiRuta As FworkHgi.HgiArchivo
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents HgiArchivo As FworkHgi.HgiArchivo
    Friend WithEvents CmdRestaurar As FworkHgi.HgiBoton
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents HgiRadioAut As FworkHgi.HgiRadioGrupo
    Friend WithEvents CboBD As FworkHgi.HgiCombo
    Friend WithEvents HgiComboServidor As FworkHgi.HgiCombo
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents BtnBasesDatos As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnBuscarServidores As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Public WithEvents AlphaGradientPanel1 As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgrUsr1 As FworkHgi.HgiGroup
    Friend WithEvents TxtPwd As FworkHgi.HgiText
    Friend WithEvents LblUsuario As System.Windows.Forms.Label
    Friend WithEvents LblPwd As System.Windows.Forms.Label
	Friend WithEvents TxtUsr As FworkHgi.HgiText
	Friend WithEvents CmdCheck As FworkHgi.HgiBoton
	Friend WithEvents CmdUtilidad As FworkHgi.HgiBoton
End Class
