<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Me.TxtCodigo = New System.Windows.Forms.TextBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.getWeightButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'TxtCodigo
        '
        Me.TxtCodigo.AcceptsReturn = True
        Me.TxtCodigo.Location = New System.Drawing.Point(94, 76)
        Me.TxtCodigo.Multiline = True
        Me.TxtCodigo.Name = "TxtCodigo"
        Me.TxtCodigo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtCodigo.Size = New System.Drawing.Size(160, 173)
        Me.TxtCodigo.TabIndex = 16
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(31, 104)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(57, 20)
        Me.Button2.TabIndex = 15
        Me.Button2.Text = "Close"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(31, 75)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(57, 20)
        Me.Button1.TabIndex = 14
        Me.Button1.Text = "Peso"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'getWeightButton
        '
        Me.getWeightButton.Location = New System.Drawing.Point(31, 12)
        Me.getWeightButton.Name = "getWeightButton"
        Me.getWeightButton.Size = New System.Drawing.Size(57, 20)
        Me.getWeightButton.TabIndex = 13
        Me.getWeightButton.Text = "Open"
        Me.getWeightButton.UseVisualStyleBackColor = True
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 261)
        Me.Controls.Add(Me.TxtCodigo)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.getWeightButton)
        Me.Name = "Form2"
        Me.Text = "Form2"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents TxtCodigo As System.Windows.Forms.TextBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents getWeightButton As System.Windows.Forms.Button
End Class
