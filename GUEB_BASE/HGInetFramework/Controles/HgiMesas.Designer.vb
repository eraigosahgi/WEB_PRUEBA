<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class HgiMesas
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.PicFoto = New DevExpress.XtraEditors.PictureEdit()
        Me.LblNombre = New System.Windows.Forms.Label()
        Me.LblMarca = New System.Windows.Forms.Label()
        CType(Me.PicFoto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PicFoto
        '
        Me.PicFoto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicFoto.ImeMode = System.Windows.Forms.ImeMode.NoControl
        Me.PicFoto.Location = New System.Drawing.Point(1, 25)
        Me.PicFoto.Name = "PicFoto"
        Me.PicFoto.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.PicFoto.Properties.Appearance.Options.UseBackColor = True
        Me.PicFoto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PicFoto.Properties.ShowMenu = False
        Me.PicFoto.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.PicFoto.Size = New System.Drawing.Size(200, 102)
        Me.PicFoto.TabIndex = 108
        Me.PicFoto.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        '
        'LblNombre
        '
        Me.LblNombre.AutoSize = True
        Me.LblNombre.Location = New System.Drawing.Point(0, 7)
        Me.LblNombre.Name = "LblNombre"
        Me.LblNombre.Size = New System.Drawing.Size(39, 13)
        Me.LblNombre.TabIndex = 109
        Me.LblNombre.Text = "Label1"
        '
        'LblMarca
        '
        Me.LblMarca.AutoSize = True
        Me.LblMarca.BackColor = System.Drawing.SystemColors.Control
        Me.LblMarca.Location = New System.Drawing.Point(3, 62)
        Me.LblMarca.Name = "LblMarca"
        Me.LblMarca.Size = New System.Drawing.Size(31, 13)
        Me.LblMarca.TabIndex = 110
        Me.LblMarca.Text = "nada"
        '
        'HgiMesas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.LblMarca)
        Me.Controls.Add(Me.LblNombre)
        Me.Controls.Add(Me.PicFoto)
        Me.Name = "HgiMesas"
        Me.Size = New System.Drawing.Size(203, 158)
        CType(Me.PicFoto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents PicFoto As DevExpress.XtraEditors.PictureEdit
    Friend WithEvents LblNombre As Label
    Public WithEvents LblMarca As Label
End Class
