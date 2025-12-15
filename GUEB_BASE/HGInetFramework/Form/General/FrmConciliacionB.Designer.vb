<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConciliacionB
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
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel
        Me.GrInformeBanco = New FworkHgi.HgiGroup
        Me.Intervalo = New FworkHgi.IntervaloReporte
        Me.CmdBanco = New DevExpress.XtraEditors.SimpleButton
        Me.HgiGroup2 = New FworkHgi.HgiGroup
        Me.ChkSoloDiferencias = New FworkHgi.HgiCheck
        Me.Generar = New DevExpress.XtraEditors.SimpleButton
        Me.HgiLabel1 = New FworkHgi.HgiLabel
        Me.ChkRecalcula = New FworkHgi.HgiCheck
        Me.Orden = New FworkHgi.HgiCombo
        Me.Banco = New FworkHgi.HgiComboTabla
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl
        Me.PanelPpal.SuspendLayout()
        Me.GrInformeBanco.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.ChkSoloDiferencias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Orden.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.GrInformeBanco)
        Me.PanelPpal.Controls.Add(Me.HgiGroup2)
        Me.PanelPpal.Controls.Add(Me.Banco)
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
        Me.PanelPpal.Location = New System.Drawing.Point(6, 57)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(571, 425)
        Me.PanelPpal.TabIndex = 33
        '
        'GrInformeBanco
        '
        Me.GrInformeBanco.Controls.Add(Me.Intervalo)
        Me.GrInformeBanco.Controls.Add(Me.CmdBanco)
        Me.GrInformeBanco.Location = New System.Drawing.Point(183, 38)
        Me.GrInformeBanco.Name = "GrInformeBanco"
        Me.GrInformeBanco.Size = New System.Drawing.Size(184, 131)
        Me.GrInformeBanco.TabIndex = 23
        Me.GrInformeBanco.TabStop = False
        Me.GrInformeBanco.Text = "Informe"
        Me.GrInformeBanco.Visible = False
        '
        'Intervalo
        '
        Me.Intervalo.Location = New System.Drawing.Point(6, 13)
        Me.Intervalo.MaximumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.MinimumSize = New System.Drawing.Size(178, 85)
        Me.Intervalo.Name = "Intervalo"
        Me.Intervalo.Size = New System.Drawing.Size(178, 85)
        Me.Intervalo.TabIndex = 24
        '
        'CmdBanco
        '
        Me.CmdBanco.Location = New System.Drawing.Point(81, 101)
        Me.CmdBanco.Name = "CmdBanco"
        Me.CmdBanco.Size = New System.Drawing.Size(96, 24)
        Me.CmdBanco.TabIndex = 20
        Me.CmdBanco.Text = "Banco"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.ChkSoloDiferencias)
        Me.HgiGroup2.Controls.Add(Me.Generar)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup2.Controls.Add(Me.ChkRecalcula)
        Me.HgiGroup2.Controls.Add(Me.Orden)
        Me.HgiGroup2.Location = New System.Drawing.Point(3, 38)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.Size = New System.Drawing.Size(170, 131)
        Me.HgiGroup2.TabIndex = 22
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Conciliacion"
        '
        'ChkSoloDiferencias
        '
        Me.ChkSoloDiferencias.EditValue = True
        Me.ChkSoloDiferencias.Location = New System.Drawing.Point(6, 11)
        Me.ChkSoloDiferencias.Name = "ChkSoloDiferencias"
        Me.ChkSoloDiferencias.Properties.Caption = "Solo Diferencias"
        Me.ChkSoloDiferencias.Size = New System.Drawing.Size(95, 19)
        Me.ChkSoloDiferencias.TabIndex = 16
        '
        'Generar
        '
        Me.Generar.Location = New System.Drawing.Point(59, 101)
        Me.Generar.Name = "Generar"
        Me.Generar.Size = New System.Drawing.Size(96, 24)
        Me.Generar.TabIndex = 15
        Me.Generar.Text = "Generar"
        '
        'HgiLabel1
        '
        Me.HgiLabel1.AutoSize = True
        Me.HgiLabel1.Location = New System.Drawing.Point(5, 56)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(37, 20)
        Me.HgiLabel1.TabIndex = 19
        Me.HgiLabel1.Text = "Orden"

        '
        'ChkRecalcula
        '
        Me.ChkRecalcula.EditValue = True
        Me.ChkRecalcula.Location = New System.Drawing.Point(6, 35)
        Me.ChkRecalcula.Name = "ChkRecalcula"
        Me.ChkRecalcula.Properties.Caption = "Recalcula"
        Me.ChkRecalcula.Size = New System.Drawing.Size(95, 19)
        Me.ChkRecalcula.TabIndex = 17
        '
        'Orden
        '
        Me.Orden.EditValue = "Fecha"
        Me.Orden.EnterMoveNextControl = True
        Me.Orden.Location = New System.Drawing.Point(64, 56)
        Me.Orden.MinimumSize = New System.Drawing.Size(0, 20)
        Me.Orden.Name = "Orden"
        Me.Orden.P_Defecto = CType(0, Byte)
        Me.Orden.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.Orden.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Orden.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.Orden.Properties.Appearance.Options.UseBackColor = True
        Me.Orden.Properties.Appearance.Options.UseFont = True
        Me.Orden.Properties.Appearance.Options.UseForeColor = True
        Me.Orden.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.Orden.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.Orden.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.Orden.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.Orden.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.Orden.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.Orden.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.Orden.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.Orden.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.Orden.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.Orden.Properties.Items.AddRange(New Object() {"Fecha", "Vr Extracto", "Vr Mvto", "Ninguno"})
        Me.Orden.Size = New System.Drawing.Size(91, 20)
        Me.Orden.TabIndex = 18
        Me.Orden.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Banco
        '
        Me.Banco._EsConsulta = False
        Me.Banco._EsGrid = False
        Me.Banco.BackColor = System.Drawing.Color.Transparent
        Me.Banco.CampoClave1 = Nothing
        Me.Banco.CampoDes = Nothing
        Me.Banco.Location = New System.Drawing.Point(3, 3)
        Me.Banco.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Banco.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Banco.Name = "Banco"
        Me.Banco.PReadOnly = False
        Me.Banco.Size = New System.Drawing.Size(432, 20)
        Me.Banco.TabIndex = 0
        Me.Banco.Tabla = "TblBancos"
        Me.Banco.titulo = "Banco"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(6, 5)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(571, 35)
        Me.PanelTitulo.TabIndex = 32
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmConciliacionB
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(700, 486)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Name = "FrmConciliacionB"
        Me.Text = "Conciliacion Bancaria"
        Me.PanelPpal.ResumeLayout(False)
        Me.GrInformeBanco.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.ChkSoloDiferencias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Orden.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents Intervalo As FworkHgi.IntervaloReporte
    Friend WithEvents GrInformeBanco As FworkHgi.HgiGroup
    Friend WithEvents CmdBanco As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents ChkSoloDiferencias As FworkHgi.HgiCheck
    Friend WithEvents Generar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents ChkRecalcula As FworkHgi.HgiCheck
    Friend WithEvents Orden As FworkHgi.HgiCombo
    Friend WithEvents Banco As FworkHgi.HgiComboTabla
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
End Class
