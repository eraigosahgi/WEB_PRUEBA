<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNavegador
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.WebBrowser1 = New System.Windows.Forms.WebBrowser()
        Me.CmdAtras = New FworkHgi.HgiBoton()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.BtnNavegar = New FworkHgi.HgiBoton()
        Me.HgiTextDireccion = New FworkHgi.HgiText()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.Controls.Add(Me.CmdAtras)
        Me.PanelControl1.Controls.Add(Me.HgiLabel1)
        Me.PanelControl1.Controls.Add(Me.BtnNavegar)
        Me.PanelControl1.Controls.Add(Me.HgiTextDireccion)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(701, 33)
        Me.PanelControl1.TabIndex = 0
        '
        'WebBrowser1
        '
        Me.WebBrowser1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WebBrowser1.Location = New System.Drawing.Point(0, 33)
        Me.WebBrowser1.MinimumSize = New System.Drawing.Size(20, 20)
        Me.WebBrowser1.Name = "WebBrowser1"
        Me.WebBrowser1.ScriptErrorsSuppressed = True
        Me.WebBrowser1.Size = New System.Drawing.Size(701, 300)
        Me.WebBrowser1.TabIndex = 1
        '
        'CmdAtras
        '
        Me.CmdAtras.Image = Global.FworkHgi.My.Resources.Resources.control_rewind_blue
        Me.CmdAtras.Location = New System.Drawing.Point(5, 5)
        Me.CmdAtras.Name = "CmdAtras"
        Me.CmdAtras.Oculta = False
        Me.CmdAtras.P_Edicion = CType(1, Byte)
        Me.CmdAtras.Size = New System.Drawing.Size(44, 23)
        Me.CmdAtras.TabIndex = 3
        '
        'HgiLabel1
        '
        Me.HgiLabel1.AutoSize = True
        Me.HgiLabel1.Location = New System.Drawing.Point(55, 9)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(76, 13)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Dirección URL:"
        '
        'BtnNavegar
        '
        Me.BtnNavegar.Location = New System.Drawing.Point(614, 5)
        Me.BtnNavegar.Name = "BtnNavegar"
        Me.BtnNavegar.Oculta = False
        Me.BtnNavegar.P_Edicion = CType(1, Byte)
        Me.BtnNavegar.Size = New System.Drawing.Size(75, 23)
        Me.BtnNavegar.TabIndex = 1
        Me.BtnNavegar.Text = "Navegar"
        '
        'HgiTextDireccion
        '
        Me.HgiTextDireccion.EnterMoveNextControl = True
        Me.HgiTextDireccion.Location = New System.Drawing.Point(137, 6)
        Me.HgiTextDireccion.Name = "HgiTextDireccion"
        Me.HgiTextDireccion.P_Defecto = CType(0, Byte)
        Me.HgiTextDireccion.P_Edicion = CType(1, Byte)
        Me.HgiTextDireccion.P_HgiNavegar = Nothing
        Me.HgiTextDireccion.P_Muestra = False
        Me.HgiTextDireccion.P_Tabla = ""
        Me.HgiTextDireccion.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiTextDireccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiTextDireccion.Size = New System.Drawing.Size(469, 20)
        Me.HgiTextDireccion.TabIndex = 0
        Me.HgiTextDireccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'FrmNavegador
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(701, 333)
        Me.Controls.Add(Me.WebBrowser1)
        Me.Controls.Add(Me.PanelControl1)
        Me.Name = "FrmNavegador"
        Me.Text = "Navegador Web"
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        Me.PanelControl1.PerformLayout()
        CType(Me.HgiTextDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents BtnNavegar As FworkHgi.HgiBoton
    Friend WithEvents WebBrowser1 As System.Windows.Forms.WebBrowser
    Public WithEvents HgiTextDireccion As FworkHgi.HgiText
    Friend WithEvents CmdAtras As FworkHgi.HgiBoton
    Public WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
End Class
