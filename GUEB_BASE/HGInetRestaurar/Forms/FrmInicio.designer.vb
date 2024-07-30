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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmInicio))
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.BtnIngresar = New DevExpress.XtraEditors.SimpleButton()
        Me.txtClave = New FworkHgi.HgiText()
        Me.DefaultLookAndFeel1 = New DevExpress.LookAndFeel.DefaultLookAndFeel(Me.components)
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me._lblLabels_1 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ToolTip1
        '
        Me.ToolTip1.IsBalloon = True
        Me.ToolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info
        Me.ToolTip1.ToolTipTitle = "Hgi"
        '
        'BtnIngresar
        '
        Me.BtnIngresar.Location = New System.Drawing.Point(245, 182)
        Me.BtnIngresar.Name = "BtnIngresar"
        Me.BtnIngresar.Size = New System.Drawing.Size(68, 22)
        Me.BtnIngresar.TabIndex = 35
        Me.BtnIngresar.Text = "&Validar"
        Me.ToolTip1.SetToolTip(Me.BtnIngresar, "Valida Serial")
        '
        'txtClave
        '
        Me.txtClave.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtClave.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtClave.EnterMoveNextControl = True
        Me.txtClave.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.txtClave.Location = New System.Drawing.Point(206, 156)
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
        Me.txtClave.ToolTip = "Serial emitido por HGI SAS ,para continuar con el proceso de Restarurar."
        '
        'DefaultLookAndFeel1
        '
        Me.DefaultLookAndFeel1.LookAndFeel.SkinName = "Black"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.HgiRestaurar.My.Resources.Resources.BarraHgi
        Me.PictureBox1.Location = New System.Drawing.Point(-7, 238)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(544, 64)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 28
        Me.PictureBox1.TabStop = False
        '
        '_lblLabels_1
        '
        Me._lblLabels_1.BackColor = System.Drawing.Color.Transparent
        Me._lblLabels_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._lblLabels_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._lblLabels_1.Location = New System.Drawing.Point(141, 159)
        Me._lblLabels_1.Name = "_lblLabels_1"
        Me._lblLabels_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._lblLabels_1.Size = New System.Drawing.Size(50, 13)
        Me._lblLabels_1.TabIndex = 32
        Me._lblLabels_1.Text = "SERIAL"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(19, 101)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(520, 39)
        Me.Label1.TabIndex = 37
        Me.Label1.Text = "PARA ESTE PROCESO ES REQUERIDO CONTAR CON LA ASISTENCIA DE NUESTRA AREA DE SOPORT" &
    "E." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "POR LO CUAL ES REQUERIDO QUE SE COMUNIQUE CON NOSOTROS."
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.HgiRestaurar.My.Resources.Resources.LogoHGI
        Me.PictureBox2.Location = New System.Drawing.Point(181, 28)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(177, 61)
        Me.PictureBox2.TabIndex = 38
        Me.PictureBox2.TabStop = False
        '
        'FrmInicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(534, 301)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnIngresar)
        Me.Controls.Add(Me._lblLabels_1)
        Me.Controls.Add(Me.txtClave)
        Me.Controls.Add(Me.PictureBox1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(140, 152)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(550, 400)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(550, 200)
        Me.Name = "FrmInicio"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.Manual
        Me.Text = "Restaurar copia de seguridad"
        CType(Me.txtClave.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DefaultLookAndFeel1 As DevExpress.LookAndFeel.DefaultLookAndFeel
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents BtnIngresar As DevExpress.XtraEditors.SimpleButton
    Public WithEvents _lblLabels_1 As System.Windows.Forms.Label
    Public WithEvents txtClave As FworkHgi.HgiText
	Friend WithEvents Label1 As Label
	Friend WithEvents PictureBox2 As PictureBox
#End Region

End Class