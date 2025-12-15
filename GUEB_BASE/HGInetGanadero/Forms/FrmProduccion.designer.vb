Imports FworkHgi
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProduccion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmProduccion))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DatHasta = New FworkHgi.HgiFecha()
        Me.DatDesde = New FworkHgi.HgiFecha()
        Me.CmdGenerar = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TblAnimal = New FworkHgi.HgiComboTabla()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LblVacas = New System.Windows.Forms.Label()
        Me.XmAnimal = New FworkHgi.HgiComboTabla()
        Me.DgrDetalle = New FworkHgi.HgiGrid()
        Me.PanelPPal = New Dna2.Forms.AlphaGradientPanel()
        Me.DatFecha = New FworkHgi.HgiFecha()
        Me.TxtPromedio = New FworkHgi.HgiText()
        Me.TxtVacas = New FworkHgi.HgiText()
        Me.TxtTotal = New FworkHgi.HgiText()
        Me.PanelTitulo = New Dna2.Forms.AlphaGradientPanel()
        Me.LblTitulo = New DevExpress.XtraEditors.LabelControl()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DatHasta.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatHasta.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatDesde.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatDesde.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelPPal.SuspendLayout()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtPromedio.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtVacas.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelTitulo.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Fecha"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(30, 60)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Produccion"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.DatHasta)
        Me.GroupBox1.Controls.Add(Me.DatDesde)
        Me.GroupBox1.Controls.Add(Me.CmdGenerar)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Location = New System.Drawing.Point(295, 37)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(270, 67)
        Me.GroupBox1.TabIndex = 15
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Insertar detalle"
        '
        'DatHasta
        '
        Me.DatHasta.EditValue = Nothing
        Me.DatHasta.EnterMoveNextControl = True
        Me.DatHasta.Location = New System.Drawing.Point(58, 41)
        Me.DatHasta.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatHasta.Name = "DatHasta"
        Me.DatHasta.P_Defecto = CType(0, Byte)
        Me.DatHasta.P_HgiNavegar = Nothing
        Me.DatHasta.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatHasta.Properties.Appearance.Options.UseFont = True
        Me.DatHasta.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatHasta.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatHasta.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatHasta.Properties.ValidateOnEnterKey = True
        Me.DatHasta.Size = New System.Drawing.Size(76, 20)
        Me.DatHasta.TabIndex = 24
        '
        'DatDesde
        '
        Me.DatDesde.EditValue = Nothing
        Me.DatDesde.EnterMoveNextControl = True
        Me.DatDesde.Location = New System.Drawing.Point(58, 13)
        Me.DatDesde.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatDesde.Name = "DatDesde"
        Me.DatDesde.P_Defecto = CType(0, Byte)
        Me.DatDesde.P_HgiNavegar = Nothing
        Me.DatDesde.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatDesde.Properties.Appearance.Options.UseFont = True
        Me.DatDesde.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatDesde.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatDesde.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatDesde.Properties.ValidateOnEnterKey = True
        Me.DatDesde.Size = New System.Drawing.Size(76, 20)
        Me.DatDesde.TabIndex = 22
        '
        'CmdGenerar
        '
        Me.CmdGenerar.Location = New System.Drawing.Point(164, 39)
        Me.CmdGenerar.Name = "CmdGenerar"
        Me.CmdGenerar.Size = New System.Drawing.Size(92, 25)
        Me.CmdGenerar.TabIndex = 25
        Me.CmdGenerar.Text = "Generar"
        Me.CmdGenerar.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 49)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(35, 13)
        Me.Label4.TabIndex = 23
        Me.Label4.Text = "Hasta"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 23)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(38, 13)
        Me.Label3.TabIndex = 21
        Me.Label3.Text = "Desde"
        '
        'TblAnimal
        '
        Me.TblAnimal._EsConsulta = False
        Me.TblAnimal._EsGrid = False
        Me.TblAnimal._EsPersonaliza = True
        Me.TblAnimal.BackColor = System.Drawing.Color.Transparent
        Me.TblAnimal.CampoClave1 = Nothing
        Me.TblAnimal.CampoDes = Nothing
        Me.TblAnimal.Location = New System.Drawing.Point(161, 9)
        Me.TblAnimal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.TblAnimal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.TblAnimal.Name = "TblAnimal"
        Me.TblAnimal.P_Edicion = CType(3, Byte)
        Me.TblAnimal.P_STT = Nothing
        Me.TblAnimal.P_Tooltip = Nothing
        Me.TblAnimal.PReadOnly = False
        Me.TblAnimal.Size = New System.Drawing.Size(353, 22)
        Me.TblAnimal.TabIndex = 28
        Me.TblAnimal.Tabla = "TblAnimales"
        Me.TblAnimal.titulo = "&Animal"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(97, 37)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(31, 13)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Total"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(147, 37)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(51, 13)
        Me.Label6.TabIndex = 18
        Me.Label6.Text = "Promedio"
        '
        'LblVacas
        '
        Me.LblVacas.AutoSize = True
        Me.LblVacas.Location = New System.Drawing.Point(206, 37)
        Me.LblVacas.Name = "LblVacas"
        Me.LblVacas.Size = New System.Drawing.Size(37, 13)
        Me.LblVacas.TabIndex = 20
        Me.LblVacas.Text = "Vacas"
        '
        'XmAnimal
        '
        Me.XmAnimal._EsConsulta = False
        Me.XmAnimal._EsGrid = True
        Me.XmAnimal._EsPersonaliza = False
        Me.XmAnimal.BackColor = System.Drawing.Color.Transparent
        Me.XmAnimal.CampoClave1 = Nothing
        Me.XmAnimal.CampoDes = Nothing
        Me.XmAnimal.Location = New System.Drawing.Point(33, 346)
        Me.XmAnimal.MaximumSize = New System.Drawing.Size(500, 24)
        Me.XmAnimal.MinimumSize = New System.Drawing.Size(334, 20)
        Me.XmAnimal.Name = "XmAnimal"
        Me.XmAnimal.P_Edicion = CType(1, Byte)
        Me.XmAnimal.P_STT = Nothing
        Me.XmAnimal.P_Tooltip = Nothing
        Me.XmAnimal.PReadOnly = False
        Me.XmAnimal.Size = New System.Drawing.Size(366, 22)
        Me.XmAnimal.TabIndex = 4
        Me.XmAnimal.Tabla = "TblAnimales"
        Me.XmAnimal.titulo = "&Animal"
        '
        'DgrDetalle
        '
        Me.DgrDetalle.Adicionar = True
        Me.DgrDetalle.CamposAnt = True
        Me.DgrDetalle.Defecto = True
        Me.DgrDetalle.EmbeddedNavigator.Text = "barra de despalzamiento"
        Me.DgrDetalle.Location = New System.Drawing.Point(33, 79)
        Me.DgrDetalle.LookAndFeel.SkinName = "Black"
        Me.DgrDetalle.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat
        Me.DgrDetalle.LookAndFeel.UseDefaultLookAndFeel = False
        Me.DgrDetalle.MuestraGrupo = False
        Me.DgrDetalle.MuestraTitulo = False
        Me.DgrDetalle.Name = "DgrDetalle"
        Me.DgrDetalle.P_Edicion = CType(1, Byte)
        Me.DgrDetalle.Size = New System.Drawing.Size(203, 125)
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
        Me.PanelPPal.Controls.Add(Me.TblAnimal)
        Me.PanelPPal.Controls.Add(Me.DatFecha)
        Me.PanelPPal.Controls.Add(Me.TxtPromedio)
        Me.PanelPPal.Controls.Add(Me.TxtVacas)
        Me.PanelPPal.Controls.Add(Me.TxtTotal)
        Me.PanelPPal.Controls.Add(Me.DgrDetalle)
        Me.PanelPPal.Controls.Add(Me.XmAnimal)
        Me.PanelPPal.Controls.Add(Me.LblVacas)
        Me.PanelPPal.Controls.Add(Me.Label1)
        Me.PanelPPal.Controls.Add(Me.Label2)
        Me.PanelPPal.Controls.Add(Me.Label6)
        Me.PanelPPal.Controls.Add(Me.GroupBox1)
        Me.PanelPPal.Controls.Add(Me.Label5)
        Me.PanelPPal.CornerRadius = 20
        Me.PanelPPal.Corners = CType((((Dna2.Forms.Corner.TopLeft Or Dna2.Forms.Corner.TopRight) _
            Or Dna2.Forms.Corner.BottomLeft) _
            Or Dna2.Forms.Corner.BottomRight), Dna2.Forms.Corner)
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
        Me.PanelPPal.Location = New System.Drawing.Point(5, 40)
        Me.PanelPPal.Name = "PanelPPal"
        Me.PanelPPal.Rounded = True
        Me.PanelPPal.Size = New System.Drawing.Size(582, 371)
        Me.PanelPPal.TabIndex = 22
        '
        'DatFecha
        '
        Me.DatFecha.EditValue = Nothing
        Me.DatFecha.EnterMoveNextControl = True
        Me.DatFecha.Location = New System.Drawing.Point(70, 9)
        Me.DatFecha.MinimumSize = New System.Drawing.Size(75, 20)
        Me.DatFecha.Name = "DatFecha"
        Me.DatFecha.P_Defecto = CType(0, Byte)
        Me.DatFecha.P_HgiNavegar = Nothing
        Me.DatFecha.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatFecha.Properties.Appearance.Options.UseFont = True
        Me.DatFecha.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.UltraFlat
        Me.DatFecha.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DatFecha.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.DatFecha.Properties.ValidateOnEnterKey = True
        Me.DatFecha.Size = New System.Drawing.Size(76, 20)
        Me.DatFecha.TabIndex = 27
        '
        'TxtPromedio
        '
        Me.TxtPromedio.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtPromedio.EnterMoveNextControl = True
        Me.TxtPromedio.Location = New System.Drawing.Point(148, 51)
        Me.TxtPromedio.Name = "TxtPromedio"
        Me.TxtPromedio.P_Defecto = CType(0, Byte)
        Me.TxtPromedio.P_Edicion = CType(1, Byte)
        Me.TxtPromedio.P_HgiNavegar = Nothing
        Me.TxtPromedio.P_Muestra = True
        Me.TxtPromedio.P_Tabla = Nothing
        Me.TxtPromedio.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtPromedio.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedio.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtPromedio.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtPromedio.Properties.Mask.EditMask = "n2"
        Me.TxtPromedio.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtPromedio.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtPromedio.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtPromedio.Size = New System.Drawing.Size(47, 20)
        Me.TxtPromedio.TabIndex = 26
        Me.TxtPromedio.TipoDato = FworkHgi.HgiText.TipoDatos.Libre
        '
        'TxtVacas
        '
        Me.TxtVacas.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtVacas.EnterMoveNextControl = True
        Me.TxtVacas.Location = New System.Drawing.Point(201, 51)
        Me.TxtVacas.Name = "TxtVacas"
        Me.TxtVacas.P_Defecto = CType(0, Byte)
        Me.TxtVacas.P_Edicion = CType(1, Byte)
        Me.TxtVacas.P_HgiNavegar = Nothing
        Me.TxtVacas.P_Muestra = True
        Me.TxtVacas.P_Tabla = Nothing
        Me.TxtVacas.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtVacas.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVacas.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtVacas.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtVacas.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtVacas.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtVacas.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtVacas.Size = New System.Drawing.Size(47, 20)
        Me.TxtVacas.TabIndex = 25
        Me.TxtVacas.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
        '
        'TxtTotal
        '
        Me.TxtTotal.AceptaDigito = FworkHgi.HgiText.AceptaDigitos.Todos
        Me.TxtTotal.EnterMoveNextControl = True
        Me.TxtTotal.Location = New System.Drawing.Point(97, 52)
        Me.TxtTotal.Name = "TxtTotal"
        Me.TxtTotal.P_Defecto = CType(0, Byte)
        Me.TxtTotal.P_Edicion = CType(1, Byte)
        Me.TxtTotal.P_HgiNavegar = Nothing
        Me.TxtTotal.P_Muestra = True
        Me.TxtTotal.P_Tabla = Nothing
        Me.TxtTotal.Properties.Appearance.Options.UseTextOptions = True
        Me.TxtTotal.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotal.Properties.AppearanceReadOnly.Options.UseTextOptions = True
        Me.TxtTotal.Properties.AppearanceReadOnly.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.TxtTotal.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        Me.TxtTotal.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.TxtTotal.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtTotal.Size = New System.Drawing.Size(47, 20)
        Me.TxtTotal.TabIndex = 24
        Me.TxtTotal.TipoDato = FworkHgi.HgiText.TipoDatos.Valor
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
        Me.PanelTitulo.Location = New System.Drawing.Point(3, 3)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Rounded = True
        Me.PanelTitulo.Size = New System.Drawing.Size(584, 35)
        Me.PanelTitulo.TabIndex = 25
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
        Me.LblTitulo.Size = New System.Drawing.Size(111, 13)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Titulo"
        '
        'FrmProduccion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(740, 523)
        Me.Controls.Add(Me.PanelTitulo)
        Me.Controls.Add(Me.PanelPPal)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProduccion"
        Me.Text = "Captura de Produccion"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DatHasta.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatHasta.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatDesde.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatDesde.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DgrDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelPPal.ResumeLayout(False)
        Me.PanelPPal.PerformLayout()
        CType(Me.DatFecha.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DatFecha.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtPromedio.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtVacas.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TxtTotal.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelTitulo.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents XmAnimal As FworkHgi.HgiComboTabla
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents CmdGenerar As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents LblVacas As System.Windows.Forms.Label
    Friend WithEvents DgrDetalle As FworkHgi.HgiGrid
    Public WithEvents PanelTitulo As Dna2.Forms.AlphaGradientPanel
    Public WithEvents LblTitulo As DevExpress.XtraEditors.LabelControl
    Public WithEvents PanelPPal As Dna2.Forms.AlphaGradientPanel
    Friend WithEvents TxtPromedio As FworkHgi.HgiText
    Friend WithEvents TxtVacas As FworkHgi.HgiText
    Friend WithEvents TxtTotal As FworkHgi.HgiText
    Friend WithEvents DatFecha As FworkHgi.HgiFecha
    Friend WithEvents DatHasta As FworkHgi.HgiFecha
    Friend WithEvents DatDesde As FworkHgi.HgiFecha
    Friend WithEvents TblAnimal As FworkHgi.HgiComboTabla
End Class
