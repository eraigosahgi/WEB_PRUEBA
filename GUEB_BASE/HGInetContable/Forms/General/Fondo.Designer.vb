<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fondo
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
Me.ImagenEmpresa = New System.Windows.Forms.PictureBox
CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).BeginInit()
Me.SuspendLayout()
'
'ImagenEmpresa
'
Me.ImagenEmpresa.BackColor = System.Drawing.Color.Transparent
Me.ImagenEmpresa.Location = New System.Drawing.Point(5, 5)
Me.ImagenEmpresa.Name = "ImagenEmpresa"
Me.ImagenEmpresa.Size = New System.Drawing.Size(270, 151)
Me.ImagenEmpresa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
Me.ImagenEmpresa.TabIndex = 1
Me.ImagenEmpresa.TabStop = False
'
'Fondo
'
Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.HgiNetContable.My.Resources.Resources.FondoContAvan
Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
Me.ClientSize = New System.Drawing.Size(853, 622)
Me.ControlBox = False
Me.Controls.Add(Me.ImagenEmpresa)
Me.DoubleBuffered = True
Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
Me.Name = "Fondo"
Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).EndInit()
Me.ResumeLayout(False)

End Sub
    Friend WithEvents ImagenEmpresa As System.Windows.Forms.PictureBox
End Class
