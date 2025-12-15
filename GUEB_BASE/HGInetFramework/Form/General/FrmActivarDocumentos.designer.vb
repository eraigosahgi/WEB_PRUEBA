<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmActivarDocumentos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmActivarDocumentos))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.TblTransaccion = New FworkHgi.HgiComboTabla()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Panel = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.RgrTipoDoc = New FworkHgi.HgiRadioGrupo()
        Me.TxtDocumentoF = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDocumentoI = New FworkHgi.HgiText()
        Me.Turnos = New DevExpress.XtraTab.XtraTabPage()
        Me.TblCaja = New FworkHgi.HgiComboTabla()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TblTurno = New FworkHgi.HgiComboTabla()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel.SuspendLayout()
        Me.General.SuspendLayout()
        CType(Me.RgrTipoDoc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumentoF.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Turnos.SuspendLayout()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.BackColor = System.Drawing.Color.Transparent
        Me.PanelTitulo.Border = True
        Me.PanelTitulo.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelTitulo.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelTitulo.Controls.Add(Me.LblTitulo)
        Me.PanelTitulo.CornerRadius = 20
        Me.PanelTitulo.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelTitulo.Gradient = True
        Me.PanelTitulo.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelTitulo.GradientOffset = 1.0!
        Me.PanelTitulo.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelTitulo.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelTitulo.Grayscale = False
        Me.PanelTitulo.Image = Nothing
        Me.PanelTitulo.ImageAlpha = 75
        Me.PanelTitulo.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelTitulo.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelTitulo.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(520, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(387, 217)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
        Me.BtnAceptar.TabIndex = 6
        Me.BtnAceptar.Text = "Aceptar"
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
        Me.TblTransaccion.Location = New System.Drawing.Point(6, 38)
        Me.TblTransaccion.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTransaccion.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTransaccion.Name = "TblTransaccion"
        Me.TblTransaccion.P_Edicion = 1
        Me.TblTransaccion.P_STT = Nothing
        Me.TblTransaccion.P_Tooltip = Nothing
        Me.TblTransaccion.PReadOnly = False
        Me.TblTransaccion.Size = New System.Drawing.Size(479, 20)
        Me.TblTransaccion.TabIndex = 1
        Me.TblTransaccion.Tabla = "TblTransaccionesActivar"
        Me.TblTransaccion.titulo = "Transaccion"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Panel)
        Me.PanelPpal.Controls.Add(Me.BtnAceptar)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Gradient = True
        Me.PanelPpal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPpal.GradientOffset = 1.0!
        Me.PanelPpal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPpal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPpal.Grayscale = False
        Me.PanelPpal.Image = Nothing
        Me.PanelPpal.ImageAlpha = 75
        Me.PanelPpal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPpal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPpal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPpal.Location = New System.Drawing.Point(3, 38)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(517, 247)
        Me.PanelPpal.TabIndex = 1
        '
        'Panel
        '
        Me.Panel.Location = New System.Drawing.Point(7, 9)
        Me.Panel.LookAndFeel.SkinName = "Black"
        Me.Panel.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Panel.Name = "Panel"
        Me.Panel.SelectedTabPage = Me.General
        Me.Panel.Size = New System.Drawing.Size(498, 202)
        Me.Panel.TabIndex = 7
        Me.Panel.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.Turnos})
        Me.Panel.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.RgrTipoDoc)
        Me.General.Controls.Add(Me.TxtDocumentoF)
        Me.General.Controls.Add(Me.TblTransaccion)
        Me.General.Controls.Add(Me.HgiLabel2)
        Me.General.Controls.Add(Me.HgiLabel1)
        Me.General.Controls.Add(Me.TxtDocumentoI)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(492, 174)
        Me.General.Tag = -1
        Me.General.Text = "Documentos"
        '
        'RgrTipoDoc
        '
        Me.RgrTipoDoc.DeshabilitaM = True
        Me.RgrTipoDoc.EditValue = 1
        Me.RgrTipoDoc.Location = New System.Drawing.Point(6, 11)
        Me.RgrTipoDoc.Name = "RgrTipoDoc"
        Me.RgrTipoDoc.P_Edicion = 1
        Me.RgrTipoDoc.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.RgrTipoDoc.Properties.Appearance.Options.UseBackColor = True
        Me.RgrTipoDoc.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(1, "Documentos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(2, "Pagos"), New DevExpress.XtraEditors.Controls.RadioGroupItem(3, "Causaciones")})
        Me.RgrTipoDoc.Size = New System.Drawing.Size(253, 24)
        Me.RgrTipoDoc.TabIndex = 0
        '
        'TxtDocumentoF
        '
        Me.TxtDocumentoF.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumentoF.EnterMoveNextControl = True
        Me.TxtDocumentoF.Location = New System.Drawing.Point(78, 82)
        Me.TxtDocumentoF.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocumentoF.Name = "TxtDocumentoF"
        Me.TxtDocumentoF.P_Defecto = CType(1, Byte)
        Me.TxtDocumentoF.P_Edicion = 1
        Me.TxtDocumentoF.P_HgiNavegar = Nothing
        Me.TxtDocumentoF.P_Muestra = True
        Me.TxtDocumentoF.P_Tabla = ""
        Me.TxtDocumentoF.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocumentoF.Properties.Appearance.Options.UseFont = True
        Me.TxtDocumentoF.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumentoF.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoF.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumentoF.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoF.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumentoF.Size = New System.Drawing.Size(69, 20)
        Me.TxtDocumentoF.TabIndex = 5
        Me.TxtDocumentoF.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(6, 88)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = 1
        Me.HgiLabel2.Size = New System.Drawing.Size(67, 13)
        Me.HgiLabel2.TabIndex = 4
        Me.HgiLabel2.Text = "Documento F."
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(6, 66)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = 1
        Me.HgiLabel1.Size = New System.Drawing.Size(65, 13)
        Me.HgiLabel1.TabIndex = 2
        Me.HgiLabel1.Text = "Documento I."
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDocumentoI
        '
        Me.TxtDocumentoI.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDocumentoI.EnterMoveNextControl = True
        Me.TxtDocumentoI.Location = New System.Drawing.Point(78, 60)
        Me.TxtDocumentoI.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDocumentoI.Name = "TxtDocumentoI"
        Me.TxtDocumentoI.P_Defecto = CType(1, Byte)
        Me.TxtDocumentoI.P_Edicion = 1
        Me.TxtDocumentoI.P_HgiNavegar = Nothing
        Me.TxtDocumentoI.P_Muestra = True
        Me.TxtDocumentoI.P_Tabla = ""
        Me.TxtDocumentoI.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDocumentoI.Properties.Appearance.Options.UseFont = True
        Me.TxtDocumentoI.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDocumentoI.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDocumentoI.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDocumentoI.Size = New System.Drawing.Size(69, 20)
        Me.TxtDocumentoI.TabIndex = 3
        Me.TxtDocumentoI.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Turnos
        '
        Me.Turnos.Controls.Add(Me.TblCaja)
        Me.Turnos.Controls.Add(Me.HgiLabel3)
        Me.Turnos.Controls.Add(Me.DatFecha)
        Me.Turnos.Controls.Add(Me.TblTurno)
        Me.Turnos.Name = "Turnos"
        Me.Turnos.PageEnabled = False
        Me.Turnos.Size = New System.Drawing.Size(492, 174)
        Me.Turnos.Tag = "2"
        Me.Turnos.Text = "Turnos"
        '
        'TblCaja
        '
        Me.TblCaja._EsConsulta = False
        Me.TblCaja._EsGrid = False
        Me.TblCaja._EsPersonaliza = True
        Me.TblCaja._EsTactil = False
        Me.TblCaja.BackColor = System.Drawing.Color.Transparent
        Me.TblCaja.CampoClave1 = Nothing
        Me.TblCaja.CampoDes = Nothing
        Me.TblCaja.Location = New System.Drawing.Point(6, 58)
        Me.TblCaja.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblCaja.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblCaja.Name = "TblCaja"
        Me.TblCaja.P_Edicion = 1
        Me.TblCaja.P_STT = Nothing
        Me.TblCaja.P_Tooltip = Nothing
        Me.TblCaja.PReadOnly = False
        Me.TblCaja.Size = New System.Drawing.Size(409, 22)
        Me.TblCaja.TabIndex = 6
        Me.TblCaja.Tabla = "TblCajas"
        Me.TblCaja.titulo = "&Caja"
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.HgiLabel3.Appearance.Options.UseBackColor = True
        Me.HgiLabel3.Location = New System.Drawing.Point(6, 13)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = 1
        Me.HgiLabel3.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel3.TabIndex = 3
        Me.HgiLabel3.Text = "Fecha"
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(78, 15)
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
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(75, 20)
        Me.DatFecha.TabIndex = 4
        '
        'TblTurno
        '
        Me.TblTurno._EsConsulta = False
        Me.TblTurno._EsGrid = False
        Me.TblTurno._EsPersonaliza = True
        Me.TblTurno._EsTactil = False
        Me.TblTurno.BackColor = System.Drawing.Color.Transparent
        Me.TblTurno.CampoClave1 = Nothing
        Me.TblTurno.CampoDes = Nothing
        Me.TblTurno.Location = New System.Drawing.Point(6, 36)
        Me.TblTurno.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblTurno.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblTurno.Name = "TblTurno"
        Me.TblTurno.P_Edicion = 1
        Me.TblTurno.P_STT = Nothing
        Me.TblTurno.P_Tooltip = Nothing
        Me.TblTurno.PReadOnly = False
        Me.TblTurno.Size = New System.Drawing.Size(409, 22)
        Me.TblTurno.TabIndex = 5
        Me.TblTurno.Tabla = "TblTurnos"
        Me.TblTurno.titulo = "&Turno"
        '
        'FrmActivarDocumentos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(535, 291)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmActivarDocumentos"
        Me.Text = "Activacion de Documentos"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.Panel, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        CType(Me.RgrTipoDoc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumentoF.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDocumentoI.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Turnos.ResumeLayout(False)
        Me.Turnos.PerformLayout()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblTransaccion As FworkHgi.HgiComboTabla
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents RgrTipoDoc As FworkHgi.HgiRadioGrupo
    Friend WithEvents TxtDocumentoF As FworkHgi.HgiText
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents TxtDocumentoI As FworkHgi.HgiText
    Friend WithEvents Panel As HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Turnos As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents TblCaja As HgiComboTabla
    Friend WithEvents HgiLabel3 As HgiLabel
    Friend WithEvents DatFecha As HgiFecha
    Friend WithEvents TblTurno As HgiComboTabla
End Class
