<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmBuscarActualizacion
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmBuscarActualizacion))
        Me.LblMensaje = New System.Windows.Forms.Label()
        Me.BtnDescargarAct = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnBuscarAct = New DevExpress.XtraEditors.SimpleButton()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.PicDireccion = New System.Windows.Forms.PictureBox()
        Me.LblTituloMsj = New System.Windows.Forms.Label()
        Me.ChkActualizacionAuto = New FworkHgi.HgiCheck()
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkActualizacionAuto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblMensaje
        '
        Me.LblMensaje.BackColor = System.Drawing.Color.Transparent
        Me.LblMensaje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.LblMensaje.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMensaje.ForeColor = System.Drawing.Color.Black
        Me.LblMensaje.Location = New System.Drawing.Point(12, 182)
        Me.LblMensaje.Name = "LblMensaje"
        Me.LblMensaje.Size = New System.Drawing.Size(482, 76)
        Me.LblMensaje.TabIndex = 140
        Me.LblMensaje.Text = "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'BtnDescargarAct
        '
        Me.BtnDescargarAct.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnDescargarAct.Enabled = False
        Me.BtnDescargarAct.ImageOptions.Image = CType(resources.GetObject("BtnDescargarAct.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnDescargarAct.Location = New System.Drawing.Point(268, 99)
        Me.BtnDescargarAct.Name = "BtnDescargarAct"
        Me.BtnDescargarAct.Size = New System.Drawing.Size(103, 35)
        Me.BtnDescargarAct.TabIndex = 139
        Me.BtnDescargarAct.Text = "Descargar"
        '
        'BtnBuscarAct
        '
        Me.BtnBuscarAct.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnBuscarAct.ImageOptions.Image = CType(resources.GetObject("BtnBuscarAct.ImageOptions.Image"), System.Drawing.Image)
        Me.BtnBuscarAct.Location = New System.Drawing.Point(116, 99)
        Me.BtnBuscarAct.Name = "BtnBuscarAct"
        Me.BtnBuscarAct.Size = New System.Drawing.Size(103, 35)
        Me.BtnBuscarAct.TabIndex = 138
        Me.BtnBuscarAct.Text = "Buscar"
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Image = Global.FworkHgi.My.Resources.Resources.Hgi_Erp_Logo_70x70
        Me.Label3.Location = New System.Drawing.Point(77, 5)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 53)
        Me.Label3.TabIndex = 136
        '
        'PicDireccion
        '
        Me.PicDireccion.Image = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.InitialImage = Global.FworkHgi.My.Resources.Resources.BarraHgi
        Me.PicDireccion.Location = New System.Drawing.Point(0, 268)
        Me.PicDireccion.Name = "PicDireccion"
        Me.PicDireccion.Size = New System.Drawing.Size(508, 62)
        Me.PicDireccion.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicDireccion.TabIndex = 135
        Me.PicDireccion.TabStop = False
        '
        'LblTituloMsj
        '
        Me.LblTituloMsj.BackColor = System.Drawing.Color.Transparent
        Me.LblTituloMsj.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloMsj.ForeColor = System.Drawing.Color.Black
        Me.LblTituloMsj.Location = New System.Drawing.Point(-7, 0)
        Me.LblTituloMsj.Name = "LblTituloMsj"
        Me.LblTituloMsj.Size = New System.Drawing.Size(522, 66)
        Me.LblTituloMsj.TabIndex = 137
        Me.LblTituloMsj.Text = "Buscar Actualización." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        Me.LblTituloMsj.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        '
        'ChkActualizacionAuto
        '
        Me.ChkActualizacionAuto.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ChkActualizacionAuto.DeshabilitaM = True
        Me.ChkActualizacionAuto.Location = New System.Drawing.Point(116, 145)
        Me.ChkActualizacionAuto.Name = "ChkActualizacionAuto"
        Me.ChkActualizacionAuto.P_Edicion = -1
        Me.ChkActualizacionAuto.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.ChkActualizacionAuto.Properties.Appearance.Options.UseBackColor = True
        Me.ChkActualizacionAuto.Properties.AutoHeight = False
        Me.ChkActualizacionAuto.Properties.AutoWidth = True
        Me.ChkActualizacionAuto.Properties.Caption = "Actualización automatica"
        Me.ChkActualizacionAuto.Size = New System.Drawing.Size(140, 15)
        Me.ChkActualizacionAuto.TabIndex = 141
        '
        'FrmBuscarActualizacion
        '
        Me.Appearance.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(506, 329)
        Me.Controls.Add(Me.ChkActualizacionAuto)
        Me.Controls.Add(Me.LblMensaje)
        Me.Controls.Add(Me.BtnDescargarAct)
        Me.Controls.Add(Me.BtnBuscarAct)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PicDireccion)
        Me.Controls.Add(Me.LblTituloMsj)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmBuscarActualizacion"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "Buscar Actualización"
        CType(Me.PicDireccion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkActualizacionAuto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ChkActualizacionAuto As HgiCheck
    Friend WithEvents LblMensaje As Label
    Friend WithEvents BtnDescargarAct As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnBuscarAct As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents Label3 As Label
    Friend WithEvents PicDireccion As PictureBox
    Friend WithEvents LblTituloMsj As Label
End Class
