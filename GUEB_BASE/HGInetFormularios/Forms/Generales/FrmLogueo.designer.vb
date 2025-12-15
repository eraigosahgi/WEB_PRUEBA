<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmLogueo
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
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLogueo))
        Me.TxtUsuario = New FworkHgi.HgiText()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.TxtClave = New FworkHgi.HgiText()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnCambiar = New DevExpress.XtraEditors.SimpleButton()
        Me.GrIngresar = New FworkHgi.HgiGroup()
        CType(Me.TxtUsuario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GrIngresar.SuspendLayout()
        Me.SuspendLayout()
        '
        'TxtUsuario
        '
        Me.TxtUsuario.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtUsuario.EnterMoveNextControl = True
        Me.TxtUsuario.Location = New System.Drawing.Point(82, 12)
        Me.TxtUsuario.Name = "TxtUsuario"
        Me.TxtUsuario.P_Defecto = CType(0, Byte)
        Me.TxtUsuario.P_Edicion = 1
        Me.TxtUsuario.P_HgiNavegar = Nothing
        Me.TxtUsuario.P_Muestra = True
        Me.TxtUsuario.P_Tabla = ""
        Me.TxtUsuario.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtUsuario.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtUsuario.Properties.Appearance.Options.UseBackColor = True
        Me.TxtUsuario.Properties.Appearance.Options.UseForeColor = True
        Me.TxtUsuario.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtUsuario.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtUsuario.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtUsuario.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtUsuario.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtUsuario.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtUsuario.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtUsuario.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtUsuario.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtUsuario.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtUsuario.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtUsuario.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtUsuario.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtUsuario.Size = New System.Drawing.Size(105, 20)
        Me.TxtUsuario.TabIndex = 1
        Me.TxtUsuario.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(7, 15)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl2.TabIndex = 0
        Me.LabelControl2.Text = "Usuario"
        '
        'TxtClave
        '
        Me.TxtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtClave.EnterMoveNextControl = True
        Me.TxtClave.Location = New System.Drawing.Point(82, 34)
        Me.TxtClave.Name = "TxtClave"
        Me.TxtClave.P_Defecto = CType(0, Byte)
        Me.TxtClave.P_Edicion = 1
        Me.TxtClave.P_HgiNavegar = Nothing
        Me.TxtClave.P_Muestra = True
        Me.TxtClave.P_Tabla = ""
        Me.TxtClave.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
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
        Me.TxtClave.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.TxtClave.Size = New System.Drawing.Size(105, 20)
        Me.TxtClave.TabIndex = 3
        Me.TxtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(7, 37)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(27, 13)
        Me.LabelControl1.TabIndex = 2
        Me.LabelControl1.Text = "Clave"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAceptar.Location = New System.Drawing.Point(193, 30)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
        ToolTipItem1.Text = "Inicia la sesión sin desconectar al usuario actual."
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.BtnAceptar.SuperTip = SuperToolTip1
        Me.BtnAceptar.TabIndex = 4
        Me.BtnAceptar.Text = "Ingresar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCancelar.Location = New System.Drawing.Point(200, 97)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(103, 24)
        Me.BtnCancelar.TabIndex = 1
        Me.BtnCancelar.Text = "Salir"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(326, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.BtnCambiar)
        Me.PanelPpal.Controls.Add(Me.GrIngresar)
        Me.PanelPpal.Controls.Add(Me.BtnCancelar)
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
        Me.PanelPpal.Location = New System.Drawing.Point(3, 42)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(326, 130)
        Me.PanelPpal.TabIndex = 1
        '
        'BtnCambiar
        '
        Me.BtnCambiar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCambiar.Location = New System.Drawing.Point(44, 96)
        Me.BtnCambiar.Name = "BtnCambiar"
        Me.BtnCambiar.Size = New System.Drawing.Size(103, 24)
        ToolTipItem2.Text = "Inicia la sesión, desconectando al usuario actual"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.BtnCambiar.SuperTip = SuperToolTip2
        Me.BtnCambiar.TabIndex = 5
        Me.BtnCambiar.Text = "Cambiar"
        '
        'GrIngresar
        '
        Me.GrIngresar.Controls.Add(Me.TxtClave)
        Me.GrIngresar.Controls.Add(Me.BtnAceptar)
        Me.GrIngresar.Controls.Add(Me.LabelControl2)
        Me.GrIngresar.Controls.Add(Me.LabelControl1)
        Me.GrIngresar.Controls.Add(Me.TxtUsuario)
        Me.GrIngresar.Location = New System.Drawing.Point(3, 3)
        Me.GrIngresar.Name = "GrIngresar"
        Me.GrIngresar.P_Edicion = 1
        Me.GrIngresar.Size = New System.Drawing.Size(300, 75)
        Me.GrIngresar.TabIndex = 0
        Me.GrIngresar.TabStop = False
        Me.GrIngresar.Text = "Ingresar"
        '
        'FrmLogueo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(331, 174)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmLogueo"
        Me.Text = "Cambio de Usuario"
        CType(Me.TxtUsuario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.GrIngresar.ResumeLayout(False)
        Me.GrIngresar.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TxtUsuario As FworkHgi.HgiText
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents TxtClave As FworkHgi.HgiText
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GrIngresar As FworkHgi.HgiGroup
    Friend WithEvents BtnCambiar As DevExpress.XtraEditors.SimpleButton
End Class
