<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmInicio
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
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInicio))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip()
        Me.BtnNuevaC = New DevExpress.XtraEditors.SimpleButton()
        Me.CmdCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnIngresar = New DevExpress.XtraEditors.SimpleButton()
        Me.Timer1 = New System.Windows.Forms.Timer()
        Me.DefaultLookAndFeel1 = New DevExpress.LookAndFeel.DefaultLookAndFeel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Cboconsulta = New System.Windows.Forms.ComboBox()
        Me.CboCompania = New System.Windows.Forms.ComboBox()
        Me._lblLabels_1 = New System.Windows.Forms.Label()
        Me.LblCompania = New System.Windows.Forms.Label()
        Me.TxtCompania = New FworkHgi.HgiText()
        Me.txtClave = New FworkHgi.HgiText()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtCompania.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.ToolTip1.ToolTipTitle = "Hgi"
        '
        'BtnNuevaC
        '
        Me.BtnNuevaC.Location = New System.Drawing.Point(317, 291)
        Me.BtnNuevaC.Name = "BtnNuevaC"
        Me.BtnNuevaC.Size = New System.Drawing.Size(115, 22)
        Me.BtnNuevaC.TabIndex = 37
        Me.BtnNuevaC.Text = "Nueva Compañía>>"
        Me.ToolTip1.SetToolTip(Me.BtnNuevaC, "Crear una nueva compañía")
        '
        'CmdCancelar
        '
        Me.CmdCancelar.Appearance.ForeColor = System.Drawing.SystemColors.ControlText
        Me.CmdCancelar.Appearance.Options.UseForeColor = True
        Me.CmdCancelar.Cursor = System.Windows.Forms.Cursors.Default
        Me.CmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CmdCancelar.Location = New System.Drawing.Point(220, 291)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CmdCancelar.Size = New System.Drawing.Size(68, 22)
        Me.CmdCancelar.TabIndex = 36
        Me.CmdCancelar.TabStop = False
        Me.CmdCancelar.Text = "&Cancelar"
        Me.ToolTip1.SetToolTip(Me.CmdCancelar, "Cancela el Ingreso al sistema")
        '
        'BtnIngresar
        '
        Me.BtnIngresar.Location = New System.Drawing.Point(146, 291)
        Me.BtnIngresar.Name = "BtnIngresar"
        Me.BtnIngresar.Size = New System.Drawing.Size(68, 22)
        Me.BtnIngresar.TabIndex = 35
        Me.BtnIngresar.Text = "&Ingresar"
        Me.ToolTip1.SetToolTip(Me.BtnIngresar, "Ingresa al sistema")
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 200
        '
        'DefaultLookAndFeel1
        '
        Me.DefaultLookAndFeel1.LookAndFeel.SkinName = "Black"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.HgiRegistro.My.Resources.Resources.BarraHgi1
        Me.PictureBox1.Location = New System.Drawing.Point(0, 350)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(544, 64)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 28
        Me.PictureBox1.TabStop = False
        '
        'Cboconsulta
        '
        Me.Cboconsulta.BackColor = System.Drawing.SystemColors.Window
        Me.Cboconsulta.Cursor = System.Windows.Forms.Cursors.Default
        Me.Cboconsulta.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Cboconsulta.Location = New System.Drawing.Point(342, 264)
        Me.Cboconsulta.MaxDropDownItems = 20
        Me.Cboconsulta.Name = "Cboconsulta"
        Me.Cboconsulta.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Cboconsulta.Size = New System.Drawing.Size(90, 21)
        Me.Cboconsulta.TabIndex = 34
        Me.Cboconsulta.TabStop = False
        Me.Cboconsulta.Visible = False
        '
        'CboCompania
        '
        Me.CboCompania.BackColor = System.Drawing.SystemColors.Window
        Me.CboCompania.Cursor = System.Windows.Forms.Cursors.Default
        Me.CboCompania.ForeColor = System.Drawing.SystemColors.WindowText
        Me.CboCompania.Location = New System.Drawing.Point(229, 242)
        Me.CboCompania.MaxDropDownItems = 20
        Me.CboCompania.Name = "CboCompania"
        Me.CboCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.CboCompania.Size = New System.Drawing.Size(203, 21)
        Me.CboCompania.TabIndex = 31
        Me.CboCompania.TabStop = False
        '
        '_lblLabels_1
        '
        Me._lblLabels_1.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_1.Location = New System.Drawing.Point(87, 268)
        Me._lblLabels_1.Name = "_lblLabels_1"
        Me._lblLabels_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_1.Size = New System.Drawing.Size(44, 13)
        Me._lblLabels_1.TabIndex = 32
        Me._lblLabels_1.Text = "RUC"
        '
        'LblCompania
        '
        Me.LblCompania.BackColor = System.Drawing.Color.Transparent
        Me.LblCompania.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblCompania.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblCompania.Location = New System.Drawing.Point(87, 242)
        Me.LblCompania.Name = "LblCompania"
        Me.LblCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblCompania.Size = New System.Drawing.Size(60, 20)
        Me.LblCompania.TabIndex = 29
        Me.LblCompania.Text = "Compañía"
        '
        'TxtCompania
        '
        Me.TxtCompania.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtCompania.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.TxtCompania.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.TxtCompania.EnterMoveNextControl = True
        Me.TxtCompania.Location = New System.Drawing.Point(146, 243)
        Me.TxtCompania.Name = "TxtCompania"
        Me.TxtCompania.P_Defecto = CType(0, Byte)
        Me.TxtCompania.P_Edicion = 1
        Me.TxtCompania.P_HgiNavegar = Nothing
        Me.TxtCompania.P_Muestra = True
        Me.TxtCompania.P_Tabla = ""
        Me.TxtCompania.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.TxtCompania.Properties.Appearance.ForeColor = System.Drawing.SystemColors.WindowText
        Me.TxtCompania.Properties.Appearance.Options.UseBackColor = True
        Me.TxtCompania.Properties.Appearance.Options.UseForeColor = True
        Me.TxtCompania.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtCompania.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCompania.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtCompania.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtCompania.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCompania.Size = New System.Drawing.Size(82, 20)
        Me.TxtCompania.TabIndex = 30
        Me.TxtCompania.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.TxtCompania, "Selecciona la Compañia de Trabajo")
        '
        'txtClave
        '
        Me.txtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtClave.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtClave.EnterMoveNextControl = True
        Me.txtClave.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtClave.Location = New System.Drawing.Point(146, 265)
        Me.txtClave.Name = "txtClave"
        Me.txtClave.P_Defecto = CType(0, Byte)
        Me.txtClave.P_Edicion = 1
        Me.txtClave.P_HgiNavegar = Nothing
        Me.txtClave.P_Muestra = True
        Me.txtClave.P_Tabla = ""
        Me.txtClave.Properties.Appearance.BackColor = System.Drawing.SystemColors.Window
        Me.txtClave.Properties.Appearance.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtClave.Properties.Appearance.Options.UseBackColor = True
        Me.txtClave.Properties.Appearance.Options.UseForeColor = True
        Me.txtClave.Properties.Appearance.Options.UseTextOptions = True
        Me.txtClave.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClave.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtClave.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtClave.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtClave.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtClave.Size = New System.Drawing.Size(142, 20)
        Me.txtClave.TabIndex = 33
        Me.txtClave.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.ToolTip1.SetToolTip(Me.txtClave, "Clave de la compañía")
        '
        'FrmInicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(534, 404)
        Me.Controls.Add(Me.BtnNuevaC)
        Me.Controls.Add(Me.Cboconsulta)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.BtnIngresar)
        Me.Controls.Add(Me.CboCompania)
        Me.Controls.Add(Me._lblLabels_1)
        Me.Controls.Add(Me.TxtCompania)
        Me.Controls.Add(Me.txtClave)
        Me.Controls.Add(Me.LblCompania)
        Me.Controls.Add(Me.PictureBox1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(140, 152)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(550, 443)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(550, 443)
        Me.Name = "FrmInicio"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Registro y Edición de Compañías"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtCompania.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents Timer1 As System.Windows.Forms.Timer
    Friend WithEvents DefaultLookAndFeel1 As DevExpress.LookAndFeel.DefaultLookAndFeel
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnNuevaC As DevExpress.XtraEditors.SimpleButton
    Public WithEvents Cboconsulta As System.Windows.Forms.ComboBox
    Public WithEvents CmdCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnIngresar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents CboCompania As System.Windows.Forms.ComboBox
    Public WithEvents _lblLabels_1 As System.Windows.Forms.Label
    Public WithEvents TxtCompania As FworkHgi.HgiText
    Public WithEvents txtClave As FworkHgi.HgiText
    Public WithEvents LblCompania As System.Windows.Forms.Label
#End Region

End Class