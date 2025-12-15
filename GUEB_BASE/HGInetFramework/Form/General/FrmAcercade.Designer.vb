<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmAcercade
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
        Me.LblVersion = New System.Windows.Forms.Label()
        Me.LblNombre = New System.Windows.Forms.Label()
        Me.PicDireccion = New System.Windows.Forms.PictureBox()
        Me.LblConectado = New System.Windows.Forms.Label()
        Me.LblVersionSql = New System.Windows.Forms.Label()
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblVersion
        '
        Me.LblVersion.BackColor = System.Drawing.Color.Transparent
        Me.LblVersion.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblVersion.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblVersion.Location = New System.Drawing.Point(12, 202)
        Me.LblVersion.Name = "LblVersion"
        Me.LblVersion.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblVersion.Size = New System.Drawing.Size(525, 20)
        Me.LblVersion.TabIndex = 18
        Me.LblVersion.Text = "Version "
        Me.LblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblNombre
        '
        Me.LblNombre.BackColor = System.Drawing.Color.Transparent
        Me.LblNombre.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblNombre.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblNombre.Location = New System.Drawing.Point(12, 176)
        Me.LblNombre.Name = "LblNombre"
        Me.LblNombre.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblNombre.Size = New System.Drawing.Size(515, 20)
        Me.LblNombre.TabIndex = 21
        Me.LblNombre.Text = "Aplicativo"
        Me.LblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PicDireccion
        '
        Me.PicDireccion.Image = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.InitialImage = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.Location = New System.Drawing.Point(0, 338)
        Me.PicDireccion.Name = "PicDireccion"
        Me.PicDireccion.Size = New System.Drawing.Size(627, 62)
        Me.PicDireccion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicDireccion.TabIndex = 22
        Me.PicDireccion.TabStop = False
        '
        'LblConectado
        '
        Me.LblConectado.BackColor = System.Drawing.Color.Transparent
        Me.LblConectado.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblConectado.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblConectado.Location = New System.Drawing.Point(12, 222)
        Me.LblConectado.Name = "LblConectado"
        Me.LblConectado.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblConectado.Size = New System.Drawing.Size(525, 20)
        Me.LblConectado.TabIndex = 24
        Me.LblConectado.Text = "Conectado"
        Me.LblConectado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblVersionSql
        '
        Me.LblVersionSql.BackColor = System.Drawing.Color.Transparent
        Me.LblVersionSql.Cursor = System.Windows.Forms.Cursors.Default
        Me.LblVersionSql.ForeColor = System.Drawing.SystemColors.ControlText
        Me.LblVersionSql.Location = New System.Drawing.Point(12, 242)
        Me.LblVersionSql.Name = "LblVersionSql"
        Me.LblVersionSql.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.LblVersionSql.Size = New System.Drawing.Size(525, 20)
        Me.LblVersionSql.TabIndex = 25
        Me.LblVersionSql.Text = "Version Sql"
        Me.LblVersionSql.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FrmAcercade
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.HGIacercade
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(624, 400)
        Me.Controls.Add(Me.LblVersionSql)
        Me.Controls.Add(Me.LblConectado)
        Me.Controls.Add(Me.PicDireccion)
        Me.Controls.Add(Me.LblNombre)
        Me.Controls.Add(Me.LblVersion)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MinimizeBox = False
        Me.Name = "FrmAcercade"
        Me.Padding = New System.Windows.Forms.Padding(9)
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Acerca de"
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

End Sub
    Public WithEvents LblVersion As System.Windows.Forms.Label
    Public WithEvents LblNombre As System.Windows.Forms.Label
    Friend WithEvents PicDireccion As System.Windows.Forms.PictureBox
    Public WithEvents LblConectado As System.Windows.Forms.Label
    Public WithEvents LblVersionSql As System.Windows.Forms.Label

End Class
