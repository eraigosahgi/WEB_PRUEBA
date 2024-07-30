<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Fondo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Fondo))
        Me.ImagenEmpresa = New System.Windows.Forms.PictureBox
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.LlbNombreVersion = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.OpcHgiAdministrativo = New DevExpress.XtraEditors.SimpleButton
        Me.OpcHgiContable = New DevExpress.XtraEditors.SimpleButton
        Me.OpcHgiNomina = New DevExpress.XtraEditors.SimpleButton
        Me.OpcHgiPos = New DevExpress.XtraEditors.SimpleButton
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'PictureBox2
        '
        Me.PictureBox2.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.PictureBox2.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox2.Enabled = False
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(596, 462)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(245, 148)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 28.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(289, 235)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(337, 46)
        Me.Label4.TabIndex = 18
        Me.Label4.Text = "Hgi Ganadero"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'LlbNombreVersion
        '
        Me.LlbNombreVersion.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.LlbNombreVersion.BackColor = System.Drawing.Color.Transparent
        Me.LlbNombreVersion.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LlbNombreVersion.ForeColor = System.Drawing.SystemColors.HotTrack
        Me.LlbNombreVersion.Location = New System.Drawing.Point(251, 295)
        Me.LlbNombreVersion.Name = "LlbNombreVersion"
        Me.LlbNombreVersion.Size = New System.Drawing.Size(401, 46)
        Me.LlbNombreVersion.TabIndex = 17
        Me.LlbNombreVersion.Text = "Version"
        Me.LlbNombreVersion.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(12, 538)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(331, 72)
        Me.Panel1.TabIndex = 19
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(4, 49)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(268, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Medellin - Colombia                            Bogota - Colombia"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(4, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(250, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "Pbx:4444 584                                      Pbx:2921331"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(310, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Clle 48 No77C-6                                 Cra 73 No  7C-60               "
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(4, 4)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(316, 17)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Herramientas de Gestion Informatica Ltda."
        '
        'OpcHgiAdministrativo
        '
        Me.OpcHgiAdministrativo.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpcHgiAdministrativo.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.OpcHgiAdministrativo.Appearance.Options.UseFont = True
        Me.OpcHgiAdministrativo.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.OpcHgiAdministrativo.Location = New System.Drawing.Point(664, 462)
        Me.OpcHgiAdministrativo.LookAndFeel.SkinName = "Money Twins"
        Me.OpcHgiAdministrativo.Name = "OpcHgiAdministrativo"
        Me.OpcHgiAdministrativo.Size = New System.Drawing.Size(114, 47)
        Me.OpcHgiAdministrativo.TabIndex = 21
        Me.OpcHgiAdministrativo.Text = "Administrativo"
        Me.OpcHgiAdministrativo.ToolTip = "Hgi Administrativo"
        Me.OpcHgiAdministrativo.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.OpcHgiAdministrativo.ToolTipTitle = "HgiNet"
        '
        'OpcHgiContable
        '
        Me.OpcHgiContable.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpcHgiContable.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.OpcHgiContable.Appearance.Options.UseFont = True
        Me.OpcHgiContable.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.OpcHgiContable.Location = New System.Drawing.Point(602, 512)
        Me.OpcHgiContable.LookAndFeel.SkinName = "Money Twins"
        Me.OpcHgiContable.Name = "OpcHgiContable"
        Me.OpcHgiContable.Size = New System.Drawing.Size(114, 47)
        Me.OpcHgiContable.TabIndex = 22
        Me.OpcHgiContable.Text = "Contable"
        Me.OpcHgiContable.ToolTip = "Hgi Contable"
        Me.OpcHgiContable.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.OpcHgiContable.ToolTipTitle = "HgiNet"
        '
        'OpcHgiNomina
        '
        Me.OpcHgiNomina.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpcHgiNomina.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.OpcHgiNomina.Appearance.Options.UseFont = True
        Me.OpcHgiNomina.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.OpcHgiNomina.Location = New System.Drawing.Point(664, 564)
        Me.OpcHgiNomina.LookAndFeel.SkinName = "Money Twins"
        Me.OpcHgiNomina.Name = "OpcHgiNomina"
        Me.OpcHgiNomina.Size = New System.Drawing.Size(114, 46)
        Me.OpcHgiNomina.TabIndex = 23
        Me.OpcHgiNomina.Text = "Nomina"
        Me.OpcHgiNomina.ToolTip = "Hgi Nomina"
        Me.OpcHgiNomina.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.OpcHgiNomina.ToolTipTitle = "HgiNet"
        '
        'OpcHgiPos
        '
        Me.OpcHgiPos.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.OpcHgiPos.Appearance.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold)
        Me.OpcHgiPos.Appearance.Options.UseFont = True
        Me.OpcHgiPos.ImageLocation = DevExpress.XtraEditors.ImageLocation.TopCenter
        Me.OpcHgiPos.Location = New System.Drawing.Point(726, 512)
        Me.OpcHgiPos.LookAndFeel.SkinName = "Money Twins"
        Me.OpcHgiPos.Name = "OpcHgiPos"
        Me.OpcHgiPos.Size = New System.Drawing.Size(114, 47)
        Me.OpcHgiPos.TabIndex = 24
        Me.OpcHgiPos.Text = "POS"
        Me.OpcHgiPos.ToolTip = "Hgi POS"
        Me.OpcHgiPos.ToolTipIconType = DevExpress.Utils.ToolTipIconType.Information
        Me.OpcHgiPos.ToolTipTitle = "HgiNet"
        '
        'PictureBox1
        '
        Me.PictureBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.PictureBox1.BackColor = System.Drawing.Color.Transparent
        Me.PictureBox1.Location = New System.Drawing.Point(338, 532)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(216, 78)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 25
        Me.PictureBox1.TabStop = False
        '
        'Fondo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(853, 622)
        Me.ControlBox = False
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.OpcHgiPos)
        Me.Controls.Add(Me.OpcHgiNomina)
        Me.Controls.Add(Me.OpcHgiContable)
        Me.Controls.Add(Me.OpcHgiAdministrativo)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LlbNombreVersion)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.PictureBox2)
        Me.Controls.Add(Me.ImagenEmpresa)
        Me.DoubleBuffered = True
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "Fondo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImagenEmpresa, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ImagenEmpresa As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents LlbNombreVersion As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents OpcHgiAdministrativo As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents OpcHgiContable As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents OpcHgiNomina As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents OpcHgiPos As DevExpress.XtraEditors.SimpleButton
    Public WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class
