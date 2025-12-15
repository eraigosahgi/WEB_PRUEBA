<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Me.Txt1 = New System.Windows.Forms.TextBox()
        Me.ReadWeightTimer = New System.Windows.Forms.Timer(Me.components)
        Me.getWeightButton = New System.Windows.Forms.Button()
        Me.scaleScannerBackgroundWorker = New System.ComponentModel.BackgroundWorker()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Txt1
        '
        Me.Txt1.Location = New System.Drawing.Point(-2, 4)
        Me.Txt1.Multiline = True
        Me.Txt1.Name = "Txt1"
        Me.Txt1.Size = New System.Drawing.Size(202, 80)
        Me.Txt1.TabIndex = 0
        Me.Txt1.Text = "Text1"
        '
        'getWeightButton
        '
        Me.getWeightButton.Location = New System.Drawing.Point(206, 2)
        Me.getWeightButton.Name = "getWeightButton"
        Me.getWeightButton.Size = New System.Drawing.Size(82, 20)
        Me.getWeightButton.TabIndex = 2
        Me.getWeightButton.Text = "Proceso"
        Me.getWeightButton.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(45, 95)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Label1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 261)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.getWeightButton)
        Me.Controls.Add(Me.Txt1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub
    Friend WithEvents Txt1 As System.Windows.Forms.TextBox
    Friend WithEvents ReadWeightTimer As System.Windows.Forms.Timer
    Friend WithEvents getWeightButton As System.Windows.Forms.Button
    Friend WithEvents scaleScannerBackgroundWorker As System.ComponentModel.BackgroundWorker
    Friend WithEvents Label1 As System.Windows.Forms.Label

End Class
