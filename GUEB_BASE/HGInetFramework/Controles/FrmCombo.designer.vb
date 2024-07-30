<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCombo
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCombo))
        Me.CboCombo = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'CboCombo
        '
        Me.CboCombo.BackColor = System.Drawing.Color.WhiteSmoke
        Me.CboCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple
        Me.CboCombo.FormattingEnabled = True
        Me.CboCombo.Location = New System.Drawing.Point(3, 2)
        Me.CboCombo.Name = "CboCombo"
        Me.CboCombo.Size = New System.Drawing.Size(380, 320)
        Me.CboCombo.TabIndex = 0
        Me.CboCombo.UseWaitCursor = True
        '
        'FrmCombo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(389, 322)
        Me.Controls.Add(Me.CboCombo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCombo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar Datos Tabla"
        Me.UseWaitCursor = True
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents CboCombo As System.Windows.Forms.ComboBox
End Class
