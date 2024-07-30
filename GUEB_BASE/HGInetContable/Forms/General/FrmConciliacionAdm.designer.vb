<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConciliacionAdm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConciliacionAdm))
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.CmdImprimir = New FworkHgi.HgiBoton()
        Me.CmdConciliar = New FworkHgi.HgiBoton()
        Me.GrupoReporte = New FworkHgi.GruposReporte()
        Me.ChkRecalcula = New FworkHgi.HgiCheck()
        Me.TblCuentaHasta = New FworkHgi.HgiComboTabla()
        Me.TblCuentaDesde = New FworkHgi.HgiComboTabla()
        Me.ChkSigno = New FworkHgi.HgiCheck()
        Me.ChkSoloDiferencias = New FworkHgi.HgiCheck()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CboItem = New FworkHgi.HgiCombo()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSigno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSoloDiferencias.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboItem.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 12)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(658, 35)
        Me.PanelTitulo.TabIndex = 23
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.CmdImprimir)
        Me.PanelPpal.Controls.Add(Me.CmdConciliar)
        Me.PanelPpal.Controls.Add(Me.GroupBox2)
        Me.PanelPpal.Controls.Add(Me.GroupBox1)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.CboItem)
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
        Me.PanelPpal.Location = New System.Drawing.Point(12, 64)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(658, 425)
        Me.PanelPpal.TabIndex = 29
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GrupoReporte)
        Me.GroupBox2.Location = New System.Drawing.Point(6, 144)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(630, 168)
        Me.GroupBox2.TabIndex = 23
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Filtros y Agrupamiento"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkRecalcula)
        Me.GroupBox1.Controls.Add(Me.TblCuentaHasta)
        Me.GroupBox1.Controls.Add(Me.TblCuentaDesde)
        Me.GroupBox1.Controls.Add(Me.ChkSigno)
        Me.GroupBox1.Controls.Add(Me.ChkSoloDiferencias)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 45)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(395, 93)
        Me.GroupBox1.TabIndex = 22
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Contable"
        '
        'CmdImprimir
        '
        Me.CmdImprimir.Location = New System.Drawing.Point(485, 324)
        Me.CmdImprimir.Name = "CmdImprimir"
        Me.CmdImprimir.Oculta = False
        Me.CmdImprimir.P_Edicion = CType(1, Byte)
        Me.CmdImprimir.Size = New System.Drawing.Size(68, 26)
        Me.CmdImprimir.TabIndex = 25
        Me.CmdImprimir.Text = "Imprimir"
        '
        'CmdConciliar
        '
        Me.CmdConciliar.Location = New System.Drawing.Point(485, 114)
        Me.CmdConciliar.Name = "CmdConciliar"
        Me.CmdConciliar.Oculta = False
        Me.CmdConciliar.P_Edicion = CType(1, Byte)
        Me.CmdConciliar.Size = New System.Drawing.Size(68, 26)
        Me.CmdConciliar.TabIndex = 24
        Me.CmdConciliar.Text = "Conciliar"
        Me.CmdConciliar.Visible = False
        '
        'GrupoReporte
        '
        Me.GrupoReporte.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrupoReporte.Location = New System.Drawing.Point(3, 17)
        Me.GrupoReporte.Name = "GrupoReporte"
        Me.GrupoReporte.Size = New System.Drawing.Size(624, 148)
        Me.GrupoReporte.TabIndex = 0
        '
        'ChkRecalcula
        '
        Me.ChkRecalcula.EditValue = True
        Me.ChkRecalcula.Location = New System.Drawing.Point(268, 71)
        Me.ChkRecalcula.Name = "ChkRecalcula"
        Me.ChkRecalcula.P_Edicion = CType(1, Byte)
        Me.ChkRecalcula.Properties.Caption = "Recalcula"
        Me.ChkRecalcula.Size = New System.Drawing.Size(95, 19)
        Me.ChkRecalcula.TabIndex = 20
        '
        'TblCuentaHasta
        '
        Me.TblCuentaHasta._EsConsulta = True
        Me.TblCuentaHasta._EsGrid = False
        Me.TblCuentaHasta._EsPersonaliza = False
        Me.TblCuentaHasta.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaHasta.CampoClave1 = Nothing
        Me.TblCuentaHasta.CampoDes = Nothing
        Me.TblCuentaHasta.Location = New System.Drawing.Point(8, 41)
        Me.TblCuentaHasta.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaHasta.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaHasta.Name = "TblCuentaHasta"
        Me.TblCuentaHasta.P_Edicion = CType(1, Byte)
        Me.TblCuentaHasta.PReadOnly = False
        Me.TblCuentaHasta.Size = New System.Drawing.Size(355, 20)
        Me.TblCuentaHasta.TabIndex = 19
        Me.TblCuentaHasta.Tabla = "TblPlanContable"
        Me.TblCuentaHasta.titulo = "Hasta"
        '
        'TblCuentaDesde
        '
        Me.TblCuentaDesde._EsConsulta = True
        Me.TblCuentaDesde._EsGrid = False
        Me.TblCuentaDesde._EsPersonaliza = False
        Me.TblCuentaDesde.BackColor = System.Drawing.Color.Transparent
        Me.TblCuentaDesde.CampoClave1 = Nothing
        Me.TblCuentaDesde.CampoDes = Nothing
        Me.TblCuentaDesde.Location = New System.Drawing.Point(8, 18)
        Me.TblCuentaDesde.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCuentaDesde.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCuentaDesde.Name = "TblCuentaDesde"
        Me.TblCuentaDesde.P_Edicion = CType(1, Byte)
        Me.TblCuentaDesde.PReadOnly = False
        Me.TblCuentaDesde.Size = New System.Drawing.Size(355, 20)
        Me.TblCuentaDesde.TabIndex = 18
        Me.TblCuentaDesde.Tabla = "TblPlanContable"
        Me.TblCuentaDesde.titulo = "Desde"
        '
        'ChkSigno
        '
        Me.ChkSigno.Location = New System.Drawing.Point(6, 71)
        Me.ChkSigno.Name = "ChkSigno"
        Me.ChkSigno.P_Edicion = CType(1, Byte)
        Me.ChkSigno.Properties.Caption = "Negativo"
        Me.ChkSigno.Size = New System.Drawing.Size(95, 19)
        Me.ChkSigno.TabIndex = 17
        '
        'ChkSoloDiferencias
        '
        Me.ChkSoloDiferencias.EditValue = True
        Me.ChkSoloDiferencias.Location = New System.Drawing.Point(126, 71)
        Me.ChkSoloDiferencias.Name = "ChkSoloDiferencias"
        Me.ChkSoloDiferencias.P_Edicion = CType(1, Byte)
        Me.ChkSoloDiferencias.Properties.Caption = "Solo Diferencias"
        Me.ChkSoloDiferencias.Size = New System.Drawing.Size(95, 19)
        Me.ChkSoloDiferencias.TabIndex = 16
        '
        'HgiLabel2
        '
        Me.HgiLabel2.AutoSize = True
        Me.HgiLabel2.Location = New System.Drawing.Point(3, 14)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(29, 20)
        Me.HgiLabel2.TabIndex = 21
        Me.HgiLabel2.Text = "Item"

        '
        'CboItem
        '
        Me.CboItem.EditValue = "Cartera"
        Me.CboItem.EnterMoveNextControl = True
        Me.CboItem.Location = New System.Drawing.Point(62, 18)
        Me.CboItem.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboItem.Name = "CboItem"
        Me.CboItem.P_Defecto = CType(0, Byte)
        Me.CboItem.P_Edicion = CType(1, Byte)
        Me.CboItem.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboItem.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboItem.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboItem.Properties.Appearance.Options.UseBackColor = True
        Me.CboItem.Properties.Appearance.Options.UseFont = True
        Me.CboItem.Properties.Appearance.Options.UseForeColor = True
        Me.CboItem.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboItem.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboItem.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboItem.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboItem.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboItem.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboItem.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboItem.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboItem.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboItem.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboItem.Properties.Items.AddRange(New Object() {"Cartera", "CxP"})
        Me.CboItem.Size = New System.Drawing.Size(91, 20)
        Me.CboItem.TabIndex = 20
        Me.CboItem.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'FrmConciliacionAdm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 491)
        Me.Controls.Add(Me.PanelPpal)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmConciliacionAdm"
        Me.Text = "Conciliacion Datos Administrativos y contables"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.ChkRecalcula.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSigno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSoloDiferencias.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboItem.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents ChkSoloDiferencias As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboItem As FworkHgi.HgiCombo
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents TblCuentaHasta As FworkHgi.HgiComboTabla
    Friend WithEvents TblCuentaDesde As FworkHgi.HgiComboTabla
    Friend WithEvents ChkSigno As FworkHgi.HgiCheck
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Public WithEvents GrupoReporte As FworkHgi.GruposReporte
    Friend WithEvents CmdConciliar As FworkHgi.HgiBoton
    Friend WithEvents CmdImprimir As FworkHgi.HgiBoton
    Friend WithEvents ChkRecalcula As FworkHgi.HgiCheck
End Class
