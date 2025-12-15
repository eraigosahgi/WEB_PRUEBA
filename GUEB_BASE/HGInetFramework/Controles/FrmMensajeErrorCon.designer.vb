<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMensajeErrorCon
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMensajeErrorCon))
        Me.LblServidor = New FworkHgi.HgiLabel
        Me.PicDireccion = New System.Windows.Forms.PictureBox
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblServidor
        '
        Me.LblServidor.AutoSize = True
        Me.LblServidor.Location = New System.Drawing.Point(68, 219)
        Me.LblServidor.Name = "LblServidor"
        Me.LblServidor.P_Defecto = CType(0, Byte)
        Me.LblServidor.Size = New System.Drawing.Size(49, 13)
        Me.LblServidor.TabIndex = 0
        Me.LblServidor.Text = "Servidor:"
        '
        'PicDireccion
        '
        Me.PicDireccion.Image = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.InitialImage = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.Location = New System.Drawing.Point(-2, 272)
        Me.PicDireccion.Name = "PicDireccion"
        Me.PicDireccion.Size = New System.Drawing.Size(504, 56)
        Me.PicDireccion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicDireccion.TabIndex = 7
        Me.PicDireccion.TabStop = False
        '
        'FrmMensajeErrorCon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIError_conexion
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(501, 330)
        Me.Controls.Add(Me.PicDireccion)
        Me.Controls.Add(Me.LblServidor)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMensajeErrorCon"
        Me.Text = "Hgi Error de Conexión"
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LblServidor As FworkHgi.HgiLabel
    Friend WithEvents PicDireccion As System.Windows.Forms.PictureBox
End Class
