<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmImpVotos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmImpVotos))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.HgiCIDestino = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.Label11 = New System.Windows.Forms.Label()
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.GrOpciones = New System.Windows.Forms.GroupBox()
        Me.CboFormato = New FworkHgi.HgiComboMultiple()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TblVotacion = New FworkHgi.HgiComboTabla()
        Me.TblAsistente = New FworkHgi.HgiComboTabla()
        Me.ChkOpcion2 = New FworkHgi.HgiCheck()
        Me.ChkOpcion1 = New FworkHgi.HgiCheck()
        CType(Me.HgiCIDestino.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GrOpciones.SuspendLayout()
        CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.ChkOpcion2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkOpcion1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(103, 6)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 35)
        Me.BtnAceptar.TabIndex = 2
        Me.BtnAceptar.Text = "Aceptar"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Location = New System.Drawing.Point(242, 6)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(93, 35)
        Me.BtnCancelar.TabIndex = 3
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
        Me.LblTitulo.Text = "IMPRESIÓN DE VOTOS"
        '
        'Label6
        '
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label6.Location = New System.Drawing.Point(3, 46)
        Me.Label6.Name = "Label6"
        Me.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label6.Size = New System.Drawing.Size(82, 19)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "Destino"
        Me.Label6.Visible = False
        '
        'HgiCIDestino
        '
        Me.HgiCIDestino.EditValue = "0"
        Me.HgiCIDestino.EnterMoveNextControl = True
        Me.HgiCIDestino.Location = New System.Drawing.Point(143, 44)
        Me.HgiCIDestino.Name = "HgiCIDestino"
        Me.HgiCIDestino.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiCIDestino.Properties.Appearance.Options.UseFont = True
        Me.HgiCIDestino.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.HgiCIDestino.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiCIDestino.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Vista Previa", "0", 0), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Impresión Directa", "1", 1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Exportación Directa PDF", "2", 2), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Exportación Directa Imagen", "3", 3)})
        Me.HgiCIDestino.Properties.LargeImages = Me.ImageCollection2
        Me.HgiCIDestino.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.HgiCIDestino.Size = New System.Drawing.Size(184, 20)
        Me.HgiCIDestino.TabIndex = 3
        Me.HgiCIDestino.Visible = False
        '
        'ImageCollection2
        '
        Me.ImageCollection2.ImageStream = CType(resources.GetObject("ImageCollection2.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection2.Images.SetKeyName(0, "RibbonUserDesigner_ZoomLarge.png")
        Me.ImageCollection2.Images.SetKeyName(1, "RibbonPrintPreview_PrintDirectLarge.png")
        Me.ImageCollection2.Images.SetKeyName(2, "RibbonPrintPreview_ExportPdfLarge.png")
        Me.ImageCollection2.Images.SetKeyName(3, "RibbonPrintPreview_ExportGraphicLarge.png")
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label11.Location = New System.Drawing.Point(3, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label11.Size = New System.Drawing.Size(121, 17)
        Me.Label11.TabIndex = 0
        Me.Label11.Text = "Formato Impresión"
        '
        'FolderBrowserDialog1
        '
        Me.FolderBrowserDialog1.Description = "Selecionar Ruta"
        '
        'GrOpciones
        '
        Me.GrOpciones.BackColor = System.Drawing.Color.Transparent
        Me.GrOpciones.Controls.Add(Me.CboFormato)
        Me.GrOpciones.Controls.Add(Me.Label11)
        Me.GrOpciones.Controls.Add(Me.Label6)
        Me.GrOpciones.Controls.Add(Me.HgiCIDestino)
        Me.GrOpciones.Location = New System.Drawing.Point(12, 109)
        Me.GrOpciones.Name = "GrOpciones"
        Me.GrOpciones.Size = New System.Drawing.Size(422, 145)
        Me.GrOpciones.TabIndex = 6
        Me.GrOpciones.TabStop = False
        Me.GrOpciones.Text = "Opciones"
        '
        'CboFormato
        '
        Me.CboFormato.EnterMoveNextControl = True
        Me.CboFormato.Location = New System.Drawing.Point(143, 16)
        Me.CboFormato.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboFormato.Name = "CboFormato"
        Me.CboFormato.P_Defecto = CType(0, Byte)
        Me.CboFormato.P_Edicion = CType(1, Byte)
        Me.CboFormato.P_HgiNavegar = Nothing
        Me.CboFormato.P_OcultarColumna0 = False
        Me.CboFormato.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboFormato.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboFormato.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboFormato.Properties.Appearance.Options.UseBackColor = True
        Me.CboFormato.Properties.Appearance.Options.UseFont = True
        Me.CboFormato.Properties.Appearance.Options.UseForeColor = True
        Me.CboFormato.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboFormato.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboFormato.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboFormato.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboFormato.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboFormato.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboFormato.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboFormato.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboFormato.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboFormato.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboFormato.Size = New System.Drawing.Size(184, 22)
        Me.CboFormato.TabIndex = 1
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
        Me.Panel1.TabIndex = 7
        '
        'TblVotacion
        '
        Me.TblVotacion._EsConsulta = True
        Me.TblVotacion._EsGrid = False
        Me.TblVotacion._EsPersonaliza = False
        Me.TblVotacion.BackColor = System.Drawing.Color.Transparent
        Me.TblVotacion.CampoClave1 = Nothing
        Me.TblVotacion.CampoDes = Nothing
        Me.TblVotacion.Location = New System.Drawing.Point(2, 63)
        Me.TblVotacion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblVotacion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblVotacion.Name = "TblVotacion"
        Me.TblVotacion.P_Edicion = CType(1, Byte)
        Me.TblVotacion.PReadOnly = False
        Me.TblVotacion.Size = New System.Drawing.Size(314, 20)
        Me.TblVotacion.TabIndex = 1
        Me.TblVotacion.Tabla = "TblVotaciones"
        Me.TblVotacion.titulo = "Votaciones"
        '
        'TblAsistente
        '
        Me.TblAsistente._EsConsulta = True
        Me.TblAsistente._EsGrid = False
        Me.TblAsistente._EsPersonaliza = False
        Me.TblAsistente.BackColor = System.Drawing.Color.Transparent
        Me.TblAsistente.CampoClave1 = Nothing
        Me.TblAsistente.CampoDes = Nothing
        Me.TblAsistente.Location = New System.Drawing.Point(2, 41)
        Me.TblAsistente.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblAsistente.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblAsistente.Name = "TblAsistente"
        Me.TblAsistente.P_Edicion = CType(1, Byte)
        Me.TblAsistente.PReadOnly = False
        Me.TblAsistente.Size = New System.Drawing.Size(314, 20)
        Me.TblAsistente.TabIndex = 0
        Me.TblAsistente.Tabla = "TblTerceros"
        Me.TblAsistente.titulo = "Asistente"
        '
        'ChkOpcion2
        '
        Me.ChkOpcion2.Location = New System.Drawing.Point(322, 62)
        Me.ChkOpcion2.Name = "ChkOpcion2"
        Me.ChkOpcion2.P_Edicion = CType(1, Byte)
        Me.ChkOpcion2.Properties.AutoHeight = False
        Me.ChkOpcion2.Properties.AutoWidth = True
        Me.ChkOpcion2.Properties.Caption = "Opcion2"
        Me.ChkOpcion2.Size = New System.Drawing.Size(62, 19)
        Me.ChkOpcion2.TabIndex = 8
        Me.ChkOpcion2.Visible = False
        '
        'ChkOpcion1
        '
        Me.ChkOpcion1.Location = New System.Drawing.Point(322, 37)
        Me.ChkOpcion1.Name = "ChkOpcion1"
        Me.ChkOpcion1.P_Edicion = CType(1, Byte)
        Me.ChkOpcion1.Properties.AutoHeight = False
        Me.ChkOpcion1.Properties.AutoWidth = True
        Me.ChkOpcion1.Properties.Caption = "Opcion1"
        Me.ChkOpcion1.Size = New System.Drawing.Size(62, 19)
        Me.ChkOpcion1.TabIndex = 5
        Me.ChkOpcion1.Visible = False
        '
        'FrmImpVotos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(454, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.TblVotacion)
        Me.Controls.Add(Me.TblAsistente)
        Me.Controls.Add(Me.ChkOpcion2)
        Me.Controls.Add(Me.ChkOpcion1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GrOpciones)
        Me.Controls.Add(Me.LblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "FrmImpVotos"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.HgiCIDestino.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrOpciones.ResumeLayout(False)
        CType(Me.CboFormato.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.ChkOpcion2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkOpcion1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents Label11 As System.Windows.Forms.Label
    Public WithEvents HgiCIDestino As DevExpress.XtraEditors.ImageComboBoxEdit
    Public WithEvents CboFormato As FworkHgi.HgiComboMultiple
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents GrOpciones As System.Windows.Forms.GroupBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents ChkOpcion1 As FworkHgi.HgiCheck
    Friend WithEvents ChkOpcion2 As FworkHgi.HgiCheck
    Friend WithEvents TblAsistente As FworkHgi.HgiComboTabla
    Friend WithEvents TblVotacion As FworkHgi.HgiComboTabla
End Class
