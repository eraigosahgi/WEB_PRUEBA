<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConsultaDocFE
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultaDocFE))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CboEstadoDoc = New FworkHgi.HgiComboMultiple()
        Me.CboAmbiente = New FworkHgi.HgiComboMultiple()
        Me.LblRutaFE = New System.Windows.Forms.Label()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.CboTipoDoc = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.DatFechaF = New FworkHgi.HgiFecha()
        Me.DatFechaI = New FworkHgi.HgiFecha()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.CboEstadoDoc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboAmbiente.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboTipoDoc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'LblTitulo
        '
        Me.LblTitulo.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LblTitulo.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Appearance.Options.UseBackColor = True
        Me.LblTitulo.Appearance.Options.UseFont = True
        Me.LblTitulo.Appearance.Options.UseTextOptions = True
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(452, 30)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Consulta documentos Plataforma"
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
        Me.Panel1.Location = New System.Drawing.Point(0, 138)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(452, 50)
        Me.Panel1.TabIndex = 5
        '
        'CboEstadoDoc
        '
        Me.CboEstadoDoc.EnterMoveNextControl = True
        Me.CboEstadoDoc.Location = New System.Drawing.Point(187, 45)
        Me.CboEstadoDoc.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboEstadoDoc.Name = "CboEstadoDoc"
        Me.CboEstadoDoc.P_Defecto = CType(0, Byte)
        Me.CboEstadoDoc.P_Edicion = 1
        Me.CboEstadoDoc.P_HgiNavegar = Nothing
        Me.CboEstadoDoc.P_OcultarColumna0 = True
        Me.CboEstadoDoc.P_OcultarColumna2 = True
        Me.CboEstadoDoc.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboEstadoDoc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboEstadoDoc.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboEstadoDoc.Properties.Appearance.Options.UseBackColor = True
        Me.CboEstadoDoc.Properties.Appearance.Options.UseFont = True
        Me.CboEstadoDoc.Properties.Appearance.Options.UseForeColor = True
        Me.CboEstadoDoc.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboEstadoDoc.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboEstadoDoc.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboEstadoDoc.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboEstadoDoc.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboEstadoDoc.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboEstadoDoc.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboEstadoDoc.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboEstadoDoc.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboEstadoDoc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboEstadoDoc.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboEstadoDoc.Properties.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Todos", "Todos"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Procesados", "Procesados"), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("Pendientes", "Pendientes")})
        Me.CboEstadoDoc.Size = New System.Drawing.Size(100, 20)
        Me.CboEstadoDoc.TabIndex = 57
        '
        'CboAmbiente
        '
        Me.CboAmbiente.EnterMoveNextControl = True
        Me.CboAmbiente.Location = New System.Drawing.Point(314, 45)
        Me.CboAmbiente.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAmbiente.Name = "CboAmbiente"
        Me.CboAmbiente.P_Defecto = CType(0, Byte)
        Me.CboAmbiente.P_Edicion = 1
        Me.CboAmbiente.P_HgiNavegar = Nothing
        Me.CboAmbiente.P_OcultarColumna0 = True
        Me.CboAmbiente.P_OcultarColumna2 = True
        Me.CboAmbiente.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAmbiente.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAmbiente.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAmbiente.Properties.Appearance.Options.UseBackColor = True
        Me.CboAmbiente.Properties.Appearance.Options.UseFont = True
        Me.CboAmbiente.Properties.Appearance.Options.UseForeColor = True
        Me.CboAmbiente.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAmbiente.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAmbiente.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAmbiente.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAmbiente.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAmbiente.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAmbiente.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAmbiente.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAmbiente.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboAmbiente.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAmbiente.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAmbiente.Size = New System.Drawing.Size(100, 20)
        Me.CboAmbiente.TabIndex = 56
        Me.CboAmbiente.Visible = False
        '
        'LblRutaFE
        '
        Me.LblRutaFE.AutoSize = True
        Me.LblRutaFE.Location = New System.Drawing.Point(-3, 115)
        Me.LblRutaFE.Name = "LblRutaFE"
        Me.LblRutaFE.Size = New System.Drawing.Size(42, 13)
        Me.LblRutaFE.TabIndex = 55
        Me.LblRutaFE.Text = "RutaFe"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(0, 50)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(77, 13)
        Me.HgiLabel1.TabIndex = 48
        Me.HgiLabel1.Text = "Tipo Documento"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboTipoDoc
        '
        Me.CboTipoDoc.EnterMoveNextControl = True
        Me.CboTipoDoc.Location = New System.Drawing.Point(81, 47)
        Me.CboTipoDoc.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipoDoc.Name = "CboTipoDoc"
        Me.CboTipoDoc.P_Defecto = CType(0, Byte)
        Me.CboTipoDoc.P_Edicion = 1
        Me.CboTipoDoc.P_HgiNavegar = Nothing
        Me.CboTipoDoc.P_OcultarColumna0 = True
        Me.CboTipoDoc.P_OcultarColumna2 = True
        Me.CboTipoDoc.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipoDoc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipoDoc.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipoDoc.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipoDoc.Properties.Appearance.Options.UseFont = True
        Me.CboTipoDoc.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipoDoc.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipoDoc.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipoDoc.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipoDoc.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipoDoc.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipoDoc.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipoDoc.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipoDoc.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipoDoc.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboTipoDoc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipoDoc.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipoDoc.Size = New System.Drawing.Size(100, 20)
        Me.CboTipoDoc.TabIndex = 49
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Location = New System.Drawing.Point(0, 95)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = 1
        Me.HgiLabel6.Size = New System.Drawing.Size(54, 13)
        Me.HgiLabel6.TabIndex = 52
        Me.HgiLabel6.Text = "Fecha Final"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Location = New System.Drawing.Point(0, 73)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = 1
        Me.HgiLabel4.Size = New System.Drawing.Size(59, 13)
        Me.HgiLabel4.TabIndex = 50
        Me.HgiLabel4.Text = "Fecha Inicial"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFechaF
        '
        Me.DatFechaF.EditValue = Nothing
        Me.DatFechaF.EnterMoveNextControl = True
        Me.DatFechaF.Location = New System.Drawing.Point(81, 92)
        Me.DatFechaF.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaF.Name = "DatFechaF"
        Me.DatFechaF.P_Defecto = CType(0, Byte)
        Me.DatFechaF.P_HgiNavegar = Nothing
        Me.DatFechaF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaF.Properties.Appearance.Options.UseFont = True
        Me.DatFechaF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaF.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaF.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaF.Size = New System.Drawing.Size(100, 20)
        Me.DatFechaF.TabIndex = 53
        '
        'DatFechaI
        '
        Me.DatFechaI.EditValue = Nothing
        Me.DatFechaI.EnterMoveNextControl = True
        Me.DatFechaI.Location = New System.Drawing.Point(81, 69)
        Me.DatFechaI.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFechaI.Name = "DatFechaI"
        Me.DatFechaI.P_Defecto = CType(0, Byte)
        Me.DatFechaI.P_HgiNavegar = Nothing
        Me.DatFechaI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFechaI.Properties.Appearance.Options.UseFont = True
        Me.DatFechaI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFechaI.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFechaI.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFechaI.Size = New System.Drawing.Size(100, 20)
        Me.DatFechaI.TabIndex = 51
        '
        'FrmConsultaDocFE
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(452, 188)
        Me.ControlBox = False
        Me.Controls.Add(Me.CboEstadoDoc)
        Me.Controls.Add(Me.CboAmbiente)
        Me.Controls.Add(Me.LblRutaFE)
        Me.Controls.Add(Me.HgiLabel1)
        Me.Controls.Add(Me.CboTipoDoc)
        Me.Controls.Add(Me.HgiLabel6)
        Me.Controls.Add(Me.HgiLabel4)
        Me.Controls.Add(Me.DatFechaF)
        Me.Controls.Add(Me.DatFechaI)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmConsultaDocFE"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.CboEstadoDoc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboAmbiente.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboTipoDoc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFechaI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Friend WithEvents CboEstadoDoc As FworkHgi.HgiComboMultiple
    Friend WithEvents CboAmbiente As FworkHgi.HgiComboMultiple
    Friend WithEvents LblRutaFE As Windows.Forms.Label
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents CboTipoDoc As FworkHgi.HgiComboMultiple
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents DatFechaF As FworkHgi.HgiFecha
    Friend WithEvents DatFechaI As FworkHgi.HgiFecha
End Class
