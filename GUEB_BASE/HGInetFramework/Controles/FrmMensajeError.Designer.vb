<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmMensajeError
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmMensajeError))
        Me.BtnCopiarPortapapeles = New System.Windows.Forms.Button()
        Me.HgiMemoText1 = New FworkHgi.HgiMemoText()
        Me.Aceptar = New System.Windows.Forms.Button()
        Me.CmdFinalizar = New System.Windows.Forms.Button()
        Me.PicDireccion = New System.Windows.Forms.PictureBox()
        Me.LblValorPar1 = New FworkHgi.HgiLabel()
        CType(Me.HgiMemoText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnCopiarPortapapeles
        '
        Me.BtnCopiarPortapapeles.Location = New System.Drawing.Point(420, 3)
        Me.BtnCopiarPortapapeles.Name = "BtnCopiarPortapapeles"
        Me.BtnCopiarPortapapeles.Size = New System.Drawing.Size(77, 34)
        Me.BtnCopiarPortapapeles.TabIndex = 3
        Me.BtnCopiarPortapapeles.Text = "Copiar a Portapapeles"
        Me.BtnCopiarPortapapeles.UseVisualStyleBackColor = True
        '
        'HgiMemoText1
        '
        Me.HgiMemoText1.Location = New System.Drawing.Point(203, 83)
        Me.HgiMemoText1.Name = "HgiMemoText1"
        Me.HgiMemoText1.P_Defecto = CType(0, Byte)
        Me.HgiMemoText1.P_HgiNavegar = Nothing
        Me.HgiMemoText1.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiMemoText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiMemoText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiMemoText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiMemoText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiMemoText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiMemoText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiMemoText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiMemoText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiMemoText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiMemoText1.Properties.LinesCount = 6
        Me.HgiMemoText1.Properties.ReadOnly = True
        Me.HgiMemoText1.Size = New System.Drawing.Size(294, 171)
        Me.HgiMemoText1.TabIndex = 4
        '
        'Aceptar
        '
        Me.Aceptar.Location = New System.Drawing.Point(420, 43)
        Me.Aceptar.Name = "Aceptar"
        Me.Aceptar.Size = New System.Drawing.Size(77, 34)
        Me.Aceptar.TabIndex = 0
        Me.Aceptar.Text = "Aceptar"
        Me.Aceptar.UseVisualStyleBackColor = True
        '
        'CmdFinalizar
        '
        Me.CmdFinalizar.Location = New System.Drawing.Point(12, 220)
        Me.CmdFinalizar.Name = "CmdFinalizar"
        Me.CmdFinalizar.Size = New System.Drawing.Size(77, 34)
        Me.CmdFinalizar.TabIndex = 5
        Me.CmdFinalizar.Text = "Finalizar"
        Me.CmdFinalizar.UseVisualStyleBackColor = True
        '
        'PicDireccion
        '
        Me.PicDireccion.Image = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.InitialImage = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.Location = New System.Drawing.Point(1, 261)
        Me.PicDireccion.Name = "PicDireccion"
        Me.PicDireccion.Size = New System.Drawing.Size(504, 56)
        Me.PicDireccion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicDireccion.TabIndex = 6
        Me.PicDireccion.TabStop = False
        '
        'LblValorPar1
        '
        Me.LblValorPar1.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.LblValorPar1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblValorPar1.Appearance.ForeColor = System.Drawing.Color.Black
        Me.LblValorPar1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Me.LblValorPar1.Location = New System.Drawing.Point(7, 5)
        Me.LblValorPar1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblValorPar1.Name = "LblValorPar1"
        Me.LblValorPar1.P_Defecto = CType(0, Byte)
        Me.LblValorPar1.P_Edicion = CType(3, Byte)
        Me.LblValorPar1.Size = New System.Drawing.Size(289, 26)
        Me.LblValorPar1.TabIndex = 133
        Me.LblValorPar1.Text = "Se ha Producido un error no controlado, Favor comunicarse con el departamento de " & _
    "soporte "
        Me.LblValorPar1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'FrmMensajeError
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Window
        Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.Error_
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(501, 311)
        Me.Controls.Add(Me.LblValorPar1)
        Me.Controls.Add(Me.PicDireccion)
        Me.Controls.Add(Me.CmdFinalizar)
        Me.Controls.Add(Me.Aceptar)
        Me.Controls.Add(Me.HgiMemoText1)
        Me.Controls.Add(Me.BtnCopiarPortapapeles)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmMensajeError"
        Me.Text = "Hgi Error"
        CType(Me.HgiMemoText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HgiMemoText1 As FworkHgi.HgiMemoText
    Friend WithEvents BtnCopiarPortapapeles As System.Windows.Forms.Button
    Friend WithEvents Aceptar As System.Windows.Forms.Button
    Friend WithEvents CmdFinalizar As System.Windows.Forms.Button
    Friend WithEvents PicDireccion As System.Windows.Forms.PictureBox
    Friend WithEvents LblValorPar1 As FworkHgi.HgiLabel
End Class
