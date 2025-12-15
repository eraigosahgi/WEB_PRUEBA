<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmCambioMvto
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
		Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmCambioMvto))
		Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
		Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
		Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
		Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
		Me.RgHistorico = New FworkHgi.HgiRadioGrupo()
		Me.HgiLabel1 = New FworkHgi.HgiLabel()
		Me.TblTabla = New FworkHgi.HgiCombo()
		Me.ChkEliminar = New FworkHgi.HgiCheck()
		Me.TblCambiaPor = New FworkHgi.HgiComboTabla()
		Me.TblActual = New FworkHgi.HgiComboTabla()
		Me.LblLote = New FworkHgi.HgiLabel()
		Me.TblCambiaLotePor = New FworkHgi.HgiComboTabla()
		Me.TblLoteActual = New FworkHgi.HgiComboTabla()
		Me.PanelTitulo.SuspendLayout()
		Me.PanelPpal.SuspendLayout()
		CType(Me.RgHistorico.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.TblTabla.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
		CType(Me.ChkEliminar.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
		Me.PanelTitulo.Location = New System.Drawing.Point(3, 4)
		Me.PanelTitulo.Name = "PanelTitulo"
		Me.PanelTitulo.Rounded = True
		Me.PanelTitulo.Size = New System.Drawing.Size(505, 35)
		Me.PanelTitulo.TabIndex = 0
		'
		'BtnAceptar
		'
		Me.BtnAceptar.Location = New System.Drawing.Point(384, 73)
		Me.BtnAceptar.Name = "BtnAceptar"
		Me.BtnAceptar.Size = New System.Drawing.Size(103, 24)
		Me.BtnAceptar.TabIndex = 7
		Me.BtnAceptar.Text = "Aceptar"
		'
		'PanelPpal
		'
		Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
		Me.PanelPpal.Border = True
		Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
		Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
		Me.PanelPpal.Controls.Add(Me.LblLote)
		Me.PanelPpal.Controls.Add(Me.RgHistorico)
		Me.PanelPpal.Controls.Add(Me.HgiLabel1)
		Me.PanelPpal.Controls.Add(Me.TblTabla)
		Me.PanelPpal.Controls.Add(Me.ChkEliminar)
		Me.PanelPpal.Controls.Add(Me.TblCambiaPor)
		Me.PanelPpal.Controls.Add(Me.TblActual)
		Me.PanelPpal.Controls.Add(Me.BtnAceptar)
		Me.PanelPpal.Controls.Add(Me.TblCambiaLotePor)
		Me.PanelPpal.Controls.Add(Me.TblLoteActual)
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
		Me.PanelPpal.Location = New System.Drawing.Point(3, 39)
		Me.PanelPpal.Name = "PanelPpal"
		Me.PanelPpal.Rounded = True
		Me.PanelPpal.Size = New System.Drawing.Size(505, 145)
		Me.PanelPpal.TabIndex = 1
		'
		'RgHistorico
		'
		Me.RgHistorico.DeshabilitaM = True
		Me.RgHistorico.EditValue = CType(0, Short)
		Me.RgHistorico.Location = New System.Drawing.Point(81, 72)
		Me.RgHistorico.Name = "RgHistorico"
		Me.RgHistorico.P_Edicion = CType(1, Byte)
		Me.RgHistorico.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
		Me.RgHistorico.Properties.Appearance.Options.UseBackColor = True
		Me.RgHistorico.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Periodo"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(1, Short), "Año"), New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(2, Short), "Historico")})
		Me.RgHistorico.Size = New System.Drawing.Size(81, 55)
		Me.RgHistorico.TabIndex = 9
		'
		'HgiLabel1
		'
		Me.HgiLabel1.Location = New System.Drawing.Point(7, 10)
		Me.HgiLabel1.Name = "HgiLabel1"
		Me.HgiLabel1.P_Defecto = CType(0, Byte)
		Me.HgiLabel1.P_Edicion = CType(1, Byte)
		Me.HgiLabel1.Size = New System.Drawing.Size(26, 13)
		Me.HgiLabel1.TabIndex = 0
		Me.HgiLabel1.Text = "Tabla"
		Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		'
		'TblTabla
		'
		Me.TblTabla.EnterMoveNextControl = True
		Me.TblTabla.Location = New System.Drawing.Point(81, 4)
		Me.TblTabla.MinimumSize = New System.Drawing.Size(0, 20)
		Me.TblTabla.Name = "TblTabla"
		Me.TblTabla.P_Defecto = CType(0, Byte)
		Me.TblTabla.P_Edicion = CType(1, Byte)
		Me.TblTabla.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
		Me.TblTabla.Properties.Appearance.Options.UseFont = True
		Me.TblTabla.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
		Me.TblTabla.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
		Me.TblTabla.Properties.Items.AddRange(New Object() {"PlanContable", "Terceros"})
		Me.TblTabla.Properties.Sorted = True
		Me.TblTabla.Size = New System.Drawing.Size(144, 20)
		Me.TblTabla.TabIndex = 1
		Me.TblTabla.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
		'
		'ChkEliminar
		'
		Me.ChkEliminar.DeshabilitaM = True
		Me.ChkEliminar.Location = New System.Drawing.Point(8, 73)
		Me.ChkEliminar.Name = "ChkEliminar"
		Me.ChkEliminar.P_Edicion = CType(1, Byte)
		Me.ChkEliminar.Properties.AutoHeight = False
		Me.ChkEliminar.Properties.AutoWidth = True
		Me.ChkEliminar.Properties.Caption = "Eliminar"
		Me.ChkEliminar.Size = New System.Drawing.Size(58, 19)
		Me.ChkEliminar.TabIndex = 6
		'
		'TblCambiaPor
		'
		Me.TblCambiaPor._EsConsulta = False
		Me.TblCambiaPor._EsGrid = False
		Me.TblCambiaPor._EsPersonaliza = False
		Me.TblCambiaPor._EsTactil = False
		Me.TblCambiaPor.BackColor = System.Drawing.Color.Transparent
		Me.TblCambiaPor.CampoClave1 = Nothing
		Me.TblCambiaPor.CampoDes = Nothing
		Me.TblCambiaPor.Location = New System.Drawing.Point(8, 47)
		Me.TblCambiaPor.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCambiaPor.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCambiaPor.Name = "TblCambiaPor"
		Me.TblCambiaPor.P_Edicion = CType(1, Byte)
		Me.TblCambiaPor.P_STT = Nothing
		Me.TblCambiaPor.P_Tooltip = Nothing
		Me.TblCambiaPor.PReadOnly = False
		Me.TblCambiaPor.Size = New System.Drawing.Size(346, 20)
		Me.TblCambiaPor.TabIndex = 3
		Me.TblCambiaPor.Tabla = "TblTerceros"
		Me.TblCambiaPor.titulo = "Cambia por"
		'
		'TblActual
		'
		Me.TblActual._EsConsulta = False
		Me.TblActual._EsGrid = False
		Me.TblActual._EsPersonaliza = False
		Me.TblActual._EsTactil = False
		Me.TblActual.BackColor = System.Drawing.Color.Transparent
		Me.TblActual.CampoClave1 = Nothing
		Me.TblActual.CampoDes = Nothing
		Me.TblActual.Location = New System.Drawing.Point(8, 26)
		Me.TblActual.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblActual.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblActual.Name = "TblActual"
		Me.TblActual.P_Edicion = CType(1, Byte)
		Me.TblActual.P_STT = Nothing
		Me.TblActual.P_Tooltip = Nothing
		Me.TblActual.PReadOnly = False
		Me.TblActual.Size = New System.Drawing.Size(346, 20)
		Me.TblActual.TabIndex = 2
		Me.TblActual.Tabla = "TblTerceros"
		Me.TblActual.titulo = "Actual"
		'
		'LblLote
		'
		Me.LblLote.Location = New System.Drawing.Point(425, 10)
		Me.LblLote.Name = "LblLote"
		Me.LblLote.P_Defecto = CType(0, Byte)
		Me.LblLote.P_Edicion = CType(1, Byte)
		Me.LblLote.Size = New System.Drawing.Size(21, 13)
		Me.LblLote.TabIndex = 10
		Me.LblLote.Text = "Lote"
		Me.LblLote.TextAlign = System.Drawing.ContentAlignment.BottomLeft
		Me.LblLote.Visible = False
		'
		'TblCambiaLotePor
		'
		Me.TblCambiaLotePor._EsConsulta = False
		Me.TblCambiaLotePor._EsGrid = False
		Me.TblCambiaLotePor._EsPersonaliza = False
		Me.TblCambiaLotePor._EsTactil = False
		Me.TblCambiaLotePor.BackColor = System.Drawing.Color.Transparent
		Me.TblCambiaLotePor.CampoClave1 = Nothing
		Me.TblCambiaLotePor.CampoDes = Nothing
		Me.TblCambiaLotePor.Location = New System.Drawing.Point(301, 47)
		Me.TblCambiaLotePor.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblCambiaLotePor.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblCambiaLotePor.Name = "TblCambiaLotePor"
		Me.TblCambiaLotePor.P_Edicion = CType(1, Byte)
		Me.TblCambiaLotePor.P_STT = Nothing
		Me.TblCambiaLotePor.P_Tooltip = Nothing
		Me.TblCambiaLotePor.PReadOnly = False
		Me.TblCambiaLotePor.Size = New System.Drawing.Size(201, 20)
		Me.TblCambiaLotePor.TabIndex = 5
		Me.TblCambiaLotePor.Tabla = "TblLotes"
		Me.TblCambiaLotePor.titulo = ""
		Me.TblCambiaLotePor.Visible = False
		'
		'TblLoteActual
		'
		Me.TblLoteActual._EsConsulta = False
		Me.TblLoteActual._EsGrid = False
		Me.TblLoteActual._EsPersonaliza = False
		Me.TblLoteActual._EsTactil = False
		Me.TblLoteActual.BackColor = System.Drawing.Color.Transparent
		Me.TblLoteActual.CampoClave1 = Nothing
		Me.TblLoteActual.CampoDes = Nothing
		Me.TblLoteActual.Location = New System.Drawing.Point(301, 26)
		Me.TblLoteActual.MaximumSize = New System.Drawing.Size(500, 20)
		Me.TblLoteActual.MinimumSize = New System.Drawing.Size(150, 20)
		Me.TblLoteActual.Name = "TblLoteActual"
		Me.TblLoteActual.P_Edicion = CType(1, Byte)
		Me.TblLoteActual.P_STT = Nothing
		Me.TblLoteActual.P_Tooltip = Nothing
		Me.TblLoteActual.PReadOnly = False
		Me.TblLoteActual.Size = New System.Drawing.Size(201, 20)
		Me.TblLoteActual.TabIndex = 4
		Me.TblLoteActual.Tabla = "TblLotes"
		Me.TblLoteActual.titulo = ""
		Me.TblLoteActual.Visible = False
		'
		'FrmCambioMvto
		'
		Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
		Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
		Me.ClientSize = New System.Drawing.Size(512, 187)
		Me.Controls.Add(Me.PanelPpal)
		Me.Controls.Add(Me.PanelTitulo)
		Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
		Me.MaximizeBox = False
		Me.MinimizeBox = False
		Me.Name = "FrmCambioMvto"
		Me.Text = "Cambio Movimiento"
		Me.PanelTitulo.ResumeLayout(False)
		Me.PanelTitulo.PerformLayout()
		Me.PanelPpal.ResumeLayout(False)
		Me.PanelPpal.PerformLayout()
		CType(Me.RgHistorico.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.TblTabla.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		CType(Me.ChkEliminar.Properties, System.ComponentModel.ISupportInitialize).EndInit()
		Me.ResumeLayout(False)

	End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents TblActual As FworkHgi.HgiComboTabla
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TblCambiaPor As FworkHgi.HgiComboTabla
    Friend WithEvents ChkEliminar As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents TblTabla As FworkHgi.HgiCombo
	Friend WithEvents RgHistorico As FworkHgi.HgiRadioGrupo
	Friend WithEvents LblLote As FworkHgi.HgiLabel
	Friend WithEvents TblCambiaLotePor As FworkHgi.HgiComboTabla
	Friend WithEvents TblLoteActual As FworkHgi.HgiComboTabla
End Class
