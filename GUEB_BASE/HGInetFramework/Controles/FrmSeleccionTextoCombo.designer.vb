<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmSeleccionTextoCombo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionTextoCombo))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo1 = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CboPeriodo = New FworkHgi.HgiCombo()
        Me.CboAno = New FworkHgi.HgiCombo()
        Me.LabelControl2 = New DevExpress.XtraEditors.LabelControl()
        Me.LabelControl1 = New DevExpress.XtraEditors.LabelControl()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.CboPeriodo.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 1
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 2
        Me.BtnCancelar.Text = "Cancelar"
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
        Me.LblTitulo1.Size = New System.Drawing.Size(446, 30)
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
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.LightSteelBlue
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.BtnAceptar)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(0, 92)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(446, 50)
        Me.Panel1.TabIndex = 5
        '
        'CboPeriodo
        '
        Me.CboPeriodo.EnterMoveNextControl = True
        Me.CboPeriodo.Location = New System.Drawing.Point(81, 52)
        Me.CboPeriodo.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboPeriodo.Name = "CboPeriodo"
        Me.CboPeriodo.P_Defecto = CType(0, Byte)
        Me.CboPeriodo.P_Edicion = -1
        Me.CboPeriodo.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboPeriodo.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboPeriodo.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboPeriodo.Properties.Appearance.Options.UseBackColor = True
        Me.CboPeriodo.Properties.Appearance.Options.UseFont = True
        Me.CboPeriodo.Properties.Appearance.Options.UseForeColor = True
        Me.CboPeriodo.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboPeriodo.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboPeriodo.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboPeriodo.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboPeriodo.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboPeriodo.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboPeriodo.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboPeriodo.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboPeriodo.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboPeriodo.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboPeriodo.Properties.DropDownRows = 24
        Me.CboPeriodo.Size = New System.Drawing.Size(33, 20)
        Me.CboPeriodo.TabIndex = 7
        Me.CboPeriodo.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'CboAno
        '
        Me.CboAno.EnterMoveNextControl = True
        Me.CboAno.Location = New System.Drawing.Point(81, 31)
        Me.CboAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAno.Name = "CboAno"
        Me.CboAno.P_Defecto = CType(0, Byte)
        Me.CboAno.P_Edicion = -1
        Me.CboAno.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAno.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.Appearance.Options.UseBackColor = True
        Me.CboAno.Properties.Appearance.Options.UseFont = True
        Me.CboAno.Properties.Appearance.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAno.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAno.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAno.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAno.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAno.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAno.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAno.Size = New System.Drawing.Size(56, 20)
        Me.CboAno.TabIndex = 5
        Me.CboAno.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'LabelControl2
        '
        Me.LabelControl2.Location = New System.Drawing.Point(12, 36)
        Me.LabelControl2.Name = "LabelControl2"
        Me.LabelControl2.Size = New System.Drawing.Size(19, 13)
        Me.LabelControl2.TabIndex = 4
        Me.LabelControl2.Text = "Año"
        '
        'LabelControl1
        '
        Me.LabelControl1.Location = New System.Drawing.Point(12, 55)
        Me.LabelControl1.Name = "LabelControl1"
        Me.LabelControl1.Size = New System.Drawing.Size(36, 13)
        Me.LabelControl1.TabIndex = 6
        Me.LabelControl1.Text = "Periodo"
        '
        'FrmSeleccionTextoCombo
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(446, 142)
        Me.ControlBox = False
        Me.Controls.Add(Me.CboPeriodo)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.CboAno)
        Me.Controls.Add(Me.LblTitulo1)
        Me.Controls.Add(Me.LabelControl2)
        Me.Controls.Add(Me.LabelControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionTextoCombo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.CboPeriodo.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Public WithEvents LblTitulo1 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CboPeriodo As HgiCombo
    Friend WithEvents CboAno As HgiCombo
    Friend WithEvents LabelControl2 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents LabelControl1 As DevExpress.XtraEditors.LabelControl
End Class
