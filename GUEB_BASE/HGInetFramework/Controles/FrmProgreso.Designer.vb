<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProgreso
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
        Me.LblTitulo1 = New System.Windows.Forms.Label()
        Me.Barra = New System.Windows.Forms.ProgressBar()
        Me.TimTiempo = New System.Windows.Forms.Timer(Me.components)
        Me.LblTiempo = New DevExpress.XtraEditors.LabelControl()
        Me.LblTitulo2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'LblTitulo1
        '
        Me.LblTitulo1.BackColor = System.Drawing.Color.Transparent
        Me.LblTitulo1.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo1.ForeColor = System.Drawing.SystemColors.InfoText
        Me.LblTitulo1.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo1.Name = "LblTitulo1"
        Me.LblTitulo1.Size = New System.Drawing.Size(310, 32)
        Me.LblTitulo1.TabIndex = 0
        Me.LblTitulo1.Text = "... Generando Informe ..."
        Me.LblTitulo1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Barra
        '
        Me.Barra.BackColor = System.Drawing.Color.LimeGreen
        Me.Barra.Cursor = System.Windows.Forms.Cursors.AppStarting
        Me.Barra.Location = New System.Drawing.Point(27, 56)
        Me.Barra.Name = "Barra"
        Me.Barra.Size = New System.Drawing.Size(258, 23)
        Me.Barra.Style = System.Windows.Forms.ProgressBarStyle.Marquee
        Me.Barra.TabIndex = 1
        '
        'TimTiempo
        '
        Me.TimTiempo.Interval = 1000
        '
        'LblTiempo
        '
        Me.LblTiempo.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LblTiempo.Appearance.Font = New System.Drawing.Font("Tahoma", 7.0!)
        Me.LblTiempo.Appearance.ForeColor = System.Drawing.Color.White
        Me.LblTiempo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.LblTiempo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTiempo.Location = New System.Drawing.Point(214, 80)
        Me.LblTiempo.Name = "LblTiempo"
        Me.LblTiempo.Size = New System.Drawing.Size(69, 15)
        Me.LblTiempo.TabIndex = 2
        Me.LblTiempo.Text = "Tiempo"
        Me.LblTiempo.Visible = False
        '
        'LblTitulo2
        '
        Me.LblTitulo2.BackColor = System.Drawing.Color.Transparent
        Me.LblTitulo2.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo2.ForeColor = System.Drawing.SystemColors.InfoText
        Me.LblTitulo2.Location = New System.Drawing.Point(0, 32)
        Me.LblTitulo2.Name = "LblTitulo2"
        Me.LblTitulo2.Size = New System.Drawing.Size(310, 19)
        Me.LblTitulo2.TabIndex = 3
        Me.LblTitulo2.Text = "... Generando Informe ..."
        Me.LblTitulo2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmProgreso
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.FworkHgi.My.Resources.Resources.untitled
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(310, 111)
        Me.ControlBox = False
        Me.Controls.Add(Me.LblTitulo2)
        Me.Controls.Add(Me.LblTiempo)
        Me.Controls.Add(Me.Barra)
        Me.Controls.Add(Me.LblTitulo1)
        Me.Cursor = System.Windows.Forms.Cursors.AppStarting
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(316, 117)
        Me.MinimizeBox = False
        Me.Name = "FrmProgreso"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents LblTitulo1 As System.Windows.Forms.Label
    Public WithEvents TimTiempo As System.Windows.Forms.Timer
    Public WithEvents LblTiempo As DevExpress.XtraEditors.LabelControl
    Public WithEvents Barra As System.Windows.Forms.ProgressBar
    Friend WithEvents LblTitulo2 As System.Windows.Forms.Label
End Class
