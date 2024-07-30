<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiArchivo
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.LblArchivo = New FworkHgi.HgiLabel()
        Me.TxtArchivo = New FworkHgi.HgiText()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.BtnArchivo = New FworkHgi.HgiBoton()
        CType(Me.TxtArchivo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'LblArchivo
        '
        Me.LblArchivo.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblArchivo.Appearance.Options.UseFont = True
        Me.LblArchivo.Location = New System.Drawing.Point(3, 0)
        Me.LblArchivo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblArchivo.Name = "LblArchivo"
        Me.LblArchivo.P_Defecto = CType(0, Byte)
        Me.LblArchivo.P_Edicion = -1
        Me.LblArchivo.Size = New System.Drawing.Size(36, 20)
        Me.LblArchivo.TabIndex = 38
        Me.LblArchivo.Text = "Archivo"
        Me.LblArchivo.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtArchivo
        '
        Me.TxtArchivo.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtArchivo.EnterMoveNextControl = True
        Me.TxtArchivo.Location = New System.Drawing.Point(73, 0)
        Me.TxtArchivo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtArchivo.Name = "TxtArchivo"
        Me.TxtArchivo.P_Defecto = CType(1, Byte)
        Me.TxtArchivo.P_Edicion = -1
        Me.TxtArchivo.P_HgiNavegar = Nothing
        Me.TxtArchivo.P_Muestra = True
        Me.TxtArchivo.P_Tabla = ""
        Me.TxtArchivo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtArchivo.Properties.Appearance.Options.UseFont = True
        Me.TxtArchivo.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtArchivo.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtArchivo.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtArchivo.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtArchivo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtArchivo.Size = New System.Drawing.Size(184, 20)
        Me.TxtArchivo.TabIndex = 36
        Me.TxtArchivo.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'BtnArchivo
        '
        Me.BtnArchivo.DeshabilitaM = True
        Me.BtnArchivo.Location = New System.Drawing.Point(271, 0)
        Me.BtnArchivo.Name = "BtnArchivo"
        Me.BtnArchivo.Oculta = False
        Me.BtnArchivo.P_Edicion = -1
        Me.BtnArchivo.Size = New System.Drawing.Size(24, 18)
        Me.BtnArchivo.TabIndex = 39
        Me.BtnArchivo.Text = "..."
        '
        'HgiArchivo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.Controls.Add(Me.BtnArchivo)
        Me.Controls.Add(Me.LblArchivo)
        Me.Controls.Add(Me.TxtArchivo)
        Me.Name = "HgiArchivo"
        Me.Size = New System.Drawing.Size(297, 21)
        CType(Me.TxtArchivo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
    Public WithEvents LblArchivo As FworkHgi.HgiLabel
    Public WithEvents TxtArchivo As FworkHgi.HgiText
    Friend WithEvents BtnArchivo As FworkHgi.HgiBoton
    Friend WithEvents SaveFileDialog1 As System.Windows.Forms.SaveFileDialog
    Friend WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog

End Class
