<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeleccionDocumentos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionDocumentos))
        Me.SpnDocumentoI = New DevExpress.XtraEditors.SpinEdit()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.SpnDocumentoF = New DevExpress.XtraEditors.SpinEdit()
        Me.LblDocF = New FworkHgi.HgiLabel()
        Me.LblDocI = New FworkHgi.HgiLabel()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        CType(Me.SpnDocumentoI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.SpnDocumentoF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SpnDocumentoI
        '
        Me.SpnDocumentoI.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDocumentoI.EnterMoveNextControl = True
        Me.SpnDocumentoI.Location = New System.Drawing.Point(84, 67)
        Me.SpnDocumentoI.Name = "SpnDocumentoI"
        Me.SpnDocumentoI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpnDocumentoI.Properties.Appearance.Options.UseFont = True
        Me.SpnDocumentoI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDocumentoI.Properties.Mask.EditMask = "d"
        Me.SpnDocumentoI.Size = New System.Drawing.Size(100, 22)
        Me.SpnDocumentoI.TabIndex = 3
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
        'LblTitulo
        '
        Me.LblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(454, 30)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "SELECCION DE DOCUMENTOS"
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
        Me.Panel1.Location = New System.Drawing.Point(0, 260)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(454, 50)
        Me.Panel1.TabIndex = 6
        '
        'SpnDocumentoF
        '
        Me.SpnDocumentoF.EditValue = New Decimal(New Integer() {0, 0, 0, 0})
        Me.SpnDocumentoF.EnterMoveNextControl = True
        Me.SpnDocumentoF.Location = New System.Drawing.Point(84, 90)
        Me.SpnDocumentoF.Name = "SpnDocumentoF"
        Me.SpnDocumentoF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SpnDocumentoF.Properties.Appearance.Options.UseFont = True
        Me.SpnDocumentoF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.SpnDocumentoF.Properties.Mask.EditMask = "d"
        Me.SpnDocumentoF.Size = New System.Drawing.Size(100, 22)
        Me.SpnDocumentoF.TabIndex = 5
        '
        'LblDocF
        '
        Me.LblDocF.Location = New System.Drawing.Point(16, 95)
        Me.LblDocF.Name = "LblDocF"
        Me.LblDocF.P_Defecto = CType(0, Byte)
        Me.LblDocF.P_Edicion = CType(1, Byte)
        Me.LblDocF.Size = New System.Drawing.Size(43, 13)
        Me.LblDocF.TabIndex = 4
        Me.LblDocF.Text = "Doc Final"
        Me.LblDocF.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblDocI
        '
        Me.LblDocI.Location = New System.Drawing.Point(16, 72)
        Me.LblDocI.Name = "LblDocI"
        Me.LblDocI.P_Defecto = CType(0, Byte)
        Me.LblDocI.P_Edicion = CType(1, Byte)
        Me.LblDocI.Size = New System.Drawing.Size(48, 13)
        Me.LblDocI.TabIndex = 2
        Me.LblDocI.Text = "Doc Inicial"
        Me.LblDocI.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblTransaccion
        '
        Me.TblTransaccion._EsConsulta = False
        Me.TblTransaccion._EsGrid = False
        Me.TblTransaccion._EsPersonaliza = False
        Me.TblTransaccion.BackColor = System.Drawing.Color.Transparent
        Me.TblTransaccion.CampoClave1 = Nothing
        Me.TblTransaccion.CampoDes = Nothing
        Me.TblTransaccion.Location = New System.Drawing.Point(12, 45)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = CType(1, Byte)
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(404, 20)
        Me.TblTransaccion.TabIndex = 1
        Me.TblTransaccion.Tabla = "TblTransacciones"
        Me.TblTransaccion.titulo = "Transaccion"
        '
        'FrmSeleccionDocumentos
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(454, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.LblDocF)
        Me.Controls.Add(Me.SpnDocumentoF)
        Me.Controls.Add(Me.LblDocI)
        Me.Controls.Add(Me.TblTransaccion)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LblTitulo)
        Me.Controls.Add(Me.SpnDocumentoI)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionDocumentos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.SpnDocumentoI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.SpnDocumentoF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SpnDocumentoI As DevExpress.XtraEditors.SpinEdit
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Friend WithEvents LblDocI As FworkHgi.HgiLabel
    Friend WithEvents LblDocF As FworkHgi.HgiLabel
    Friend WithEvents SpnDocumentoF As DevExpress.XtraEditors.SpinEdit
End Class
