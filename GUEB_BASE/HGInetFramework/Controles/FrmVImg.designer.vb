<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVImg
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
        Me.PicImagen = New DevExpress.XtraEditors.PictureEdit()
        CType(Me.PicImagen.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PicImagen
        '
        Me.PicImagen.AllowDrop = True
        Me.PicImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PicImagen.Location = New System.Drawing.Point(2, 1)
        Me.PicImagen.Name = "PicImagen"
        Me.PicImagen.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.HotFlat
        Me.PicImagen.Properties.PictureAlignment = System.Drawing.ContentAlignment.TopLeft
        Me.PicImagen.Properties.ShowMenu = False
        Me.PicImagen.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
        Me.PicImagen.Size = New System.Drawing.Size(923, 483)
        Me.PicImagen.TabIndex = 66
        Me.PicImagen.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.PicImagen.ToolTipTitle = "Imagen"
        '
        'FrmVImg
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(925, 482)
        Me.Controls.Add(Me.PicImagen)
        Me.Name = "FrmVImg"
        Me.Text = "Visor de Imagenes"
        CType(Me.PicImagen.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PicImagen As DevExpress.XtraEditors.PictureEdit
End Class
