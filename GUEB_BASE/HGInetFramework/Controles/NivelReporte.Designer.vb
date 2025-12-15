<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class NivelReporte
    Inherits System.Windows.Forms.UserControl

    'UserControl reemplaza a Dispose para limpiar la lista de componentes.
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
        Me.components = New System.ComponentModel.Container()
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NivelReporte))
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem2 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem3 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim SuperToolTip4 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem4 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem4 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.CboBorde = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.ChkMuestra = New FworkHgi.HgiCheck()
        Me.TxtAlto = New FworkHgi.HgiText()
        Me.CboOrdenC = New FworkHgi.HgiCombo()
        Me.ChkAsc = New FworkHgi.HgiCheck()
        Me.ChkRepite = New FworkHgi.HgiCheck()
        Me.ChkSp = New FworkHgi.HgiCheck()
        Me.CboNivel = New FworkHgi.HgiCombo()
        Me.Combo = New FworkHgi.HgiComboTabla()
        CType(Me.CboBorde.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkMuestra.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtAlto.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboOrdenC.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkAsc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkRepite.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSp.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboNivel.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'CboBorde
        '
        Me.CboBorde.EditValue = 0
        Me.CboBorde.EnterMoveNextControl = True
        Me.CboBorde.Location = New System.Drawing.Point(474, 0)
        Me.CboBorde.Name = "CboBorde"
        Me.CboBorde.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboBorde.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboBorde.Properties.HideSelection = False
        Me.CboBorde.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Ninguno", 0, -1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Arriba", 2, 84), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Abajo", 8, 85), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Arriba-Abajo", 28, 86), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Todo", 15, 87), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Izquierda", 1, 82), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Derecha", 4, 83), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Izquierda-Derecha", 14, 87)})
        Me.CboBorde.Properties.LargeImages = Me.ImageCollection1
        Me.CboBorde.Properties.SmallImages = Me.ImageCollection1
        Me.CboBorde.Size = New System.Drawing.Size(39, 20)
        ToolTipTitleItem1.Text = "Borde"
        ToolTipItem1.LeftIndent = 6
        ToolTipItem1.Text = "Asigna Un borde a la Sección"
        SuperToolTip1.Items.Add(ToolTipTitleItem1)
        SuperToolTip1.Items.Add(ToolTipItem1)
        Me.CboBorde.SuperTip = SuperToolTip1
        Me.CboBorde.TabIndex = 6
        Me.CboBorde.TabStop = False
        '
        'ImageCollection1
        '
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "car.ico")
        Me.ImageCollection1.Images.SetKeyName(1, "Lineas.ico")
        Me.ImageCollection1.Images.SetKeyName(2, "Marcas.ico")
        Me.ImageCollection1.Images.SetKeyName(3, "numbers.ico")
        Me.ImageCollection1.Images.SetKeyName(4, "TiposMto.ico")
        Me.ImageCollection1.Images.SetKeyName(5, "undo.ico")
        Me.ImageCollection1.Images.SetKeyName(6, "help.ico")
        Me.ImageCollection1.Images.SetKeyName(7, "Database.ico")
        Me.ImageCollection1.Images.SetKeyName(8, "Usuario.ico")
        Me.ImageCollection1.Images.SetKeyName(9, "remote1.jpg")
        Me.ImageCollection1.Images.SetKeyName(10, "connect16_h.ico")
        Me.ImageCollection1.Images.SetKeyName(11, "Documentos.ico")
        Me.ImageCollection1.Images.SetKeyName(12, "Alarmas.ico")
        Me.ImageCollection1.Images.SetKeyName(13, "calendar_view_week.ico")
        Me.ImageCollection1.Images.SetKeyName(14, "Informes.ico")
        Me.ImageCollection1.Images.SetKeyName(15, "logo.jpg")
        Me.ImageCollection1.Images.SetKeyName(16, "accept.ico")
        Me.ImageCollection1.Images.SetKeyName(17, "key.ico")
        Me.ImageCollection1.Images.SetKeyName(18, "control_play.ico")
        Me.ImageCollection1.Images.SetKeyName(19, "user.ico")
        Me.ImageCollection1.Images.SetKeyName(20, "user_edit.ico")
        Me.ImageCollection1.Images.SetKeyName(21, "key_go.ico")
        Me.ImageCollection1.Images.SetKeyName(22, "group.ico")
        Me.ImageCollection1.Images.SetKeyName(23, "group_edit.ico")
        Me.ImageCollection1.Images.SetKeyName(24, "group_go.ico")
        Me.ImageCollection1.Images.SetKeyName(25, "calendar.ico")
        Me.ImageCollection1.Images.SetKeyName(26, "clock.ico")
        Me.ImageCollection1.Images.SetKeyName(27, "clock_add.ico")
        Me.ImageCollection1.Images.SetKeyName(28, "cog.ico")
        Me.ImageCollection1.Images.SetKeyName(29, "cog_add.ico")
        Me.ImageCollection1.Images.SetKeyName(30, "coins.ico")
        Me.ImageCollection1.Images.SetKeyName(31, "css.ico")
        Me.ImageCollection1.Images.SetKeyName(32, "date.ico")
        Me.ImageCollection1.Images.SetKeyName(33, "email.ico")
        Me.ImageCollection1.Images.SetKeyName(34, "email_add.ico")
        Me.ImageCollection1.Images.SetKeyName(35, "hourglass.ico")
        Me.ImageCollection1.Images.SetKeyName(36, "lock.ico")
        Me.ImageCollection1.Images.SetKeyName(37, "lock_open.ico")
        Me.ImageCollection1.Images.SetKeyName(38, "money.ico")
        Me.ImageCollection1.Images.SetKeyName(39, "money_dollar.ico")
        Me.ImageCollection1.Images.SetKeyName(40, "monitor.ico")
        Me.ImageCollection1.Images.SetKeyName(41, "newspaper_go.ico")
        Me.ImageCollection1.Images.SetKeyName(42, "package.ico")
        Me.ImageCollection1.Images.SetKeyName(43, "phone.ico")
        Me.ImageCollection1.Images.SetKeyName(44, "script.ico")
        Me.ImageCollection1.Images.SetKeyName(45, "star.ico")
        Me.ImageCollection1.Images.SetKeyName(46, "status_online.ico")
        Me.ImageCollection1.Images.SetKeyName(47, "stop.ico")
        Me.ImageCollection1.Images.SetKeyName(48, "tick.ico")
        Me.ImageCollection1.Images.SetKeyName(49, "time.ico")
        Me.ImageCollection1.Images.SetKeyName(50, "transmit.ico")
        Me.ImageCollection1.Images.SetKeyName(51, "vcard.ico")
        Me.ImageCollection1.Images.SetKeyName(52, "wand.ico")
        Me.ImageCollection1.Images.SetKeyName(53, "world.ico")
        Me.ImageCollection1.Images.SetKeyName(54, "16 (Pie chart).ico")
        Me.ImageCollection1.Images.SetKeyName(55, "16 (Ruler).ico")
        Me.ImageCollection1.Images.SetKeyName(56, "Windows.ico")
        Me.ImageCollection1.Images.SetKeyName(57, "award_star_bronze_2.ico")
        Me.ImageCollection1.Images.SetKeyName(58, "DIAN.ico")
        Me.ImageCollection1.Images.SetKeyName(59, "LogoCompanias.png")
        Me.ImageCollection1.Images.SetKeyName(60, "HgiCiudades.png")
        Me.ImageCollection1.Images.SetKeyName(61, "shape_group.ico")
        Me.ImageCollection1.Images.SetKeyName(62, "asterisk_orange.ico")
        Me.ImageCollection1.Images.SetKeyName(63, "brick_add.ico")
        Me.ImageCollection1.Images.SetKeyName(64, "bullet_add.ico")
        Me.ImageCollection1.Images.SetKeyName(65, "door.ico")
        Me.ImageCollection1.Images.SetKeyName(66, "user_suit.ico")
        Me.ImageCollection1.Images.SetKeyName(67, "currency.ico")
        Me.ImageCollection1.Images.SetKeyName(68, "money bag.ico")
        Me.ImageCollection1.Images.SetKeyName(69, "skipf_16.ico")
        Me.ImageCollection1.Images.SetKeyName(70, "record.ico")
        Me.ImageCollection1.Images.SetKeyName(71, "gente.gif")
        Me.ImageCollection1.Images.SetKeyName(72, "bullet_blue.ico")
        Me.ImageCollection1.Images.SetKeyName(73, "bullet_star.ico")
        Me.ImageCollection1.Images.SetKeyName(74, "16 (Home).ico")
        Me.ImageCollection1.Images.SetKeyName(75, "numbering-2.ico")
        Me.ImageCollection1.Images.SetKeyName(76, "crop.ico")
        Me.ImageCollection1.Images.SetKeyName(77, "16 (Empty).ico")
        Me.ImageCollection1.Images.SetKeyName(78, "16 (Menu_popup).ico")
        Me.ImageCollection1.Images.SetKeyName(79, "16 (Box_select_all_over).ico")
        Me.ImageCollection1.Images.SetKeyName(80, "16 (Cog).ico")
        Me.ImageCollection1.Images.SetKeyName(81, "16 (Footer first).ico")
        Me.ImageCollection1.Images.SetKeyName(82, "16 (Border left).ico")
        Me.ImageCollection1.Images.SetKeyName(83, "16 (Border right).ico")
        Me.ImageCollection1.Images.SetKeyName(84, "16 (Border top).ico")
        Me.ImageCollection1.Images.SetKeyName(85, "16 (Border btm).ico")
        '
        'ChkMuestra
        '
        Me.ChkMuestra.DeshabilitaM = True
        Me.ChkMuestra.EditValue = True
        Me.ChkMuestra.Location = New System.Drawing.Point(0, 4)
        Me.ChkMuestra.MaximumSize = New System.Drawing.Size(20, 20)
        Me.ChkMuestra.Name = "ChkMuestra"
        Me.ChkMuestra.P_Edicion = -1
        Me.ChkMuestra.Properties.AutoHeight = False
        Me.ChkMuestra.Properties.AutoWidth = True
        Me.ChkMuestra.Properties.Caption = ""
        Me.ChkMuestra.Size = New System.Drawing.Size(19, 20)
        ToolTipTitleItem2.Text = "Muestra Sección"
        ToolTipItem2.LeftIndent = 6
        ToolTipItem2.Text = "Indica si la sección se muestra en el Informe"
        SuperToolTip2.Items.Add(ToolTipTitleItem2)
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.ChkMuestra.SuperTip = SuperToolTip2
        Me.ChkMuestra.TabIndex = 0
        Me.ChkMuestra.TabStop = False
        '
        'TxtAlto
        '
        Me.TxtAlto.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtAlto.EditValue = "15"
        Me.TxtAlto.EnterMoveNextControl = True
        Me.TxtAlto.Location = New System.Drawing.Point(448, 0)
        Me.TxtAlto.Name = "TxtAlto"
        Me.TxtAlto.P_Defecto = CType(0, Byte)
        Me.TxtAlto.P_Edicion = -1
        Me.TxtAlto.P_HgiNavegar = Nothing
        Me.TxtAlto.P_Muestra = True
        Me.TxtAlto.P_Tabla = ""
        Me.TxtAlto.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtAlto.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAlto.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtAlto.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtAlto.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtAlto.Properties.Mask.EditMask = "n"
        Me.TxtAlto.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtAlto.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtAlto.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtAlto.Size = New System.Drawing.Size(25, 20)
        Me.TxtAlto.TabIndex = 5
        Me.TxtAlto.TipoDato = FworkHgi.HgiText.TipoDatos.Entero
        '
        'CboOrdenC
        '
        Me.CboOrdenC.EnterMoveNextControl = True
        Me.CboOrdenC.Location = New System.Drawing.Point(515, 0)
        Me.CboOrdenC.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboOrdenC.Name = "CboOrdenC"
        Me.CboOrdenC.P_Defecto = CType(0, Byte)
        Me.CboOrdenC.P_Edicion = -1
        Me.CboOrdenC.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboOrdenC.Properties.Appearance.Options.UseFont = True
        Me.CboOrdenC.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboOrdenC.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboOrdenC.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.CboOrdenC.Size = New System.Drawing.Size(86, 20)
        Me.CboOrdenC.TabIndex = 7
        Me.CboOrdenC.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'ChkAsc
        '
        Me.ChkAsc.DeshabilitaM = True
        Me.ChkAsc.EditValue = 1
        Me.ChkAsc.Location = New System.Drawing.Point(606, 0)
        Me.ChkAsc.Name = "ChkAsc"
        Me.ChkAsc.P_Edicion = -1
        Me.ChkAsc.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.ChkAsc.Properties.Appearance.Options.UseBackColor = True
        Me.ChkAsc.Properties.AutoHeight = False
        Me.ChkAsc.Properties.AutoWidth = True
        Me.ChkAsc.Properties.Caption = ""
        Me.ChkAsc.Properties.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.UserDefined
        Me.ChkAsc.Properties.ImageOptions.ImageChecked = CType(resources.GetObject("ChkAsc.Properties.ImageOptions.ImageChecked"), System.Drawing.Image)
        Me.ChkAsc.Properties.ImageOptions.ImageUnchecked = CType(resources.GetObject("ChkAsc.Properties.ImageOptions.ImageUnchecked"), System.Drawing.Image)
        Me.ChkAsc.Properties.ValueChecked = 2
        Me.ChkAsc.Properties.ValueUnchecked = 1
        Me.ChkAsc.Size = New System.Drawing.Size(20, 20)
        Me.ChkAsc.TabIndex = 8
        Me.ChkAsc.TabStop = False
        '
        'ChkRepite
        '
        Me.ChkRepite.DeshabilitaM = True
        Me.ChkRepite.Location = New System.Drawing.Point(428, 0)
        Me.ChkRepite.Name = "ChkRepite"
        Me.ChkRepite.P_Edicion = -1
        Me.ChkRepite.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.ChkRepite.Properties.Appearance.Options.UseBackColor = True
        Me.ChkRepite.Properties.AutoHeight = False
        Me.ChkRepite.Properties.AutoWidth = True
        Me.ChkRepite.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.[Default]
        Me.ChkRepite.Properties.Caption = ""
        Me.ChkRepite.Properties.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.UserDefined
        Me.ChkRepite.Properties.ImageOptions.ImageChecked = Global.FworkHgi.My.Resources.Resources.Marcas
        Me.ChkRepite.Properties.ImageOptions.ImageUnchecked = Global.FworkHgi.My.Resources.Resources.hgiSPn1
        Me.ChkRepite.Size = New System.Drawing.Size(20, 20)
        ToolTipTitleItem3.Text = "Repetición por Página"
        ToolTipItem3.LeftIndent = 6
        ToolTipItem3.Text = "Indica Si la sección se muestra en cada Página"
        SuperToolTip3.Items.Add(ToolTipTitleItem3)
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.ChkRepite.SuperTip = SuperToolTip3
        Me.ChkRepite.TabIndex = 4
        Me.ChkRepite.TabStop = False
        '
        'ChkSp
        '
        Me.ChkSp.DeshabilitaM = True
        Me.ChkSp.Location = New System.Drawing.Point(409, 0)
        Me.ChkSp.Name = "ChkSp"
        Me.ChkSp.P_Edicion = -1
        Me.ChkSp.Properties.Appearance.BackColor = System.Drawing.Color.Transparent
        Me.ChkSp.Properties.Appearance.Options.UseBackColor = True
        Me.ChkSp.Properties.AutoHeight = False
        Me.ChkSp.Properties.AutoWidth = True
        Me.ChkSp.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.[Default]
        Me.ChkSp.Properties.Caption = ""
        Me.ChkSp.Properties.CheckStyle = DevExpress.XtraEditors.Controls.CheckStyles.UserDefined
        Me.ChkSp.Properties.ImageOptions.ImageChecked = Global.FworkHgi.My.Resources.Resources.hgiSPc
        Me.ChkSp.Properties.ImageOptions.ImageUnchecked = Global.FworkHgi.My.Resources.Resources.hgiSPn1
        Me.ChkSp.Size = New System.Drawing.Size(20, 20)
        ToolTipTitleItem4.Text = "Salto de Página"
        ToolTipItem4.LeftIndent = 6
        ToolTipItem4.Text = "Cuando esta activado Salta de página por cada Registro de la sección" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "En el Ult" &
    "imo nivel indica si hace entramado por cada linea"
        SuperToolTip4.Items.Add(ToolTipTitleItem4)
        SuperToolTip4.Items.Add(ToolTipItem4)
        Me.ChkSp.SuperTip = SuperToolTip4
        Me.ChkSp.TabIndex = 3
        Me.ChkSp.TabStop = False
        '
        'CboNivel
        '
        Me.CboNivel.EnterMoveNextControl = True
        Me.CboNivel.Location = New System.Drawing.Point(18, 0)
        Me.CboNivel.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboNivel.Name = "CboNivel"
        Me.CboNivel.P_Defecto = CType(0, Byte)
        Me.CboNivel.P_Edicion = -1
        Me.CboNivel.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboNivel.Properties.Appearance.Options.UseFont = True
        Me.CboNivel.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboNivel.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboNivel.Properties.Sorted = True
        Me.CboNivel.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.CboNivel.Size = New System.Drawing.Size(97, 20)
        Me.CboNivel.TabIndex = 1
        Me.CboNivel.TipoDato = FworkHgi.HgiCombo.TipoDatos.Letras
        '
        'Combo
        '
        Me.Combo._EsConsulta = True
        Me.Combo._EsGrid = False
        Me.Combo._EsPersonaliza = False
        Me.Combo._EsTactil = False
        Me.Combo.BackColor = System.Drawing.Color.Transparent
        Me.Combo.CampoClave1 = Nothing
        Me.Combo.CampoDes = Nothing
        Me.Combo.Location = New System.Drawing.Point(44, 0)
        Me.Combo.MaximumSize = New System.Drawing.Size(500, 20)
        Me.Combo.MinimumSize = New System.Drawing.Size(150, 20)
        Me.Combo.Name = "Combo"
        Me.Combo.P_Edicion = -1
        Me.Combo.P_STT = Nothing
        Me.Combo.P_Tooltip = Nothing
        Me.Combo.PReadOnly = False
        Me.Combo.Size = New System.Drawing.Size(365, 20)
        Me.Combo.TabIndex = 2
        Me.Combo.Tabla = Nothing
        Me.Combo.titulo = "Default"
        '
        'NivelReporte
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.White
        Me.Controls.Add(Me.ChkMuestra)
        Me.Controls.Add(Me.TxtAlto)
        Me.Controls.Add(Me.CboOrdenC)
        Me.Controls.Add(Me.ChkAsc)
        Me.Controls.Add(Me.ChkRepite)
        Me.Controls.Add(Me.CboBorde)
        Me.Controls.Add(Me.ChkSp)
        Me.Controls.Add(Me.CboNivel)
        Me.Controls.Add(Me.Combo)
        Me.Name = "NivelReporte"
        Me.Size = New System.Drawing.Size(632, 20)
        CType(Me.CboBorde.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkMuestra.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtAlto.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboOrdenC.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkAsc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkRepite.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSp.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboNivel.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Public WithEvents ChkSp As FworkHgi.HgiCheck
    Public WithEvents CboBorde As DevExpress.XtraEditors.ImageComboBoxEdit
    Public WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Public WithEvents Combo As FworkHgi.HgiComboTabla
    Public WithEvents ChkRepite As FworkHgi.HgiCheck
    Public WithEvents ChkAsc As FworkHgi.HgiCheck
    Public WithEvents CboNivel As FworkHgi.HgiCombo
    Public WithEvents CboOrdenC As FworkHgi.HgiCombo
    Public WithEvents TxtAlto As FworkHgi.HgiText
    Public WithEvents ChkMuestra As FworkHgi.HgiCheck

End Class
