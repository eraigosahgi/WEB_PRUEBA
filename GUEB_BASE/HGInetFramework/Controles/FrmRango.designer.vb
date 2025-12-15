<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRango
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
        Me.CmdCancelar = New FworkHgi.HgiBoton()
        Me.CmdAceptar = New FworkHgi.HgiBoton()
        Me.TblTablaF = New FworkHgi.HgiComboTabla()
        Me.TblTablaI = New FworkHgi.HgiComboTabla()
        Me.SuspendLayout()
        '
        'CmdCancelar
        '
        Me.CmdCancelar.DeshabilitaM = True
        Me.CmdCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.CmdCancelar.Location = New System.Drawing.Point(198, 75)
        Me.CmdCancelar.Name = "CmdCancelar"
        Me.CmdCancelar.Oculta = False
        Me.CmdCancelar.P_Edicion = -1
        Me.CmdCancelar.Size = New System.Drawing.Size(62, 29)
        Me.CmdCancelar.TabIndex = 3
        Me.CmdCancelar.Text = "Cancelar"
        '
        'CmdAceptar
        '
        Me.CmdAceptar.DeshabilitaM = True
        Me.CmdAceptar.Location = New System.Drawing.Point(81, 75)
        Me.CmdAceptar.Name = "CmdAceptar"
        Me.CmdAceptar.Oculta = False
        Me.CmdAceptar.P_Edicion = -1
        Me.CmdAceptar.Size = New System.Drawing.Size(62, 29)
        Me.CmdAceptar.TabIndex = 2
        Me.CmdAceptar.Text = "Aceptar"
        '
        'TblTablaF
        '
        Me.TblTablaF._EsConsulta = False
        Me.TblTablaF._EsGrid = False
        Me.TblTablaF._EsPersonaliza = False
        Me.TblTablaF._EsTactil = False
        Me.TblTablaF.BackColor = System.Drawing.Color.Transparent
        Me.TblTablaF.CampoClave1 = Nothing
        Me.TblTablaF.CampoDes = Nothing
        Me.TblTablaF.Location = New System.Drawing.Point(12, 27)
        Me.TblTablaF.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTablaF.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTablaF.Name = "TblTablaF"
        Me.TblTablaF.P_Edicion = -1
        Me.TblTablaF.P_STT = Nothing
        Me.TblTablaF.P_Tooltip = Nothing
        Me.TblTablaF.PReadOnly = False
        Me.TblTablaF.Size = New System.Drawing.Size(401, 20)
        Me.TblTablaF.TabIndex = 1
        Me.TblTablaF.Tabla = Nothing
        Me.TblTablaF.titulo = "Final"
        '
        'TblTablaI
        '
        Me.TblTablaI._EsConsulta = False
        Me.TblTablaI._EsGrid = False
        Me.TblTablaI._EsPersonaliza = False
        Me.TblTablaI._EsTactil = False
        Me.TblTablaI.BackColor = System.Drawing.Color.Transparent
        Me.TblTablaI.CampoClave1 = Nothing
        Me.TblTablaI.CampoDes = Nothing
        Me.TblTablaI.Location = New System.Drawing.Point(12, 5)
        Me.TblTablaI.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTablaI.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTablaI.Name = "TblTablaI"
        Me.TblTablaI.P_Edicion = -1
        Me.TblTablaI.P_STT = Nothing
        Me.TblTablaI.P_Tooltip = Nothing
        Me.TblTablaI.PReadOnly = False
        Me.TblTablaI.Size = New System.Drawing.Size(401, 20)
        Me.TblTablaI.TabIndex = 0
        Me.TblTablaI.Tabla = Nothing
        Me.TblTablaI.titulo = "Inicial"
        '
        'FrmRango
        '
        Me.AcceptButton = Me.CmdAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.CmdCancelar
        Me.ClientSize = New System.Drawing.Size(458, 120)
        Me.Controls.Add(Me.CmdCancelar)
        Me.Controls.Add(Me.CmdAceptar)
        Me.Controls.Add(Me.TblTablaF)
        Me.Controls.Add(Me.TblTablaI)
        Me.Name = "FrmRango"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Seleccionar Datos"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents TblTablaI As FworkHgi.HgiComboTabla
    Friend WithEvents TblTablaF As FworkHgi.HgiComboTabla
    Friend WithEvents CmdAceptar As FworkHgi.HgiBoton
    Friend WithEvents CmdCancelar As FworkHgi.HgiBoton
End Class
