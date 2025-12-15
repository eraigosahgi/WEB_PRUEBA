<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmConsultaTercero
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmConsultaTercero))
        Me.BtnAceptar = New DevExpress.XtraEditors.SimpleButton()
        Me.BtnCancelar = New DevExpress.XtraEditors.SimpleButton()
        Me.LabelControl3 = New DevExpress.XtraEditors.LabelControl()
        Me.ImageCollection2 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.FolderBrowserDialog1 = New System.Windows.Forms.FolderBrowserDialog()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LblTxtPuntos = New FworkHgi.HgiLblTxt()
        Me.HgiGroup4 = New FworkHgi.HgiGroup()
        Me.LblTxtCCTotal = New FworkHgi.HgiLblTxt()
        Me.LblTxtCCDisponible = New FworkHgi.HgiLblTxt()
        Me.HgiGroup3 = New FworkHgi.HgiGroup()
        Me.LblTxtDMMayor = New FworkHgi.HgiLblTxt()
        Me.LblTxtDMPromedio = New FworkHgi.HgiLblTxt()
        Me.HgiGroup2 = New FworkHgi.HgiGroup()
        Me.TxtMPGeneral = New FworkHgi.HgiText()
        Me.TxtMPAno = New FworkHgi.HgiText()
        Me.TxtMPMes = New FworkHgi.HgiText()
        Me.HgiLabel1 = New FworkHgi.HgiLabel()
        Me.HgiLabel8 = New FworkHgi.HgiLabel()
        Me.LblTxtPPMes = New FworkHgi.HgiLblTxt()
        Me.LblTxtPPGeneral = New FworkHgi.HgiLblTxt()
        Me.LblTxtPPAno = New FworkHgi.HgiLblTxt()
        Me.HgiGroup1 = New FworkHgi.HgiGroup()
        Me.LblTxtCartera = New FworkHgi.HgiLblTxt()
        Me.LblTxtPagos = New FworkHgi.HgiLblTxt()
        Me.LblTxtVentas = New FworkHgi.HgiLblTxt()
        Me.TblTercero = New FworkHgi.HgiComboTabla()
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.HgiGroup4.SuspendLayout()
        Me.HgiGroup3.SuspendLayout()
        Me.HgiGroup2.SuspendLayout()
        CType(Me.TxtMPGeneral.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMPAno.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtMPMes.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.HgiGroup1.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnAceptar.Location = New System.Drawing.Point(358, 6)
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
        Me.BtnCancelar.Visible = False
        '
        'LabelControl3
        '
        Me.LabelControl3.Appearance.BackColor = System.Drawing.Color.LightSteelBlue
        Me.LabelControl3.Appearance.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LabelControl3.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Me.LabelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None
        Me.LabelControl3.Dock = System.Windows.Forms.DockStyle.Top
        Me.LabelControl3.Location = New System.Drawing.Point(0, 0)
        Me.LabelControl3.Name = "LabelControl3"
        Me.LabelControl3.Size = New System.Drawing.Size(454, 30)
        Me.LabelControl3.TabIndex = 0
        Me.LabelControl3.Text = "Historia del tercero"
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
        Me.Panel1.TabIndex = 4
        '
        'LblTxtPuntos
        '
        Me.LblTxtPuntos.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtPuntos.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtPuntos.Location = New System.Drawing.Point(251, 166)
        Me.LblTxtPuntos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtPuntos.Name = "LblTxtPuntos"
        Me.LblTxtPuntos.P_Defecto = CType(1, Byte)
        Me.LblTxtPuntos.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtPuntos.TabIndex = 15
        Me.LblTxtPuntos.titulo = "Puntos"
        Me.LblTxtPuntos.Visible = False
        '
        'HgiGroup4
        '
        Me.HgiGroup4.Controls.Add(Me.LblTxtCCTotal)
        Me.HgiGroup4.Controls.Add(Me.LblTxtCCDisponible)
        Me.HgiGroup4.Location = New System.Drawing.Point(245, 101)
        Me.HgiGroup4.Name = "HgiGroup4"
        Me.HgiGroup4.P_Edicion = CType(1, Byte)
        Me.HgiGroup4.Size = New System.Drawing.Size(188, 59)
        Me.HgiGroup4.TabIndex = 14
        Me.HgiGroup4.TabStop = False
        Me.HgiGroup4.Text = "Cupo Credito"
        '
        'LblTxtCCTotal
        '
        Me.LblTxtCCTotal.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtCCTotal.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtCCTotal.Location = New System.Drawing.Point(6, 15)
        Me.LblTxtCCTotal.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtCCTotal.Name = "LblTxtCCTotal"
        Me.LblTxtCCTotal.P_Defecto = CType(1, Byte)
        Me.LblTxtCCTotal.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtCCTotal.TabIndex = 5
        Me.LblTxtCCTotal.titulo = "Total"
        '
        'LblTxtCCDisponible
        '
        Me.LblTxtCCDisponible.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtCCDisponible.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtCCDisponible.Location = New System.Drawing.Point(6, 36)
        Me.LblTxtCCDisponible.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtCCDisponible.Name = "LblTxtCCDisponible"
        Me.LblTxtCCDisponible.P_Defecto = CType(1, Byte)
        Me.LblTxtCCDisponible.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtCCDisponible.TabIndex = 9
        Me.LblTxtCCDisponible.titulo = "Disponible"
        '
        'HgiGroup3
        '
        Me.HgiGroup3.Controls.Add(Me.LblTxtDMMayor)
        Me.HgiGroup3.Controls.Add(Me.LblTxtDMPromedio)
        Me.HgiGroup3.Location = New System.Drawing.Point(245, 36)
        Me.HgiGroup3.Name = "HgiGroup3"
        Me.HgiGroup3.P_Edicion = CType(1, Byte)
        Me.HgiGroup3.Size = New System.Drawing.Size(188, 59)
        Me.HgiGroup3.TabIndex = 13
        Me.HgiGroup3.TabStop = False
        Me.HgiGroup3.Text = "Dias Mora"
        '
        'LblTxtDMMayor
        '
        Me.LblTxtDMMayor.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtDMMayor.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtDMMayor.Location = New System.Drawing.Point(6, 15)
        Me.LblTxtDMMayor.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtDMMayor.Name = "LblTxtDMMayor"
        Me.LblTxtDMMayor.P_Defecto = CType(1, Byte)
        Me.LblTxtDMMayor.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtDMMayor.TabIndex = 5
        Me.LblTxtDMMayor.titulo = "Mayor"
        '
        'LblTxtDMPromedio
        '
        Me.LblTxtDMPromedio.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtDMPromedio.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtDMPromedio.Location = New System.Drawing.Point(6, 36)
        Me.LblTxtDMPromedio.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtDMPromedio.Name = "LblTxtDMPromedio"
        Me.LblTxtDMPromedio.P_Defecto = CType(1, Byte)
        Me.LblTxtDMPromedio.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtDMPromedio.TabIndex = 9
        Me.LblTxtDMPromedio.titulo = "Promedio"
        '
        'HgiGroup2
        '
        Me.HgiGroup2.Controls.Add(Me.TxtMPGeneral)
        Me.HgiGroup2.Controls.Add(Me.TxtMPAno)
        Me.HgiGroup2.Controls.Add(Me.TxtMPMes)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel1)
        Me.HgiGroup2.Controls.Add(Me.HgiLabel8)
        Me.HgiGroup2.Controls.Add(Me.LblTxtPPMes)
        Me.HgiGroup2.Controls.Add(Me.LblTxtPPGeneral)
        Me.HgiGroup2.Controls.Add(Me.LblTxtPPAno)
        Me.HgiGroup2.Location = New System.Drawing.Point(2, 116)
        Me.HgiGroup2.Name = "HgiGroup2"
        Me.HgiGroup2.P_Edicion = CType(1, Byte)
        Me.HgiGroup2.Size = New System.Drawing.Size(203, 94)
        Me.HgiGroup2.TabIndex = 12
        Me.HgiGroup2.TabStop = False
        Me.HgiGroup2.Text = "Edad de Pagos"
        '
        'TxtMPGeneral
        '
        Me.TxtMPGeneral.EnterMoveNextControl = True
        Me.TxtMPGeneral.Location = New System.Drawing.Point(144, 69)
        Me.TxtMPGeneral.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMPGeneral.Name = "TxtMPGeneral"
        Me.TxtMPGeneral.P_Defecto = CType(1, Byte)
        Me.TxtMPGeneral.P_Edicion = CType(2, Byte)
        Me.TxtMPGeneral.P_HgiNavegar = Nothing
        Me.TxtMPGeneral.P_Muestra = False
        Me.TxtMPGeneral.P_Tabla = ""
        Me.TxtMPGeneral.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMPGeneral.Properties.Appearance.Options.UseFont = True
        Me.TxtMPGeneral.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMPGeneral.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPGeneral.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMPGeneral.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPGeneral.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMPGeneral.Properties.Mask.EditMask = "n"
        Me.TxtMPGeneral.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMPGeneral.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMPGeneral.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMPGeneral.Size = New System.Drawing.Size(54, 20)
        Me.TxtMPGeneral.TabIndex = 15
        Me.TxtMPGeneral.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtMPAno
        '
        Me.TxtMPAno.EnterMoveNextControl = True
        Me.TxtMPAno.Location = New System.Drawing.Point(144, 48)
        Me.TxtMPAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMPAno.Name = "TxtMPAno"
        Me.TxtMPAno.P_Defecto = CType(1, Byte)
        Me.TxtMPAno.P_Edicion = CType(2, Byte)
        Me.TxtMPAno.P_HgiNavegar = Nothing
        Me.TxtMPAno.P_Muestra = False
        Me.TxtMPAno.P_Tabla = ""
        Me.TxtMPAno.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMPAno.Properties.Appearance.Options.UseFont = True
        Me.TxtMPAno.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMPAno.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPAno.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMPAno.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPAno.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMPAno.Properties.Mask.EditMask = "n"
        Me.TxtMPAno.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMPAno.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMPAno.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMPAno.Size = New System.Drawing.Size(54, 20)
        Me.TxtMPAno.TabIndex = 14
        Me.TxtMPAno.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtMPMes
        '
        Me.TxtMPMes.EnterMoveNextControl = True
        Me.TxtMPMes.Location = New System.Drawing.Point(144, 27)
        Me.TxtMPMes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.TxtMPMes.Name = "TxtMPMes"
        Me.TxtMPMes.P_Defecto = CType(1, Byte)
        Me.TxtMPMes.P_Edicion = CType(2, Byte)
        Me.TxtMPMes.P_HgiNavegar = Nothing
        Me.TxtMPMes.P_Muestra = False
        Me.TxtMPMes.P_Tabla = ""
        Me.TxtMPMes.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMPMes.Properties.Appearance.Options.UseFont = True
        Me.TxtMPMes.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtMPMes.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPMes.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtMPMes.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtMPMes.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.TxtMPMes.Properties.Mask.EditMask = "n"
        Me.TxtMPMes.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtMPMes.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtMPMes.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtMPMes.Size = New System.Drawing.Size(54, 20)
        Me.TxtMPMes.TabIndex = 13
        Me.TxtMPMes.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'HgiLabel1
        '
        Me.HgiLabel1.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel1.Location = New System.Drawing.Point(168, 5)
        Me.HgiLabel1.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel1.Name = "HgiLabel1"
        Me.HgiLabel1.P_Defecto = CType(0, Byte)
        Me.HgiLabel1.P_Edicion = CType(1, Byte)
        Me.HgiLabel1.Size = New System.Drawing.Size(30, 20)
        Me.HgiLabel1.TabIndex = 12
        Me.HgiLabel1.Text = "Mayor"
        Me.HgiLabel1.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'HgiLabel8
        '
        Me.HgiLabel8.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HgiLabel8.Location = New System.Drawing.Point(97, 5)
        Me.HgiLabel8.MinimumSize = New System.Drawing.Size(0, 20)
        Me.HgiLabel8.Name = "HgiLabel8"
        Me.HgiLabel8.P_Defecto = CType(0, Byte)
        Me.HgiLabel8.P_Edicion = CType(1, Byte)
        Me.HgiLabel8.Size = New System.Drawing.Size(44, 20)
        Me.HgiLabel8.TabIndex = 11
        Me.HgiLabel8.Text = "Promedio"
        Me.HgiLabel8.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblTxtPPMes
        '
        Me.LblTxtPPMes.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtPPMes.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtPPMes.Location = New System.Drawing.Point(6, 27)
        Me.LblTxtPPMes.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtPPMes.Name = "LblTxtPPMes"
        Me.LblTxtPPMes.P_Defecto = CType(1, Byte)
        Me.LblTxtPPMes.Size = New System.Drawing.Size(135, 20)
        Me.LblTxtPPMes.TabIndex = 5
        Me.LblTxtPPMes.titulo = "Mes"
        '
        'LblTxtPPGeneral
        '
        Me.LblTxtPPGeneral.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtPPGeneral.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtPPGeneral.Location = New System.Drawing.Point(6, 69)
        Me.LblTxtPPGeneral.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtPPGeneral.Name = "LblTxtPPGeneral"
        Me.LblTxtPPGeneral.P_Defecto = CType(1, Byte)
        Me.LblTxtPPGeneral.Size = New System.Drawing.Size(135, 20)
        Me.LblTxtPPGeneral.TabIndex = 10
        Me.LblTxtPPGeneral.titulo = "General"
        '
        'LblTxtPPAno
        '
        Me.LblTxtPPAno.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtPPAno.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtPPAno.Location = New System.Drawing.Point(6, 48)
        Me.LblTxtPPAno.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtPPAno.Name = "LblTxtPPAno"
        Me.LblTxtPPAno.P_Defecto = CType(1, Byte)
        Me.LblTxtPPAno.Size = New System.Drawing.Size(135, 20)
        Me.LblTxtPPAno.TabIndex = 9
        Me.LblTxtPPAno.titulo = "Año"
        '
        'HgiGroup1
        '
        Me.HgiGroup1.Controls.Add(Me.LblTxtCartera)
        Me.HgiGroup1.Controls.Add(Me.LblTxtPagos)
        Me.HgiGroup1.Controls.Add(Me.LblTxtVentas)
        Me.HgiGroup1.Location = New System.Drawing.Point(2, 36)
        Me.HgiGroup1.Name = "HgiGroup1"
        Me.HgiGroup1.P_Edicion = CType(1, Byte)
        Me.HgiGroup1.Size = New System.Drawing.Size(188, 79)
        Me.HgiGroup1.TabIndex = 11
        Me.HgiGroup1.TabStop = False
        Me.HgiGroup1.Text = "Informacion Mes Actual"
        '
        'LblTxtCartera
        '
        Me.LblTxtCartera.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtCartera.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtCartera.Location = New System.Drawing.Point(6, 15)
        Me.LblTxtCartera.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtCartera.Name = "LblTxtCartera"
        Me.LblTxtCartera.P_Defecto = CType(1, Byte)
        Me.LblTxtCartera.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtCartera.TabIndex = 5
        Me.LblTxtCartera.titulo = "Cartera"
        '
        'LblTxtPagos
        '
        Me.LblTxtPagos.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtPagos.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtPagos.Location = New System.Drawing.Point(6, 57)
        Me.LblTxtPagos.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtPagos.Name = "LblTxtPagos"
        Me.LblTxtPagos.P_Defecto = CType(1, Byte)
        Me.LblTxtPagos.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtPagos.TabIndex = 10
        Me.LblTxtPagos.titulo = "Pagos"
        '
        'LblTxtVentas
        '
        Me.LblTxtVentas.BackColor = System.Drawing.Color.Transparent
        Me.LblTxtVentas.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTxtVentas.Location = New System.Drawing.Point(6, 36)
        Me.LblTxtVentas.MinimumSize = New System.Drawing.Size(0, 20)
        Me.LblTxtVentas.Name = "LblTxtVentas"
        Me.LblTxtVentas.P_Defecto = CType(1, Byte)
        Me.LblTxtVentas.Size = New System.Drawing.Size(176, 20)
        Me.LblTxtVentas.TabIndex = 9
        Me.LblTxtVentas.titulo = "Ventas"
        '
        'TblTercero
        '
        Me.TblTercero._EsConsulta = False
        Me.TblTercero._EsGrid = False
        Me.TblTercero._EsPersonaliza = False
        Me.TblTercero.BackColor = System.Drawing.Color.Transparent
        Me.TblTercero.CampoClave1 = Nothing
        Me.TblTercero.CampoDes = Nothing
        Me.TblTercero.Location = New System.Drawing.Point(0, 234)
        Me.TblTercero.MaximumSize = New System.Drawing.Size(500, 20)
        Me.TblTercero.MinimumSize = New System.Drawing.Size(150, 20)
        Me.TblTercero.Name = "TblTercero"
        Me.TblTercero.P_Edicion = CType(1, Byte)
        Me.TblTercero.P_STT = Nothing
        Me.TblTercero.P_Tooltip = Nothing
        Me.TblTercero.PReadOnly = False
        Me.TblTercero.Size = New System.Drawing.Size(433, 20)
        Me.TblTercero.TabIndex = 8
        Me.TblTercero.Tabla = "TblTerceros"
        Me.TblTercero.titulo = "Tercero"
        Me.TblTercero.Visible = False
        '
        'FrmConsultaTercero
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnAceptar
        Me.ClientSize = New System.Drawing.Size(454, 310)
        Me.ControlBox = False
        Me.Controls.Add(Me.LblTxtPuntos)
        Me.Controls.Add(Me.HgiGroup4)
        Me.Controls.Add(Me.HgiGroup3)
        Me.Controls.Add(Me.HgiGroup2)
        Me.Controls.Add(Me.HgiGroup1)
        Me.Controls.Add(Me.TblTercero)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.LabelControl3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.Name = "FrmConsultaTercero"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        CType(Me.ImageCollection2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.HgiGroup4.ResumeLayout(False)
        Me.HgiGroup3.ResumeLayout(False)
        Me.HgiGroup2.ResumeLayout(False)
        Me.HgiGroup2.PerformLayout()
        CType(Me.TxtMPGeneral.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMPAno.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtMPMes.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.HgiGroup1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents BtnAceptar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents BtnCancelar As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents LabelControl3 As DevExpress.XtraEditors.LabelControl
    Friend WithEvents ImageCollection2 As DevExpress.Utils.ImageCollection
    Public WithEvents FolderBrowserDialog1 As System.Windows.Forms.FolderBrowserDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents LblTxtCartera As FworkHgi.HgiLblTxt
    Friend WithEvents TblTercero As FworkHgi.HgiComboTabla
    Friend WithEvents LblTxtVentas As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtPagos As FworkHgi.HgiLblTxt
    Friend WithEvents HgiGroup1 As FworkHgi.HgiGroup
    Friend WithEvents HgiGroup2 As FworkHgi.HgiGroup
    Friend WithEvents LblTxtPPMes As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtPPGeneral As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtPPAno As FworkHgi.HgiLblTxt
    Friend WithEvents HgiGroup3 As FworkHgi.HgiGroup
    Friend WithEvents LblTxtDMMayor As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtDMPromedio As FworkHgi.HgiLblTxt
    Friend WithEvents HgiGroup4 As FworkHgi.HgiGroup
    Friend WithEvents LblTxtCCTotal As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtCCDisponible As FworkHgi.HgiLblTxt
    Friend WithEvents LblTxtPuntos As FworkHgi.HgiLblTxt
    Friend WithEvents HgiLabel1 As FworkHgi.HgiLabel
    Friend WithEvents HgiLabel8 As FworkHgi.HgiLabel
    Friend WithEvents TxtMPGeneral As FworkHgi.HgiText
    Friend WithEvents TxtMPAno As FworkHgi.HgiText
    Friend WithEvents TxtMPMes As FworkHgi.HgiText
End Class
