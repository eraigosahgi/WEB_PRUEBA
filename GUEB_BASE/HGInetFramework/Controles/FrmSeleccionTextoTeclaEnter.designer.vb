<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSeleccionTextoTeclaEnter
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionTextoTeclaEnter))
        Me.LblTitulo1 = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.LblTxtTexto = New System.Windows.Forms.Label()
        Me.Txt = New FworkHgi.HgiText()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Txt.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo1
        '
        Me.LblTitulo1.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LblTitulo1.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo1.Appearance.Options.UseBackColor = True
        Me.LblTitulo1.Appearance.Options.UseFont = True
        Me.LblTitulo1.Appearance.Options.UseTextOptions = True
        Me.LblTitulo1.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo1.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo1.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo1.Name = "LblTitulo1"
        Me.LblTitulo1.Size = New System.Drawing.Size(442, 30)
        Me.LblTitulo1.TabIndex = 0
        Me.LblTitulo1.Text = "TEXTO"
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
        'LblTxtTexto
        '
        Me.LblTxtTexto.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblTxtTexto.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtTexto.Font = New System.Drawing.Font("Tahoma", 14.0!)
        Me.LblTxtTexto.Location = New System.Drawing.Point(12, 59)
        Me.LblTxtTexto.Name = "LblTxtTexto"
        Me.LblTxtTexto.Size = New System.Drawing.Size(100, 26)
        Me.LblTxtTexto.TabIndex = 5
        Me.LblTxtTexto.Text = "Nombre"
        Me.LblTxtTexto.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Txt
        '
        Me.Txt.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.Txt.EnterMoveNextControl = True
        Me.Txt.Location = New System.Drawing.Point(118, 58)
        Me.Txt.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Txt.Name = "Txt"
        Me.Txt.P_Defecto = CType(0, Byte)
        Me.Txt.P_Edicion = 1
        Me.Txt.P_HgiNavegar = Nothing
        Me.Txt.P_Muestra = True
        Me.Txt.P_Tabla = ""
        Me.Txt.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Txt.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Txt.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Txt.Properties.Appearance.Options.UseBackColor = True
        Me.Txt.Properties.Appearance.Options.UseFont = True
        Me.Txt.Properties.Appearance.Options.UseForeColor = True
        Me.Txt.Properties.Appearance.Options.UseTextOptions = True
        Me.Txt.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Txt.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.Txt.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.Txt.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Txt.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.BlueViolet
        Me.Txt.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.Snow
        Me.Txt.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Txt.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Txt.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Txt.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.Txt.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.Txt.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Txt.Size = New System.Drawing.Size(161, 26)
        Me.Txt.TabIndex = 6
        Me.Txt.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'BtnCancelar
        '
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.Location = New System.Drawing.Point(341, 66)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 7
        Me.BtnCancelar.Text = "Cancelar"
        '
        'FrmSeleccionTextoTeclaEnter
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(442, 109)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.Txt)
        Me.Controls.Add(Me.LblTxtTexto)
        Me.Controls.Add(Me.LblTitulo1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionTextoTeclaEnter"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Txt.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Public WithEvents LblTitulo1 As DevExpress.XtraEditors.LabelControl
    Public WithEvents Txt As HgiText
    Public WithEvents LblTxtTexto As Label
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
End Class
