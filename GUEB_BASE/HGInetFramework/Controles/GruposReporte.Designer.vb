<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class GruposReporte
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
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.Nivel1 = New FworkHgi.NivelReporte()
        Me.Nivel5 = New FworkHgi.NivelReporte()
        Me.Nivel3 = New FworkHgi.NivelReporte()
        Me.Nivel6 = New FworkHgi.NivelReporte()
        Me.Nivel2 = New FworkHgi.NivelReporte()
        Me.Nivel7 = New FworkHgi.NivelReporte()
        Me.Nivel4 = New FworkHgi.NivelReporte()
        Me.CmdBaja = New FworkHgi.HgiBoton()
        Me.CmdSube = New FworkHgi.HgiBoton()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.Nivel1)
        Me.GroupControl2.Controls.Add(Me.Nivel5)
        Me.GroupControl2.Controls.Add(Me.Nivel3)
        Me.GroupControl2.Controls.Add(Me.Nivel6)
        Me.GroupControl2.Controls.Add(Me.Nivel2)
        Me.GroupControl2.Controls.Add(Me.Nivel7)
        Me.GroupControl2.Controls.Add(Me.Nivel4)
        Me.GroupControl2.Location = New System.Drawing.Point(3, -2)
        Me.GroupControl2.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.GroupControl2.LookAndFeel.UseDefaultLookAndFeel = False
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.ShowCaption = False
        Me.GroupControl2.Size = New System.Drawing.Size(637, 150)
        Me.GroupControl2.TabIndex = 10
        Me.GroupControl2.Text = "GroupControl2"
        '
        'Nivel1
        '
        Me.Nivel1.BackColor = System.Drawing.Color.Transparent
        Me.Nivel1.Location = New System.Drawing.Point(7, 2)
        Me.Nivel1.Name = "Nivel1"
        Me.Nivel1.Size = New System.Drawing.Size(626, 20)
        Me.Nivel1.TabIndex = 0
        '
        'Nivel5
        '
        Me.Nivel5.BackColor = System.Drawing.Color.Transparent
        Me.Nivel5.Location = New System.Drawing.Point(7, 86)
        Me.Nivel5.Name = "Nivel5"
        Me.Nivel5.Size = New System.Drawing.Size(626, 20)
        Me.Nivel5.TabIndex = 4
        '
        'Nivel3
        '
        Me.Nivel3.BackColor = System.Drawing.Color.Transparent
        Me.Nivel3.Location = New System.Drawing.Point(7, 44)
        Me.Nivel3.Name = "Nivel3"
        Me.Nivel3.Size = New System.Drawing.Size(626, 20)
        Me.Nivel3.TabIndex = 2
        '
        'Nivel6
        '
        Me.Nivel6.BackColor = System.Drawing.Color.Transparent
        Me.Nivel6.Location = New System.Drawing.Point(7, 107)
        Me.Nivel6.Name = "Nivel6"
        Me.Nivel6.Size = New System.Drawing.Size(626, 20)
        Me.Nivel6.TabIndex = 5
        '
        'Nivel2
        '
        Me.Nivel2.BackColor = System.Drawing.Color.Transparent
        Me.Nivel2.Location = New System.Drawing.Point(7, 23)
        Me.Nivel2.Name = "Nivel2"
        Me.Nivel2.Size = New System.Drawing.Size(626, 20)
        Me.Nivel2.TabIndex = 1
        '
        'Nivel7
        '
        Me.Nivel7.BackColor = System.Drawing.Color.Transparent
        Me.Nivel7.Location = New System.Drawing.Point(7, 128)
        Me.Nivel7.Name = "Nivel7"
        Me.Nivel7.Size = New System.Drawing.Size(626, 20)
        Me.Nivel7.TabIndex = 6
        '
        'Nivel4
        '
        Me.Nivel4.BackColor = System.Drawing.Color.Transparent
        Me.Nivel4.Location = New System.Drawing.Point(7, 65)
        Me.Nivel4.Name = "Nivel4"
        Me.Nivel4.Size = New System.Drawing.Size(626, 20)
        Me.Nivel4.TabIndex = 3
        '
        'CmdBaja
        '
        Me.CmdBaja.DeshabilitaM = True
        Me.CmdBaja.ImageOptions.Image = Global.FworkHgi.My.Resources.Resources.down_16
        Me.CmdBaja.Location = New System.Drawing.Point(649, 73)
        Me.CmdBaja.Name = "CmdBaja"
        Me.CmdBaja.Oculta = False
        Me.CmdBaja.P_Edicion = -1
        Me.CmdBaja.Size = New System.Drawing.Size(25, 27)
        Me.CmdBaja.TabIndex = 8
        Me.CmdBaja.TabStop = False
        '
        'CmdSube
        '
        Me.CmdSube.DeshabilitaM = True
        Me.CmdSube.ImageOptions.Image = Global.FworkHgi.My.Resources.Resources.up_16
        Me.CmdSube.Location = New System.Drawing.Point(649, 40)
        Me.CmdSube.Name = "CmdSube"
        Me.CmdSube.Oculta = False
        Me.CmdSube.P_Edicion = -1
        Me.CmdSube.Size = New System.Drawing.Size(25, 27)
        Me.CmdSube.TabIndex = 7
        Me.CmdSube.TabStop = False
        '
        'GruposReporte
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.AutoScroll = True
        Me.Controls.Add(Me.CmdBaja)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.CmdSube)
        Me.Name = "GruposReporte"
        Me.Size = New System.Drawing.Size(688, 155)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.ResumeLayout(false)

End Sub
    Public WithEvents Nivel1 As FworkHgi.NivelReporte
    Public WithEvents Nivel2 As FworkHgi.NivelReporte
    Public WithEvents Nivel3 As FworkHgi.NivelReporte
    Public WithEvents Nivel4 As FworkHgi.NivelReporte
    Public WithEvents Nivel5 As FworkHgi.NivelReporte
    Public WithEvents Nivel6 As FworkHgi.NivelReporte
    Public WithEvents Nivel7 As FworkHgi.NivelReporte
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents CmdSube As FworkHgi.HgiBoton
    Friend WithEvents CmdBaja As FworkHgi.HgiBoton

End Class
