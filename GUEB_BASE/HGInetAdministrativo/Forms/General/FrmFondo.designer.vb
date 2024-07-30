<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmFondo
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
		Me.ImagenEmpresa = New System.Windows.Forms.PictureBox()
		Me.pnlMensajeActualizacion = New System.Windows.Forms.Panel()
		Me.btnCerrar = New DevExpress.XtraEditors.SimpleButton()
		Me.lblMensajeActualizacion = New System.Windows.Forms.Label()
		Me.TmrVersion = New System.Windows.Forms.Timer(Me.components)
		Me.TmrMensajeSegundos = New System.Windows.Forms.Timer(Me.components)
		CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).BeginInit()
		Me.pnlMensajeActualizacion.SuspendLayout()
		Me.SuspendLayout()
		'
		'ImagenEmpresa
		'
		Me.ImagenEmpresa.BackColor = System.Drawing.Color.Transparent
		Me.ImagenEmpresa.Location = New System.Drawing.Point(5, 5)
		Me.ImagenEmpresa.Name = "ImagenEmpresa"
		Me.ImagenEmpresa.Size = New System.Drawing.Size(270, 151)
		Me.ImagenEmpresa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
		Me.ImagenEmpresa.TabIndex = 1
		Me.ImagenEmpresa.TabStop = False
		'
		'pnlMensajeActualizacion
		'
		Me.pnlMensajeActualizacion.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.Resources.HGIActualizacionAlerta
		Me.pnlMensajeActualizacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
		Me.pnlMensajeActualizacion.Controls.Add(Me.btnCerrar)
		Me.pnlMensajeActualizacion.Controls.Add(Me.lblMensajeActualizacion)
		Me.pnlMensajeActualizacion.Location = New System.Drawing.Point(70, 197)
		Me.pnlMensajeActualizacion.Name = "pnlMensajeActualizacion"
		Me.pnlMensajeActualizacion.Size = New System.Drawing.Size(771, 394)
		Me.pnlMensajeActualizacion.TabIndex = 2
		Me.pnlMensajeActualizacion.Visible = False
		'
		'btnCerrar
		'
		Me.btnCerrar.Location = New System.Drawing.Point(354, 353)
		Me.btnCerrar.Name = "btnCerrar"
		Me.btnCerrar.Size = New System.Drawing.Size(94, 29)
		Me.btnCerrar.TabIndex = 1
		Me.btnCerrar.Text = "Cerrar"
		'
		'lblMensajeActualizacion
		'
		Me.lblMensajeActualizacion.BackColor = System.Drawing.Color.Transparent
		Me.lblMensajeActualizacion.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.6!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.lblMensajeActualizacion.ForeColor = System.Drawing.Color.Blue
		Me.lblMensajeActualizacion.Location = New System.Drawing.Point(151, 243)
		Me.lblMensajeActualizacion.Name = "lblMensajeActualizacion"
		Me.lblMensajeActualizacion.Size = New System.Drawing.Size(543, 95)
		Me.lblMensajeActualizacion.TabIndex = 0
		Me.lblMensajeActualizacion.Text = "El sistema se cerrara automaticamente ya que ha detectado una actualización impor" &
	"tante, por favor cierre todas todos los procesos..."
		Me.lblMensajeActualizacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
		'
		'TmrVersion
		'
		Me.TmrVersion.Enabled = True
		Me.TmrVersion.Interval = 10000
		'
		'TmrMensajeSegundos
		'
		Me.TmrMensajeSegundos.Interval = 1000
		'
		'FrmFondo
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.BackgroundImage = Global.HgiNetAdministrativo.My.Resources.Resources.FondoAdminAvan
		Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
		Me.ClientSize = New System.Drawing.Size(853, 622)
		Me.ControlBox = False
		Me.Controls.Add(Me.pnlMensajeActualizacion)
		Me.Controls.Add(Me.ImagenEmpresa)
		Me.DoubleBuffered = True
		Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
		Me.MaximizeBox = False
		Me.Name = "FrmFondo"
		Me.ShowIcon = False
		Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
		CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).EndInit()
		Me.pnlMensajeActualizacion.ResumeLayout(False)
		Me.ResumeLayout(False)

	End Sub
	Friend WithEvents ImagenEmpresa As System.Windows.Forms.PictureBox
	Friend WithEvents pnlMensajeActualizacion As Panel
	Friend WithEvents lblMensajeActualizacion As Label
	Friend WithEvents TmrVersion As Timer
	Friend WithEvents btnCerrar As DevExpress.XtraEditors.SimpleButton
	Friend WithEvents TmrMensajeSegundos As Timer
End Class
