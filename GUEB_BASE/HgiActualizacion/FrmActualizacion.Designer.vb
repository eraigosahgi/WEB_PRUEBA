<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmActualizacion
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
		Me.components = New System.ComponentModel.Container()
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActualizacion))
		Me.BtnActualizar = New DevExpress.XtraEditors.SimpleButton()
		Me.BtnSalir = New DevExpress.XtraEditors.SimpleButton()
		Me.PictureBox1 = New System.Windows.Forms.PictureBox()
		Me.Label1 = New System.Windows.Forms.Label()
		Me.Label2 = New System.Windows.Forms.Label()
		Me.TmrActualizacion = New System.Windows.Forms.Timer(Me.components)
		CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).BeginInit
		Me.SuspendLayout
		'
		'BtnActualizar
		'
		Me.BtnActualizar.Location = New System.Drawing.Point(362, 266)
		Me.BtnActualizar.Name = "BtnActualizar"
		Me.BtnActualizar.Size = New System.Drawing.Size(88, 39)
		Me.BtnActualizar.TabIndex = 3
		Me.BtnActualizar.Text = "Actualizar"
		Me.BtnActualizar.Visible = false
		'
		'BtnSalir
		'
		Me.BtnSalir.Location = New System.Drawing.Point(456, 266)
		Me.BtnSalir.LookAndFeel.SkinName = "Black"
		Me.BtnSalir.LookAndFeel.UseDefaultLookAndFeel = false
		Me.BtnSalir.Name = "BtnSalir"
		Me.BtnSalir.Size = New System.Drawing.Size(88, 39)
		Me.BtnSalir.TabIndex = 4
		Me.BtnSalir.Text = "Salir"
		Me.BtnSalir.Visible = false
		'
		'PictureBox1
		'
		Me.PictureBox1.Image = Global.HgiActualizacion.My.Resources.Resources.Direccion1
		Me.PictureBox1.Location = New System.Drawing.Point(0, 305)
		Me.PictureBox1.Name = "PictureBox1"
		Me.PictureBox1.Size = New System.Drawing.Size(544, 64)
		Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.PictureBox1.TabIndex = 29
		Me.PictureBox1.TabStop = false
		'
		'Label1
		'
		Me.Label1.AutoSize = true
		Me.Label1.BackColor = System.Drawing.Color.Transparent
		Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label1.ForeColor = System.Drawing.Color.Gray
		Me.Label1.Location = New System.Drawing.Point(122, 188)
		Me.Label1.Name = "Label1"
		Me.Label1.Size = New System.Drawing.Size(310, 32)
		Me.Label1.TabIndex = 30
		Me.Label1.Text = "Se encontró una actualización para el sistema."&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"Se procederá a realizarla"
		Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'Label2
		'
		Me.Label2.AutoSize = true
		Me.Label2.BackColor = System.Drawing.Color.Transparent
		Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
		Me.Label2.ForeColor = System.Drawing.Color.Blue
		Me.Label2.Location = New System.Drawing.Point(77, 230)
		Me.Label2.Name = "Label2"
		Me.Label2.Size = New System.Drawing.Size(457, 32)
		Me.Label2.TabIndex = 31
		Me.Label2.Text = "Se cerrarán todas las instancias existentes de la aplicación; verifique"&Global.Microsoft.VisualBasic.ChrW(13)&Global.Microsoft.VisualBasic.ChrW(10)&"que no e"& _ 
    "stén abiertas para evitar pérdida de información."
		Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'TmrActualizacion
		'
		Me.TmrActualizacion.Enabled = true
		Me.TmrActualizacion.Interval = 90000
		'
		'FrmActualizacion
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackgroundImageLayoutStore = System.Windows.Forms.ImageLayout.Stretch
		Me.BackgroundImageStore = CType(resources.GetObject("$this.BackgroundImageStore"),System.Drawing.Image)
		Me.ClientSize = New System.Drawing.Size(542, 365)
		Me.Controls.Add(Me.Label2)
		Me.Controls.Add(Me.Label1)
		Me.Controls.Add(Me.PictureBox1)
		Me.Controls.Add(Me.BtnSalir)
		Me.Controls.Add(Me.BtnActualizar)
		Me.DoubleBuffered = true
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.Icon = CType(resources.GetObject("$this.Icon"),System.Drawing.Icon)
		Me.LookAndFeel.SkinName = "Black"
		Me.LookAndFeel.UseDefaultLookAndFeel = false
		Me.MaximizeBox = false
		Me.MinimizeBox = false
		Me.Name = "FrmActualizacion"
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
		Me.Text = "Actualización Hgi"
		CType(Me.PictureBox1,System.ComponentModel.ISupportInitialize).EndInit
		Me.ResumeLayout(false)
		Me.PerformLayout

End Sub
    Friend WithEvents BtnActualizar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnSalir As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
	Friend WithEvents Label1 As Label
	Friend WithEvents Label2 As Label
	Friend WithEvents TmrActualizacion As Timer
End Class
