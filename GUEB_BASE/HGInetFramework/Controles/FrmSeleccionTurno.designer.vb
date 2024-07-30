<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSeleccionTurno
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSeleccionTurno))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.HgiLabel3 = New FworkHgi.HgiLabel
        Me.DatFecha = New FworkHgi.HgiFecha
        Me.TblTurno = New FworkHgi.HgiComboTabla
        Me.TblCaja = New FworkHgi.HgiComboTabla
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTitulo.Location = New System.Drawing.Point(0, 0)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(454, 30)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "SELECCION DE TURNO"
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
        Me.Panel1.TabIndex = 5
        '
        'HgiLabel3
        '
        Me.HgiLabel3.AutoSize = True
        Me.HgiLabel3.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 60)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = CType(1, Byte)
        Me.HgiLabel3.Size = New System.Drawing.Size(36, 20)
        Me.HgiLabel3.TabIndex = 2
        Me.HgiLabel3.Text = "Fecha"

        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(78, 62)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.Appearance.Options.UseBackColor = True
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.Appearance.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.DatFecha.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.DatFecha.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.DatFecha.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Properties.VistaTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton})
        Me.DatFecha.Size = New System.Drawing.Size(75, 20)
        Me.DatFecha.TabIndex = 3
        '
        'TblTurno
        '
        Me.TblTurno._EsConsulta = False
        Me.TblTurno._EsGrid = False
        Me.TblTurno._EsPersonaliza = False
        Me.TblTurno.BackColor = System.Drawing.Color.Transparent
        Me.TblTurno.CampoClave1 = Nothing
        Me.TblTurno.CampoDes = Nothing
        Me.TblTurno.Location = New System.Drawing.Point(6, 83)
        Me.TblTurno.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTurno.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTurno.Name = "TblTurno"
        Me.TblTurno.P_Edicion = CType(1, Byte)
        Me.TblTurno.PReadOnly = False
        Me.TblTurno.Size = New System.Drawing.Size(409, 22)
        Me.TblTurno.TabIndex = 4
        Me.TblTurno.Tabla = "TblTurnos"
        Me.TblTurno.titulo = "&Turno"
        '
        'TblCaja
        '
        Me.TblCaja._EsConsulta = False
        Me.TblCaja._EsGrid = False
        Me.TblCaja._EsPersonaliza = True
        Me.TblCaja.BackColor = System.Drawing.Color.Transparent
        Me.TblCaja.CampoClave1 = Nothing
        Me.TblCaja.CampoDes = Nothing
        Me.TblCaja.Location = New System.Drawing.Point(6, 41)
        Me.TblCaja.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblCaja.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblCaja.Name = "TblCaja"
        Me.TblCaja.P_Edicion = CType(1, Byte)
        Me.TblCaja.PReadOnly = False
        Me.TblCaja.Size = New System.Drawing.Size(409, 22)
        Me.TblCaja.TabIndex = 1
        Me.TblCaja.Tabla = "TblCajas"
        Me.TblCaja.TabStop = False
        Me.TblCaja.titulo = "&Caja"
        '
        'FrmSeleccionTurno
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(454, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.HgiLabel3)
        Me.Controls.Add(Me.DatFecha)
        Me.Controls.Add(Me.TblTurno)
        Me.Controls.Add(Me.TblCaja)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmSeleccionTurno"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        CType(Me.DatFecha.Properties.VistaTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Public WithEvents DatFecha As FworkHgi.HgiFecha
    Public WithEvents TblTurno As FworkHgi.HgiComboTabla
    Public WithEvents TblCaja As FworkHgi.HgiComboTabla
End Class
