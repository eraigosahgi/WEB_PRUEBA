Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> Partial Class FrmRegimenLab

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRegimenLab))
        Me.ColorFondo3 = New Dna2.Forms.ColorWithAlpha()
        Me.ColorFondo4 = New Dna2.Forms.ColorWithAlpha()
        Me.XtraTabControl1 = New FworkHgi.HgiTab()
        Me.Registro = New DevExpress.XtraTab.XtraTabPage()
        Me.PanelPpal = New Dna2.Forms.AlphaGradientPanel()
        Me.ChkLiquidaSalario = New FworkHgi.HgiCheck()
        Me.ChkSabadosFestivos = New FworkHgi.HgiCheck()
        Me.ChkPrimaVacaciones = New FworkHgi.HgiCheck()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.HgiText6 = New FworkHgi.HgiText()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.HgiText5 = New FworkHgi.HgiText()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.HgiText4 = New FworkHgi.HgiText()
        Me.CheckEdit3 = New DevExpress.XtraEditors.CheckEdit()
        Me.CheckEdit2 = New DevExpress.XtraEditors.CheckEdit()
        Me.CheckEdit1 = New DevExpress.XtraEditors.CheckEdit()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.HgiText3 = New FworkHgi.HgiText()
        Me.HgiText2 = New FworkHgi.HgiText()
        Me.HgiText1 = New FworkHgi.HgiText()
        Me._LAbel1_1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Detalle = New DevExpress.XtraTab.XtraTabPage()
        Me.HgiGrid1 = New FworkHgi.HgiGrid()
        Me.RepositoryItemCheckEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit()
        Me.RepositoryItemTimeEdit1 = New DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit()
        Me.DxErrorProvider1 = New DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.HgiNavegar1 = New FworkHgi.HgiNavegar()
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.XtraTabControl1.SuspendLayout()
        Me.Registro.SuspendLayout()
        Me.PanelPpal.SuspendLayout()
        CType(Me.ChkLiquidaSalario.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkSabadosFestivos.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ChkPrimaVacaciones.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText6.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText5.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEdit3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEdit2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Detalle.SuspendLayout()
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DxErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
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
        Me.XtraTabControl1.Location = New System.Drawing.Point(6, 42)
        Me.XtraTabControl1.LookAndFeel.SkinName = "Black"
        Me.XtraTabControl1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.XtraTabControl1.Name = "XtraTabControl1"
        Me.XtraTabControl1.SelectedTabPage = Me.Registro
        Me.XtraTabControl1.Size = New System.Drawing.Size(529, 229)
        Me.XtraTabControl1.TabIndex = 21
        Me.XtraTabControl1.TabPages.AddRange(New DevExpress.XtraTab.XtraTabPage() {Me.Registro, Me.Detalle})
        Me.XtraTabControl1.TabStop = False
        '
        'Registro
        '
        Me.Registro.Appearance.PageClient.BackColor = System.Drawing.Color.Gainsboro
        Me.Registro.Appearance.PageClient.Options.UseBackColor = True
        Me.Registro.Controls.Add(Me.PanelPpal)
        Me.Registro.Name = "Registro"
        Me.Registro.Size = New System.Drawing.Size(502, 224)
        Me.Registro.Text = "Registro"
        '
        'PanelPpal
        '
        Me.PanelPpal.BackColor = System.Drawing.Color.Transparent
        Me.PanelPpal.Border = True
        Me.PanelPpal.BorderColor = System.Drawing.SystemColors.ActiveBorder
        Me.PanelPpal.ContentPadding = New System.Windows.Forms.Padding(0)
        Me.PanelPpal.Controls.Add(Me.ChkLiquidaSalario)
        Me.PanelPpal.Controls.Add(Me.ChkSabadosFestivos)
        Me.PanelPpal.Controls.Add(Me.ChkPrimaVacaciones)
        Me.PanelPpal.Controls.Add(Me.Label5)
        Me.PanelPpal.Controls.Add(Me.HgiText6)
        Me.PanelPpal.Controls.Add(Me.Label3)
        Me.PanelPpal.Controls.Add(Me.HgiText5)
        Me.PanelPpal.Controls.Add(Me.Label1)
        Me.PanelPpal.Controls.Add(Me.HgiText4)
        Me.PanelPpal.Controls.Add(Me.CheckEdit3)
        Me.PanelPpal.Controls.Add(Me.CheckEdit2)
        Me.PanelPpal.Controls.Add(Me.CheckEdit1)
        Me.PanelPpal.Controls.Add(Me.Label4)
        Me.PanelPpal.Controls.Add(Me.HgiText3)
        Me.PanelPpal.Controls.Add(Me.HgiText2)
        Me.PanelPpal.Controls.Add(Me.HgiText1)
        Me.PanelPpal.Controls.Add(Me._LAbel1_1)
        Me.PanelPpal.Controls.Add(Me.Label2)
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
        Me.PanelPpal.Size = New System.Drawing.Size(502, 224)
        Me.PanelPpal.TabIndex = 28
        '
        'ChkLiquidaSalario
        '
        Me.ChkLiquidaSalario.DeshabilitaM = True
        Me.ChkLiquidaSalario.Location = New System.Drawing.Point(6, 189)
        Me.ChkLiquidaSalario.Name = "ChkLiquidaSalario"
        Me.ChkLiquidaSalario.P_Edicion = CType(1, Byte)
        Me.ChkLiquidaSalario.Properties.AutoHeight = False
        Me.ChkLiquidaSalario.Properties.AutoWidth = True
        Me.ChkLiquidaSalario.Properties.Caption = "Liquida Salario Básico"
        Me.ChkLiquidaSalario.Size = New System.Drawing.Size(123, 19)
        Me.ChkLiquidaSalario.TabIndex = 54
        '
        'ChkSabadosFestivos
        '
        Me.ChkSabadosFestivos.DeshabilitaM = True
        Me.ChkSabadosFestivos.Location = New System.Drawing.Point(6, 164)
        Me.ChkSabadosFestivos.Name = "ChkSabadosFestivos"
        Me.ChkSabadosFestivos.P_Edicion = CType(1, Byte)
        Me.ChkSabadosFestivos.Properties.AutoHeight = False
        Me.ChkSabadosFestivos.Properties.AutoWidth = True
        Me.ChkSabadosFestivos.Properties.Caption = "No Labora Sabados"
        Me.ChkSabadosFestivos.Size = New System.Drawing.Size(115, 19)
        Me.ChkSabadosFestivos.TabIndex = 53
        '
        'ChkPrimaVacaciones
        '
        Me.ChkPrimaVacaciones.DeshabilitaM = True
        Me.ChkPrimaVacaciones.Location = New System.Drawing.Point(6, 139)
        Me.ChkPrimaVacaciones.Name = "ChkPrimaVacaciones"
        Me.ChkPrimaVacaciones.P_Edicion = CType(1, Byte)
        Me.ChkPrimaVacaciones.Properties.AutoHeight = False
        Me.ChkPrimaVacaciones.Properties.AutoWidth = True
        Me.ChkPrimaVacaciones.Properties.Caption = "Prima de Vacaciones"
        Me.ChkPrimaVacaciones.Size = New System.Drawing.Size(119, 19)
        Me.ChkPrimaVacaciones.TabIndex = 52
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(181, 140)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label5.Size = New System.Drawing.Size(35, 16)
        Me.Label5.TabIndex = 51
        Me.Label5.Text = "Dias"
        '
        'HgiText6
        '
        Me.HgiText6.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText6.EnterMoveNextControl = True
        Me.HgiText6.Location = New System.Drawing.Point(222, 137)
        Me.HgiText6.Name = "HgiText6"
        Me.HgiText6.P_Defecto = CType(0, Byte)
        Me.HgiText6.P_Edicion = CType(1, Byte)
        Me.HgiText6.P_Muestra = False
        Me.HgiText6.P_Tabla = ""
        Me.HgiText6.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText6.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText6.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText6.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText6.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText6.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText6.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText6.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText6.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText6.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText6.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText6.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText6.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText6.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText6.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText6.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText6.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText6.Size = New System.Drawing.Size(41, 20)
        Me.HgiText6.TabIndex = 10
        Me.HgiText6.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(181, 118)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(35, 16)
        Me.Label3.TabIndex = 49
        Me.Label3.Text = "Dias"
        '
        'HgiText5
        '
        Me.HgiText5.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText5.EnterMoveNextControl = True
        Me.HgiText5.Location = New System.Drawing.Point(222, 113)
        Me.HgiText5.Name = "HgiText5"
        Me.HgiText5.P_Defecto = CType(0, Byte)
        Me.HgiText5.P_Edicion = CType(1, Byte)
        Me.HgiText5.P_Muestra = False
        Me.HgiText5.P_Tabla = ""
        Me.HgiText5.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText5.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText5.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText5.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText5.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText5.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText5.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText5.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText5.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText5.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText5.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText5.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText5.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText5.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText5.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText5.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText5.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText5.Size = New System.Drawing.Size(41, 20)
        Me.HgiText5.TabIndex = 8
        Me.HgiText5.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(181, 94)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(35, 16)
        Me.Label1.TabIndex = 47
        Me.Label1.Text = "Dias"
        '
        'HgiText4
        '
        Me.HgiText4.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText4.EnterMoveNextControl = True
        Me.HgiText4.Location = New System.Drawing.Point(222, 89)
        Me.HgiText4.Name = "HgiText4"
        Me.HgiText4.P_Defecto = CType(0, Byte)
        Me.HgiText4.P_Edicion = CType(1, Byte)
        Me.HgiText4.P_Muestra = False
        Me.HgiText4.P_Tabla = ""
        Me.HgiText4.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText4.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText4.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText4.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText4.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText4.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText4.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText4.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText4.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText4.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText4.Size = New System.Drawing.Size(41, 20)
        Me.HgiText4.TabIndex = 6
        Me.HgiText4.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'CheckEdit3
        '
        Me.CheckEdit3.Location = New System.Drawing.Point(6, 114)
        Me.CheckEdit3.Name = "CheckEdit3"
        Me.CheckEdit3.Properties.Caption = "Vacaciones"
        Me.CheckEdit3.Size = New System.Drawing.Size(162, 19)
        Me.CheckEdit3.TabIndex = 7
        '
        'CheckEdit2
        '
        Me.CheckEdit2.Location = New System.Drawing.Point(6, 90)
        Me.CheckEdit2.Name = "CheckEdit2"
        Me.CheckEdit2.Properties.Caption = "Prima de Servicios"
        Me.CheckEdit2.Size = New System.Drawing.Size(162, 19)
        Me.CheckEdit2.TabIndex = 5
        '
        'CheckEdit1
        '
        Me.CheckEdit1.Location = New System.Drawing.Point(6, 66)
        Me.CheckEdit1.Name = "CheckEdit1"
        Me.CheckEdit1.Properties.Caption = "Cesantias"
        Me.CheckEdit1.Size = New System.Drawing.Size(162, 19)
        Me.CheckEdit1.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(181, 68)
        Me.Label4.Name = "Label4"
        Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label4.Size = New System.Drawing.Size(35, 16)
        Me.Label4.TabIndex = 41
        Me.Label4.Text = "Dias"
        '
        'HgiText3
        '
        Me.HgiText3.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText3.EnterMoveNextControl = True
        Me.HgiText3.Location = New System.Drawing.Point(222, 65)
        Me.HgiText3.Name = "HgiText3"
        Me.HgiText3.P_Defecto = CType(0, Byte)
        Me.HgiText3.P_Edicion = CType(1, Byte)
        Me.HgiText3.P_Muestra = False
        Me.HgiText3.P_Tabla = ""
        Me.HgiText3.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText3.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText3.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText3.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText3.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText3.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText3.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText3.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText3.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText3.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText3.Size = New System.Drawing.Size(41, 20)
        Me.HgiText3.TabIndex = 4
        Me.HgiText3.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText2
        '
        Me.HgiText2.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText2.EnterMoveNextControl = True
        Me.HgiText2.Location = New System.Drawing.Point(76, 30)
        Me.HgiText2.Name = "HgiText2"
        Me.HgiText2.P_Defecto = CType(0, Byte)
        Me.HgiText2.P_Edicion = CType(1, Byte)
        Me.HgiText2.P_Muestra = False
        Me.HgiText2.P_Tabla = ""
        Me.HgiText2.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText2.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText2.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText2.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText2.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText2.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText2.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText2.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText2.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText2.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText2.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText2.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText2.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText2.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText2.Properties.ValidateOnEnterKey = True
        Me.HgiText2.Size = New System.Drawing.Size(387, 20)
        Me.HgiText2.TabIndex = 2
        Me.HgiText2.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        'HgiText1
        '
        Me.HgiText1.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.HgiText1.EnterMoveNextControl = True
        Me.HgiText1.Location = New System.Drawing.Point(76, 4)
        Me.HgiText1.Name = "HgiText1"
        Me.HgiText1.P_Defecto = CType(0, Byte)
        Me.HgiText1.P_Edicion = CType(1, Byte)
        Me.HgiText1.P_Muestra = False
        Me.HgiText1.P_Tabla = "TblRegimenLab"
        Me.HgiText1.Properties.Appearance.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.Appearance.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.Appearance.Options.UseBackColor = True
        Me.HgiText1.Properties.Appearance.Options.UseForeColor = True
        Me.HgiText1.Properties.Appearance.Options.UseTextOptions = True
        Me.HgiText1.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.AppearanceFocused.BackColor = System.Drawing.Color.AliceBlue
        Me.HgiText1.Properties.AppearanceFocused.ForeColor = System.Drawing.Color.Black
        Me.HgiText1.Properties.AppearanceFocused.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceFocused.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.BackColor = System.Drawing.Color.White
        Me.HgiText1.Properties.AppearanceReadOnly.ForeColor = System.Drawing.Color.Gray
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseBackColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseForeColor = True
        Me.HgiText1.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.HgiText1.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near
        Me.HgiText1.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.HgiText1.Properties.ValidateOnEnterKey = True
        Me.HgiText1.Size = New System.Drawing.Size(66, 20)
        Me.HgiText1.TabIndex = 1
        Me.HgiText1.TipoDato = FworkHgi.HgiText.TipoDatos.Texto
        '
        '_LAbel1_1
        '
        Me._LAbel1_1.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me._LAbel1_1.BackColor = System.Drawing.Color.Transparent
        Me._LAbel1_1.Cursor = System.Windows.Forms.Cursors.Default
        Me._LAbel1_1.ForeColor = System.Drawing.SystemColors.ControlText
        Me._LAbel1_1.Location = New System.Drawing.Point(5, 16)
        Me._LAbel1_1.Name = "_LAbel1_1"
        Me._LAbel1_1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me._LAbel1_1.Size = New System.Drawing.Size(65, 19)
        Me._LAbel1_1.TabIndex = 32
        Me._LAbel1_1.Text = "*&Código "
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(5, 31)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(65, 16)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "&Descripción"
        '
        'Detalle
        '
        Me.Detalle.Controls.Add(Me.HgiGrid1)
        Me.Detalle.Name = "Detalle"
        Me.Detalle.Size = New System.Drawing.Size(502, 224)
        Me.Detalle.Text = "Detalle"
        '
        'HgiGrid1
        '
        Me.HgiGrid1.Adicionar = True
        Me.HgiGrid1.AutoGuardar = False
        Me.HgiGrid1.CamposAnt = True
        Me.HgiGrid1.Defecto = True
        Me.HgiGrid1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.HgiGrid1.EmbeddedNavigator.Text = "Barra de despalzamiento"
        Me.HgiGrid1.Location = New System.Drawing.Point(0, 0)
        Me.HgiGrid1.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.HgiGrid1.LookAndFeel.UseDefaultLookAndFeel = False
        Me.HgiGrid1.MuestraGrupo = False
        Me.HgiGrid1.MuestraTitulo = False
        Me.HgiGrid1.Name = "HgiGrid1"
        Me.HgiGrid1.P_Edicion = CType(1, Byte)
        Me.HgiGrid1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.RepositoryItemCheckEdit1, Me.RepositoryItemTimeEdit1})
        Me.HgiGrid1.Size = New System.Drawing.Size(502, 224)
        Me.HgiGrid1.SoloLectura = True
        Me.HgiGrid1.SoloLecturaW = False
        Me.HgiGrid1.TabIndex = 0
        Me.HgiGrid1.TeclaMaestro = False
        Me.HgiGrid1.Titulo = Nothing
        Me.HgiGrid1.ValidaCeros = True
        '
        'RepositoryItemCheckEdit1
        '
        Me.RepositoryItemCheckEdit1.AutoHeight = False
        Me.RepositoryItemCheckEdit1.Name = "RepositoryItemCheckEdit1"
        '
        'RepositoryItemTimeEdit1
        '
        Me.RepositoryItemTimeEdit1.AutoHeight = False
        Me.RepositoryItemTimeEdit1.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.RepositoryItemTimeEdit1.Name = "RepositoryItemTimeEdit1"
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
        Me.PanelTitulo.Location = New System.Drawing.Point(12, 2)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(523, 35)
        Me.PanelTitulo.TabIndex = 22
        '
        'LblTitulo
        '
        Me.LblTitulo.Location = New System.Drawing.Point(183, 10)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(66, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "LabelControl1"
        '
        'HgiNavegar1
        '
        Me.HgiNavegar1.BackColor = System.Drawing.Color.Transparent
        Me.HgiNavegar1.Location = New System.Drawing.Point(6, 277)
        Me.HgiNavegar1.MaximumSize = New System.Drawing.Size(520, 39)
        Me.HgiNavegar1.MinimumSize = New System.Drawing.Size(520, 54)
        Me.HgiNavegar1.Name = "HgiNavegar1"
        Me.HgiNavegar1.Size = New System.Drawing.Size(520, 54)
        Me.HgiNavegar1.TabIndex = 30
        '
        'FrmRegimenLab
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 340)
        Me.Controls.Add(Me.HgiNavegar1)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.XtraTabControl1)
        Me.Cursor = System.Windows.Forms.Cursors.Default
        Me.HelpButton = True
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Location = New System.Drawing.Point(4, 23)
        Me.MinimumSize = New System.Drawing.Size(16, 248)
        Me.Name = "FrmRegimenLab"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Tag = "ARegimenes"
        Me.Text = "Titulo"
        CType(Me.XtraTabControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.XtraTabControl1.ResumeLayout(False)
        Me.Registro.ResumeLayout(False)
        Me.PanelPpal.ResumeLayout(False)
        CType(Me.ChkLiquidaSalario.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkSabadosFestivos.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ChkPrimaVacaciones.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText6.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText5.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText4.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEdit3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEdit2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CheckEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText3.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText2.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.HgiText1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Detalle.ResumeLayout(False)
        CType(Me.HgiGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemCheckEdit1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepositoryItemTimeEdit1, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents HgiGrid1 As FworkHgi.HgiGrid
    Public WithEvents Registro As DevExpress.XtraTab.XtraTabPage
    Friend WithEvents DxErrorProvider1 As DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPpal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents HgiText2 As FworkHgi.HgiText
    Public WithEvents HgiText1 As FworkHgi.HgiText
    Public WithEvents _LAbel1_1 As System.Windows.Forms.Label
    Public WithEvents Label2 As System.Windows.Forms.Label
    Public WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents HgiText3 As FworkHgi.HgiText
    Friend WithEvents CheckEdit1 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents CheckEdit2 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents RepositoryItemCheckEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit
    Friend WithEvents RepositoryItemTimeEdit1 As DevExpress.XtraEditors.Repository.RepositoryItemTimeEdit
    Public WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents HgiText6 As FworkHgi.HgiText
    Public WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents HgiText5 As FworkHgi.HgiText
    Public WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents HgiText4 As FworkHgi.HgiText
    Friend WithEvents CheckEdit3 As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents ChkSabadosFestivos As FworkHgi.HgiCheck
    Friend WithEvents ChkPrimaVacaciones As FworkHgi.HgiCheck
    Friend WithEvents ChkLiquidaSalario As FworkHgi.HgiCheck
    Public WithEvents HgiNavegar1 As HgiNavegar
#End Region
End Class