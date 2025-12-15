<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCambioPeriodo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioPeriodo))
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiCTPerfil = New FworkHgi.HgiComboTabla()
        Me.CboModo = New FworkHgi.HgiComboMultiple()
        Me.LabelControl4 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.TxtValorLetras = New FworkHgi.HgiText()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkIconosMenu = New FworkHgi.HgiCheck()
        Me.CboPeriodo = New FworkHgi.HgiCombo()
        Me.CboAno = New FworkHgi.HgiCombo()
        Me.CboEmpresa = New FworkHgi.HgiComboTabla()
        Me.HgiTextIdEmpleado = New FworkHgi.HgiText()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.CboModo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtValorLetras.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkIconosMenu.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboPeriodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiTextIdEmpleado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(11, 9)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl2.TabIndex = 0
        Me.LabelControl2.Text = "Año"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(11, 28)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Periodo"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(337, 167)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
        Me.BtnAceptar.TabIndex = 11
        Me.BtnAceptar.Text = "Aceptar"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(443, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiCTPerfil)
        Me.PanelPpal.Controls.Add(Me.CboModo)
        Me.PanelPpal.Controls.Add(Me.LabelControl4)
        Me.PanelPpal.Controls.Add(Me.LabelControl3)
        Me.PanelPpal.Controls.Add(Me.TxtValorLetras)
        Me.PanelPpal.Controls.Add(Me.GroupBox1)
        Me.PanelPpal.Controls.Add(Me.CboPeriodo)
        Me.PanelPpal.Controls.Add(Me.CboAno)
        Me.PanelPpal.Controls.Add(Me.CboEmpresa)
        Me.PanelPpal.Controls.Add(Me.HgiTextIdEmpleado)
        Me.PanelPpal.Controls.Add(Me.LabelControl2)
        Me.PanelPpal.Controls.Add(Me.BtnAceptar)
        Me.PanelPpal.Controls.Add(Me.LabelControl1)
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(443, 203)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiCTPerfil
        '
        Me.HgiCTPerfil._EsConsulta = False
        Me.HgiCTPerfil._EsGrid = False
        Me.HgiCTPerfil._EsPersonaliza = False
        Me.HgiCTPerfil._EsTactil = False
        Me.HgiCTPerfil.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTPerfil.CampoClave1 = Nothing
        Me.HgiCTPerfil.CampoDes = Nothing
        Me.HgiCTPerfil.Location = New System.Drawing.Point(8, 109)
        Me.HgiCTPerfil.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTPerfil.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTPerfil.Name = "HgiCTPerfil"
        Me.HgiCTPerfil.P_Edicion = 1
        Me.HgiCTPerfil.P_STT = Nothing
        Me.HgiCTPerfil.P_Tooltip = Nothing
        Me.HgiCTPerfil.PReadOnly = False
        Me.HgiCTPerfil.Size = New System.Drawing.Size(340, 20)
        Me.HgiCTPerfil.TabIndex = 12
        Me.HgiCTPerfil.Tabla = "TblPerfiles"
        Me.HgiCTPerfil.titulo = "Perfil Usuario"
        Me.HgiCTPerfil.Visible = False
        '
        'CboModo
        '
        Me.CboModo.EnterMoveNextControl = True
        Me.CboModo.Location = New System.Drawing.Point(80, 67)
        Me.CboModo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboModo.Name = "CboModo"
        Me.CboModo.P_Defecto = CType(0, Byte)
        Me.CboModo.P_Edicion = -1
        Me.CboModo.P_HgiNavegar = Nothing
        Me.CboModo.P_OcultarColumna0 = True
        Me.CboModo.P_OcultarColumna2 = True
        Me.CboModo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboModo.Properties.Appearance.Options.UseFont = True
        Me.CboModo.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboModo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboModo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboModo.Size = New System.Drawing.Size(87, 20)
        Me.CboModo.TabIndex = 6
        '
        'LabelControl4
        '
        Me.LabelControl4.Location = New System.Drawing.Point(12, 71)
        Me.LabelControl4.Name = "LabelControl4"
        Me.LabelControl4.Size = New System.Drawing.Size(26, 13)
        Me.LabelControl4.TabIndex = 5
        Me.LabelControl4.Text = "Modo"
        '
        'LabelControl3
        '
        Me.LabelControl3.Location = New System.Drawing.Point(11, 96)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(57, 13)
        Me.LabelControl3.TabIndex = 7
        Me.LabelControl3.Text = "Valor Letras"
        '
        'TxtValorLetras
        '
        Me.TxtValorLetras.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtValorLetras.EnterMoveNextControl = True
        Me.TxtValorLetras.Location = New System.Drawing.Point(80, 88)
        Me.TxtValorLetras.Name = "TxtValorLetras"
        Me.TxtValorLetras.P_Defecto = CType(0, Byte)
        Me.TxtValorLetras.P_Edicion = -1
        Me.TxtValorLetras.P_HgiNavegar = Nothing
        Me.TxtValorLetras.P_Muestra = False
        Me.TxtValorLetras.P_Tabla = ""
        Me.TxtValorLetras.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtValorLetras.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtValorLetras.Properties.Appearance.Options.UseBackColor = True
        Me.TxtValorLetras.Properties.Appearance.Options.UseForeColor = True
        Me.TxtValorLetras.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtValorLetras.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtValorLetras.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtValorLetras.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtValorLetras.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtValorLetras.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtValorLetras.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtValorLetras.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtValorLetras.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtValorLetras.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtValorLetras.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtValorLetras.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtValorLetras.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtValorLetras.Size = New System.Drawing.Size(64, 20)
        Me.TxtValorLetras.TabIndex = 8
        Me.TxtValorLetras.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkIconosMenu)
        Me.GroupBox1.Location = New System.Drawing.Point(8, 141)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(131, 44)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones de Usuario"
        Me.GroupBox1.Visible = False
        '
        'ChkIconosMenu
        '
        Me.ChkIconosMenu.DeshabilitaM = True
        Me.ChkIconosMenu.Location = New System.Drawing.Point(5, 18)
        Me.ChkIconosMenu.Name = "ChkIconosMenu"
        Me.ChkIconosMenu.P_Edicion = 1
        Me.ChkIconosMenu.Properties.AutoHeight = False
        Me.ChkIconosMenu.Properties.AutoWidth = True
        Me.ChkIconosMenu.Properties.Caption = "Iconos de opciones"
        Me.ChkIconosMenu.Size = New System.Drawing.Size(114, 19)
        Me.ChkIconosMenu.TabIndex = 0
        '
        'CboPeriodo
        '
        Me.CboPeriodo.EnterMoveNextControl = True
        Me.CboPeriodo.Location = New System.Drawing.Point(80, 25)
        Me.CboPeriodo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPeriodo.Name = "CboPeriodo"
        Me.CboPeriodo.P_Defecto = CType(0, Byte)
        Me.CboPeriodo.P_Edicion = -1
        Me.CboPeriodo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboPeriodo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPeriodo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPeriodo.Properties.Appearance.Options.UseBackColor = True
        Me.CboPeriodo.Properties.Appearance.Options.UseFont = True
        Me.CboPeriodo.Properties.Appearance.Options.UseForeColor = True
        Me.CboPeriodo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPeriodo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPeriodo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPeriodo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPeriodo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPeriodo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPeriodo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPeriodo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPeriodo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPeriodo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPeriodo.Properties.DropDownRows = 24
        Me.CboPeriodo.Size = New System.Drawing.Size(33, 20)
        Me.CboPeriodo.TabIndex = 3
        Me.CboPeriodo.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboAno
        '
        Me.CboAno.EnterMoveNextControl = True
        Me.CboAno.Location = New System.Drawing.Point(80, 4)
        Me.CboAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAno.Name = "CboAno"
        Me.CboAno.P_Defecto = CType(0, Byte)
        Me.CboAno.P_Edicion = -1
        Me.CboAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.Appearance.Options.UseBackColor = True
        Me.CboAno.Properties.Appearance.Options.UseFont = True
        Me.CboAno.Properties.Appearance.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAno.Size = New System.Drawing.Size(56, 20)
        Me.CboAno.TabIndex = 1
        Me.CboAno.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboEmpresa
        '
        Me.CboEmpresa._EsConsulta = False
        Me.CboEmpresa._EsGrid = False
        Me.CboEmpresa._EsPersonaliza = False
        Me.CboEmpresa._EsTactil = False
        Me.CboEmpresa.BackColor = System.Drawing.Color.Transparent
        Me.CboEmpresa.CampoClave1 = Nothing
        Me.CboEmpresa.CampoDes = Nothing
        Me.CboEmpresa.Location = New System.Drawing.Point(8, 46)
        Me.CboEmpresa.MaximumSize = New System.Drawing.Size(500, 20)
        Me.CboEmpresa.MinimumSize = New System.Drawing.Size(150, 20)
        Me.CboEmpresa.Name = "CboEmpresa"
        Me.CboEmpresa.P_Edicion = 1
        Me.CboEmpresa.P_STT = Nothing
        Me.CboEmpresa.P_Tooltip = Nothing
        Me.CboEmpresa.PReadOnly = False
        Me.CboEmpresa.Size = New System.Drawing.Size(340, 20)
        Me.CboEmpresa.TabIndex = 4
        Me.CboEmpresa.Tabla = "TblEmpresas"
        Me.CboEmpresa.titulo = "Empresa"
        '
        'HgiTextIdEmpleado
        '
        Me.HgiTextIdEmpleado.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiTextIdEmpleado.EnterMoveNextControl = True
        Me.HgiTextIdEmpleado.Location = New System.Drawing.Point(343, 12)
        Me.HgiTextIdEmpleado.Name = "HgiTextIdEmpleado"
        Me.HgiTextIdEmpleado.P_Defecto = CType(0, Byte)
        Me.HgiTextIdEmpleado.P_Edicion = -1
        Me.HgiTextIdEmpleado.P_HgiNavegar = Nothing
        Me.HgiTextIdEmpleado.P_Muestra = False
        Me.HgiTextIdEmpleado.P_Tabla = ""
        Me.HgiTextIdEmpleado.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.HgiTextIdEmpleado.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiTextIdEmpleado.Properties.Appearance.Options.UseBackColor = True
        Me.HgiTextIdEmpleado.Properties.Appearance.Options.UseForeColor = True
        Me.HgiTextIdEmpleado.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextIdEmpleado.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdEmpleado.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiTextIdEmpleado.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiTextIdEmpleado.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiTextIdEmpleado.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextIdEmpleado.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextIdEmpleado.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiTextIdEmpleado.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.HgiTextIdEmpleado.Size = New System.Drawing.Size(64, 20)
        Me.HgiTextIdEmpleado.TabIndex = 10
        Me.HgiTextIdEmpleado.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.HgiTextIdEmpleado.Visible = False
        '
        'FrmCambioPeriodo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(450, 245)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCambioPeriodo"
        Me.Text = "Cambio Periodo"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.CboModo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtValorLetras.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.ChkIconosMenu.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboPeriodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiTextIdEmpleado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiTextIdEmpleado As FworkHgi.HgiText
    Friend WithEvents CboEmpresa As FworkHgi.HgiComboTabla
    Friend WithEvents CboPeriodo As FworkHgi.HgiCombo
    Friend WithEvents CboAno As FworkHgi.HgiCombo
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents ChkIconosMenu As FworkHgi.HgiCheck
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TxtValorLetras As FworkHgi.HgiText
    Friend WithEvents CboModo As FworkHgi.HgiComboMultiple
    Friend WithEvents LabelControl4 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents HgiCTPerfil As FworkHgi.HgiComboTabla
End Class
