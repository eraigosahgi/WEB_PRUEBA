Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmEmpresas

#Region "Código generado por el Diseñador de Windows Forms "
    <System.Diagnostics.DebuggerNonUserCode()> Public Sub New()
        MyBase.New()
        'Llamada necesaria para el Diseñador de Windows Forms.
        InitializeComponent()
    End Sub
    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> Protected Overloads Overrides Sub Dispose(ByVal Disposing As Boolean)
        If Disposing Then
            If Not components Is Nothing Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(Disposing)
    End Sub
    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer
    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar mediante el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmEmpresas))
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.Tab = New FworkHgi.HgiTab()
        Me.General = New DevExpress.XtraTab.XtraTabPage()
        Me.CboAmbienteFENomina = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel3 = New FworkHgi.HgiLabel()
        Me.TxtDireccion = New FworkHgi.HgiText()
        Me.HgiLabel14 = New FworkHgi.HgiLabel()
        Me.TxtDv = New FworkHgi.HgiText()
        Me.TxtNit = New FworkHgi.HgiText()
        Me.HgiLabel13 = New FworkHgi.HgiLabel()
        Me.TxtTelefono = New FworkHgi.HgiText()
        Me.TxtSeccionalDian = New FworkHgi.HgiText()
        Me.TxtFax = New FworkHgi.HgiText()
        Me.TxtEmail = New FworkHgi.HgiText()
        Me.HgiLabel12 = New FworkHgi.HgiLabel()
        Me.TxtWeb = New FworkHgi.HgiText()
        Me.txtSerialPagos = New FworkHgi.HgiText()
        Me.TblCiudad = New FworkHgi.HgiComboTabla()
        Me.HgiLabel11 = New FworkHgi.HgiLabel()
        Me.HgiLabel4 = New FworkHgi.HgiLabel()
        Me.TxtSerial = New FworkHgi.HgiText()
        Me.HgiLabel5 = New FworkHgi.HgiLabel()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.ChkLicAdm = New FworkHgi.HgiCheck()
        Me.ChkLicNom = New FworkHgi.HgiCheck()
        Me.ChkLicPos = New FworkHgi.HgiCheck()
        Me.ChkLicCon = New FworkHgi.HgiCheck()
        Me.HgiLabel6 = New FworkHgi.HgiLabel()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.ChkResp05 = New FworkHgi.HgiCheck()
        Me.ChkResp35 = New FworkHgi.HgiCheck()
        Me.CboRegimenVentas = New FworkHgi.HgiComboMultiple()
        Me.ChkResp09 = New FworkHgi.HgiCheck()
        Me.ChkAr = New FworkHgi.HgiCheck()
        Me.ChkGc = New FworkHgi.HgiCheck()
        Me.HgiLabel10 = New FworkHgi.HgiLabel()
        Me.ChkRImpRenta = New FworkHgi.HgiCheck()
        Me.ChkResp07 = New FworkHgi.HgiCheck()
        Me.HgiLabel7 = New FworkHgi.HgiLabel()
        Me.TblActividad = New FworkHgi.HgiComboTabla()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.CboTipoId = New FworkHgi.HgiComboMultiple()
        Me.CboTipoPersona = New FworkHgi.HgiComboMultiple()
        Me.HgiLabel9 = New FworkHgi.HgiLabel()
        Me.HgiLabel23 = New FworkHgi.HgiLabel()
        Me.TxtEAN = New FworkHgi.HgiText()
        Me.Tercero = New DevExpress.XtraTab.XtraTabPage()
        Me.DgrTercero = New FworkHgi.HgiGrid()
        Me.RepBoton = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.cmdDuplicar = New FworkHgi.HgiBoton()
        Me.TxtResolAR = New FworkHgi.HgiText()
        Me.TxtResolGc = New FworkHgi.HgiText()
        Me.HgiLabel2 = New FworkHgi.HgiLabel()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.TxtDescripcion = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemLookUpEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.RepositoryItemSpinEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tab.SuspendLayout()
        Me.General.SuspendLayout()
        CType(Me.CboAmbienteFENomina.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDireccion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDv.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtNit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTelefono.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSeccionalDian.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtFax.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEmail.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtWeb.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSerialPagos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtSerial.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.ChkLicAdm.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkLicNom.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkLicPos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkLicCon.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        CType(Me.ChkResp05.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkResp35.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboRegimenVentas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkResp09.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkAr.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkGc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkRImpRenta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkResp07.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboTipoId.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CboTipoPersona.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtEAN.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Tercero.SuspendLayout()
        CType(Me.DgrTercero, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtResolAR.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtResolGc.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(85, 496)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 60)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 54)
        Me.HgiNavegar1.TabIndex = 2
        '
        'ColorFondo3
        '
        Me.ColorFondo3.Alpha = 255
        Me.ColorFondo3.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo3.Parent = Nothing
        '
        'ColorFondo4
        '
        Me.ColorFondo4.Alpha = 255
        Me.ColorFondo4.Color = System.Drawing.SystemColors.Control
        Me.ColorFondo4.Parent = Nothing
        '
        'XtraTabControl1
        '
        Me.XtraTabControl1.HeaderLocation = DevExpress.XtraTab.TabHeaderLocation.Right
        Me.XtraTabControl1.Location = New System.Drawing.Point(3, 37)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(787, 457)
        Me.XtraTabControl1.TabIndex = 1
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(758, 451)
        Me.Registro.Tag = -1
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.Tab)
        Me.PanelPpal.Controls.Add(Me.cmdDuplicar)
        Me.PanelPpal.Controls.Add(Me.TxtResolAR)
        Me.PanelPpal.Controls.Add(Me.TxtResolGc)
        Me.PanelPpal.Controls.Add(Me.HgiLabel2)
        Me.PanelPpal.Controls.Add(Me.HgiLabel1)
        Me.PanelPpal.Controls.Add(Me.TxtDescripcion)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.CornerRadius = 20
        Me.PanelPpal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
        Me.PanelPpal.Dock = System.Windows.Forms.DockStyle.Fill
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
        Me.PanelPpal.Size = New System.Drawing.Size(758, 451)
        Me.PanelPpal.TabIndex = 0
        '
        'Tab
        '
        Me.Tab.Location = New System.Drawing.Point(9, 51)
        Me.Tab.LookAndFeel.SkinName = "Black"
        Me.Tab.LookAndFeel.UseDefaultLookAndFeel = False
        Me.Tab.Name = "Tab"
        Me.Tab.SelectedTabPage = Me.General
        Me.Tab.Size = New System.Drawing.Size(745, 387)
        Me.Tab.TabIndex = 92
        Me.Tab.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.General, Me.Tercero})
        Me.Tab.TabStop = False
        '
        'General
        '
        Me.General.Controls.Add(Me.CboAmbienteFENomina)
        Me.General.Controls.Add(Me.HgiLabel3)
        Me.General.Controls.Add(Me.TxtDireccion)
        Me.General.Controls.Add(Me.HgiLabel14)
        Me.General.Controls.Add(Me.TxtDv)
        Me.General.Controls.Add(Me.TxtNit)
        Me.General.Controls.Add(Me.HgiLabel13)
        Me.General.Controls.Add(Me.TxtTelefono)
        Me.General.Controls.Add(Me.TxtSeccionalDian)
        Me.General.Controls.Add(Me.TxtFax)
        Me.General.Controls.Add(Me.TxtEmail)
        Me.General.Controls.Add(Me.HgiLabel12)
        Me.General.Controls.Add(Me.TxtWeb)
        Me.General.Controls.Add(Me.txtSerialPagos)
        Me.General.Controls.Add(Me.TblCiudad)
        Me.General.Controls.Add(Me.HgiLabel11)
        Me.General.Controls.Add(Me.HgiLabel4)
        Me.General.Controls.Add(Me.TxtSerial)
        Me.General.Controls.Add(Me.HgiLabel5)
        Me.General.Controls.Add(Me.HgiGroup2)
        Me.General.Controls.Add(Me.HgiLabel6)
        Me.General.Controls.Add(Me.HgiGroup1)
        Me.General.Controls.Add(Me.HgiLabel7)
        Me.General.Controls.Add(Me.TblActividad)
        Me.General.Controls.Add(Me.HgiLabel8)
        Me.General.Controls.Add(Me.CboTipoId)
        Me.General.Controls.Add(Me.CboTipoPersona)
        Me.General.Controls.Add(Me.HgiLabel9)
        Me.General.Controls.Add(Me.HgiLabel23)
        Me.General.Controls.Add(Me.TxtEAN)
        Me.General.Name = "General"
        Me.General.Size = New System.Drawing.Size(739, 359)
        Me.General.Tag = -1
        Me.General.Text = "General"
        '
        'CboAmbienteFENomina
        '
        Me.CboAmbienteFENomina.EnterMoveNextControl = True
        Me.CboAmbienteFENomina.Location = New System.Drawing.Point(504, 169)
        Me.CboAmbienteFENomina.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboAmbienteFENomina.Name = "CboAmbienteFENomina"
        Me.CboAmbienteFENomina.P_Defecto = CType(0, Byte)
        Me.CboAmbienteFENomina.P_Edicion = -1
        Me.CboAmbienteFENomina.P_HgiNavegar = Nothing
        Me.CboAmbienteFENomina.P_OcultarColumna0 = True
        Me.CboAmbienteFENomina.P_OcultarColumna2 = True
        Me.CboAmbienteFENomina.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboAmbienteFENomina.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboAmbienteFENomina.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboAmbienteFENomina.Properties.Appearance.Options.UseBackColor = True
        Me.CboAmbienteFENomina.Properties.Appearance.Options.UseFont = True
        Me.CboAmbienteFENomina.Properties.Appearance.Options.UseForeColor = True
        Me.CboAmbienteFENomina.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboAmbienteFENomina.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboAmbienteFENomina.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboAmbienteFENomina.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboAmbienteFENomina.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboAmbienteFENomina.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboAmbienteFENomina.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboAmbienteFENomina.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboAmbienteFENomina.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboAmbienteFENomina.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboAmbienteFENomina.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboAmbienteFENomina.Size = New System.Drawing.Size(98, 20)
        Me.CboAmbienteFENomina.TabIndex = 92
        '
        'HgiLabel3
        '
        Me.HgiLabel3.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel3.Appearance.Options.UseFont = True
        Me.HgiLabel3.Location = New System.Drawing.Point(12, 14)
        Me.HgiLabel3.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel3.Name = "HgiLabel3"
        Me.HgiLabel3.P_Defecto = CType(0, Byte)
        Me.HgiLabel3.P_Edicion = -1
        Me.HgiLabel3.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel3.TabIndex = 4
        Me.HgiLabel3.Text = "Ident."
        Me.HgiLabel3.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDireccion
        '
        Me.TxtDireccion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDireccion.EnterMoveNextControl = True
        Me.TxtDireccion.Location = New System.Drawing.Point(84, 35)
        Me.TxtDireccion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDireccion.Name = "TxtDireccion"
        Me.TxtDireccion.P_Defecto = CType(0, Byte)
        Me.TxtDireccion.P_Edicion = -1
        Me.TxtDireccion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDireccion.P_Muestra = False
        Me.TxtDireccion.P_Tabla = ""
        Me.TxtDireccion.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtDireccion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDireccion.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtDireccion.Properties.Appearance.Options.UseBackColor = True
        Me.TxtDireccion.Properties.Appearance.Options.UseFont = True
        Me.TxtDireccion.Properties.Appearance.Options.UseForeColor = True
        Me.TxtDireccion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDireccion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDireccion.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtDireccion.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtDireccion.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtDireccion.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtDireccion.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtDireccion.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtDireccion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDireccion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDireccion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDireccion.Properties.ValidateOnEnterKey = True
        Me.TxtDireccion.Size = New System.Drawing.Size(258, 20)
        Me.TxtDireccion.TabIndex = 9
        Me.TxtDireccion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel14
        '
        Me.HgiLabel14.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel14.Appearance.Options.UseFont = True
        Me.HgiLabel14.Location = New System.Drawing.Point(342, 167)
        Me.HgiLabel14.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel14.Name = "HgiLabel14"
        Me.HgiLabel14.P_Defecto = CType(0, Byte)
        Me.HgiLabel14.P_Edicion = -1
        Me.HgiLabel14.Size = New System.Drawing.Size(107, 20)
        Me.HgiLabel14.TabIndex = 91
        Me.HgiLabel14.Text = "Ambiente Dian Nómina"
        Me.HgiLabel14.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDv
        '
        Me.TxtDv.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDv.EnterMoveNextControl = True
        Me.TxtDv.Location = New System.Drawing.Point(251, 14)
        Me.TxtDv.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDv.Name = "TxtDv"
        Me.TxtDv.P_Defecto = CType(1, Byte)
        Me.TxtDv.P_Edicion = -1
        Me.TxtDv.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDv.P_Muestra = False
        Me.TxtDv.P_Tabla = ""
        Me.TxtDv.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDv.Properties.Appearance.Options.UseFont = True
        Me.TxtDv.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDv.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDv.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDv.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDv.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDv.Properties.ValidateOnEnterKey = True
        Me.TxtDv.Size = New System.Drawing.Size(24, 20)
        Me.TxtDv.TabIndex = 7
        Me.TxtDv.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtNit
        '
        Me.TxtNit.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtNit.EnterMoveNextControl = True
        Me.TxtNit.Location = New System.Drawing.Point(129, 14)
        Me.TxtNit.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtNit.Name = "TxtNit"
        Me.TxtNit.P_Defecto = CType(1, Byte)
        Me.TxtNit.P_Edicion = -1
        Me.TxtNit.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtNit.P_Muestra = False
        Me.TxtNit.P_Tabla = ""
        Me.TxtNit.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtNit.Properties.Appearance.Options.UseFont = True
        Me.TxtNit.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtNit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNit.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtNit.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtNit.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtNit.Properties.ValidateOnEnterKey = True
        Me.TxtNit.Size = New System.Drawing.Size(121, 20)
        Me.TxtNit.TabIndex = 6
        Me.TxtNit.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel13
        '
        Me.HgiLabel13.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel13.Appearance.Options.UseFont = True
        Me.HgiLabel13.Location = New System.Drawing.Point(342, 144)
        Me.HgiLabel13.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel13.Name = "HgiLabel13"
        Me.HgiLabel13.P_Defecto = CType(0, Byte)
        Me.HgiLabel13.P_Edicion = -1
        Me.HgiLabel13.Size = New System.Drawing.Size(94, 20)
        Me.HgiLabel13.TabIndex = 28
        Me.HgiLabel13.Text = "Seccional de la Dian"
        Me.HgiLabel13.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtTelefono
        '
        Me.TxtTelefono.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTelefono.EnterMoveNextControl = True
        Me.TxtTelefono.Location = New System.Drawing.Point(84, 56)
        Me.TxtTelefono.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtTelefono.Name = "TxtTelefono"
        Me.TxtTelefono.P_Defecto = CType(0, Byte)
        Me.TxtTelefono.P_Edicion = -1
        Me.TxtTelefono.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtTelefono.P_Muestra = False
        Me.TxtTelefono.P_Tabla = ""
        Me.TxtTelefono.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtTelefono.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTelefono.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtTelefono.Properties.Appearance.Options.UseBackColor = True
        Me.TxtTelefono.Properties.Appearance.Options.UseFont = True
        Me.TxtTelefono.Properties.Appearance.Options.UseForeColor = True
        Me.TxtTelefono.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTelefono.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTelefono.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtTelefono.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtTelefono.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtTelefono.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtTelefono.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTelefono.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtTelefono.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtTelefono.Properties.ValidateOnEnterKey = True
        Me.TxtTelefono.Size = New System.Drawing.Size(101, 20)
        Me.TxtTelefono.TabIndex = 11
        Me.TxtTelefono.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtSeccionalDian
        '
        Me.TxtSeccionalDian.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSeccionalDian.EnterMoveNextControl = True
        Me.TxtSeccionalDian.Location = New System.Drawing.Point(504, 141)
        Me.TxtSeccionalDian.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtSeccionalDian.Name = "TxtSeccionalDian"
        Me.TxtSeccionalDian.P_Defecto = CType(0, Byte)
        Me.TxtSeccionalDian.P_Edicion = -1
        Me.TxtSeccionalDian.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtSeccionalDian.P_Muestra = False
        Me.TxtSeccionalDian.P_Tabla = ""
        Me.TxtSeccionalDian.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtSeccionalDian.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSeccionalDian.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtSeccionalDian.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSeccionalDian.Properties.Appearance.Options.UseFont = True
        Me.TxtSeccionalDian.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSeccionalDian.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSeccionalDian.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSeccionalDian.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSeccionalDian.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSeccionalDian.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSeccionalDian.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSeccionalDian.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSeccionalDian.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSeccionalDian.Properties.ValidateOnEnterKey = True
        Me.TxtSeccionalDian.Size = New System.Drawing.Size(98, 20)
        Me.TxtSeccionalDian.TabIndex = 29
        Me.TxtSeccionalDian.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtFax
        '
        Me.TxtFax.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtFax.EnterMoveNextControl = True
        Me.TxtFax.Location = New System.Drawing.Point(241, 56)
        Me.TxtFax.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtFax.Name = "TxtFax"
        Me.TxtFax.P_Defecto = CType(0, Byte)
        Me.TxtFax.P_Edicion = -1
        Me.TxtFax.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtFax.P_Muestra = False
        Me.TxtFax.P_Tabla = ""
        Me.TxtFax.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtFax.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtFax.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtFax.Properties.Appearance.Options.UseBackColor = True
        Me.TxtFax.Properties.Appearance.Options.UseFont = True
        Me.TxtFax.Properties.Appearance.Options.UseForeColor = True
        Me.TxtFax.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtFax.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFax.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtFax.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtFax.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtFax.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtFax.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtFax.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtFax.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtFax.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtFax.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtFax.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtFax.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtFax.Properties.ValidateOnEnterKey = True
        Me.TxtFax.Size = New System.Drawing.Size(101, 20)
        Me.TxtFax.TabIndex = 13
        Me.TxtFax.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TxtEmail
        '
        Me.TxtEmail.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEmail.EnterMoveNextControl = True
        Me.TxtEmail.Location = New System.Drawing.Point(504, 36)
        Me.TxtEmail.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.P_Defecto = CType(0, Byte)
        Me.TxtEmail.P_Edicion = -1
        Me.TxtEmail.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtEmail.P_Muestra = False
        Me.TxtEmail.P_Tabla = ""
        Me.TxtEmail.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEmail.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtEmail.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEmail.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEmail.Properties.Appearance.Options.UseFont = True
        Me.TxtEmail.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEmail.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEmail.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmail.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEmail.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEmail.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEmail.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEmail.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEmail.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEmail.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEmail.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEmail.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEmail.Properties.ValidateOnEnterKey = True
        Me.TxtEmail.Size = New System.Drawing.Size(223, 20)
        Me.TxtEmail.TabIndex = 20
        Me.TxtEmail.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel12
        '
        Me.HgiLabel12.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel12.Appearance.Options.UseFont = True
        Me.HgiLabel12.Location = New System.Drawing.Point(342, 123)
        Me.HgiLabel12.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel12.Name = "HgiLabel12"
        Me.HgiLabel12.P_Defecto = CType(0, Byte)
        Me.HgiLabel12.P_Edicion = -1
        Me.HgiLabel12.Size = New System.Drawing.Size(133, 20)
        Me.HgiLabel12.TabIndex = 26
        Me.HgiLabel12.Text = "Serial HGInet CloudServices"
        Me.HgiLabel12.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtWeb
        '
        Me.TxtWeb.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtWeb.EnterMoveNextControl = True
        Me.TxtWeb.Location = New System.Drawing.Point(84, 77)
        Me.TxtWeb.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtWeb.Name = "TxtWeb"
        Me.TxtWeb.P_Defecto = CType(0, Byte)
        Me.TxtWeb.P_Edicion = -1
        Me.TxtWeb.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtWeb.P_Muestra = False
        Me.TxtWeb.P_Tabla = ""
        Me.TxtWeb.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtWeb.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtWeb.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtWeb.Properties.Appearance.Options.UseBackColor = True
        Me.TxtWeb.Properties.Appearance.Options.UseFont = True
        Me.TxtWeb.Properties.Appearance.Options.UseForeColor = True
        Me.TxtWeb.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtWeb.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtWeb.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtWeb.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtWeb.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtWeb.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtWeb.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtWeb.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtWeb.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtWeb.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtWeb.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtWeb.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtWeb.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtWeb.Properties.ValidateOnEnterKey = True
        Me.TxtWeb.Size = New System.Drawing.Size(151, 20)
        Me.TxtWeb.TabIndex = 15
        Me.TxtWeb.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'txtSerialPagos
        '
        Me.txtSerialPagos.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.txtSerialPagos.EnterMoveNextControl = True
        Me.txtSerialPagos.Location = New System.Drawing.Point(504, 120)
        Me.txtSerialPagos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.txtSerialPagos.Name = "txtSerialPagos"
        Me.txtSerialPagos.P_Defecto = CType(0, Byte)
        Me.txtSerialPagos.P_Edicion = -1
        Me.txtSerialPagos.P_HgiNavegar = Me.HgiNavegar1
        Me.txtSerialPagos.P_Muestra = False
        Me.txtSerialPagos.P_Tabla = ""
        Me.txtSerialPagos.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.txtSerialPagos.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSerialPagos.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.txtSerialPagos.Properties.Appearance.Options.UseBackColor = True
        Me.txtSerialPagos.Properties.Appearance.Options.UseFont = True
        Me.txtSerialPagos.Properties.Appearance.Options.UseForeColor = True
        Me.txtSerialPagos.Properties.Appearance.Options.UseTextOptions = True
        Me.txtSerialPagos.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtSerialPagos.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.txtSerialPagos.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.txtSerialPagos.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.txtSerialPagos.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.txtSerialPagos.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.txtSerialPagos.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.txtSerialPagos.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.txtSerialPagos.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.txtSerialPagos.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.txtSerialPagos.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.txtSerialPagos.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.txtSerialPagos.Properties.ValidateOnEnterKey = True
        Me.txtSerialPagos.Size = New System.Drawing.Size(223, 20)
        Me.txtSerialPagos.TabIndex = 27
        Me.txtSerialPagos.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'TblCiudad
        '
        Me.TblCiudad._EsConsulta = False
        Me.TblCiudad._EsGrid = False
        Me.TblCiudad._EsPersonaliza = False
        Me.TblCiudad._EsTactil = False
        Me.TblCiudad.BackColor = System.Drawing.Color.Transparent
        Me.TblCiudad.CampoClave1 = Nothing
        Me.TblCiudad.CampoDes = Nothing
        Me.TblCiudad.Location = New System.Drawing.Point(432, 15)
        Me.TblCiudad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblCiudad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblCiudad.Name = "TblCiudad"
        Me.TblCiudad.P_Edicion = -1
        Me.TblCiudad.P_STT = Nothing
        Me.TblCiudad.P_Tooltip = Nothing
        Me.TblCiudad.PReadOnly = False
        Me.TblCiudad.Size = New System.Drawing.Size(296, 20)
        Me.TblCiudad.TabIndex = 18
        Me.TblCiudad.Tabla = "TblCiudades"
        Me.TblCiudad.titulo = "Ciudad"
        '
        'HgiLabel11
        '
        Me.HgiLabel11.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel11.Appearance.Options.UseFont = True
        Me.HgiLabel11.Location = New System.Drawing.Point(336, 101)
        Me.HgiLabel11.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel11.Name = "HgiLabel11"
        Me.HgiLabel11.P_Defecto = CType(0, Byte)
        Me.HgiLabel11.P_Edicion = -1
        Me.HgiLabel11.Size = New System.Drawing.Size(140, 20)
        Me.HgiLabel11.TabIndex = 24
        Me.HgiLabel11.Text = "Serial Facturación Electrónica"
        Me.HgiLabel11.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel4
        '
        Me.HgiLabel4.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel4.Appearance.Options.UseFont = True
        Me.HgiLabel4.Location = New System.Drawing.Point(12, 35)
        Me.HgiLabel4.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel4.Name = "HgiLabel4"
        Me.HgiLabel4.P_Defecto = CType(0, Byte)
        Me.HgiLabel4.P_Edicion = -1
        Me.HgiLabel4.Size = New System.Drawing.Size(43, 20)
        Me.HgiLabel4.TabIndex = 8
        Me.HgiLabel4.Text = "Dirección"
        Me.HgiLabel4.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtSerial
        '
        Me.TxtSerial.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtSerial.EnterMoveNextControl = True
        Me.TxtSerial.Location = New System.Drawing.Point(504, 99)
        Me.TxtSerial.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtSerial.Name = "TxtSerial"
        Me.TxtSerial.P_Defecto = CType(0, Byte)
        Me.TxtSerial.P_Edicion = -1
        Me.TxtSerial.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtSerial.P_Muestra = False
        Me.TxtSerial.P_Tabla = ""
        Me.TxtSerial.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtSerial.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtSerial.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtSerial.Properties.Appearance.Options.UseBackColor = True
        Me.TxtSerial.Properties.Appearance.Options.UseFont = True
        Me.TxtSerial.Properties.Appearance.Options.UseForeColor = True
        Me.TxtSerial.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtSerial.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSerial.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtSerial.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtSerial.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtSerial.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtSerial.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtSerial.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtSerial.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtSerial.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtSerial.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtSerial.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtSerial.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtSerial.Properties.ValidateOnEnterKey = True
        Me.TxtSerial.Size = New System.Drawing.Size(223, 20)
        Me.TxtSerial.TabIndex = 25
        Me.TxtSerial.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiLabel5
        '
        Me.HgiLabel5.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel5.Appearance.Options.UseFont = True
        Me.HgiLabel5.Location = New System.Drawing.Point(12, 56)
        Me.HgiLabel5.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel5.Name = "HgiLabel5"
        Me.HgiLabel5.P_Defecto = CType(0, Byte)
        Me.HgiLabel5.P_Edicion = -1
        Me.HgiLabel5.Size = New System.Drawing.Size(42, 20)
        Me.HgiLabel5.TabIndex = 10
        Me.HgiLabel5.Text = "Telefono"
        Me.HgiLabel5.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.ChkLicAdm)
        Me.HgiGroup2.Controls.Add(Me.ChkLicNom)
        Me.HgiGroup2.Controls.Add(Me.ChkLicPos)
        Me.HgiGroup2.Controls.Add(Me.ChkLicCon)
        Me.HgiGroup2.Location = New System.Drawing.Point(17, 253)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = -1
        Me.HgiGroup2.Size = New System.Drawing.Size(114, 82)
        Me.HgiGroup2.TabIndex = 31
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Licencia Para"
        '
        'ChkLicAdm
        '
        Me.ChkLicAdm.DeshabilitaM = True
        Me.ChkLicAdm.Location = New System.Drawing.Point(6, 18)
        Me.ChkLicAdm.Name = "ChkLicAdm"
        Me.ChkLicAdm.P_Edicion = -1
        Me.ChkLicAdm.Properties.AutoHeight = False
        Me.ChkLicAdm.Properties.AutoWidth = True
        Me.ChkLicAdm.Properties.Caption = "Administrativo"
        Me.ChkLicAdm.Size = New System.Drawing.Size(90, 19)
        Me.ChkLicAdm.TabIndex = 0
        '
        'ChkLicNom
        '
        Me.ChkLicNom.DeshabilitaM = True
        Me.ChkLicNom.Location = New System.Drawing.Point(6, 49)
        Me.ChkLicNom.Name = "ChkLicNom"
        Me.ChkLicNom.P_Edicion = 1
        Me.ChkLicNom.Properties.AutoHeight = False
        Me.ChkLicNom.Properties.AutoWidth = True
        Me.ChkLicNom.Properties.Caption = "Nomina"
        Me.ChkLicNom.Size = New System.Drawing.Size(57, 19)
        Me.ChkLicNom.TabIndex = 2
        '
        'ChkLicPos
        '
        Me.ChkLicPos.DeshabilitaM = True
        Me.ChkLicPos.Location = New System.Drawing.Point(6, 65)
        Me.ChkLicPos.Name = "ChkLicPos"
        Me.ChkLicPos.P_Edicion = 1
        Me.ChkLicPos.Properties.AutoHeight = False
        Me.ChkLicPos.Properties.AutoWidth = True
        Me.ChkLicPos.Properties.Caption = "POS"
        Me.ChkLicPos.Size = New System.Drawing.Size(42, 19)
        Me.ChkLicPos.TabIndex = 3
        '
        'ChkLicCon
        '
        Me.ChkLicCon.DeshabilitaM = True
        Me.ChkLicCon.Location = New System.Drawing.Point(6, 33)
        Me.ChkLicCon.Name = "ChkLicCon"
        Me.ChkLicCon.P_Edicion = 1
        Me.ChkLicCon.Properties.AutoHeight = False
        Me.ChkLicCon.Properties.AutoWidth = True
        Me.ChkLicCon.Properties.Caption = "Contable"
        Me.ChkLicCon.Size = New System.Drawing.Size(65, 19)
        Me.ChkLicCon.TabIndex = 1
        '
        'HgiLabel6
        '
        Me.HgiLabel6.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel6.Appearance.Options.UseFont = True
        Me.HgiLabel6.Location = New System.Drawing.Point(197, 56)
        Me.HgiLabel6.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel6.Name = "HgiLabel6"
        Me.HgiLabel6.P_Defecto = CType(0, Byte)
        Me.HgiLabel6.P_Edicion = -1
        Me.HgiLabel6.Size = New System.Drawing.Size(18, 20)
        Me.HgiLabel6.TabIndex = 12
        Me.HgiLabel6.Text = "Fax"
        Me.HgiLabel6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.ChkResp05)
        Me.HgiGroup1.Controls.Add(Me.ChkResp35)
        Me.HgiGroup1.Controls.Add(Me.CboRegimenVentas)
        Me.HgiGroup1.Controls.Add(Me.ChkResp09)
        Me.HgiGroup1.Controls.Add(Me.ChkAr)
        Me.HgiGroup1.Controls.Add(Me.ChkGc)
        Me.HgiGroup1.Controls.Add(Me.HgiLabel10)
        Me.HgiGroup1.Controls.Add(Me.ChkRImpRenta)
        Me.HgiGroup1.Controls.Add(Me.ChkResp07)
        Me.HgiGroup1.Location = New System.Drawing.Point(11, 122)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = -1
        Me.HgiGroup1.Size = New System.Drawing.Size(314, 130)
        Me.HgiGroup1.TabIndex = 30
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Responsabilidades"
        '
        'ChkResp05
        '
        Me.ChkResp05.DeshabilitaM = True
        Me.ChkResp05.Location = New System.Drawing.Point(6, 32)
        Me.ChkResp05.Name = "ChkResp05"
        Me.ChkResp05.P_Edicion = -1
        Me.ChkResp05.Properties.AutoHeight = False
        Me.ChkResp05.Properties.AutoWidth = True
        Me.ChkResp05.Properties.Caption = "05 - Impto. renta y compl. régimen ordinario"
        Me.ChkResp05.Size = New System.Drawing.Size(234, 19)
        Me.ChkResp05.TabIndex = 2
        '
        'ChkResp35
        '
        Me.ChkResp35.DeshabilitaM = True
        Me.ChkResp35.Location = New System.Drawing.Point(6, 112)
        Me.ChkResp35.Name = "ChkResp35"
        Me.ChkResp35.P_Edicion = -1
        Me.ChkResp35.Properties.AutoHeight = False
        Me.ChkResp35.Properties.AutoWidth = True
        Me.ChkResp35.Properties.Caption = "35 - Impuesto sobre la renta  para la Equidad CREE"
        Me.ChkResp35.Size = New System.Drawing.Size(268, 19)
        Me.ChkResp35.TabIndex = 7
        '
        'CboRegimenVentas
        '
        Me.CboRegimenVentas.EnterMoveNextControl = True
        Me.CboRegimenVentas.Location = New System.Drawing.Point(98, 12)
        Me.CboRegimenVentas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboRegimenVentas.Name = "CboRegimenVentas"
        Me.CboRegimenVentas.P_Defecto = CType(0, Byte)
        Me.CboRegimenVentas.P_Edicion = -1
        Me.CboRegimenVentas.P_HgiNavegar = Nothing
        Me.CboRegimenVentas.P_OcultarColumna0 = True
        Me.CboRegimenVentas.P_OcultarColumna2 = True
        Me.CboRegimenVentas.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboRegimenVentas.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboRegimenVentas.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboRegimenVentas.Properties.Appearance.Options.UseBackColor = True
        Me.CboRegimenVentas.Properties.Appearance.Options.UseFont = True
        Me.CboRegimenVentas.Properties.Appearance.Options.UseForeColor = True
        Me.CboRegimenVentas.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboRegimenVentas.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboRegimenVentas.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboRegimenVentas.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboRegimenVentas.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboRegimenVentas.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboRegimenVentas.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboRegimenVentas.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboRegimenVentas.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboRegimenVentas.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboRegimenVentas.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboRegimenVentas.Size = New System.Drawing.Size(210, 20)
        Me.CboRegimenVentas.TabIndex = 1
        '
        'ChkResp09
        '
        Me.ChkResp09.DeshabilitaM = True
        Me.ChkResp09.Location = New System.Drawing.Point(6, 63)
        Me.ChkResp09.Name = "ChkResp09"
        Me.ChkResp09.P_Edicion = -1
        Me.ChkResp09.Properties.AutoHeight = False
        Me.ChkResp09.Properties.AutoWidth = True
        Me.ChkResp09.Properties.Caption = "09 - Retencion en la fuente en el iva"
        Me.ChkResp09.Size = New System.Drawing.Size(196, 19)
        Me.ChkResp09.TabIndex = 4
        '
        'ChkAr
        '
        Me.ChkAr.DeshabilitaM = True
        Me.ChkAr.Location = New System.Drawing.Point(6, 96)
        Me.ChkAr.Name = "ChkAr"
        Me.ChkAr.P_Edicion = -1
        Me.ChkAr.Properties.AutoHeight = False
        Me.ChkAr.Properties.AutoWidth = True
        Me.ChkAr.Properties.Caption = "15 - Auto Retenedor"
        Me.ChkAr.Size = New System.Drawing.Size(121, 19)
        Me.ChkAr.TabIndex = 6
        '
        'ChkGc
        '
        Me.ChkGc.DeshabilitaM = True
        Me.ChkGc.Location = New System.Drawing.Point(6, 79)
        Me.ChkGc.Name = "ChkGc"
        Me.ChkGc.P_Edicion = -1
        Me.ChkGc.Properties.AutoHeight = False
        Me.ChkGc.Properties.AutoWidth = True
        Me.ChkGc.Properties.Caption = "13 - Gran Contribuyente"
        Me.ChkGc.Size = New System.Drawing.Size(139, 19)
        Me.ChkGc.TabIndex = 5
        '
        'HgiLabel10
        '
        Me.HgiLabel10.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel10.Appearance.Options.UseFont = True
        Me.HgiLabel10.Location = New System.Drawing.Point(10, 12)
        Me.HgiLabel10.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel10.Name = "HgiLabel10"
        Me.HgiLabel10.P_Defecto = CType(0, Byte)
        Me.HgiLabel10.P_Edicion = -1
        Me.HgiLabel10.Size = New System.Drawing.Size(77, 20)
        Me.HgiLabel10.TabIndex = 0
        Me.HgiLabel10.Text = "Régimen Ventas"
        Me.HgiLabel10.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'ChkRImpRenta
        '
        Me.ChkRImpRenta.DeshabilitaM = True
        Me.ChkRImpRenta.Location = New System.Drawing.Point(6, 12)
        Me.ChkRImpRenta.Name = "ChkRImpRenta"
        Me.ChkRImpRenta.P_Edicion = 1
        Me.ChkRImpRenta.Properties.AutoHeight = False
        Me.ChkRImpRenta.Properties.AutoWidth = True
        Me.ChkRImpRenta.Properties.Caption = "05 - Impto Renta y compl régimen ordinario"
        Me.ChkRImpRenta.Size = New System.Drawing.Size(229, 19)
        Me.ChkRImpRenta.TabIndex = 24
        Me.ChkRImpRenta.Visible = False
        '
        'ChkResp07
        '
        Me.ChkResp07.DeshabilitaM = True
        Me.ChkResp07.Location = New System.Drawing.Point(6, 47)
        Me.ChkResp07.Name = "ChkResp07"
        Me.ChkResp07.P_Edicion = -1
        Me.ChkResp07.Properties.AutoHeight = False
        Me.ChkResp07.Properties.AutoWidth = True
        Me.ChkResp07.Properties.Caption = "07 - Retencion en la fuente a titulo de renta"
        Me.ChkResp07.Size = New System.Drawing.Size(233, 19)
        Me.ChkResp07.TabIndex = 3
        '
        'HgiLabel7
        '
        Me.HgiLabel7.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel7.Appearance.Options.UseFont = True
        Me.HgiLabel7.Location = New System.Drawing.Point(432, 40)
        Me.HgiLabel7.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel7.Name = "HgiLabel7"
        Me.HgiLabel7.P_Defecto = CType(0, Byte)
        Me.HgiLabel7.P_Edicion = -1
        Me.HgiLabel7.Size = New System.Drawing.Size(24, 20)
        Me.HgiLabel7.TabIndex = 19
        Me.HgiLabel7.Text = "Email"
        Me.HgiLabel7.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TblActividad
        '
        Me.TblActividad._EsConsulta = False
        Me.TblActividad._EsGrid = False
        Me.TblActividad._EsPersonaliza = False
        Me.TblActividad._EsTactil = False
        Me.TblActividad.BackColor = System.Drawing.Color.Transparent
        Me.TblActividad.CampoClave1 = Nothing
        Me.TblActividad.CampoDes = Nothing
        Me.TblActividad.Location = New System.Drawing.Point(432, 78)
        Me.TblActividad.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblActividad.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblActividad.Name = "TblActividad"
        Me.TblActividad.P_Edicion = -1
        Me.TblActividad.P_STT = Nothing
        Me.TblActividad.P_Tooltip = Nothing
        Me.TblActividad.PReadOnly = False
        Me.TblActividad.Size = New System.Drawing.Size(296, 20)
        Me.TblActividad.TabIndex = 23
        Me.TblActividad.Tabla = "TblActividadEco"
        Me.TblActividad.titulo = "Actividad"
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Appearance.Options.UseFont = True
        Me.HgiLabel8.Location = New System.Drawing.Point(16, 77)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = -1
        Me.HgiLabel8.Size = New System.Drawing.Size(22, 20)
        Me.HgiLabel8.TabIndex = 14
        Me.HgiLabel8.Text = "Web"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'CboTipoId
        '
        Me.CboTipoId.EnterMoveNextControl = True
        Me.CboTipoId.Location = New System.Drawing.Point(84, 14)
        Me.CboTipoId.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipoId.Name = "CboTipoId"
        Me.CboTipoId.P_Defecto = CType(0, Byte)
        Me.CboTipoId.P_Edicion = -1
        Me.CboTipoId.P_HgiNavegar = Nothing
        Me.CboTipoId.P_OcultarColumna0 = True
        Me.CboTipoId.P_OcultarColumna2 = True
        Me.CboTipoId.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipoId.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipoId.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipoId.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipoId.Properties.Appearance.Options.UseFont = True
        Me.CboTipoId.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipoId.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipoId.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipoId.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipoId.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipoId.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipoId.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipoId.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipoId.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipoId.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboTipoId.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipoId.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipoId.Size = New System.Drawing.Size(44, 20)
        Me.CboTipoId.TabIndex = 5
        '
        'CboTipoPersona
        '
        Me.CboTipoPersona.EnterMoveNextControl = True
        Me.CboTipoPersona.Location = New System.Drawing.Point(84, 98)
        Me.CboTipoPersona.MinimumSize = New System.Drawing.Size(0, 20)
        Me.CboTipoPersona.Name = "CboTipoPersona"
        Me.CboTipoPersona.P_Defecto = CType(0, Byte)
        Me.CboTipoPersona.P_Edicion = -1
        Me.CboTipoPersona.P_HgiNavegar = Nothing
        Me.CboTipoPersona.P_OcultarColumna0 = True
        Me.CboTipoPersona.P_OcultarColumna2 = True
        Me.CboTipoPersona.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.CboTipoPersona.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CboTipoPersona.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.CboTipoPersona.Properties.Appearance.Options.UseBackColor = True
        Me.CboTipoPersona.Properties.Appearance.Options.UseFont = True
        Me.CboTipoPersona.Properties.Appearance.Options.UseForeColor = True
        Me.CboTipoPersona.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.CboTipoPersona.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.CboTipoPersona.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.CboTipoPersona.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.CboTipoPersona.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.CboTipoPersona.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.CboTipoPersona.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.CboTipoPersona.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.CboTipoPersona.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
        Me.CboTipoPersona.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.CboTipoPersona.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.CboTipoPersona.Size = New System.Drawing.Size(132, 20)
        Me.CboTipoPersona.TabIndex = 17
        '
        'HgiLabel9
        '
        Me.HgiLabel9.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel9.Appearance.Options.UseFont = True
        Me.HgiLabel9.Location = New System.Drawing.Point(432, 62)
        Me.HgiLabel9.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel9.Name = "HgiLabel9"
        Me.HgiLabel9.P_Defecto = CType(0, Byte)
        Me.HgiLabel9.P_Edicion = -1
        Me.HgiLabel9.Size = New System.Drawing.Size(20, 20)
        Me.HgiLabel9.TabIndex = 21
        Me.HgiLabel9.Text = "EAN"
        Me.HgiLabel9.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel23
        '
        Me.HgiLabel23.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel23.Appearance.Options.UseFont = True
        Me.HgiLabel23.Location = New System.Drawing.Point(14, 98)
        Me.HgiLabel23.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel23.Name = "HgiLabel23"
        Me.HgiLabel23.P_Defecto = CType(0, Byte)
        Me.HgiLabel23.P_Edicion = -1
        Me.HgiLabel23.Size = New System.Drawing.Size(62, 20)
        Me.HgiLabel23.TabIndex = 16
        Me.HgiLabel23.Text = "Tipo Persona"
        Me.HgiLabel23.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtEAN
        '
        Me.TxtEAN.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtEAN.EnterMoveNextControl = True
        Me.TxtEAN.Location = New System.Drawing.Point(504, 57)
        Me.TxtEAN.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtEAN.Name = "TxtEAN"
        Me.TxtEAN.P_Defecto = CType(0, Byte)
        Me.TxtEAN.P_Edicion = -1
        Me.TxtEAN.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtEAN.P_Muestra = False
        Me.TxtEAN.P_Tabla = ""
        Me.TxtEAN.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtEAN.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtEAN.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtEAN.Properties.Appearance.Options.UseBackColor = True
        Me.TxtEAN.Properties.Appearance.Options.UseFont = True
        Me.TxtEAN.Properties.Appearance.Options.UseForeColor = True
        Me.TxtEAN.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtEAN.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEAN.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtEAN.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtEAN.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtEAN.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtEAN.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtEAN.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtEAN.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtEAN.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtEAN.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtEAN.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtEAN.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtEAN.Properties.ValidateOnEnterKey = True
        Me.TxtEAN.Size = New System.Drawing.Size(223, 20)
        Me.TxtEAN.TabIndex = 22
        Me.TxtEAN.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Tercero
        '
        Me.Tercero.Controls.Add(Me.DgrTercero)
        Me.Tercero.Name = "Tercero"
        Me.Tercero.PageEnabled = False
        Me.Tercero.Size = New System.Drawing.Size(739, 359)
        Me.Tercero.Tag = "2"
        Me.Tercero.Text = "Tercero"
        '
        'DgrTercero
        '
        Me.DgrTercero.Adicionar = True
        Me.DgrTercero.AutoGuardar = False
        Me.DgrTercero.CamposAnt = True
        Me.DgrTercero.Defecto = True
        Me.DgrTercero.DesactivarEvento = False
        Me.DgrTercero.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrTercero.Location = New System.Drawing.Point(3, 6)
        Me.DgrTercero.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrTercero.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrTercero.MuestraGrupo = False
        Me.DgrTercero.MuestraTitulo = True
        Me.DgrTercero.Name = "DgrTercero"
        Me.DgrTercero.P_Edicion = 1
        Me.DgrTercero.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepBoton})
        Me.DgrTercero.Size = New System.Drawing.Size(722, 206)
        Me.DgrTercero.SoloLectura = False
        Me.DgrTercero.SoloLecturaW = False
        Me.DgrTercero.TabIndex = 3
        Me.DgrTercero.TeclaMaestro = False
        Me.DgrTercero.Titulo = "Parametrización de lista de Precios"
        Me.DgrTercero.ValidaCeros = True
        '
        'RepBoton
        '
        Me.RepBoton.AutoHeight = False
        EditorButtonImageOptions1.Image = CType(resources.GetObject("EditorButtonImageOptions1.Image"), System.Drawing.Image)
        Me.RepBoton.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, True, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.RepBoton.Name = "RepBoton"
        '
        'cmdDuplicar
        '
        Me.cmdDuplicar.DeshabilitaM = True
        Me.cmdDuplicar.Location = New System.Drawing.Point(661, 8)
        Me.cmdDuplicar.Name = "cmdDuplicar"
        Me.cmdDuplicar.Oculta = False
        Me.cmdDuplicar.P_Edicion = -1
        Me.cmdDuplicar.Size = New System.Drawing.Size(59, 27)
        Me.cmdDuplicar.TabIndex = 88
        Me.cmdDuplicar.Text = "Duplicar"
        '
        'TxtResolAR
        '
        Me.TxtResolAR.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtResolAR.EnterMoveNextControl = True
        Me.TxtResolAR.Location = New System.Drawing.Point(521, 26)
        Me.TxtResolAR.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtResolAR.Name = "TxtResolAR"
        Me.TxtResolAR.P_Defecto = CType(0, Byte)
        Me.TxtResolAR.P_Edicion = 1
        Me.TxtResolAR.P_HgiNavegar = Nothing
        Me.TxtResolAR.P_Muestra = False
        Me.TxtResolAR.P_Tabla = ""
        Me.TxtResolAR.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtResolAR.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtResolAR.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtResolAR.Properties.Appearance.Options.UseBackColor = True
        Me.TxtResolAR.Properties.Appearance.Options.UseFont = True
        Me.TxtResolAR.Properties.Appearance.Options.UseForeColor = True
        Me.TxtResolAR.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtResolAR.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResolAR.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtResolAR.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtResolAR.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtResolAR.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtResolAR.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtResolAR.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtResolAR.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtResolAR.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtResolAR.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtResolAR.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtResolAR.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtResolAR.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtResolAR.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtResolAR.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResolAR.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtResolAR.Size = New System.Drawing.Size(199, 20)
        Me.TxtResolAR.TabIndex = 30
        Me.TxtResolAR.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtResolAR.Visible = False
        '
        'TxtResolGc
        '
        Me.TxtResolGc.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtResolGc.EnterMoveNextControl = True
        Me.TxtResolGc.Location = New System.Drawing.Point(521, 5)
        Me.TxtResolGc.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtResolGc.Name = "TxtResolGc"
        Me.TxtResolGc.P_Defecto = CType(0, Byte)
        Me.TxtResolGc.P_Edicion = 1
        Me.TxtResolGc.P_HgiNavegar = Nothing
        Me.TxtResolGc.P_Muestra = False
        Me.TxtResolGc.P_Tabla = ""
        Me.TxtResolGc.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.TxtResolGc.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtResolGc.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.TxtResolGc.Properties.Appearance.Options.UseBackColor = True
        Me.TxtResolGc.Properties.Appearance.Options.UseFont = True
        Me.TxtResolGc.Properties.Appearance.Options.UseForeColor = True
        Me.TxtResolGc.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtResolGc.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResolGc.Properties.AppearanceDisabled.BackColor = System.Drawing.Color.LightGray
        Me.TxtResolGc.Properties.AppearanceDisabled.ForeColor = System.Drawing.Color.Gray
        Me.TxtResolGc.Properties.AppearanceDisabled.Options.UseBackColor = True
        Me.TxtResolGc.Properties.AppearanceDisabled.Options.UseForeColor = True
        Me.TxtResolGc.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.TxtResolGc.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.TxtResolGc.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.TxtResolGc.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.TxtResolGc.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.TxtResolGc.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.TxtResolGc.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.TxtResolGc.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.TxtResolGc.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtResolGc.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtResolGc.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtResolGc.Size = New System.Drawing.Size(199, 20)
        Me.TxtResolGc.TabIndex = 28
        Me.TxtResolGc.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        Me.TxtResolGc.Visible = False
        '
        'HgiLabel2
        '
        Me.HgiLabel2.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel2.Appearance.Options.UseFont = True
        Me.HgiLabel2.Location = New System.Drawing.Point(9, 25)
        Me.HgiLabel2.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel2.Name = "HgiLabel2"
        Me.HgiLabel2.P_Defecto = CType(0, Byte)
        Me.HgiLabel2.P_Edicion = -1
        Me.HgiLabel2.Size = New System.Drawing.Size(54, 20)
        Me.HgiLabel2.TabIndex = 2
        Me.HgiLabel2.Text = "Descripción"
        Me.HgiLabel2.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Appearance.Options.UseFont = True
        Me.HgiLabel1.Location = New System.Drawing.Point(9, 0)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = -1
        Me.HgiLabel1.Size = New System.Drawing.Size(33, 20)
        Me.HgiLabel1.TabIndex = 0
        Me.HgiLabel1.Text = "Código"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtDescripcion.EnterMoveNextControl = True
        Me.TxtDescripcion.Location = New System.Drawing.Point(81, 25)
        Me.TxtDescripcion.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.P_Defecto = CType(1, Byte)
        Me.TxtDescripcion.P_Edicion = -1
        Me.TxtDescripcion.P_HgiNavegar = Me.HgiNavegar1
        Me.TxtDescripcion.P_Muestra = False
        Me.TxtDescripcion.P_Tabla = ""
        Me.TxtDescripcion.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDescripcion.Properties.Appearance.Options.UseFont = True
        Me.TxtDescripcion.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtDescripcion.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.TxtDescripcion.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtDescripcion.Properties.ValidateOnEnterKey = True
        Me.TxtDescripcion.Size = New System.Drawing.Size(384, 20)
        Me.TxtDescripcion.TabIndex = 3
        Me.TxtDescripcion.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(81, 3)
        Me.HgiText1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(1, Byte)
        Me.HgiText1.P_Edicion = -1
        Me.HgiText1.P_HgiNavegar = Me.HgiNavegar1
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblEmpresas"
        Me.HgiText1.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiText1.Properties.Appearance.Options.UseFont = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(91, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(758, 451)
        Me.Detalle.Tag = -1
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.DesactivarEvento = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = 1
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemLookUpEdit1, Me.RepositoryItemSpinEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(758, 451)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemLookUpEdit1
        '
        Me.RepositoryItemLookUpEdit1.AutoHeight = False
        Me.RepositoryItemLookUpEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.RepositoryItemLookUpEdit1.Name = "RepositoryItemLookUpEdit1"
        '
        'RepositoryItemSpinEdit1
        '
        Me.RepositoryItemSpinEdit1.AutoHeight = False
        Me.RepositoryItemSpinEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemSpinEdit1.Name = "RepositoryItemSpinEdit1"
        '
        'DxErrorProvider1
        '
        Me.DxErrorProvider1.ContainerControl = Me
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(755, 35)
        Me.PanelTitulo.TabIndex = 1
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'FrmEmpresas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(804, 575)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmEmpresas"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "AEmpresas"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        Me.PanelPpal.PerformLayout()
        CType(Me.Tab, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tab.ResumeLayout(False)
        Me.General.ResumeLayout(False)
        Me.General.PerformLayout()
        CType(Me.CboAmbienteFENomina.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDireccion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDv.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtNit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTelefono.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSeccionalDian.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtFax.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEmail.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtWeb.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSerialPagos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtSerial.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.ChkLicAdm.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkLicNom.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkLicPos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkLicCon.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.HgiGroup1.PerformLayout()
        CType(Me.ChkResp05.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkResp35.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboRegimenVentas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkResp09.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkAr.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkGc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkRImpRenta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkResp07.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboTipoId.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CboTipoPersona.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtEAN.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Tercero.ResumeLayout(False)
        CType(Me.DgrTercero, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepBoton, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtResolAR.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtResolGc.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtDescripcion.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemLookUpEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemSpinEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    'Friend WithEvents HgiDataSet As Hgi.HgiDataSet
    'Friend WithEvents TblAreasTableAdapter As Hgi.HgiDataSetTableAdapters.TblAreasTableAdapter
    Public WithEvents ColorFondo3 As Dna2.Forms.ColorWithAlpha
    Public WithEvents ColorFondo4 As Dna2.Forms.ColorWithAlpha
    Public WithEvents XtraTabControl1 As FworkHgi.HgiTab
    Public WithEvents Detalle As DevExpress.XtraTab.XtraTabPage
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents HgiNavegar1 As FworkHgi.HgiNavegar
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtDescripcion As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Friend WithEvents RepositoryItemLookUpEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents RepositoryItemSpinEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit
    Friend WithEvents TxtDireccion As FworkHgi.HgiText
    Friend WithEvents TxtDv As FworkHgi.HgiText
    Friend WithEvents TxtNit As FworkHgi.HgiText
    Friend WithEvents TxtWeb As FworkHgi.HgiText
    Friend WithEvents TxtEmail As FworkHgi.HgiText
    Friend WithEvents TxtFax As FworkHgi.HgiText
    Friend WithEvents TxtTelefono As FworkHgi.HgiText
    Friend WithEvents TblCiudad As FworkHgi.HgiComboTabla
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel5 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel4 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel3 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel2 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel7 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel6 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel23 As FworkHgi.HgiLabel
    Friend WithEvents CboTipoPersona As FworkHgi.HgiComboMultiple
    Friend WithEvents TxtResolGc As FworkHgi.HgiText
    Friend WithEvents TxtResolAR As FworkHgi.HgiText
    Friend WithEvents HgiLabel9 As FworkHgi.HgiLabel
    Friend WithEvents TxtEAN As FworkHgi.HgiText
    Friend WithEvents CboTipoId As FworkHgi.HgiComboMultiple
    Friend WithEvents TblActividad As FworkHgi.HgiComboTabla
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents ChkResp35 As FworkHgi.HgiCheck
    Friend WithEvents CboRegimenVentas As FworkHgi.HgiComboMultiple
    Friend WithEvents ChkResp09 As FworkHgi.HgiCheck
    Friend WithEvents ChkAr As FworkHgi.HgiCheck
    Friend WithEvents ChkGc As FworkHgi.HgiCheck
    Friend WithEvents HgiLabel10 As FworkHgi.HgiLabel
    Friend WithEvents ChkRImpRenta As FworkHgi.HgiCheck
    Friend WithEvents ChkResp07 As FworkHgi.HgiCheck
    Friend WithEvents ChkResp05 As FworkHgi.HgiCheck
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents ChkLicAdm As FworkHgi.HgiCheck
    Friend WithEvents ChkLicNom As FworkHgi.HgiCheck
    Friend WithEvents ChkLicPos As FworkHgi.HgiCheck
	Friend WithEvents ChkLicCon As FworkHgi.HgiCheck
	Friend WithEvents HgiLabel11 As FworkHgi.HgiLabel
    Friend WithEvents TxtSerial As FworkHgi.HgiText
	Friend WithEvents HgiLabel12 As HgiLabel
	Friend WithEvents txtSerialPagos As HgiText
    Friend WithEvents cmdDuplicar As HgiBoton
    Friend WithEvents HgiLabel13 As HgiLabel
    Friend WithEvents TxtSeccionalDian As HgiText
    Friend WithEvents HgiLabel14 As HgiLabel
    Friend WithEvents Tab As HgiTab
    Friend WithEvents General As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents Tercero As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DgrTercero As HgiGrid
    Friend WithEvents RepBoton As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents CboAmbienteFENomina As HgiComboMultiple
#End Region
End Class