<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeleccionTabla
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionTabla))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TblTabla2 = New FworkHgi.HgiComboTabla()
        Me.TblTabla = New FworkHgi.HgiComboTabla()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 0
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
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
        Me.LabelControl3.Size = New System.Drawing.Size(460, 30)
        Me.LabelControl3.TabIndex = 0
        Me.LabelControl3.Text = "SELECCION "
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
        Me.Panel1.Location = New System.Drawing.Point(0, 266)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(460, 50)
        Me.Panel1.TabIndex = 3
        '
        'TblTabla2
        '
        Me.TblTabla2._EsConsulta = False
        Me.TblTabla2._EsGrid = False
        Me.TblTabla2._EsPersonaliza = False
        Me.TblTabla2._EsTactil = False
        Me.TblTabla2.BackColor = System.Drawing.Color.Transparent
        Me.TblTabla2.CampoClave1 = Nothing
        Me.TblTabla2.CampoDes = Nothing
        Me.TblTabla2.Location = New System.Drawing.Point(12, 68)
        Me.TblTabla2.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTabla2.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTabla2.Name = "TblTabla2"
        Me.TblTabla2.P_Edicion = -1
        Me.TblTabla2.P_STT = Nothing
        Me.TblTabla2.P_Tooltip = Nothing
        Me.TblTabla2.PReadOnly = False
        Me.TblTabla2.Size = New System.Drawing.Size(404, 20)
        Me.TblTabla2.TabIndex = 2
        Me.TblTabla2.Tabla = "TblTransacciones"
        Me.TblTabla2.titulo = "Transaccion"
        Me.TblTabla2.Visible = False
        '
        'TblTabla
        '
        Me.TblTabla._EsConsulta = False
        Me.TblTabla._EsGrid = False
        Me.TblTabla._EsPersonaliza = False
        Me.TblTabla._EsTactil = False
        Me.TblTabla.BackColor = System.Drawing.Color.Transparent
        Me.TblTabla.CampoClave1 = Nothing
        Me.TblTabla.CampoDes = Nothing
        Me.TblTabla.Location = New System.Drawing.Point(12, 45)
        Me.TblTabla.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTabla.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTabla.Name = "TblTabla"
        Me.TblTabla.P_Edicion = -1
        Me.TblTabla.P_STT = Nothing
        Me.TblTabla.P_Tooltip = Nothing
        Me.TblTabla.PReadOnly = False
        Me.TblTabla.Size = New System.Drawing.Size(404, 20)
        Me.TblTabla.TabIndex = 1
        Me.TblTabla.Tabla = "TblTransacciones"
        Me.TblTabla.titulo = "Transaccion"
        '
        'FrmSeleccionTabla
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(460, 316)
        Me.ControlBox = False
        Me.Controls.Add(Me.TblTabla2)
        Me.Controls.Add(Me.TblTabla)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LabelControl3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionTabla"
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
    Friend WithEvents TblTabla As FworkHgi.HgiComboTabla
    Friend WithEvents TblTabla2 As HgiComboTabla
End Class
