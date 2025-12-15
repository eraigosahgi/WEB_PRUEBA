Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultas
    Inherits System.Windows.Forms.Form
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultas))
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel()
        Me.CmdEliminar = New System.Windows.Forms.Button()
        Me.CmdGrabar = New System.Windows.Forms.Button()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.CmdActualizaDatos1 = New FworkHgi.HgiBoton()
        Me.CmdConsulta1 = New FworkHgi.HgiBoton()
        Me.TxtConsulta = New FworkHgi.HgiMemoText()
        Me.CboConsulta = New FworkHgi.HgiCombo()
        Me.BtnExportar = New FworkHgi.HgiBoton()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPPal.SuspendLayout()
        CType(Me.TxtConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboConsulta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.AutoGuardar = False
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(12, 189)
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(767, 264)
        Me.DgrDetalle.SoloLectura = False
        Me.DgrDetalle.SoloLecturaW = False
        Me.DgrDetalle.TabIndex = 21
        Me.DgrDetalle.TeclaMaestro = False
        Me.DgrDetalle.Titulo = Nothing
        Me.DgrDetalle.ValidaCeros = True
        '
        'PanelPPal
        '
        Me.PanelPPal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPPal.Border = True
        Me.PanelPPal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPPal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPPal.Controls.Add(Me.BtnExportar)
        Me.PanelPPal.Controls.Add(Me.CmdEliminar)
        Me.PanelPPal.Controls.Add(Me.CmdGrabar)
        Me.PanelPPal.Controls.Add(Me.DgrDetalle)
        Me.PanelPPal.Controls.Add(Me.HgiLabel1)
        Me.PanelPPal.Controls.Add(Me.CmdActualizaDatos1)
        Me.PanelPPal.Controls.Add(Me.CmdConsulta1)
        Me.PanelPPal.Controls.Add(Me.TxtConsulta)
        Me.PanelPPal.Controls.Add(Me.CboConsulta)
        Me.PanelPPal.CornerRadius = 20
        Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPPal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelPPal.Gradient = True
        Me.PanelPPal.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        Me.PanelPPal.GradientOffset = 1.0!
        Me.PanelPPal.GradientSize = New System.Drawing.Size(0, 0)
        Me.PanelPPal.GradientWrapMode = System.Drawing.Drawing2D.WrapMode.Tile
        Me.PanelPPal.Grayscale = False
        Me.PanelPPal.Image = Nothing
        Me.PanelPPal.ImageAlpha = 75
        Me.PanelPPal.ImagePadding = New System.Windows.Forms.Padding(5)
        Me.PanelPPal.ImagePosition = Dna2.Forms.ImagePosition.BottomRight
        Me.PanelPPal.ImageSize = New System.Drawing.Size(48, 48)
        Me.PanelPPal.Location = New System.Drawing.Point(0, 0)
        Me.PanelPPal.Name = "PanelPPal"
        Me.PanelPPal.Rounded = True
        Me.PanelPPal.Size = New System.Drawing.Size(827, 523)
        Me.PanelPPal.TabIndex = 22
        '
        'CmdEliminar
        '
        Me.CmdEliminar.Enabled = False
        Me.CmdEliminar.Image = Global.FworkHgi.My.Resources.Resources.delete
        Me.CmdEliminar.Location = New System.Drawing.Point(494, 22)
        Me.CmdEliminar.Name = "CmdEliminar"
        Me.CmdEliminar.Size = New System.Drawing.Size(31, 20)
        Me.CmdEliminar.TabIndex = 30
        Me.CmdEliminar.TabStop = False
        Me.CmdEliminar.UseVisualStyleBackColor = True
        '
        'CmdGrabar
        '
        Me.CmdGrabar.Enabled = False
        Me.CmdGrabar.Image = Global.FworkHgi.My.Resources.Resources.save
        Me.CmdGrabar.Location = New System.Drawing.Point(456, 22)
        Me.CmdGrabar.Name = "CmdGrabar"
        Me.CmdGrabar.Size = New System.Drawing.Size(31, 21)
        Me.CmdGrabar.TabIndex = 29
        Me.CmdGrabar.TabStop = False
        Me.CmdGrabar.UseVisualStyleBackColor = True
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Location = New System.Drawing.Point(9, 6)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(42, 13)
        Me.HgiLabel1.TabIndex = 28
        Me.HgiLabel1.Text = "Consulta"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CmdActualizaDatos1
        '
        Me.CmdActualizaDatos1.DeshabilitaM = True
        Me.CmdActualizaDatos1.Enabled = False
        Me.CmdActualizaDatos1.Location = New System.Drawing.Point(752, 151)
        Me.CmdActualizaDatos1.Name = "CmdActualizaDatos1"
        Me.CmdActualizaDatos1.Oculta = False
        Me.CmdActualizaDatos1.P_Edicion = CType(1, Byte)
        Me.CmdActualizaDatos1.Size = New System.Drawing.Size(63, 32)
        Me.CmdActualizaDatos1.TabIndex = 27
        Me.CmdActualizaDatos1.Text = "Grabar"
        Me.CmdActualizaDatos1.Visible = False
        '
        'CmdConsulta1
        '
        Me.CmdConsulta1.DeshabilitaM = True
        Me.CmdConsulta1.Enabled = False
        Me.CmdConsulta1.Location = New System.Drawing.Point(576, 12)
        Me.CmdConsulta1.Name = "CmdConsulta1"
        Me.CmdConsulta1.Oculta = False
        Me.CmdConsulta1.P_Edicion = CType(1, Byte)
        Me.CmdConsulta1.Size = New System.Drawing.Size(63, 33)
        Me.CmdConsulta1.TabIndex = 26
        Me.CmdConsulta1.Text = "Ejecutar"
        '
        'TxtConsulta
        '
        Me.TxtConsulta.ImeMode = System.Windows.Forms.ImeMode.Disable
        Me.TxtConsulta.Location = New System.Drawing.Point(12, 48)
        Me.TxtConsulta.Name = "TxtConsulta"
        Me.TxtConsulta.P_Defecto = CType(0, Byte)
        Me.TxtConsulta.P_HgiNavegar = Nothing
        Me.TxtConsulta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtConsulta.Properties.Appearance.Options.UseFont = True
        Me.TxtConsulta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtConsulta.Properties.LinesCount = 6
        Me.TxtConsulta.Size = New System.Drawing.Size(728, 135)
        Me.TxtConsulta.TabIndex = 23
        '
        'CboConsulta
        '
        Me.CboConsulta.EnterMoveNextControl = True
        Me.CboConsulta.Location = New System.Drawing.Point(12, 22)
        Me.CboConsulta.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboConsulta.Name = "CboConsulta"
        Me.CboConsulta.P_Defecto = CType(0, Byte)
        Me.CboConsulta.P_Edicion = CType(1, Byte)
        Me.CboConsulta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboConsulta.Properties.Appearance.Options.UseFont = True
        Me.CboConsulta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboConsulta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboConsulta.Size = New System.Drawing.Size(436, 20)
        Me.CboConsulta.TabIndex = 22
        Me.CboConsulta.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'BtnExportar
        '
        Me.BtnExportar.DeshabilitaM = True
        Me.BtnExportar.Enabled = False
        Me.BtnExportar.Location = New System.Drawing.Point(659, 12)
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Oculta = False
        Me.BtnExportar.P_Edicion = CType(1, Byte)
        Me.BtnExportar.Size = New System.Drawing.Size(63, 33)
        Me.BtnExportar.TabIndex = 31
        Me.BtnExportar.Text = "Exportar"
        '
        'FrmConsultas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(827, 523)
        Me.Controls.Add(Me.PanelPPal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmConsultas"
        Me.Text = "Consultas"
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPPal.ResumeLayout(False)
        Me.PanelPPal.PerformLayout()
        CType(Me.TxtConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboConsulta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtConsulta As FworkHgi.HgiMemoText
    Friend WithEvents CboConsulta As FworkHgi.HgiCombo
    Friend WithEvents CmdConsulta1 As FworkHgi.HgiBoton
    Friend WithEvents CmdActualizaDatos1 As FworkHgi.HgiBoton
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Public WithEvents CmdEliminar As System.Windows.Forms.Button
    Public WithEvents CmdGrabar As System.Windows.Forms.Button
    Friend WithEvents BtnExportar As FworkHgi.HgiBoton
End Class
