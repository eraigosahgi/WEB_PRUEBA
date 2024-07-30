<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeleccionarCaja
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionarCaja))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TblEstablecimiento = New FworkHgi.HgiComboTabla()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.TblUsuario = New FworkHgi.HgiComboTabla()
        Me.TblCaja = New FworkHgi.HgiComboTabla()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnAceptar.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 0
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 1
        Me.BtnCancelar.Text = "Cancelar"
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.Options.UseBackColor = True
        Me.LabelControl3.Appearance.Options.UseFont = True
        Me.LabelControl3.Appearance.Options.UseTextOptions = True
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl3.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelControl3.Location = New System.Drawing.Point(0, 0)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(482, 30)
        Me.LabelControl3.TabIndex = 0
        Me.LabelControl3.Text = "SELECCIONAR CAJA"
        '
        'ImageCollection2
        '
        Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection2.Images.SetKeyName(0, "RibbonUserDesigner_ZoomLarge.png")
        Me.ImageCollection2.Images.SetKeyName(1, "RibbonPrintPreview_PrintDirectLarge.png")
        Me.ImageCollection2.Images.SetKeyName(2, "RibbonPrintPreview_ExportPdfLarge.png")
        Me.ImageCollection2.Images.SetKeyName(3, "RibbonPrintPreview_ExportGraphicLarge.png")
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.Description = "Selecionar Ruta"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.BtnAceptar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 171)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(482, 50)
        Me.Panel1.TabIndex = 5
        '
        'TblEstablecimiento
        '
        Me.TblEstablecimiento._EsConsulta = False
        Me.TblEstablecimiento._EsGrid = False
        Me.TblEstablecimiento._EsPersonaliza = False
        Me.TblEstablecimiento._EsTactil = False
        Me.TblEstablecimiento.BackColor = System.Drawing.Color.Transparent
        Me.TblEstablecimiento.CampoClave1 = Nothing
        Me.TblEstablecimiento.CampoDes = Nothing
        Me.TblEstablecimiento.Location = New System.Drawing.Point(25, 94)
        Me.TblEstablecimiento.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEstablecimiento.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEstablecimiento.Name = "TblEstablecimiento"
        Me.TblEstablecimiento.P_Edicion = 1
        Me.TblEstablecimiento.P_STT = Nothing
        Me.TblEstablecimiento.P_Tooltip = Nothing
        Me.TblEstablecimiento.PReadOnly = False
        Me.TblEstablecimiento.Size = New System.Drawing.Size(409, 20)
        Me.TblEstablecimiento.TabIndex = 3
        Me.TblEstablecimiento.Tabla = "TblEstablecimientos"
        Me.TblEstablecimiento.Tag = "Establecimiento de la empresa"
        Me.TblEstablecimiento.titulo = "Establto"
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion._EsTactil = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(24, 118)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(409, 20)
        Me.TblTransaccion.TabIndex = 4
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transaccion"
        Me.TblTransaccion.Visible = False
        '
        'TblUsuario
        '
        Me.TblUsuario._EsConsulta = False
        Me.TblUsuario._EsGrid = False
        Me.TblUsuario._EsPersonaliza = False
        Me.TblUsuario._EsTactil = False
        Me.TblUsuario.BackColor = System.Drawing.Color.Transparent
        Me.TblUsuario.CampoClave1 = Nothing
        Me.TblUsuario.CampoDes = Nothing
        Me.TblUsuario.Location = New System.Drawing.Point(25, 71)
        Me.TblUsuario.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblUsuario.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblUsuario.Name = "TblUsuario"
        Me.TblUsuario.P_Edicion = 1
        Me.TblUsuario.P_STT = Nothing
        Me.TblUsuario.P_Tooltip = Nothing
        Me.TblUsuario.PReadOnly = False
        Me.TblUsuario.Size = New System.Drawing.Size(409, 20)
        Me.TblUsuario.TabIndex = 2
        Me.TblUsuario.Tabla = "TblUsuarios"
        Me.TblUsuario.titulo = "Usuario"
        '
        'TblCaja
        '
        Me.TblCaja._EsConsulta = False
        Me.TblCaja._EsGrid = False
        Me.TblCaja._EsPersonaliza = False
        Me.TblCaja._EsTactil = False
        Me.TblCaja.BackColor = System.Drawing.Color.Transparent
        Me.TblCaja.CampoClave1 = Nothing
        Me.TblCaja.CampoDes = Nothing
        Me.TblCaja.Location = New System.Drawing.Point(25, 49)
        Me.TblCaja.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCaja.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCaja.Name = "TblCaja"
        Me.TblCaja.P_Edicion = 1
        Me.TblCaja.P_STT = Nothing
        Me.TblCaja.P_Tooltip = Nothing
        Me.TblCaja.PReadOnly = False
        Me.TblCaja.Size = New System.Drawing.Size(409, 20)
        Me.TblCaja.TabIndex = 1
        Me.TblCaja.Tabla = "TblCajas"
        Me.TblCaja.titulo = "Caja"
        '
        'FrmSeleccionarCaja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(482, 221)
        Me.ControlBox = False
        Me.Controls.Add(Me.TblEstablecimiento)
        Me.Controls.Add(Me.TblTransaccion)
        Me.Controls.Add(Me.TblUsuario)
        Me.Controls.Add(Me.TblCaja)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LabelControl3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "FrmSeleccionarCaja"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TblCaja As FworkHgi.HgiComboTabla
    Friend WithEvents TblUsuario As FworkHgi.HgiComboTabla
    Friend WithEvents TblTransaccion As HgiComboTabla
    Friend WithEvents TblEstablecimiento As HgiComboTabla
End Class
