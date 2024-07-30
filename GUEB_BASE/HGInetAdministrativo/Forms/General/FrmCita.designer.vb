<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCita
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCita))
        Me.HFin = New DevExpress.XtraEditors.TimeEdit()
        Me.HInicio = New DevExpress.XtraEditors.TimeEdit()
        Me.FFin = New DevExpress.XtraEditors.DateEdit()
        Me.Finicio = New DevExpress.XtraEditors.DateEdit()
        Me.lblEnd = New System.Windows.Forms.Label()
        Me.lblStart = New System.Windows.Forms.Label()
        Me.lblLabel = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.HgiComboEstado = New DevExpress.XtraScheduler.UI.AppointmentStatusEdit()
        Me.HgiComboClasificacion = New DevExpress.XtraScheduler.UI.AppointmentLabelEdit()
        Me.btnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.CmdOK = New DevExpress.XtraEditors.SimpleButton()
        Me.ChkTododia = New DevExpress.XtraEditors.CheckEdit()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.HgiComboRecurso = New DevExpress.XtraScheduler.UI.AppointmentResourceEdit()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.TblDependencia = New FworkHgi.HgiComboTabla()
        Me.HgiCTParametro1 = New FworkHgi.HgiComboTabla()
        Me.TblOportunidad = New FworkHgi.HgiComboTabla()
        Me.HgiCTActividad = New FworkHgi.HgiComboTabla()
        Me.ChkRecordar = New DevExpress.XtraEditors.CheckEdit()
        Me.HgiMemoDescripcion = New FworkHgi.HgiMemoText()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        Me.CmdFinalizar = New FworkHgi.HgiBoton()
        CType(Me.HFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HInicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FFin.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Finicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Finicio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiComboEstado.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiComboClasificacion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkTododia.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiComboRecurso.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkRecordar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiMemoDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'HFin
        '
        Me.HFin.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
        Me.HFin.EnterMoveNextControl = True
        Me.HFin.Location = New System.Drawing.Point(184, 152)
        Me.HFin.Name = "HFin"
        Me.HFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HFin.Size = New System.Drawing.Size(80, 20)
        Me.HFin.TabIndex = 10
        '
        'HInicio
        '
        Me.HInicio.EditValue = New Date(2006, 3, 28, 0, 0, 0, 0)
        Me.HInicio.EnterMoveNextControl = True
        Me.HInicio.Location = New System.Drawing.Point(184, 128)
        Me.HInicio.Name = "HInicio"
        Me.HInicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.HInicio.Size = New System.Drawing.Size(80, 20)
        Me.HInicio.TabIndex = 7
        '
        'FFin
        '
        Me.FFin.EditValue = New Date(2008, 11, 25, 0, 0, 0, 0)
        Me.FFin.EnterMoveNextControl = True
        Me.FFin.Location = New System.Drawing.Point(82, 151)
        Me.FFin.Name = "FFin"
        Me.FFin.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.FFin.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.FFin.Size = New System.Drawing.Size(96, 20)
        Me.FFin.TabIndex = 9
        '
        'Finicio
        '
        Me.Finicio.EditValue = New Date(2008, 11, 25, 0, 0, 0, 0)
        Me.Finicio.EnterMoveNextControl = True
        Me.Finicio.Location = New System.Drawing.Point(82, 127)
        Me.Finicio.Name = "Finicio"
        Me.Finicio.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Finicio.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.Finicio.Size = New System.Drawing.Size(96, 20)
        Me.Finicio.TabIndex = 6
        '
        'lblEnd
        '
        Me.lblEnd.Location = New System.Drawing.Point(9, 153)
        Me.lblEnd.Name = "lblEnd"
        Me.lblEnd.Size = New System.Drawing.Size(48, 18)
        Me.lblEnd.TabIndex = 8
        Me.lblEnd.Text = "Fin:"
        '
        'lblStart
        '
        Me.lblStart.Location = New System.Drawing.Point(9, 129)
        Me.lblStart.Name = "lblStart"
        Me.lblStart.Size = New System.Drawing.Size(56, 18)
        Me.lblStart.TabIndex = 5
        Me.lblStart.Text = "Inicio:"
        '
        'lblLabel
        '
        Me.lblLabel.Location = New System.Drawing.Point(9, 178)
        Me.lblLabel.Name = "lblLabel"
        Me.lblLabel.Size = New System.Drawing.Size(67, 18)
        Me.lblLabel.TabIndex = 11
        Me.lblLabel.Text = "Clasificar:"
        '
        'lblStatus
        '
        Me.lblStatus.Location = New System.Drawing.Point(286, 178)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(44, 18)
        Me.lblStatus.TabIndex = 17
        Me.lblStatus.Text = "Estado:"
        '
        'HgiComboEstado
        '
        Me.HgiComboEstado.EnterMoveNextControl = True
        Me.HgiComboEstado.Location = New System.Drawing.Point(336, 177)
        Me.HgiComboEstado.Name = "HgiComboEstado"
        Me.HgiComboEstado.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiComboEstado.Properties.DropDownRows = 11
        Me.HgiComboEstado.Size = New System.Drawing.Size(117, 20)
        Me.HgiComboEstado.TabIndex = 18
        '
        'HgiComboClasificacion
        '
        Me.HgiComboClasificacion.EnterMoveNextControl = True
        Me.HgiComboClasificacion.Location = New System.Drawing.Point(82, 177)
        Me.HgiComboClasificacion.Name = "HgiComboClasificacion"
        Me.HgiComboClasificacion.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiComboClasificacion.Properties.DropDownRows = 11
        Me.HgiComboClasificacion.Size = New System.Drawing.Size(182, 20)
        Me.HgiComboClasificacion.TabIndex = 12
        '
        'btnCancelar
        '
        Me.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancelar.Location = New System.Drawing.Point(205, 411)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(75, 27)
        Me.btnCancelar.TabIndex = 2
        Me.btnCancelar.Text = "Cancelar"
        '
        'CmdOK
        '
        Me.CmdOK.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.CmdOK.Enabled = False
        Me.CmdOK.Location = New System.Drawing.Point(317, 413)
        Me.CmdOK.Name = "CmdOK"
        Me.CmdOK.Size = New System.Drawing.Size(75, 27)
        Me.CmdOK.TabIndex = 3
        Me.CmdOK.Text = "OK"
        Me.CmdOK.Visible = False
        '
        'ChkTododia
        '
        Me.ChkTododia.Location = New System.Drawing.Point(287, 127)
        Me.ChkTododia.Name = "ChkTododia"
        Me.ChkTododia.Properties.Caption = "Todo el día"
        Me.ChkTododia.Size = New System.Drawing.Size(75, 19)
        Me.ChkTododia.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(9, 226)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(78, 18)
        Me.Label1.TabIndex = 19
        Me.Label1.Text = "Descripción:"
        '
        'HgiComboRecurso
        '
        Me.HgiComboRecurso.EnterMoveNextControl = True
        Me.HgiComboRecurso.Location = New System.Drawing.Point(82, 203)
        Me.HgiComboRecurso.Name = "HgiComboRecurso"
        Me.HgiComboRecurso.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.HgiComboRecurso.Size = New System.Drawing.Size(371, 20)
        Me.HgiComboRecurso.TabIndex = 14
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(9, 206)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(67, 17)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Recurso:"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.TblDependencia)
        Me.PanelPpal.Controls.Add(Me.HgiCTParametro1)
        Me.PanelPpal.Controls.Add(Me.TblOportunidad)
        Me.PanelPpal.Controls.Add(Me.HgiCTActividad)
        Me.PanelPpal.Controls.Add(Me.ChkRecordar)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.Label2)
        Me.PanelPpal.Controls.Add(Me.HgiMemoDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiComboRecurso)
        Me.PanelPpal.Controls.Add(Me.HgiComboClasificacion)
        Me.PanelPpal.Controls.Add(Me.HgiComboEstado)
        Me.PanelPpal.Controls.Add(Me.TblTercero)
        Me.PanelPpal.Controls.Add(Me.lblStatus)
        Me.PanelPpal.Controls.Add(Me.lblLabel)
        Me.PanelPpal.Controls.Add(Me.ChkTododia)
        Me.PanelPpal.Controls.Add(Me.lblStart)
        Me.PanelPpal.Controls.Add(Me.HFin)
        Me.PanelPpal.Controls.Add(Me.lblEnd)
        Me.PanelPpal.Controls.Add(Me.HInicio)
        Me.PanelPpal.Controls.Add(Me.Finicio)
        Me.PanelPpal.Controls.Add(Me.FFin)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Top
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(480, 403)
        Me.PanelPpal.TabIndex = 0
        '
        'TblDependencia
        '
        Me.TblDependencia._EsConsulta = False
        Me.TblDependencia._EsGrid = False
        Me.TblDependencia._EsPersonaliza = False
        Me.TblDependencia._EsTactil = False
        Me.TblDependencia.BackColor = System.Drawing.Color.Transparent
        Me.TblDependencia.CampoClave1 = Nothing
        Me.TblDependencia.CampoDes = Nothing
        Me.TblDependencia.Location = New System.Drawing.Point(11, 32)
        Me.TblDependencia.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblDependencia.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblDependencia.Name = "TblDependencia"
        Me.TblDependencia.P_Edicion = CType(1, Byte)
        Me.TblDependencia.P_STT = Nothing
        Me.TblDependencia.P_Tooltip = Nothing
        Me.TblDependencia.PReadOnly = False
        Me.TblDependencia.Size = New System.Drawing.Size(445, 20)
        Me.TblDependencia.TabIndex = 1
        Me.TblDependencia.Tabla = "TblVinculados"
        Me.TblDependencia.titulo = "&Dependencia"
        '
        'HgiCTParametro1
        '
        Me.HgiCTParametro1._EsConsulta = False
        Me.HgiCTParametro1._EsGrid = False
        Me.HgiCTParametro1._EsPersonaliza = False
        Me.HgiCTParametro1._EsTactil = False
        Me.HgiCTParametro1.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTParametro1.CampoClave1 = Nothing
        Me.HgiCTParametro1.CampoDes = Nothing
        Me.HgiCTParametro1.Location = New System.Drawing.Point(12, 101)
        Me.HgiCTParametro1.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTParametro1.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTParametro1.Name = "HgiCTParametro1"
        Me.HgiCTParametro1.P_Edicion = CType(1, Byte)
        Me.HgiCTParametro1.P_STT = Nothing
        Me.HgiCTParametro1.P_Tooltip = Nothing
        Me.HgiCTParametro1.PReadOnly = False
        Me.HgiCTParametro1.Size = New System.Drawing.Size(444, 20)
        Me.HgiCTParametro1.TabIndex = 4
        Me.HgiCTParametro1.Tabla = "TblCrmParametro3"
        Me.HgiCTParametro1.titulo = "Parametro1"
        '
        'TblOportunidad
        '
        Me.TblOportunidad._EsConsulta = False
        Me.TblOportunidad._EsGrid = False
        Me.TblOportunidad._EsPersonaliza = False
        Me.TblOportunidad._EsTactil = False
        Me.TblOportunidad.BackColor = System.Drawing.Color.Transparent
        Me.TblOportunidad.CampoClave1 = Nothing
        Me.TblOportunidad.CampoDes = "Nombre"
        Me.TblOportunidad.Location = New System.Drawing.Point(11, 55)
        Me.TblOportunidad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblOportunidad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblOportunidad.Name = "TblOportunidad"
        Me.TblOportunidad.P_Edicion = CType(1, Byte)
        Me.TblOportunidad.P_STT = Nothing
        Me.TblOportunidad.P_Tooltip = Nothing
        Me.TblOportunidad.PReadOnly = False
        Me.TblOportunidad.Size = New System.Drawing.Size(444, 20)
        Me.TblOportunidad.TabIndex = 2
        Me.TblOportunidad.Tabla = "TblOportunidades"
        Me.TblOportunidad.titulo = "Oportunidad:"
        '
        'HgiCTActividad
        '
        Me.HgiCTActividad._EsConsulta = False
        Me.HgiCTActividad._EsGrid = False
        Me.HgiCTActividad._EsPersonaliza = False
        Me.HgiCTActividad._EsTactil = False
        Me.HgiCTActividad.BackColor = System.Drawing.Color.Transparent
        Me.HgiCTActividad.CampoClave1 = Nothing
        Me.HgiCTActividad.CampoDes = Nothing
        Me.HgiCTActividad.Location = New System.Drawing.Point(12, 78)
        Me.HgiCTActividad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.HgiCTActividad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.HgiCTActividad.Name = "HgiCTActividad"
        Me.HgiCTActividad.P_Edicion = CType(1, Byte)
        Me.HgiCTActividad.P_STT = Nothing
        Me.HgiCTActividad.P_Tooltip = Nothing
        Me.HgiCTActividad.PReadOnly = False
        Me.HgiCTActividad.Size = New System.Drawing.Size(444, 20)
        Me.HgiCTActividad.TabIndex = 3
        Me.HgiCTActividad.Tabla = "TblActividades"
        Me.HgiCTActividad.titulo = "Actividad"
        '
        'ChkRecordar
        '
        Me.ChkRecordar.Location = New System.Drawing.Point(287, 150)
        Me.ChkRecordar.Name = "ChkRecordar"
        Me.ChkRecordar.Properties.Caption = "Recordar"
        Me.ChkRecordar.Size = New System.Drawing.Size(63, 19)
        Me.ChkRecordar.TabIndex = 16
        '
        'HgiMemoDescripcion
        '
        Me.HgiMemoDescripcion.Location = New System.Drawing.Point(9, 247)
        Me.HgiMemoDescripcion.Name = "HgiMemoDescripcion"
        Me.HgiMemoDescripcion.P_Defecto = CType(0, Byte)
        Me.HgiMemoDescripcion.P_HgiNavegar = Nothing
        Me.HgiMemoDescripcion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiMemoDescripcion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoDescripcion.Properties.Appearance.Options.UseBackColor = True
        Me.HgiMemoDescripcion.Properties.Appearance.Options.UseForeColor = True
        Me.HgiMemoDescripcion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiMemoDescripcion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoDescripcion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiMemoDescripcion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiMemoDescripcion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiMemoDescripcion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Black
        Me.HgiMemoDescripcion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiMemoDescripcion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiMemoDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiMemoDescripcion.Properties.LinesCount = 6
        Me.HgiMemoDescripcion.Size = New System.Drawing.Size(444, 144)
        Me.HgiMemoDescripcion.TabIndex = 20
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero._EsTactil = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(12, 10)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = CType(1, Byte)
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(444, 20)
        Me.TblTercero.TabIndex = 0
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero:"
        '
        'CmdFinalizar
        '
        Me.CmdFinalizar.DeshabilitaM = True
        Me.CmdFinalizar.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleRight
        Me.CmdFinalizar.Location = New System.Drawing.Point(60, 413)
        Me.CmdFinalizar.Name = "CmdFinalizar"
        Me.CmdFinalizar.Oculta = False
        Me.CmdFinalizar.P_Edicion = CType(1, Byte)
        Me.CmdFinalizar.Size = New System.Drawing.Size(73, 26)
        Me.CmdFinalizar.TabIndex = 1
        Me.CmdFinalizar.Text = "&Aceptar"
        '
        'FrmCita
        '
        Me.Appearance.BackColor = System.Drawing.Color.Gainsboro
        Me.Appearance.Options.UseBackColor = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(480, 448)
        Me.Controls.Add(Me.CmdFinalizar)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.CmdOK)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmCita"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Cita"
        CType(Me.HFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HInicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FFin.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FFin.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Finicio.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Finicio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiComboEstado.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiComboClasificacion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkTododia.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiComboRecurso.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.ChkRecordar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiMemoDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents HFin As DevExpress.XtraEditors.TimeEdit
    Private WithEvents HInicio As DevExpress.XtraEditors.TimeEdit
    Private WithEvents FFin As DevExpress.XtraEditors.DateEdit
    Private WithEvents Finicio As DevExpress.XtraEditors.DateEdit
    Private WithEvents lblEnd As System.Windows.Forms.Label
    Private WithEvents lblStart As System.Windows.Forms.Label
    Private WithEvents lblLabel As System.Windows.Forms.Label
    Private WithEvents lblStatus As System.Windows.Forms.Label
    Private WithEvents HgiComboEstado As DevExpress.XtraScheduler.UI.AppointmentStatusEdit
    Private WithEvents HgiComboClasificacion As DevExpress.XtraScheduler.UI.AppointmentLabelEdit
    Private WithEvents btnCancelar As DevExpress.XtraEditors.SimpleButton
    Private WithEvents CmdOK As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ChkTododia As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents HgiMemoDescripcion As FworkHgi.HgiMemoText
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Private WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents HgiComboRecurso As DevExpress.XtraScheduler.UI.AppointmentResourceEdit
    Private WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents ChkRecordar As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents HgiCTActividad As FworkHgi.HgiComboTabla
    Friend WithEvents TblOportunidad As FworkHgi.HgiComboTabla
    Friend WithEvents CmdFinalizar As FworkHgi.HgiBoton
    Friend WithEvents HgiCTParametro1 As FworkHgi.HgiComboTabla
    Friend WithEvents TblDependencia As FworkHgi.HgiComboTabla
End Class
