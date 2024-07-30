<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmIPlanillaPago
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
        Dim DxPopupMenu3 As DevExpress.Utils.Menu.DXPopupMenu = New DevExpress.Utils.Menu.DXPopupMenu()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmIPlanillaPago))
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.HgiImprimir = New FworkHgi.HgiImprimir()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ChkFiltro3 = New FworkHgi.HgiCheck()
        Me.ChkFiltro2 = New FworkHgi.HgiCheck()
        Me.TblCCosto = New FworkHgi.HgiComboTabla()
        Me.ChkFiltro1 = New FworkHgi.HgiCheck()
        Me.TblSubCCosto = New FworkHgi.HgiComboTabla()
        Me.TblSucursal = New FworkHgi.HgiComboTabla()
        Me.TblEmpleado = New FworkHgi.HgiComboTabla()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.CboVacaciones1 = New FworkHgi.HgiCombo()
        Me.LblCombo1A = New FworkHgi.HgiLabel()
        Me.CboCombo1A = New FworkHgi.HgiCombo()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboVacaciones1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboCombo1A.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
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
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(720, 35)
        Me.PanelTitulo.TabIndex = 0
        '
        'LblTitulo
        '
        Me.LblTitulo.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LblTitulo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LblTitulo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LblTitulo.Location = New System.Drawing.Point(290, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(247, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.HgiImprimir)
        Me.PanelPpal.Controls.Add(Me.GroupBox1)
        Me.PanelPpal.Controls.Add(Me.GroupBox2)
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
        Me.PanelPpal.Location = New System.Drawing.Point(0, 35)
        Me.PanelPpal.Name = "PanelPpal"
        Me.PanelPpal.Rounded = True
        Me.PanelPpal.Size = New System.Drawing.Size(720, 379)
        Me.PanelPpal.TabIndex = 1
        '
        'HgiImprimir
        '
        DxPopupMenu3.BeginGroup = False
        DxPopupMenu3.Caption = ""
        DxPopupMenu3.Enabled = True
        DxPopupMenu3.Image = Nothing
        DxPopupMenu3.ImageDisabled = Nothing
        DxPopupMenu3.IsRightToLeft = False
        DxPopupMenu3.LargeImage = Nothing
        DxPopupMenu3.LargeImageDisabled = Nothing
        DxPopupMenu3.OwnerPopup = Nothing
        DxPopupMenu3.Priority = DevExpress.Utils.Menu.DXMenuItemPriority.Normal
        DxPopupMenu3.Shortcut = System.Windows.Forms.Shortcut.None
        DxPopupMenu3.SuperTip = Nothing
        DxPopupMenu3.Tag = Nothing
        DxPopupMenu3.Visible = True
        Me.HgiImprimir.Image = CType(resources.GetObject("HgiImprimir.Image"), System.Drawing.Image)
        Me.HgiImprimir.Location = New System.Drawing.Point(606, 324)
        Me.HgiImprimir.Name = "HgiImprimir"
        Me.HgiImprimir.Size = New System.Drawing.Size(101, 26)
        Me.HgiImprimir.TabIndex = 4
        Me.HgiImprimir.Text = "Generar"
        '
        'GroupBox1
        '
        Me.GroupBox1.Location = New System.Drawing.Point(10, 260)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(590, 90)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Opciones"
        Me.GroupBox1.Visible = False
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.LblCombo1A)
        Me.GroupBox2.Controls.Add(Me.CboCombo1A)
        Me.GroupBox2.Controls.Add(Me.ChkFiltro3)
        Me.GroupBox2.Controls.Add(Me.ChkFiltro2)
        Me.GroupBox2.Controls.Add(Me.TblCCosto)
        Me.GroupBox2.Controls.Add(Me.ChkFiltro1)
        Me.GroupBox2.Controls.Add(Me.TblSubCCosto)
        Me.GroupBox2.Controls.Add(Me.TblSucursal)
        Me.GroupBox2.Controls.Add(Me.TblEmpleado)
        Me.GroupBox2.Controls.Add(Me.HgiLabel2)
        Me.GroupBox2.Controls.Add(Me.CboVacaciones1)
        Me.GroupBox2.Location = New System.Drawing.Point(10, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(700, 250)
        Me.GroupBox2.TabIndex = 0
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Filtros y Agrupamiento"
        '
        'ChkFiltro3
        '
        Me.ChkFiltro3.DeshabilitaM = True
        Me.ChkFiltro3.Location = New System.Drawing.Point(81, 129)
        Me.ChkFiltro3.Name = "ChkFiltro3"
        Me.ChkFiltro3.P_Edicion = CType(1, Byte)
        Me.ChkFiltro3.Properties.AutoHeight = False
        Me.ChkFiltro3.Properties.AutoWidth = True
        Me.ChkFiltro3.Properties.Caption = "Filtro 3"
        Me.ChkFiltro3.Size = New System.Drawing.Size(55, 19)
        Me.ChkFiltro3.TabIndex = 15
        Me.ChkFiltro3.Visible = False
        '
        'ChkFiltro2
        '
        Me.ChkFiltro2.DeshabilitaM = True
        Me.ChkFiltro2.Location = New System.Drawing.Point(81, 114)
        Me.ChkFiltro2.Name = "ChkFiltro2"
        Me.ChkFiltro2.P_Edicion = CType(1, Byte)
        Me.ChkFiltro2.Properties.AutoHeight = False
        Me.ChkFiltro2.Properties.AutoWidth = True
        Me.ChkFiltro2.Properties.Caption = "Filtro 2"
        Me.ChkFiltro2.Size = New System.Drawing.Size(55, 19)
        Me.ChkFiltro2.TabIndex = 14
        Me.ChkFiltro2.Visible = False
        '
        'TblCCosto
        '
        Me.TblCCosto._EsConsulta = True
        Me.TblCCosto._EsGrid = False
        Me.TblCCosto._EsPersonaliza = False
        Me.TblCCosto._EsTactil = False
        Me.TblCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblCCosto.CampoClave1 = Nothing
        Me.TblCCosto.CampoDes = Nothing
        Me.TblCCosto.Location = New System.Drawing.Point(10, 34)
        Me.TblCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCCosto.Name = "TblCCosto"
        Me.TblCCosto.P_Edicion = CType(1, Byte)
        Me.TblCCosto.P_STT = Nothing
        Me.TblCCosto.P_Tooltip = Nothing
        Me.TblCCosto.PReadOnly = False
        Me.TblCCosto.Size = New System.Drawing.Size(341, 20)
        Me.TblCCosto.TabIndex = 1
        Me.TblCCosto.Tabla = "TblCCosto"
        Me.TblCCosto.titulo = "C.Costo"
        '
        'ChkFiltro1
        '
        Me.ChkFiltro1.DeshabilitaM = True
        Me.ChkFiltro1.Location = New System.Drawing.Point(81, 99)
        Me.ChkFiltro1.Name = "ChkFiltro1"
        Me.ChkFiltro1.P_Edicion = CType(1, Byte)
        Me.ChkFiltro1.Properties.AutoHeight = False
        Me.ChkFiltro1.Properties.AutoWidth = True
        Me.ChkFiltro1.Properties.Caption = "Filtro 1"
        Me.ChkFiltro1.Size = New System.Drawing.Size(55, 19)
        Me.ChkFiltro1.TabIndex = 13
        Me.ChkFiltro1.Visible = False
        '
        'TblSubCCosto
        '
        Me.TblSubCCosto._EsConsulta = True
        Me.TblSubCCosto._EsGrid = False
        Me.TblSubCCosto._EsPersonaliza = False
        Me.TblSubCCosto._EsTactil = False
        Me.TblSubCCosto.BackColor = System.Drawing.Color.Transparent
        Me.TblSubCCosto.CampoClave1 = Nothing
        Me.TblSubCCosto.CampoDes = Nothing
        Me.TblSubCCosto.Location = New System.Drawing.Point(10, 55)
        Me.TblSubCCosto.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSubCCosto.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSubCCosto.Name = "TblSubCCosto"
        Me.TblSubCCosto.P_Edicion = CType(1, Byte)
        Me.TblSubCCosto.P_STT = Nothing
        Me.TblSubCCosto.P_Tooltip = Nothing
        Me.TblSubCCosto.PReadOnly = False
        Me.TblSubCCosto.Size = New System.Drawing.Size(341, 20)
        Me.TblSubCCosto.TabIndex = 2
        Me.TblSubCCosto.Tabla = "TblSubCCosto"
        Me.TblSubCCosto.titulo = "Sub C.Costo"
        '
        'TblSucursal
        '
        Me.TblSucursal._EsConsulta = True
        Me.TblSucursal._EsGrid = False
        Me.TblSucursal._EsPersonaliza = False
        Me.TblSucursal._EsTactil = False
        Me.TblSucursal.BackColor = System.Drawing.Color.Transparent
        Me.TblSucursal.CampoClave1 = Nothing
        Me.TblSucursal.CampoDes = Nothing
        Me.TblSucursal.Location = New System.Drawing.Point(10, 13)
        Me.TblSucursal.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblSucursal.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblSucursal.Name = "TblSucursal"
        Me.TblSucursal.P_Edicion = CType(1, Byte)
        Me.TblSucursal.P_STT = Nothing
        Me.TblSucursal.P_Tooltip = Nothing
        Me.TblSucursal.PReadOnly = False
        Me.TblSucursal.Size = New System.Drawing.Size(341, 20)
        Me.TblSucursal.TabIndex = 0
        Me.TblSucursal.Tabla = "TblSucursales"
        Me.TblSucursal.titulo = "Sucursal"
        '
        'TblEmpleado
        '
        Me.TblEmpleado._EsConsulta = True
        Me.TblEmpleado._EsGrid = False
        Me.TblEmpleado._EsPersonaliza = False
        Me.TblEmpleado._EsTactil = False
        Me.TblEmpleado.BackColor = System.Drawing.Color.Transparent
        Me.TblEmpleado.CampoClave1 = Nothing
        Me.TblEmpleado.CampoDes = Nothing
        Me.TblEmpleado.Location = New System.Drawing.Point(10, 77)
        Me.TblEmpleado.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblEmpleado.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblEmpleado.Name = "TblEmpleado"
        Me.TblEmpleado.P_Edicion = CType(1, Byte)
        Me.TblEmpleado.P_STT = Nothing
        Me.TblEmpleado.P_Tooltip = Nothing
        Me.TblEmpleado.PReadOnly = False
        Me.TblEmpleado.Size = New System.Drawing.Size(341, 20)
        Me.TblEmpleado.TabIndex = 3
        Me.TblEmpleado.Tabla = "TblEmpleados"
        Me.TblEmpleado.titulo = "Empleado"
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Location = New System.Drawing.Point(7, 174)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = CType(1, Byte)
        Me.HgiLabel2.Size = New System.Drawing.Size(44, 20)
        Me.HgiLabel2.TabIndex = 4
        Me.HgiLabel2.Text = "Seleccion"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.HgiLabel2.Visible = False
        '
        'CboVacaciones1
        '
        Me.CboVacaciones1.EditValue = "General"
        Me.CboVacaciones1.EnterMoveNextControl = True
        Me.CboVacaciones1.Location = New System.Drawing.Point(83, 176)
        Me.CboVacaciones1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboVacaciones1.Name = "CboVacaciones1"
        Me.CboVacaciones1.P_Defecto = CType(0, Byte)
        Me.CboVacaciones1.P_Edicion = CType(1, Byte)
        Me.CboVacaciones1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboVacaciones1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboVacaciones1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboVacaciones1.Properties.Appearance.Options.UseBackColor = True
        Me.CboVacaciones1.Properties.Appearance.Options.UseFont = True
        Me.CboVacaciones1.Properties.Appearance.Options.UseForeColor = True
        Me.CboVacaciones1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboVacaciones1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboVacaciones1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboVacaciones1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboVacaciones1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboVacaciones1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboVacaciones1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboVacaciones1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboVacaciones1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboVacaciones1.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboVacaciones1.Properties.Items.AddRange(New Object() {"General", "Vacaciones", "Todos"})
        Me.CboVacaciones1.Size = New System.Drawing.Size(70, 20)
        Me.CboVacaciones1.TabIndex = 5
        Me.CboVacaciones1.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboVacaciones1.Visible = False
        '
        'LblCombo1A
        '
        Me.LblCombo1A.Location = New System.Drawing.Point(189, 103)
        Me.LblCombo1A.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblCombo1A.Name = "LblCombo1A"
        Me.LblCombo1A.P_Defecto = CType(0, Byte)
        Me.LblCombo1A.P_Edicion = CType(1, Byte)
        Me.LblCombo1A.Size = New System.Drawing.Size(43, 20)
        Me.LblCombo1A.TabIndex = 16
        Me.LblCombo1A.Text = "Novedad"
        Me.LblCombo1A.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.LblCombo1A.Visible = False
        '
        'CboCombo1A
        '
        Me.CboCombo1A.EditValue = "Todas"
        Me.CboCombo1A.EnterMoveNextControl = True
        Me.CboCombo1A.Location = New System.Drawing.Point(192, 124)
        Me.CboCombo1A.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboCombo1A.Name = "CboCombo1A"
        Me.CboCombo1A.P_Defecto = CType(0, Byte)
        Me.CboCombo1A.P_Edicion = CType(1, Byte)
        Me.CboCombo1A.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboCombo1A.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboCombo1A.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboCombo1A.Properties.Appearance.Options.UseBackColor = True
        Me.CboCombo1A.Properties.Appearance.Options.UseFont = True
        Me.CboCombo1A.Properties.Appearance.Options.UseForeColor = True
        Me.CboCombo1A.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboCombo1A.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboCombo1A.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboCombo1A.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboCombo1A.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboCombo1A.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboCombo1A.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboCombo1A.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboCombo1A.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboCombo1A.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboCombo1A.Properties.Items.AddRange(New Object() {"Nomina", "Vacaciones", "Todas"})
        Me.CboCombo1A.Size = New System.Drawing.Size(70, 20)
        Me.CboCombo1A.TabIndex = 17
        Me.CboCombo1A.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        Me.CboCombo1A.Visible = False
        '
        'FrmIPlanillaPago
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(772, 433)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPpal)
        Me.Name = "FrmIPlanillaPago"
        Me.Text = "Planilla de Pago"
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.ChkFiltro3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkFiltro1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboVacaciones1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboCombo1A.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents CboVacaciones1 As FworkHgi.HgiCombo
    Friend WithEvents TblEmpleado As FworkHgi.HgiComboTabla
    Friend WithEvents TblCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSubCCosto As FworkHgi.HgiComboTabla
    Friend WithEvents TblSucursal As FworkHgi.HgiComboTabla
    Public WithEvents ChkFiltro3 As FworkHgi.HgiCheck
    Public WithEvents ChkFiltro2 As FworkHgi.HgiCheck
    Public WithEvents ChkFiltro1 As FworkHgi.HgiCheck
    Friend WithEvents HgiImprimir As FworkHgi.HgiImprimir
    Friend WithEvents LblCombo1A As FworkHgi.HgiLabel
    Friend WithEvents CboCombo1A As FworkHgi.HgiCombo
End Class
