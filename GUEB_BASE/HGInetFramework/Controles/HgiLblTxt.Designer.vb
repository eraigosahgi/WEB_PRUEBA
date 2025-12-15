<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class HgiLblTxt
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
        Me.Lbl = New System.Windows.Forms.Label()
        Me.Txt = New FworkHgi.HgiText()
        CType(Me.Txt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Lbl
        '
        Me.Lbl.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Lbl.BackColor = System.Drawing.Color.Transparent
        Me.Lbl.Location = New System.Drawing.Point(0, -3)
        Me.Lbl.Name = "Lbl"
        Me.Lbl.Size = New System.Drawing.Size(70, 19)
        Me.Lbl.TabIndex = 3
        Me.Lbl.Text = "Nombre"
        Me.Lbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Txt
        '
        Me.Txt.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Txt.EnterMoveNextControl = True
        Me.Txt.Location = New System.Drawing.Point(72, 0)
        Me.Txt.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Txt.Name = "Txt"
        Me.Txt.P_Defecto = CType(0, Byte)
        Me.Txt.P_Edicion = 1
        Me.Txt.P_HgiNavegar = Nothing
        Me.Txt.P_Muestra = True
        Me.Txt.P_Tabla = ""
        Me.Txt.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Txt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Txt.Properties.Appearance.Options.UseBackColor = True
        Me.Txt.Properties.Appearance.Options.UseFont = True
        Me.Txt.Properties.Appearance.Options.UseForeColor = True
        Me.Txt.Properties.Appearance.Options.UseTextOptions = True
        Me.Txt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Txt.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Txt.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Txt.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Txt.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
        Me.Txt.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.Txt.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Txt.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Txt.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Txt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Txt.Size = New System.Drawing.Size(43, 18)
        Me.Txt.TabIndex = 4
        Me.Txt.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLblTxt
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Transparent
        Me.Controls.Add(Me.Txt)
        Me.Controls.Add(Me.Lbl)
        Me.Name = "HgiLblTxt"
        Me.Size = New System.Drawing.Size(133, 20)
        CType(Me.Txt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents Lbl As System.Windows.Forms.Label
    Public WithEvents Txt As FworkHgi.HgiText

End Class
